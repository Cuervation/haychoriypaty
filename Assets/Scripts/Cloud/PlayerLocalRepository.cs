using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace HayChoriYPaty.Cloud
{
    /// <summary>Bounded, non-mutating information that may be displayed before manual recovery.</summary>
    internal readonly struct LocalBackupPreview
    {
        internal readonly long? MarketBalanceCents;
        internal readonly long? TicketBalance;
        internal readonly int PendingCount;

        internal LocalBackupPreview(long? marketBalanceCents, long? ticketBalance, int pendingCount)
        { MarketBalanceCents = marketBalanceCents; TicketBalance = ticketBalance; PendingCount = pendingCount; }
    }

    [Serializable] public sealed class PlayerCloudOperation
    {
        public string id, snapshot, payloadHash;
        public long expectedRevision;
        public StreetMatchRecord match;
    }
    [Serializable] public sealed class PlayerLocalState
    {
        public int schemaVersion = 1;
        public string uid, snapshot, legacySourceHash, lastAcknowledgedMatchId;
        public long acknowledgedRevision;
        public bool migrationCommitted;
        public List<PlayerCloudOperation> pending = new List<PlayerCloudOperation>();
    }

    /// <summary>One durable account snapshot + outbox. Never writes the unowned PlayerPrefs v4 key.</summary>
    public sealed class PlayerLocalRepository
    {
        // Preview parsing is read-only and capped even if a concurrently modified file grows.
        internal const int MaxBackupPreviewBytes = 16 * 1024 * 1024;
        private const int MaxPendingOperations = 512;
        [Serializable] private sealed class CheckedFile { public string payload, hash; }
        private readonly string directory, path;
        public PlayerLocalState State { get; private set; }
        public PlayerLocalRepository(string root, string uid)
        {
            if (string.IsNullOrWhiteSpace(uid)) throw new ArgumentException("UID required");
            directory = Path.Combine(root, "Accounts", Hash(uid)); path = Path.Combine(directory, "state.json");
            bool hasPrimary = File.Exists(path);
            // A backup means this UID is not new. Do not auto-roll back to an older outbox.
            if (!hasPrimary && File.Exists(path + ".bak"))
                throw new InvalidDataException("Account file missing; recovery copy preserved");
            State = hasPrimary ? Read(path) : new PlayerLocalState { uid = uid };
            if (State.uid != uid || State.schemaVersion != 1 || State.pending == null || State.acknowledgedRevision < 0)
                throw new InvalidDataException("Invalid account envelope");
            for (int i = 0; i < State.pending.Count; i++)
            {
                var op = State.pending[i];
                if (op.expectedRevision != State.acknowledgedRevision + i || op.payloadHash != Hash(op.snapshot))
                    throw new InvalidDataException("Invalid outbox chain");
            }
        }
        public static string Hash(string value)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? ""))).Replace("-", "").ToLowerInvariant();
        }
        public static void ValidateSnapshot(string json)
        {
            if (string.IsNullOrWhiteSpace(json) || json.Length > 450000) throw new InvalidDataException("Invalid snapshot size");
            var save = JsonUtility.FromJson<StreetGame.SaveData>(json);
            if (save == null || save.version < 1 || save.version > 9 || save.unlockedLevel < 0 || save.unlockedLevel > 10 ||
                (save.version >= 7 && (save.unlockedLevelIds == null || save.unlockedLevelIds.Length != (save.version >= 9 ? 15 : save.version == 8 ? 14 : 13) || !save.unlockedLevelIds[0])))
                throw new InvalidDataException("Invalid snapshot version/progress");
            if (save.tickets != null && !save.tickets.IsValid()) throw new InvalidDataException("Invalid ticket ledger");
            if (save.market != null)
            {
                if (save.market.balanceCents < 0 || save.market.stockUnits == null || save.market.stockUnits.Length != 10)
                    throw new InvalidDataException("Invalid economy/inventory");
                foreach (int units in save.market.stockUnits) if (units < 0) throw new InvalidDataException("Negative inventory");
            }
        }

        /// <summary>
        /// Reads only the same UID's last-known-good copy for an explicit recovery preview.
        /// This never repairs, promotes, creates, or modifies account data.
        /// </summary>
        internal static bool TryReadBackupPreview(string root, string uid, out LocalBackupPreview preview)
        {
            preview = default;
            if (string.IsNullOrWhiteSpace(root) || string.IsNullOrWhiteSpace(uid)) return false;
            try
            {
                string path = Path.Combine(root, "Accounts", Hash(uid), "state.json.bak");
                byte[] bytes;
                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    long initialLength = stream.Length;
                    if (initialLength <= 0 || initialLength > MaxBackupPreviewBytes) return false;
                    using (var buffer = new MemoryStream((int)initialLength))
                    {
                        byte[] chunk = new byte[8192];
                        int read;
                        while ((read = stream.Read(chunk, 0, chunk.Length)) > 0)
                        {
                            if (buffer.Length + read > MaxBackupPreviewBytes) return false;
                            buffer.Write(chunk, 0, read);
                        }
                        if (stream.Length != initialLength || buffer.Length != initialLength) return false;
                        bytes = buffer.ToArray();
                    }
                }

                string json = new UTF8Encoding(false, true).GetString(bytes);
                var record = JsonUtility.FromJson<CheckedFile>(json);
                if (record == null || string.IsNullOrEmpty(record.payload) || record.hash != Hash(record.payload)) return false;
                var state = NormalizeOptionalRecords(JsonUtility.FromJson<PlayerLocalState>(record.payload));
                if (state == null || state.uid != uid || state.schemaVersion != 1 || state.acknowledgedRevision < 0 ||
                    state.pending == null || state.pending.Count > MaxPendingOperations || state.snapshot == null ||
                    state.acknowledgedRevision > long.MaxValue - state.pending.Count) return false;

                ValidateSnapshot(state.snapshot);
                var operationIds = new HashSet<string>(StringComparer.Ordinal);
                for (int i = 0; i < state.pending.Count; i++)
                {
                    var operation = state.pending[i];
                    if (operation == null || string.IsNullOrEmpty(operation.id) || !operationIds.Add(operation.id) ||
                        string.IsNullOrEmpty(operation.snapshot) || operation.expectedRevision != state.acknowledgedRevision + i ||
                        operation.payloadHash != Hash(operation.snapshot)) return false;
                    ValidateSnapshot(operation.snapshot);
                }
                if (state.pending.Count > 0 && state.pending[state.pending.Count - 1].snapshot != state.snapshot) return false;

                // The Unity DTO can synthesize zero-valued wallets for missing legacy fields.
                // Read only the recorded amounts from their exact top-level objects.
                var snapshot = JObject.Parse(state.snapshot, new JsonLoadSettings
                {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                });
                preview = new LocalBackupPreview(RecordedAmount(snapshot, "market", "balanceCents"),
                    RecordedAmount(snapshot, "tickets", "balance"), state.pending.Count);
                return true;
            }
            catch (Exception)
            {
                // Malformed or unreadable recovery data is not usable for preview; leave it untouched.
                preview = default;
                return false;
            }
        }
        private static long? RecordedAmount(JObject snapshot, string wallet, string field)
        {
            if (!(snapshot[wallet] is JObject section)) return null;
            JToken amount = section[field];
            if (amount == null || amount.Type == JTokenType.Null) return null;
            if (amount.Type != JTokenType.Integer)
                throw new InvalidDataException("Invalid recorded balance");
            long value = amount.Value<long>();
            if (value < 0) throw new InvalidDataException("Negative recorded balance");
            return value;
        }
        private static PlayerLocalState Read(string filename)
        {
            var record = JsonUtility.FromJson<CheckedFile>(File.ReadAllText(filename));
            if (record == null || record.hash != Hash(record.payload))
                throw new InvalidDataException("Account file damaged; recovery copy preserved");
            return NormalizeOptionalRecords(JsonUtility.FromJson<PlayerLocalState>(record.payload));
        }
        private void Write(PlayerLocalState next)
        {
            Directory.CreateDirectory(directory);
            string payload = JsonUtility.ToJson(next);
            byte[] bytes = Encoding.UTF8.GetBytes(JsonUtility.ToJson(new CheckedFile { payload = payload, hash = Hash(payload) }));
            string temp = path + ".tmp";
            using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
            { stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
            if (File.Exists(path)) File.Replace(temp, path, path + ".bak"); else File.Move(temp, path);
            State = next;
        }
        private static PlayerLocalState NormalizeOptionalRecords(PlayerLocalState state)
        {
            if (state?.pending != null)
                foreach (var operation in state.pending)
                    if (operation != null && StreetMatchRecord.IsAbsent(operation.match)) operation.match = null;
            return state;
        }
        private PlayerLocalState Copy() => NormalizeOptionalRecords(JsonUtility.FromJson<PlayerLocalState>(JsonUtility.ToJson(State)));
        public bool Commit(string snapshot, StreetMatchRecord match)
        {
            try
            {
                ValidateSnapshot(snapshot);
                if (StreetMatchRecord.IsAbsent(match)) match = null;
                if (match != null)
                {
                    bool alreadyQueued = State.pending.Exists(op => op.match != null && op.match.id == match.id);
                    if (alreadyQueued || State.lastAcknowledgedMatchId == match.id) match = null;
                }
                if (State.snapshot == snapshot && match == null) return true;
                // Bound disk growth, never drop pending economic operations to make room.
                if (State.pending.Count >= 512) return false;
                var next = Copy();
                next.pending.Add(new PlayerCloudOperation { id = Guid.NewGuid().ToString("N"), snapshot = snapshot,
                    payloadHash = Hash(snapshot), expectedRevision = next.acknowledgedRevision + next.pending.Count,
                    match = match == null ? null : JsonUtility.FromJson<StreetMatchRecord>(JsonUtility.ToJson(match)) });
                next.snapshot = snapshot; Write(next); return true;
            }
            catch (Exception) { return false; } // Preserve the prior durable state and fail the caller's command.
        }
        public void SetLegacySource(string hash)
        { var next = Copy(); next.legacySourceHash = hash; Write(next); }
        public void Acknowledge(string operationId, long revision)
        {
            if (State.pending.Count == 0 || State.pending[0].id != operationId || revision != State.pending[0].expectedRevision + 1)
                throw new InvalidDataException("Unexpected operation acknowledgment");
            var next = Copy();
            if (next.pending[0].match != null) next.lastAcknowledgedMatchId = next.pending[0].match.id;
            next.pending.RemoveAt(0); next.acknowledgedRevision = revision;
            if (!string.IsNullOrEmpty(next.legacySourceHash)) next.migrationCommitted = true;
            Write(next);
        }
        public void AdoptRemote(string snapshot, long revision, bool preserveBranch)
        {
            ValidateSnapshot(snapshot);
            if (revision < 1) throw new InvalidDataException("Invalid remote revision");
            if (State.pending.Count > 0 && !preserveBranch) throw new InvalidOperationException("Unsynced branch must be preserved");
            if (preserveBranch && File.Exists(path))
                File.Copy(path, Path.Combine(directory, "branch-" + Guid.NewGuid().ToString("N") + ".json"), false);
            var next = Copy(); next.snapshot = snapshot; next.acknowledgedRevision = revision; next.pending.Clear(); Write(next);
        }
        public static string BackupLegacy(string root, string legacyJson)
        {
            if (legacyJson == null) return null;
            string hash = Hash(legacyJson), folder = Path.Combine(root, "Legacy"); Directory.CreateDirectory(folder);
            string destination = Path.Combine(folder, hash + ".json");
            if (!File.Exists(destination))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(legacyJson);
                using (var stream = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                { stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
            }
            if (File.ReadAllText(destination) != legacyJson) throw new IOException("Legacy backup mismatch");
            return hash;
        }
        public static bool CanClaimLegacy(string root, string uid)
        { string file = Path.Combine(root, "Legacy", "owner"); return !File.Exists(file) || File.ReadAllText(file) == uid; }
        public static void ClaimLegacy(string root, string uid)
        {
            if (!CanClaimLegacy(root, uid)) throw new InvalidOperationException("Legacy already associated to another account");
            string folder = Path.Combine(root, "Legacy"); Directory.CreateDirectory(folder);
            string file = Path.Combine(folder, "owner");
            if (!File.Exists(file))
            {
                using (var stream = new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                { byte[] bytes = Encoding.UTF8.GetBytes(uid); stream.Write(bytes, 0, bytes.Length); stream.Flush(true); }
            }
        }
    }
}
