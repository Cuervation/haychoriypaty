using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine;

namespace HayChoriYPaty.Cloud
{
    public enum PlayerSessionState { Initializing, LoginRequired, Authenticating, Recovering, LegacyConsent, Ready, Conflict, Error, LocalSaveReview }
    public enum AccountEntry { General, Play, Profile }
    internal enum AccountLoginNotice { None, Offline, Timeout, Failed, Expired }
    [Serializable] public sealed class PlayerFirebaseConfig
    {
        public string projectId, appId, apiKey, webClientId;
        /// <summary>Firebase iOS app (com.haychoriypaty.game) and its iOS OAuth client, used only by the iOS player.</summary>
        public string iosAppId, iosApiKey, iosClientId;
#if UNITY_IOS && !UNITY_EDITOR
        public string PlatformAppId => iosAppId;
        public string PlatformApiKey => iosApiKey;
        public string SignInClientId => iosClientId;
#else
        public string PlatformAppId => appId;
        public string PlatformApiKey => apiKey;
        public string SignInClientId => webClientId;
#endif
    }

    /// <summary>Auth is a hard lifecycle gate, not just a hidden play button. No guest path exists.</summary>
    public sealed class FirebasePlayerSession : MonoBehaviour
    {
        // Legacy community ranking re-enabled by request. Client scores are not authoritative.
        internal static bool PublicRankingsEnabled => true;
        public const string ProjectId = "haychoriypaty";
        public static FirebasePlayerSession Instance { get; private set; }
        public PlayerSessionState State { get; private set; } = PlayerSessionState.Initializing;
        public bool AccountMenuOpen => accountOpen;
        public bool BlocksGameInput
        {
            get
            {
#if UNITY_EDITOR
                if (StreetGame.AllowEditorTestInitialization) return false;
#endif
                return State != PlayerSessionState.Ready || accountOpen;
            }
        }
        public string ProgressSyncStatus
        {
            get
            {
                if (State != PlayerSessionState.Ready) return "Esperando sesión de Google";
                if (offline) return OfflineProfileStatus;
                if (syncing || local == null || local.State.pending.Count > 0 || local.State.acknowledgedRevision < 1)
                    return "Pendiente de sincronizar con Firebase";
                return "Sincronizado con Firebase";
            }
        }
        public string OfflineProfileStatus => State == PlayerSessionState.Ready && offline
            ? local != null && local.State.pending.Count > 0 ? "Sin conexión · Progreso por sincronizar" : "Sin conexión"
            : null;
        private string message, errorTitle, root, legacyJson, legacyHash;
        private AccountEntry accountEntry;
        private AccountLoginNotice loginNotice;
        private bool confirmAccountChange, confirmSignOut;
        private string conflictLocalSummary, conflictCloudSummary;
        private PlayerFirebaseConfig config;
        private FirebaseApp app;
        private FirebaseAuth auth;
        private FirebaseFirestore firestore;
        private GoogleCredentialProvider google;
        private PlayerLocalRepository local;
        private string localSaveReviewUid;
        private LocalBackupPreview? localBackupPreview;
        private FirestorePlayerRepository remote;
        private RemotePlayerState conflictRemote;
        private StreetGame game;
        private Texture2D googleButton;
        private int generation;
        private bool syncing, offline, accountOpen, initialSyncWaiting;
        private float retryAt, retryDelay = 2;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Install()
        {
#if UNITY_EDITOR
            if (StreetGame.AllowEditorTestInitialization) return;
#endif
            if (Instance != null) return;
            var host = new GameObject("FirebasePlayerSession"); DontDestroyOnLoad(host); host.AddComponent<FirebasePlayerSession>();
        }
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            root = Path.Combine(Application.persistentDataPath, "PlayerCloud");
            google = gameObject.AddComponent<GoogleCredentialProvider>();
            googleButton = Resources.Load<Texture2D>("Google/google-g");
        }
        private async void Start() { await BootstrapAsync(); }
        private void OnDestroy()
        {
            generation++;
            if (auth != null) auth.StateChanged -= OnAuthChanged;
            if (Instance == this)
            {
                HayChoriYPaty.Ads.AdsPrivacy.ResetSession();
                Instance = null;
            }
        }
        private void OnAuthChanged(object sender, EventArgs args)
        {
            var current = auth.CurrentUser;
            if ((local != null && (current == null || current.UserId != local.State.uid)) ||
                (localSaveReviewUid != null && !SameLocalReviewOwner(localSaveReviewUid, IsGoogleUser(current) ? current.UserId : null)))
            {
                HayChoriYPaty.Ads.AdsPrivacy.ResetSession();
                ClearLocalSaveReview();
                generation++; game?.SuspendPlayer();
                State = PlayerSessionState.LoginRequired; loginNotice = AccountLoginNotice.Expired;
                accountEntry = AccountEntry.General; confirmAccountChange = confirmSignOut = false;
                accountOpen = true;
                FindAnyObjectByType<StreetView>()?.ReturnToHubAfterAuthenticationRequired();
            }
        }
        private async Task BootstrapAsync()
        {
            int ticket = ++generation;
            ClearLocalSaveReview();
            initialSyncWaiting = false;
            State = PlayerSessionState.Initializing; loginNotice = AccountLoginNotice.None;
            try
            {
                if (game != null && !game.SuspendPlayer()) throw new IOException("Previous account snapshot not durable");
                // Legacy bytes are backed up before the game can initialize or repair anything.
                legacyJson = PlayerPrefs.HasKey(StreetGame.ProgressKey) ? PlayerPrefs.GetString(StreetGame.ProgressKey) : null;
                legacyHash = PlayerLocalRepository.BackupLegacy(root, legacyJson);
                var asset = Resources.Load<TextAsset>("player-firebase-config");
                if (asset == null) throw new InvalidOperationException("Firebase configuration is not installed");
                config = JsonUtility.FromJson<PlayerFirebaseConfig>(asset.text);
                if (config == null || config.projectId != ProjectId || string.IsNullOrEmpty(config.PlatformAppId) ||
                    string.IsNullOrEmpty(config.PlatformApiKey) || string.IsNullOrEmpty(config.SignInClientId))
                    throw new InvalidOperationException("Invalid Firebase target/OAuth configuration");
                var dependency = await Within(FirebaseApp.CheckAndFixDependenciesAsync());
                if (ticket != generation || this == null) return;
                if (dependency != DependencyStatus.Available) throw new InvalidOperationException("Firebase dependencies unavailable");
                if (app == null) app = FirebaseApp.GetInstance("HayChoriYPatyPlayer") ?? FirebaseApp.Create(
                    new AppOptions { ProjectId = config.projectId, AppId = config.PlatformAppId, ApiKey = config.PlatformApiKey }, "HayChoriYPatyPlayer");
                if (app.Options.ProjectId != ProjectId) throw new InvalidOperationException("Firebase project mismatch");
                if (auth == null) { auth = FirebaseAuth.GetAuth(app); auth.StateChanged += OnAuthChanged; }
                firestore = FirebaseFirestore.GetInstance(app);
                if (IsGoogleUser(auth.CurrentUser))
                {
                    await ResolvePlayerAsync(ticket);
                    if (ticket == generation && accountOpen) ContinueToGameAfterGoogleSignIn();
                }
                else State = PlayerSessionState.LoginRequired;
            }
            catch (Exception error)
            {
                LogFailure("bootstrap", error);
                if (ticket == generation) Fail("No pudimos preparar el acceso. Tu progreso está protegido. Reintentá.");
            }
        }
        private static bool IsGoogleUser(FirebaseUser user) => user != null && !user.IsAnonymous && user.ProviderData.Any(p => p.ProviderId == "google.com");
        public async void SignIn()
        {
            if (auth == null || State != PlayerSessionState.LoginRequired) return;
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                loginNotice = AccountLoginNotice.Offline;
                return;
            }
            int ticket = ++generation;
            State = PlayerSessionState.Authenticating;
            loginNotice = AccountLoginNotice.None;
            try
            {
                string idToken = await Within(google.SignInAsync(config.SignInClientId), 65);
                if (ticket != generation) return;
                await Within(auth.SignInWithCredentialAsync(GoogleAuthProvider.GetCredential(idToken, null)));
                idToken = null;
                if (ticket != generation) return;
                if (!IsGoogleUser(auth.CurrentUser)) throw new InvalidOperationException("Google provider required");
                await ResolvePlayerAsync(ticket);
                if (ticket == generation && accountOpen && IsGoogleUser(auth.CurrentUser)) ContinueToGameAfterGoogleSignIn();
            }
            catch (Exception error)
            {
                if (ticket != generation || this == null) return;
                if (State == PlayerSessionState.Recovering)
                {
                    LogFailure("player-recovery", error);
                    Fail("No pudimos cargar tu progreso. Volvé a intentar.", "NO PUDIMOS CARGAR TU PROGRESO");
                    return;
                }
                google.Cancel();
                loginNotice = ClassifyLoginFailure(error, Application.internetReachability == NetworkReachability.NotReachable);
                if (loginNotice != AccountLoginNotice.None) LogFailure("google-sign-in", error);
                State = PlayerSessionState.LoginRequired;
            }
        }
        private static AccountLoginNotice ClassifyLoginFailure(Exception error, bool unreachable)
        {
            if (error is OperationCanceledException) return AccountLoginNotice.None;
            if (unreachable) return AccountLoginNotice.Offline;
            return error is TimeoutException ? AccountLoginNotice.Timeout : AccountLoginNotice.Failed;
        }
        private async Task ResolvePlayerAsync(int ticket)
        {
            var owner = auth?.CurrentUser;
            if (ticket != generation || !IsGoogleUser(owner)) return;
            State = PlayerSessionState.Recovering;
            ClearLocalSaveReview();
            string uid = owner.UserId;
            try { local = new PlayerLocalRepository(root, uid); }
            catch (Exception error) when (error is IOException || error is InvalidDataException ||
                                          error is UnauthorizedAccessException || error is ArgumentException)
            {
                LogFailure("local-save-open", error);
                var current = auth?.CurrentUser;
                if (ticket != generation || !IsGoogleUser(current) || current.UserId != uid) return;
                local = null; remote = null; conflictRemote = null;
                initialSyncWaiting = false; offline = false;
                localSaveReviewUid = uid;
                State = PlayerSessionState.LocalSaveReview;
                RefreshLocalBackupReview();
                OpenAccountMenu();
                return; // A local fault must not fall through to cloud adoption, play or a new profile.
            }
            remote = new FirestorePlayerRepository(firestore, uid);
            leaderboardNickname = null; publishedPoints = -1; publishedWonLevels = -1;
            RemotePlayerState cloud;
            try { cloud = await Within(remote.ReadAsync()); }
            catch (Exception error)
            {
                LogFailure("firestore-read", error);
                // Only a previously owned durable profile is available offline, never an unowned legacy save.
                if (ticket == generation && local.State.snapshot != null && IsTransient(error))
                { Activate(local.State.snapshot); offline = true; return; }
                throw;
            }
            if (ticket != generation || !IsGoogleUser(auth.CurrentUser) || auth.CurrentUser.UserId != uid) return;
            if (local.State.snapshot != null)
            {
                if (local.State.pending.Count > 0)
                {
                    if (cloud != null && cloud.revision != local.State.acknowledgedRevision &&
                        !(cloud.revision == local.State.pending[0].expectedRevision + 1 && cloud.operationId == local.State.pending[0].id))
                    { ShowConflict(cloud); return; }
                    Activate(local.State.snapshot); retryAt = 0; SyncPending(); return;
                }
                if (cloud == null) throw new InvalidOperationException("Previously acknowledged cloud profile missing");
                if (cloud.revision < local.State.acknowledgedRevision ||
                    (cloud.revision == local.State.acknowledgedRevision && cloud.snapshot != local.State.snapshot))
                { ShowConflict(cloud); return; }
                local.AdoptRemote(cloud.snapshot, cloud.revision, false); Activate(local.State.snapshot); return;
            }
            bool unownedLegacy = legacyJson != null && PlayerLocalRepository.CanClaimLegacy(root, uid);
            if (cloud != null)
            {
                if (unownedLegacy) { ShowConflict(cloud, true); return; }
                local.AdoptRemote(cloud.snapshot, cloud.revision, false); Activate(local.State.snapshot); return;
            }
            if (unownedLegacy)
            { State = PlayerSessionState.LegacyConsent; return; }
            Activate(null); // New profile only after a real authenticated server read proves cloud is empty.
            SyncPending();
        }
        private void Activate(string snapshot)
        {
            game = FindAnyObjectByType<StreetGame>();
            var ownerRepository = local; // A stale callback may only ever write its original UID's local envelope.
            if (game == null || !game.ActivatePlayer(snapshot, (json, match) => ownerRepository.Commit(json, match)))
                throw new InvalidOperationException("Cannot safely activate player data");
            initialSyncWaiting = ownerRepository.State.acknowledgedRevision == 0;
            State = initialSyncWaiting ? PlayerSessionState.Recovering : PlayerSessionState.Ready;
            offline = false; retryDelay = 2; retryAt = 0;
        }
        private void ContinueToGameAfterGoogleSignIn()
        {
            if (game == null || !game.IsPlayerActive || State != PlayerSessionState.Ready) return;
            accountOpen = false;
            FindAnyObjectByType<StreetView>()?.ContinueToGameAfterGoogleSignIn();
        }

        public void ConfirmLegacyImport()
        {
            if (State != PlayerSessionState.LegacyConsent || !IsGoogleUser(auth.CurrentUser)) return;
            try
            {
                PlayerLocalRepository.ValidateSnapshot(legacyJson);
                PlayerLocalRepository.ClaimLegacy(root, auth.CurrentUser.UserId);
                local.SetLegacySource(legacyHash); Activate(legacyJson); SyncPending(); ContinueToGameAfterGoogleSignIn();
            }
            catch (Exception error)
            {
                LogFailure("legacy-import", error);
                Fail("No pudimos vincular la partida. La copia original sigue protegida.");
            }
        }
        public void UseRemotePreservingLocal()
        {
            if (State != PlayerSessionState.Conflict || conflictRemote == null) return;
            try
            {
                if (game != null && game.IsPlayerActive && !game.SuspendPlayer()) throw new IOException();
                if (legacyJson != null && PlayerLocalRepository.CanClaimLegacy(root, local.State.uid))
                    PlayerLocalRepository.ClaimLegacy(root, local.State.uid);
                local.AdoptRemote(conflictRemote.snapshot, conflictRemote.revision, true); Activate(local.State.snapshot);
                conflictRemote = null; ContinueToGameAfterGoogleSignIn();
            }
            catch (Exception error)
            {
                LogFailure("conflict-local-adoption", error);
                Fail("No pudimos cambiar de progreso con seguridad. Conservamos ambas copias.");
            }
        }
        private void ShowConflict(RemotePlayerState cloud, bool fromLegacy = false)
        {
            if (State == PlayerSessionState.Ready)
            {
                OpenAccountMenu();
                FindAnyObjectByType<StreetView>()?.ReturnToHubAfterAuthenticationRequired();
            }
            game?.SuspendPlayer();
            conflictRemote = cloud;
            conflictLocalSummary = AccountSaveSummary(fromLegacy ? legacyJson : local?.State.snapshot);
            conflictCloudSummary = AccountSaveSummary(cloud?.snapshot);
            State = PlayerSessionState.Conflict;
            if (cloud == null) Fail("No encontramos la copia de la nube. Conservamos tu progreso local.", "NO PUDIMOS CARGAR LA NUBE");
        }
        private static string AccountSaveSummary(string snapshot)
        {
            if (string.IsNullOrEmpty(snapshot) ||
                snapshot.IndexOf("\"statistics\"", StringComparison.Ordinal) < 0) return "Sin resumen disponible";
            try
            {
                // Use only the stored stats, never activate or repair a save just to render it.
                var stats = JsonUtility.FromJson<StreetGame.SaveData>(snapshot)?.statistics;
                if (stats != null)
                {
                    int levels = StreetLeague.WonLevels(stats);
                    return $"{levels} {(levels == 1 ? "cancha" : "canchas")} · {StreetLeague.Points(stats):N0} pts";
                }
            }
            catch (ArgumentException) { /* An unreadable summary must not block the safe conflict options. */ }
            return "Sin resumen disponible";
        }
        private void Update()
        {
            if ((State == PlayerSessionState.Ready || (initialSyncWaiting && State == PlayerSessionState.Recovering)) &&
                local != null && local.State.pending.Count > 0 && Time.unscaledTime >= retryAt)
                SyncPending();
            // Ranking prefetch (2026-11-26): read once per sign-in as soon as the session is ready (usually behind the splash).
            if (PublicRankingsEnabled && prefetchedLeaderboardGeneration != generation && LeaderboardReady) PrefetchLeaderboard();
            if (PublicRankingsEnabled && Time.unscaledTime >= nextLevelRankingPublicationCheck)
            {
                nextLevelRankingPublicationCheck = Time.unscaledTime + 1f;
                _ = EnsureLevelLeaderboardPublicationsAsync();
            }
        }
        private async void SyncPending()
        {
            if (syncing || (State != PlayerSessionState.Ready && !(initialSyncWaiting && State == PlayerSessionState.Recovering)) ||
                !IsGoogleUser(auth?.CurrentUser)) return;
            syncing = true; int ticket = generation;
            var repository = local; var server = remote;
            try
            {
                for (int i = 0; i < 8 && repository.State.pending.Count > 0; i++)
                {
                    var op = repository.State.pending[0];
                    long revision = await Within(server.CommitAsync(op));
                    if (ticket != generation || this == null) return;
                    repository.Acknowledge(op.id, revision); offline = false; retryDelay = 2;
                    if (initialSyncWaiting && repository.State.acknowledgedRevision > 0)
                    {
                        initialSyncWaiting = false;
                        State = PlayerSessionState.Ready;
                        if (accountOpen) ContinueToGameAfterGoogleSignIn();
                    }
                }
                retryAt = Time.unscaledTime + 1;
                PublishLeaderboardInBackground();
            }
            catch (Exception error)
            {
                if (ticket != generation || this == null) return;
                LogFailure("firestore-commit", error);
                if (ContainsConflict(error))
                {
                    try { var cloud = await Within(server.ReadAsync()); if (ticket == generation) ShowConflict(cloud); }
                    catch (Exception reconcileError)
                    {
                        LogFailure("firestore-conflict-reconcile", reconcileError);
                        if (ticket == generation) Fail("No pudimos reconciliar el progreso. Tus datos locales están protegidos.");
                    }
                }
                else if (!IsTransient(error)) HandlePermanentSyncFailure();
                else
                {
                    offline = true; retryAt = Time.unscaledTime + retryDelay; retryDelay = Mathf.Min(120, retryDelay * 2);
                }
            }
            finally { syncing = false; }
        }
        private void HandlePermanentSyncFailure()
        {
            // A terminal commit can fail while StreetView is still on the round. Suspending
            // clears StreetGame.Sim; move to the account hub before that leaves a blank scene.
            game?.SuspendPlayer();
            OpenAccountMenu();
            FindAnyObjectByType<StreetView>()?.ReturnToHubAfterAuthenticationRequired();
            Fail("Tu progreso local está protegido. Volvé a intentar.", "NO PUDIMOS SINCRONIZAR");
        }
        private static bool ContainsConflict(Exception error) => error is CloudRevisionConflict ||
            (error.InnerException != null && ContainsConflict(error.InnerException));
        private static void LogFailure(string stage, Exception error)
        {
            // Never log Exception.Message/ToString: provider exceptions can contain account identifiers or tokens.
            Debug.LogError("[FirebasePlayerSession] " + FormatFailureDiagnostic(stage, error));
        }
        private static string FormatFailureDiagnostic(string stage, Exception error)
        {
            string diagnostic = "stage=" + stage + " exceptionType=" + (error == null ? "Unknown" : error.GetType().Name);
            FirebaseException firebaseError = FindFirebaseException(error);
            if (firebaseError != null) diagnostic += " firebaseErrorCode=" + firebaseError.ErrorCode;
            FirestoreException firestoreError = FindFirestoreException(error);
            if (firestoreError != null) diagnostic += " firestoreErrorCode=" + firestoreError.ErrorCode;
            return diagnostic;
        }
        private static FirebaseException FindFirebaseException(Exception error)
        {
            Exception current = error;
            for (int depth = 0; current != null && depth < 16; depth++, current = current.InnerException)
                if (current is FirebaseException firebaseError) return firebaseError;
            return null;
        }
        private static FirestoreException FindFirestoreException(Exception error)
        {
            Exception current = error;
            for (int depth = 0; current != null && depth < 16; depth++, current = current.InnerException)
                if (current is FirestoreException firestoreError) return firestoreError;
            return null;
        }
        private static bool IsTransient(Exception error)
        {
            if (error is TimeoutException) return true;
            FirestoreException firestoreError = FindFirestoreException(error);
            if (firestoreError != null) return IsTransient(firestoreError.ErrorCode);
            if (error is FirebaseException firebaseError)
                return IsTransient((FirestoreError)firebaseError.ErrorCode);
            return error.InnerException != null && IsTransient(error.InnerException);
        }
        private static bool IsTransient(FirestoreError code) => code == FirestoreError.Unavailable ||
            code == FirestoreError.DeadlineExceeded || code == FirestoreError.Cancelled || code == FirestoreError.Aborted;
        // ---- Ranking de la hinchada (2026-11-25): public apodo + Liga points, one row per player (rules: leaderboard/{uid}). ----
        private string leaderboardNickname;
        private long publishedPoints = -1, publishedWonLevels = -1;
        private bool publishingLeaderboard;
        private LeaderboardSnapshot cachedLeaderboard;
        private Task<LeaderboardSnapshot> leaderboardLoad;
        private int cachedLeaderboardGeneration = -1, leaderboardLoadGeneration = -1, prefetchedLeaderboardGeneration = -1;
        private const string LeaderboardNicknameKey = "HayChoriYPaty.Leaderboard.Nickname.";

        // Separate publication state from General. A timeout or permission failure here must not stop normal saves or Liga.
        private sealed class LevelRankingPublication
        {
            internal readonly int generation;
            internal readonly int[] marks = new int[StreetLevelRanking.LevelCount];
            internal readonly int[] customers = new int[StreetLevelRanking.LevelCount];
            internal readonly string[] nicknames = new string[StreetLevelRanking.LevelCount];
            internal long revision = -1;
            internal string nickname;
            internal float retryAt;
            internal Task pending;
            internal LevelRankingPublication(int generation) { this.generation = generation; }
        }
        private LevelRankingPublication levelRankingPublication;
        private int verifiedLevelRankingNicknameGeneration = -1;
        private float nextLevelRankingPublicationCheck;

        public async Task<LevelLeaderboardSnapshot> LoadLevelLeaderboardAsync(int levelId)
        {
            if (!PublicRankingsEnabled) throw new InvalidOperationException("Public rankings are temporarily disabled");
            if (!LeaderboardReady) throw new InvalidOperationException("Ranking unavailable");
            int ticket = generation;
            var repository = new FirestoreLevelLeaderboardRepository(firestore, auth.CurrentUser.UserId);
            await EnsureLevelLeaderboardPublicationsAsync(retryNow: true);
            if (ticket != generation) throw new OperationCanceledException();
            LevelLeaderboardSnapshot snapshot = await Within(repository.ReadAsync(levelId));
            if (ticket != generation) throw new OperationCanceledException();
            return snapshot;
        }

        private Task EnsureLevelLeaderboardPublicationsAsync(bool retryNow = false)
        {
            if (!PublicRankingsEnabled) return Task.CompletedTask;
            if (!LeaderboardReady || verifiedLevelRankingNicknameGeneration != generation ||
                local == null || local.State.acknowledgedRevision < 1 ||
                local.State.pending.Count != 0 || string.IsNullOrEmpty(local.State.snapshot)) return Task.CompletedTask;
            string nickname = LeaderboardNickname;
            if (nickname == null) return Task.CompletedTask;
            if (levelRankingPublication == null || levelRankingPublication.generation != generation)
                levelRankingPublication = new LevelRankingPublication(generation);
            var publication = levelRankingPublication;
            if (publication.pending != null && !publication.pending.IsCompleted) return publication.pending;
            long revision = local.State.acknowledgedRevision;
            if (publication.revision == revision && publication.nickname == nickname) return Task.CompletedTask;
            if (!retryNow && Time.unscaledTime < publication.retryAt) return Task.CompletedTask;
            // Synchronize only records in the confirmed profile. In-memory game stats can be ahead of the outbox.
            var repository = new FirestoreLevelLeaderboardRepository(firestore, auth.CurrentUser.UserId);
            return publication.pending = PublishLevelLeaderboardRecordsAsync(repository, publication, local.State.snapshot, revision, nickname);
        }

        private async Task PublishLevelLeaderboardRecordsAsync(FirestoreLevelLeaderboardRepository repository,
            LevelRankingPublication publication, string snapshotJson, long revision, string nickname)
        {
            try
            {
                var stats = JsonUtility.FromJson<StreetGame.SaveData>(snapshotJson)?.statistics;
                var writes = new List<Task>();
                for (int levelId = 0; levelId < StreetLevelRanking.LevelCount; levelId++)
                {
                    if (publication.generation != generation || this == null) return;
                    int customers = 0, ms;
                    if (StreetSimulation.IsTowerDefenseLevel(levelId))
                    {
                        if (!StreetLevelRanking.TryGetTowerDefenseBest(stats, levelId, out customers, out ms)) continue;
                    }
                    else ms = StreetLevelRanking.BestMilliseconds(stats, levelId);
                    if (ms == 0 || (publication.marks[levelId] == ms && publication.customers[levelId] == customers &&
                        publication.nicknames[levelId] == nickname)) continue;
                    writes.Add(PublishLevelRankingRecordAsync(repository, publication, levelId, customers, ms, nickname));
                }
                await Task.WhenAll(writes);
                publication.revision = revision;
                publication.nickname = nickname;
                publication.retryAt = 0f;
            }
            catch (Exception error)
            {
                if (publication.generation != generation || this == null) return;
                // Let the public board retry later, without discrediting the confirmed private record.
                publication.retryAt = Time.unscaledTime + 30f;
                Debug.LogWarning("[FirebasePlayerSession] " + FormatFailureDiagnostic("level-leaderboard-publish", error));
            }
        }

        private static async Task PublishLevelRankingRecordAsync(FirestoreLevelLeaderboardRepository repository,
            LevelRankingPublication publication, int levelId, int customers, int milliseconds, string nickname)
        {
            await Within(repository.PublishAsync(levelId, customers, milliseconds, nickname));
            publication.marks[levelId] = milliseconds;
            publication.customers[levelId] = customers;
            publication.nicknames[levelId] = nickname;
        }

        /// <summary>The ranking needs a live Google session and a connection; it never blocks or changes the game.</summary>
        public bool LeaderboardReady => PublicRankingsEnabled && State == PlayerSessionState.Ready && !offline && firestore != null && IsGoogleUser(auth?.CurrentUser);
        // ---- Perfil del barrio (2026-11-26, a pedido): datos de la cuenta que el propio jugador ve en su perfil. ----
        /// <summary>True while a Google player is signed in and their progress is loaded.</summary>
        public bool ProfileSignedIn => State == PlayerSessionState.Ready && IsGoogleUser(auth?.CurrentUser);
        /// <summary>The signed-in Google account's mail, shown only to its owner in the profile (never published or logged).</summary>
        public string AccountEmail => ProfileSignedIn ? auth.CurrentUser.Email : null;
        /// <summary>Stable id used only to colour the player's own avatar the same way the ranking does.</summary>
        public string AccountUid => ProfileSignedIn ? auth.CurrentUser.UserId : null;

        public string LeaderboardNickname
        {
            get
            {
                if (!PublicRankingsEnabled) return null;
                if (leaderboardNickname == null && auth?.CurrentUser != null)
                    leaderboardNickname = PlayerPrefs.GetString(LeaderboardNicknameKey + auth.CurrentUser.UserId, null);
                return string.IsNullOrEmpty(leaderboardNickname) ? null : leaderboardNickname;
            }
        }

        private void RememberNickname(string nickname)
        {
            if (!PublicRankingsEnabled) return;
            leaderboardNickname = nickname;
            verifiedLevelRankingNicknameGeneration = generation;
            if (auth?.CurrentUser != null) PlayerPrefs.SetString(LeaderboardNicknameKey + auth.CurrentUser.UserId, nickname ?? "");
        }

        /// <summary>Last ranking read in this sign-in (startup prefetch or the last open), or null; the screen shows it at once and refreshes.</summary>
        public LeaderboardSnapshot CachedLeaderboard => PublicRankingsEnabled && cachedLeaderboardGeneration == generation ? cachedLeaderboard : null;

        /// <summary>Reads the top and the player's own position; a read already in flight for this sign-in is shared instead of repeated.</summary>
        public Task<LeaderboardSnapshot> LoadLeaderboardAsync()
        {
            if (!PublicRankingsEnabled) throw new InvalidOperationException("Public rankings are temporarily disabled");
            if (leaderboardLoad != null && !leaderboardLoad.IsCompleted && leaderboardLoadGeneration == generation) return leaderboardLoad;
            leaderboardLoadGeneration = generation;
            return leaderboardLoad = ReadLeaderboardAsync();
        }

        private async void PrefetchLeaderboard()
        {
            prefetchedLeaderboardGeneration = generation; // one silent attempt per sign-in; opening the ranking still loads on its own
            try { await LoadLeaderboardAsync(); }
            catch (OperationCanceledException) { }
            catch (Exception error) { Debug.LogWarning("[FirebasePlayerSession] " + FormatFailureDiagnostic("leaderboard-prefetch", error)); }
        }

        // First brings the player's published points up to date, then reads the top.
        private async Task<LeaderboardSnapshot> ReadLeaderboardAsync()
        {
            if (!LeaderboardReady) throw new InvalidOperationException("Ranking unavailable");
            int ticket = generation;
            var repository = new FirestoreLeaderboardRepository(firestore, auth.CurrentUser.UserId);
            LeaderboardEntry own = await Within(repository.ReadOwnAsync());
            if (ticket != generation) throw new OperationCanceledException();
            RememberNickname(own?.nickname); publishedPoints = own == null ? -1 : own.points; publishedWonLevels = own == null ? -1 : own.wonLevels;
            if (own != null) await PublishLeaderboardAsync(repository, ticket);
            LeaderboardSnapshot snapshot = await Within(repository.ReadAsync());
            if (ticket != generation) throw new OperationCanceledException();
            cachedLeaderboard = snapshot; cachedLeaderboardGeneration = ticket;
            return snapshot;
        }

        /// <summary>Creates the row (or renames it) with the current Liga points. False when the apodo is invalid or the write fails.</summary>
        public async Task<bool> SaveLeaderboardNicknameAsync(string raw)
        {
            if (!PublicRankingsEnabled) return false;
            if (!StreetLeague.TryNormalizeNickname(raw, out string nickname) || !LeaderboardReady) return false;
            int ticket = generation;
            try
            {
                var repository = new FirestoreLeaderboardRepository(firestore, auth.CurrentUser.UserId);
                StreetPlayerStatistics stats = game?.PlayerStatistics;
                // Points never go down on the server: a rename keeps whatever is higher.
                long points = Math.Max(StreetLeague.Points(stats), Math.Max(0L, publishedPoints));
                long won = Math.Max(StreetLeague.WonLevels(stats), Math.Max(0L, publishedWonLevels));
                await Within(repository.PublishAsync(nickname, points, won));
                if (ticket != generation) return false;
                RememberNickname(nickname); publishedPoints = points; publishedWonLevels = won;
                return true;
            }
            catch (Exception error) { LogFailure("leaderboard-nickname", error); return false; }
        }

        private async Task PublishLeaderboardAsync(FirestoreLeaderboardRepository repository, int ticket)
        {
            string nickname = LeaderboardNickname; StreetPlayerStatistics stats = game?.PlayerStatistics;
            if (nickname == null || stats == null) return;
            long points = StreetLeague.Points(stats), won = StreetLeague.WonLevels(stats);
            if (points <= publishedPoints && won <= publishedWonLevels) return;
            await Within(repository.PublishAsync(nickname, Math.Max(points, publishedPoints), Math.Max(won, publishedWonLevels)));
            if (ticket != generation) return;
            publishedPoints = Math.Max(points, publishedPoints); publishedWonLevels = Math.Max(won, publishedWonLevels);
        }

        /// <summary>After a confirmed cloud commit: best effort, silent, never blocks the progress sync.</summary>
        private async void PublishLeaderboardInBackground()
        {
            if (publishingLeaderboard || !LeaderboardReady || LeaderboardNickname == null) return;
            publishingLeaderboard = true; int ticket = generation;
            try { await PublishLeaderboardAsync(new FirestoreLeaderboardRepository(firestore, auth.CurrentUser.UserId), ticket); }
            catch (Exception error)
            {
                // A row already ahead on the server (played elsewhere) is refused by the rules: stop retrying until the ranking is opened again.
                LogFailure("leaderboard-publish", error); publishedPoints = long.MaxValue; publishedWonLevels = long.MaxValue;
            }
            finally { publishingLeaderboard = false; }
        }

        public void OpenAccountMenu(AccountEntry entry = AccountEntry.General)
        {
            // Changing the entry point only changes the copy, never what the gate permits.
            accountEntry = entry;
            confirmAccountChange = confirmSignOut = false;
            accountOpen = true;
        }
        public void SignOut()
        {
            confirmAccountChange = confirmSignOut = false;
            if (game != null && !game.SuspendPlayer())
            {
                OpenAccountMenu();
                Fail("No pudimos guardar. Tu cuenta sigue abierta para proteger la partida.", "NO CERRAMOS TU SESIÓN");
                return;
            }
            ClearLocalSaveReview();
            HayChoriYPaty.Ads.AdsPrivacy.ResetSession();
            generation++; google.Cancel(); auth?.SignOut(); google.SignOut(); local = null; remote = null; conflictRemote = null;
            leaderboardNickname = null; publishedPoints = -1; publishedWonLevels = -1; // never carry one account's ranking row to the next
            accountOpen = true; initialSyncWaiting = false; State = PlayerSessionState.LoginRequired;
            accountEntry = AccountEntry.General; loginNotice = AccountLoginNotice.None; confirmAccountChange = confirmSignOut = false;
            FindAnyObjectByType<StreetView>()?.ReturnToHubAfterAuthenticationRequired();
        }
        private void RefreshLocalBackupReview()
        {
            if (!CanReviewLocalSave()) return;
            localBackupPreview = PlayerLocalRepository.TryReadBackupPreview(root, localSaveReviewUid, out var preview)
                ? preview : (LocalBackupPreview?)null;
        }
        private void ClearLocalSaveReview()
        {
            localSaveReviewUid = null;
            localBackupPreview = null;
        }
        internal static bool SameLocalReviewOwner(string reviewUid, string currentGoogleUid) =>
            !string.IsNullOrEmpty(reviewUid) && string.Equals(reviewUid, currentGoogleUid, StringComparison.Ordinal);
        private bool CanReviewLocalSave()
        {
            var current = auth?.CurrentUser;
            return State == PlayerSessionState.LocalSaveReview &&
                SameLocalReviewOwner(localSaveReviewUid, IsGoogleUser(current) ? current.UserId : null);
        }
        private void Fail(string text, string heading = "NO PUDIMOS CONTINUAR")
        {
            ClearLocalSaveReview();
            State = PlayerSessionState.Error;
            errorTitle = heading;
            message = text;
        }
        private static async Task<T> Within<T>(Task<T> task, int seconds = 20)
        {
            if (await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(seconds))) != task)
            { _ = task.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted); throw new TimeoutException(); }
            return await task;
        }
        private AccountDialog BuildAccountDialog()
        {
            var dialog = new AccountDialog { BackLabel = "VOLVER AL BARRIO", Back = CloseAccountMenu };
            if (confirmAccountChange || confirmSignOut)
            {
                dialog.Title = confirmSignOut ? "¿CERRAR SESIÓN?" : "¿CAMBIAR DE CUENTA?";
                dialog.Body = "El progreso sigue asociado a esta cuenta. No se transfiere a otra.";
                dialog.PrimaryLabel = confirmSignOut ? "CERRAR SESIÓN" : "CAMBIAR CUENTA";
                dialog.ConfirmSignOut = confirmSignOut;
                dialog.Primary = SignOut;
                dialog.BackLabel = "CANCELAR";
                dialog.Back = () => confirmAccountChange = confirmSignOut = false;
                return dialog;
            }
            switch (State)
            {
                case PlayerSessionState.LoginRequired:
                    dialog = LoginDialog(accountEntry, loginNotice);
                    dialog.Back = CloseAccountMenu;
                    dialog.Primary = SignIn;
                    break;
                case PlayerSessionState.Initializing:
                    dialog.Title = "PREPARANDO TU CUENTA…";
                    dialog.Waiting = true;
                    break;
                case PlayerSessionState.Authenticating:
                    dialog.Title = "ABRIENDO GOOGLE…";
                    dialog.Waiting = true;
                    break;
                case PlayerSessionState.Recovering:
                    if (initialSyncWaiting && offline)
                    {
                        dialog.Title = "SINCRONIZACIÓN PENDIENTE";
                        dialog.Body = "Tu progreso está guardado en este teléfono. Conectate para confirmar el primer guardado antes de jugar.";
                        dialog.PrimaryLabel = "REINTENTAR SINCRONIZACIÓN";
                        dialog.Primary = () => { retryAt = 0; SyncPending(); };
                        dialog.Symbol = AccountSymbol.Offline;
                    }
                    else
                    {
                        dialog.Title = initialSyncWaiting ? "GUARDANDO TU PROGRESO…" : "BUSCANDO TU PROGRESO…";
                        dialog.Body = "Un momento, ya casi.";
                        dialog.Waiting = true;
                    }
                    break;
                case PlayerSessionState.LegacyConsent:
                    dialog.Title = "¿VINCULAR TU PARTIDA?";
                    dialog.Body = "Podés vincular el progreso de este teléfono. Conservamos una copia de recuperación.";
                    string email = auth?.CurrentUser?.Email;
                    dialog.Detail = string.IsNullOrWhiteSpace(email) ? "Cuenta Google que elegiste" : email;
                    dialog.Symbol = AccountSymbol.Profile;
                    dialog.PrimaryLabel = "VINCULAR PROGRESO";
                    dialog.Primary = ConfirmLegacyImport;
                    break;
                case PlayerSessionState.Conflict:
                    dialog.Title = "DOS PROGRESOS DISTINTOS";
                    dialog.Body = "No se van a mezclar.";
                    dialog.PhoneSummary = conflictLocalSummary;
                    dialog.CloudSummary = conflictCloudSummary;
                    dialog.PrimaryLabel = "USAR NUBE Y CONSERVAR COPIA LOCAL";
                    dialog.Primary = UseRemotePreservingLocal;
                    break;
                case PlayerSessionState.LocalSaveReview:
                    bool currentOwner = CanReviewLocalSave();
                    dialog = LocalSaveReviewDialog(currentOwner ? localBackupPreview : null);
                    dialog.Back = CloseAccountMenu;
                    if (currentOwner)
                    {
                        dialog.PrimaryLabel = "REVISAR RESPALDO";
                        dialog.Primary = RefreshLocalBackupReview;
                        dialog.ChangeAccount = () => { if (CanReviewLocalSave()) confirmAccountChange = true; };
                    }
                    break;
                case PlayerSessionState.Error:
                    dialog.Title = errorTitle;
                    dialog.Body = message;
                    dialog.PrimaryLabel = "REINTENTAR";
                    dialog.Primary = () => { _ = BootstrapAsync(); };
                    break;
                case PlayerSessionState.Ready:
                    dialog.Title = "TU CUENTA";
                    dialog.Body = OfflineProfileStatus ?? "Tu progreso está vinculado con Google.";
                    dialog.PrimaryLabel = "CERRAR SESIÓN";
                    dialog.ConfirmSignOut = true;
                    dialog.Primary = () => confirmSignOut = true;
                    break;
            }
            if ((State == PlayerSessionState.LegacyConsent || State == PlayerSessionState.Conflict || State == PlayerSessionState.Error ||
                (State == PlayerSessionState.Recovering && initialSyncWaiting && offline)) && IsGoogleUser(auth?.CurrentUser))
                dialog.ChangeAccount = () => confirmAccountChange = true;
            return dialog;
        }

        internal static AccountDialog LocalSaveReviewDialog(LocalBackupPreview? preview) => new AccountDialog
        {
            Title = "REVISÁ TU GUARDADO",
            Body = preview.HasValue
                ? "No pudimos abrir tu guardado actual. Este respaldo puede no incluir tus últimos cambios. Todavía no restauramos nada."
                : "No pudimos leer tu guardado ni verificar un respaldo local. No reemplazamos tu partida.",
            BackLabel = "VOLVER AL BARRIO",
            Symbol = AccountSymbol.Profile,
            LocalBackup = preview
        };
        internal static AccountDialog LoginDialog(AccountEntry entry, AccountLoginNotice notice)
        {
            var dialog = new AccountDialog { BackLabel = "VOLVER AL BARRIO", Google = true, PrimaryLabel = "INICIAR SESIÓN CON GOOGLE" };
            dialog.Title = entry == AccountEntry.Profile ? "TU FICHA DE JUGADOR" : entry == AccountEntry.Play ? "ENTRÁ A LA CANCHA" : "INICIÁ SESIÓN";
            dialog.Body = entry == AccountEntry.Profile ? "Iniciá sesión para ver tu perfil." : "Iniciá sesión con Google para jugar y guardar tu progreso.";
            dialog.Symbol = entry == AccountEntry.Profile ? AccountSymbol.Profile : AccountSymbol.Ticket;
            switch (notice)
            {
                case AccountLoginNotice.Offline:
                    dialog.Title = "SIN CONEXIÓN";
                    dialog.Body = "Necesitás internet para entrar con Google.";
                    dialog.Symbol = AccountSymbol.Offline;
                    break;
                case AccountLoginNotice.Timeout:
                    dialog.Title = "GOOGLE ESTÁ TARDANDO";
                    dialog.Body = "No se completó el inicio de sesión. Volvé a intentar.";
                    break;
                case AccountLoginNotice.Failed:
                    dialog.Title = "NO PUDIMOS INICIAR SESIÓN";
                    dialog.Body = "Volvé a intentar con Google.";
                    break;
                case AccountLoginNotice.Expired:
                    dialog.Title = "VOLVÉ A INICIAR SESIÓN";
                    dialog.Body = "Entrá con Google para seguir con tu progreso.";
                    return dialog;
                default: return dialog;
            }
            dialog.Google = false;
            dialog.PrimaryLabel = "REINTENTAR";
            return dialog;
        }

        private void CloseAccountMenu() { accountOpen = false; confirmAccountChange = confirmSignOut = false; }

        internal void DrawAccountMenu(StreetView view)
        {
#if UNITY_EDITOR
            if (StreetGame.AllowEditorTestInitialization) return;
#endif
            if (accountOpen && view.AccountMenuVisible)
                view.DrawAccountBoleteria(BuildAccountDialog(), googleButton);
        }
    }
}
