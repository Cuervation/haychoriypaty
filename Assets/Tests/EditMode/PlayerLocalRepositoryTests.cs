using System;
using System.IO;
using NUnit.Framework;
using System.Reflection;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    public sealed class PlayerLocalRepositoryTests
    {
        [Serializable] private sealed class BackupEnvelope { public string payload, hash; }
        private string root;
        private static Type Repository => Type.GetType("HayChoriYPaty.Cloud.PlayerLocalRepository, Assembly-CSharp", true);
        private dynamic Repo(string uid) => Activator.CreateInstance(Repository, root, uid);
        private static string Save(long cents = 250) => "{\"version\":4,\"unlockedLevel\":2,\"market\":{\"balanceCents\":" + cents + ",\"stockUnits\":[0,0,0,0,0,0,0,0,0,0]}}";
        private static object Static(string name, params object[] args)
        {
            try { return Repository.GetMethod(name).Invoke(null, args); }
            catch (TargetInvocationException e) { throw e.InnerException; }
        }
        private object Preview(string uid, out object result)
        {
            var args = new object[] { root, uid, null };
            object success = Repository.GetMethod("TryReadBackupPreview", BindingFlags.Static | BindingFlags.NonPublic)
                .Invoke(null, args);
            result = (bool)success ? args[2] : null;
            return success;
        }
        private string BackupPath(string uid) => Path.Combine(root, "Accounts", (string)Static("Hash", uid), "state.json.bak");
        private static void WriteEnvelope(string path, string payload)
        {
            File.WriteAllText(path, JsonUtility.ToJson(new BackupEnvelope
            { payload = payload, hash = (string)Static("Hash", payload) }));
        }
        private static object PreviewField(object preview, string name) => preview.GetType()
            .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(preview);
        [SetUp] public void SetUp() { root = Path.Combine(Path.GetTempPath(), "hcyp-account-tests-" + Guid.NewGuid().ToString("N")); }
        [TearDown] public void TearDown() { if (Directory.Exists(root)) Directory.Delete(root, true); if (File.Exists(root)) File.Delete(root); }
        [Test] public void SnapshotAndStableOutboxSurviveRestart()
        {
            var repo = Repo("google-uid");
            Assert.IsTrue(repo.Commit(Save(), null));
            string id = repo.State.pending[0].id;
            repo = Repo("google-uid");
            Assert.AreEqual(id, repo.State.pending[0].id); Assert.AreEqual(0, repo.State.pending[0].expectedRevision);
            Assert.AreEqual(Save(), repo.State.snapshot);
            Assert.IsNull(repo.State.pending[0].match, "Restart must not create a phantom match from Unity inline serialization.");
        }
        [Test] public void VersionSevenRequiresTheExplicitStableIdUnlockSet()
        {
            const string valid = "{\"version\":7,\"unlockedLevel\":2,\"unlockedLevelIds\":[true,false,false,false,false,false,false,false,false,false,false,false,false],\"market\":{\"balanceCents\":250,\"stockUnits\":[0,0,0,0,0,0,0,0,0,0]}}";
            Assert.IsTrue(Repo("v7").Commit(valid, null));
            MethodInfo validate = Repository.GetMethod("ValidateSnapshot", BindingFlags.Public | BindingFlags.Static);
            string invalid = "{\"version\":7,\"unlockedLevel\":2,\"unlockedLevelIds\":[true,false],\"market\":{\"balanceCents\":250,\"stockUnits\":[0,0,0,0,0,0,0,0,0,0]}}";
            Assert.Throws<InvalidDataException>(() =>
            {
                try { validate.Invoke(null, new object[] { invalid }); }
                catch (TargetInvocationException error) { throw error.InnerException; }
            });
        }
        [Test] public void CopyAndAckNeverTurnNoMatchOperationsIntoEmptyMatches()
        {
            var repo = Repo("uid"); Assert.IsTrue(repo.Commit(Save(), null)); Assert.IsTrue(repo.Commit(Save(300), null));
            Assert.IsNull(repo.State.pending[0].match);
            repo.Acknowledge(repo.State.pending[0].id, 1);
            Assert.IsNull(repo.State.pending[0].match);
            repo = Repo("uid"); Assert.IsNull(repo.State.pending[0].match);
        }
        [Test] public void DuplicateSnapshotDoesNotCreateOperations()
        {
            var repo = Repo("uid"); repo.Commit(Save(), null); repo.Commit(Save(), null);
            Assert.AreEqual(1, repo.State.pending.Count);
        }
        [Test] public void MatchIdentityIsNotRequeuedBeforeOrAfterAck()
        {
            var repo = Repo("uid");
            dynamic match = Activator.CreateInstance(Type.GetType("HayChoriYPaty.StreetMatchRecord, Assembly-CSharp", true)); match.id = Guid.NewGuid().ToString("N");
            repo.Commit(Save(), match); repo.Commit(Save(), match);
            Assert.AreEqual(1, repo.State.pending.Count);
            repo.Acknowledge(repo.State.pending[0].id, 1);
            repo.Commit(Save(), match); Assert.AreEqual(0, repo.State.pending.Count);
        }
        [Test] public void OrderedAckIsDurableAndNeverRemovesAnotherOperation()
        {
            var repo = Repo("uid"); repo.Commit(Save(), null); repo.Commit(Save(300), null);
            Assert.Throws<InvalidDataException>(() => repo.Acknowledge(repo.State.pending[1].id, 2));
            repo.Acknowledge(repo.State.pending[0].id, 1);
            repo = Repo("uid");
            Assert.AreEqual(1, repo.State.acknowledgedRevision); Assert.AreEqual(1, repo.State.pending.Count);
            Assert.AreEqual(1, repo.State.pending[0].expectedRevision);
        }
        [Test] public void AccountsNeverShareTheirSnapshot()
        {
            Repo("uid-a").Commit(Save(), null);
            var other = Repo("uid-b"); Assert.IsNull(other.State.snapshot); Assert.AreEqual(0, other.State.pending.Count);
        }
        [Test] public void LegacyBackupIsExactAndCannotBeClaimedByTwoAccounts()
        {
            string original = Save(); string hash = (string)Static("BackupLegacy", root, original);
            Assert.AreEqual(original, File.ReadAllText(Path.Combine(root, "Legacy", hash + ".json")));
            Static("ClaimLegacy", root, "uid-a");
            Assert.IsFalse((bool)Static("CanClaimLegacy", root, "uid-b"));
            Assert.Throws<InvalidOperationException>(() => Static("ClaimLegacy", root, "uid-b"));
            Assert.AreEqual(hash, (string)Static("BackupLegacy", root, original));
        }
        [Test] public void CorruptOrNegativeSnapshotsAreRejectedWithoutReplacingGoodState()
        {
            var repo = Repo("uid"); repo.Commit(Save(), null);
            Assert.IsFalse(repo.Commit("not-json", null)); Assert.IsFalse(repo.Commit(Save(-1), null));
            Assert.AreEqual(Save(), Repo("uid").State.snapshot);
        }
        [Test] public void MissingPrimaryWithBackupRefusesToOpenAndPreservesRecoveryCopy()
        {
            const string uid = "uid";
            var repo = Repo(uid);
            Assert.IsTrue((bool)repo.Commit(Save(), null));
            Assert.IsTrue((bool)repo.Commit(Save(300), null));
            string primary = Path.Combine(root, "Accounts", (string)Static("Hash", uid), "state.json");
            string backupPath = primary + ".bak";
            byte[] backup = File.ReadAllBytes(backupPath);
            File.Move(primary, Path.Combine(root, "test-primary-not-present.json"));

            var failure = Assert.Throws<TargetInvocationException>(() => { Repo(uid); });
            Assert.That(failure.InnerException, Is.TypeOf<InvalidDataException>());

            CollectionAssert.AreEqual(backup, File.ReadAllBytes(backupPath));
            Assert.IsFalse(File.Exists(primary), "Never recreate the primary automatically from an older revision.");
            Assert.IsNull(Repo("unrelated-new-uid").State.snapshot);
        }
        [Test] public void BackupPreviewReportsPriorDurableProgressWithoutChangingBytes()
        {
            var repo = Repo("uid");
            Assert.IsTrue((bool)repo.Commit(Save(100), null));
            Assert.IsTrue((bool)repo.Commit(Save(300), null));
            string path = BackupPath("uid");
            byte[] before = File.ReadAllBytes(path);

            Assert.IsTrue((bool)Preview("uid", out object preview));

            Assert.AreEqual(100L, PreviewField(preview, "MarketBalanceCents"));
            Assert.IsNull(PreviewField(preview, "TicketBalance"), "Legacy snapshot has no ticket wallet.");
            Assert.AreEqual(1, PreviewField(preview, "PendingCount"));
            CollectionAssert.AreEqual(before, File.ReadAllBytes(path));
        }
        [TestCase("", false)]
        [TestCase(",\"market\":{\"stockUnits\":[0,0,0,0,0,0,0,0,0,0]},\"tickets\":{}", false)]
        [TestCase(",\"market\":{\"balanceCents\":0,\"stockUnits\":[0,0,0,0,0,0,0,0,0,0]},\"tickets\":{\"balance\":0}", true)]
        public void BackupPreviewDistinguishesAbsentAmountsFromKnownZero(string economy, bool hasAmounts)
        {
            var repo = Repo("uid");
            string snapshot = "{\"version\":4,\"unlockedLevel\":2" + economy + "}";
            Assert.IsTrue((bool)repo.Commit(snapshot, null));
            Assert.IsTrue((bool)repo.Commit(snapshot + " ", null));

            Assert.IsTrue((bool)Preview("uid", out object preview));

            long? expected = hasAmounts ? 0L : (long?)null;
            Assert.AreEqual(expected, PreviewField(preview, "MarketBalanceCents"));
            Assert.AreEqual(expected, PreviewField(preview, "TicketBalance"));
            Assert.AreEqual(1, PreviewField(preview, "PendingCount"));
        }
        [Test] public void BackupPreviewRejectsMissingInvalidForeignAndOversizedFiles()
        {
            Assert.IsFalse((bool)Preview("", out object emptyUid)); Assert.IsNull(emptyUid);
            Assert.IsFalse((bool)Preview("missing", out object missing)); Assert.IsNull(missing);

            var repo = Repo("uid"); Assert.IsTrue((bool)repo.Commit(Save(), null)); Assert.IsTrue((bool)repo.Commit(Save(300), null));
            string path = BackupPath("uid");
            byte[] original = File.ReadAllBytes(path);
            File.WriteAllText(path, "corrupt");
            Assert.IsFalse((bool)Preview("uid", out object corrupt)); Assert.IsNull(corrupt);

            var record = JsonUtility.FromJson<BackupEnvelope>(System.Text.Encoding.UTF8.GetString(original));
            string foreign = record.payload.Replace("\"uid\":\"uid\"", "\"uid\":\"foreign\"");
            Assert.AreNotEqual(record.payload, foreign);
            WriteEnvelope(path, foreign);
            Assert.IsFalse((bool)Preview("uid", out object wrongOwner)); Assert.IsNull(wrongOwner);

            File.WriteAllBytes(path, new byte[16 * 1024 * 1024 + 1]);
            Assert.IsFalse((bool)Preview("uid", out object oversized)); Assert.IsNull(oversized);
        }
        [Test] public void BackupPreviewRejectsInvalidPendingChainOrHash()
        {
            var repo = Repo("uid"); Assert.IsTrue((bool)repo.Commit(Save(), null)); Assert.IsTrue((bool)repo.Commit(Save(300), null));
            string path = BackupPath("uid");
            var record = JsonUtility.FromJson<BackupEnvelope>(File.ReadAllText(path));

            string invalidHash = record.payload.Replace("\"payloadHash\":\"", "\"payloadHash\":\"invalid");
            Assert.AreNotEqual(record.payload, invalidHash);
            WriteEnvelope(path, invalidHash);
            Assert.IsFalse((bool)Preview("uid", out object badHash)); Assert.IsNull(badHash);

            string invalidChain = record.payload.Replace("\"expectedRevision\":0", "\"expectedRevision\":8");
            Assert.AreNotEqual(record.payload, invalidChain);
            WriteEnvelope(path, invalidChain);
            Assert.IsFalse((bool)Preview("uid", out object badRevision)); Assert.IsNull(badRevision);
        }
        [Test] public void DiskWriteFailureDoesNotAcknowledgeTheCommand()
        {
            File.WriteAllText(root, "not-a-directory"); var repo = Repo("uid");
            Assert.IsFalse(repo.Commit(Save(), null)); Assert.IsNull(repo.State.snapshot); Assert.AreEqual(0, repo.State.pending.Count);
        }
        [Test] public void ConflictRequiresPreservingTheEntireLocalBranch()
        {
            var repo = Repo("uid"); repo.Commit(Save(), null);
            Assert.Throws<InvalidOperationException>(() => repo.AdoptRemote(Save(500), 8, false));
            repo.AdoptRemote(Save(500), 8, true);
            Assert.AreEqual(8, repo.State.acknowledgedRevision); Assert.AreEqual(0, repo.State.pending.Count);
            Assert.AreEqual(1, Directory.GetFiles(Path.Combine(root, "Accounts", (string)Static("Hash", "uid")), "branch-*.json").Length);
        }
    }
}
