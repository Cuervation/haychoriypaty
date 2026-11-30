using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase.Firestore;

namespace HayChoriYPaty.Cloud
{
    public sealed class LevelLeaderboardEntry
    {
        public string uid, nickname;
        public long milliseconds;
    }

    public sealed class LevelLeaderboardSnapshot
    {
        public List<LevelLeaderboardEntry> top = new List<LevelLeaderboardEntry>();
        public LevelLeaderboardEntry me;
        public long myRank;
    }

    internal sealed class FirestoreLevelLeaderboardRepository
    {
        private readonly FirebaseFirestore db;
        private readonly string ownerUid;

        internal FirestoreLevelLeaderboardRepository(FirebaseFirestore firestore, string ownerUid)
        {
            db = firestore;
            this.ownerUid = ownerUid;
        }

        private CollectionReference Scores(int levelId)
        {
            if (!StreetLevelRanking.IsValidLevel(levelId)) throw new ArgumentOutOfRangeException(nameof(levelId));
            string board = FormattableString.Invariant($"v{StreetLevelRanking.BalanceVersion}-{levelId}");
            return db.Collection("levelLeaderboards").Document(board).Collection("scores");
        }

        internal Task<bool> PublishAsync(int levelId, int milliseconds, string nickname)
        {
            if (!StreetLevelRanking.IsValidMark(milliseconds)) throw new ArgumentOutOfRangeException(nameof(milliseconds));
            if (!StreetLeague.TryNormalizeNickname(nickname, out string clean)) throw new ArgumentException("Invalid apodo");
            DocumentReference row = Scores(levelId).Document(ownerUid);
            return db.RunTransactionAsync(async transaction =>
            {
                DocumentSnapshot existing = await transaction.GetSnapshotAsync(row);
                if (existing.Exists && existing.GetValue<long>("milliseconds") <= milliseconds)
                {
                    if (existing.GetValue<string>("nickname") != clean)
                        transaction.Update(row, new Dictionary<string, object> { { "nickname", clean } });
                    return false;
                }
                transaction.Set(row, new Dictionary<string, object> {
                    { "uid", ownerUid }, { "nickname", clean }, { "milliseconds", (long)milliseconds },
                    { "achievedAt", FieldValue.ServerTimestamp }
                });
                return true;
            });
        }

        internal async Task<LevelLeaderboardSnapshot> ReadAsync(int levelId)
        {
            var scores = Scores(levelId);
            // Firestore then uses document ID as its stable order if both public sort fields are identical.
            Query ordered = scores.OrderBy("milliseconds").OrderBy("achievedAt");
            Task<QuerySnapshot> topTask = ordered.Limit(LeaderboardSnapshot.TopSize).GetSnapshotAsync(Source.Server);
            Task<DocumentSnapshot> ownTask = scores.Document(ownerUid).GetSnapshotAsync(Source.Server);
            await Task.WhenAll(topTask, ownTask);
            var result = new LevelLeaderboardSnapshot();
            foreach (DocumentSnapshot row in (await topTask).Documents) result.top.Add(Entry(row));
            DocumentSnapshot own = await ownTask;
            if (!own.Exists) return result;
            int ownIndex = result.top.FindIndex(entry => entry.uid == ownerUid);
            if (ownIndex >= 0)
            {
                result.me = result.top[ownIndex];
                result.myRank = ownIndex + 1;
                return result;
            }
            result.me = Entry(own);
            try
            {
                AggregateQuerySnapshot above = await ordered.EndBefore(own).Count.GetSnapshotAsync(AggregateSource.Server);
                result.myRank = above.Count + 1;
            }
            catch (FirestoreException) { /* Keep displaying the player's mark if the position could not be read. */ }
            return result;
        }

        private static LevelLeaderboardEntry Entry(DocumentSnapshot row) => new LevelLeaderboardEntry
        {
            uid = row.Id, nickname = row.GetValue<string>("nickname"), milliseconds = row.GetValue<long>("milliseconds")
        };
    }
}
