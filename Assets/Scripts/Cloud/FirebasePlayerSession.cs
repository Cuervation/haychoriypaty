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
    public enum PlayerSessionState { Initializing, LoginRequired, Authenticating, Recovering, LegacyConsent, Ready, Conflict, Error }
    [Serializable] public sealed class PlayerFirebaseConfig { public string projectId, appId, apiKey, webClientId; }

    /// <summary>Auth is a hard lifecycle gate, not just a hidden play button. No guest path exists.</summary>
    public sealed class FirebasePlayerSession : MonoBehaviour
    {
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
                if (offline) return "Sin conexión · progreso pendiente";
                if (syncing || local == null || local.State.pending.Count > 0 || local.State.acknowledgedRevision < 1)
                    return "Pendiente de sincronizar con Firebase";
                return "Sincronizado con Firebase";
            }
        }
        private string message = "Inicializando…", root, legacyJson, legacyHash;
        private PlayerFirebaseConfig config;
        private FirebaseApp app;
        private FirebaseAuth auth;
        private FirebaseFirestore firestore;
        private GoogleCredentialProvider google;
        private PlayerLocalRepository local;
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
            if (Instance == this) Instance = null;
        }
        private void OnAuthChanged(object sender, EventArgs args)
        {
            if (local != null && (auth.CurrentUser == null || auth.CurrentUser.UserId != local.State.uid))
            {
                generation++; game?.SuspendPlayer();
                State = PlayerSessionState.LoginRequired; message = "Volvé a iniciar sesión con Google.";
                accountOpen = true;
                FindAnyObjectByType<StreetView>()?.ReturnToHubAfterAuthenticationRequired();
            }
        }
        private async Task BootstrapAsync()
        {
            int ticket = ++generation;
            initialSyncWaiting = false;
            State = PlayerSessionState.Initializing; message = "Inicializando…";
            try
            {
                if (game != null && !game.SuspendPlayer()) throw new IOException("Previous account snapshot not durable");
                // Legacy bytes are backed up before the game can initialize or repair anything.
                legacyJson = PlayerPrefs.HasKey(StreetGame.ProgressKey) ? PlayerPrefs.GetString(StreetGame.ProgressKey) : null;
                legacyHash = PlayerLocalRepository.BackupLegacy(root, legacyJson);
                var asset = Resources.Load<TextAsset>("player-firebase-config");
                if (asset == null) throw new InvalidOperationException("Firebase configuration is not installed");
                config = JsonUtility.FromJson<PlayerFirebaseConfig>(asset.text);
                if (config == null || config.projectId != ProjectId || string.IsNullOrEmpty(config.appId) ||
                    string.IsNullOrEmpty(config.apiKey) || string.IsNullOrEmpty(config.webClientId))
                    throw new InvalidOperationException("Invalid Firebase target/OAuth configuration");
                var dependency = await Within(FirebaseApp.CheckAndFixDependenciesAsync());
                if (ticket != generation || this == null) return;
                if (dependency != DependencyStatus.Available) throw new InvalidOperationException("Firebase dependencies unavailable");
                if (app == null) app = FirebaseApp.GetInstance("HayChoriYPatyPlayer") ?? FirebaseApp.Create(
                    new AppOptions { ProjectId = config.projectId, AppId = config.appId, ApiKey = config.apiKey }, "HayChoriYPatyPlayer");
                if (app.Options.ProjectId != ProjectId) throw new InvalidOperationException("Firebase project mismatch");
                if (auth == null) { auth = FirebaseAuth.GetAuth(app); auth.StateChanged += OnAuthChanged; }
                firestore = FirebaseFirestore.GetInstance(app);
                if (IsGoogleUser(auth.CurrentUser)) await ResolvePlayerAsync(ticket);
                else { State = PlayerSessionState.LoginRequired; message = ""; }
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
            if (auth == null || State == PlayerSessionState.Authenticating) return;
            int ticket = ++generation; State = PlayerSessionState.Authenticating; message = "Iniciando sesión con Google…";
            try
            {
                string idToken = await Within(google.SignInAsync(config.webClientId), 65);
                if (ticket != generation) return;
                await Within(auth.SignInWithCredentialAsync(GoogleAuthProvider.GetCredential(idToken, null)));
                idToken = null;
                if (ticket != generation) return;
                if (!IsGoogleUser(auth.CurrentUser)) throw new InvalidOperationException("Google provider required");
                await ResolvePlayerAsync(ticket);
                if (ticket == generation && IsGoogleUser(auth.CurrentUser)) ContinueToGameAfterGoogleSignIn();
            }
            catch (Exception error)
            {
                LogFailure("google-sign-in", error);
                google.Cancel();
                if (ticket == generation) { State = PlayerSessionState.LoginRequired; message = "No se pudo iniciar sesión. Podés volver a intentar."; }
            }
        }
        private async Task ResolvePlayerAsync(int ticket)
        {
            State = PlayerSessionState.Recovering; message = "Recuperando tu progreso…";
            string uid = auth.CurrentUser.UserId;
            local = new PlayerLocalRepository(root, uid); remote = new FirestorePlayerRepository(firestore, uid);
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
                if (unownedLegacy) { conflictRemote = cloud; State = PlayerSessionState.Conflict; message = "Esta cuenta y este teléfono tienen progresos distintos. No los mezclamos. Podés usar la nube conservando una copia de este teléfono."; return; }
                local.AdoptRemote(cloud.snapshot, cloud.revision, false); Activate(local.State.snapshot); return;
            }
            if (unownedLegacy)
            { State = PlayerSessionState.LegacyConsent; message = "¿Vincular el progreso de este teléfono a la cuenta Google elegida? Conservaremos una copia de recuperación."; return; }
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
            message = initialSyncWaiting ? "Confirmando la primera sincronización de tu progreso…" : "";
            offline = false; retryDelay = 2; retryAt = 0;
        }
        private void ContinueToGameAfterGoogleSignIn()
        {
            if (game == null || !game.IsPlayerActive ||
                (State != PlayerSessionState.Ready && State != PlayerSessionState.Recovering)) return;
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
        private void ShowConflict(RemotePlayerState cloud)
        {
            game?.SuspendPlayer(); conflictRemote = cloud;
            State = PlayerSessionState.Conflict;
            message = "Se jugó en otro dispositivo. Guardamos tu progreso de este teléfono por separado; no sumamos monedas ni mercadería. Podés cargar el progreso de la nube conservando esta copia.";
        }
        private void Update()
        {
            if ((State == PlayerSessionState.Ready || (initialSyncWaiting && State == PlayerSessionState.Recovering)) &&
                local != null && local.State.pending.Count > 0 && Time.unscaledTime >= retryAt)
                SyncPending();
            // Ranking prefetch (2026-11-26): read once per sign-in as soon as the session is ready (usually behind the splash).
            if (prefetchedLeaderboardGeneration != generation && LeaderboardReady) PrefetchLeaderboard();
            if (Time.unscaledTime >= nextLevelRankingPublicationCheck)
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
                    { initialSyncWaiting = false; State = PlayerSessionState.Ready; message = ""; }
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
                    if (initialSyncWaiting) message = "Tu progreso local está protegido. Necesitás conexión para confirmar la primera sincronización antes de jugar.";
                }
            }
            finally { syncing = false; }
        }
        private void HandlePermanentSyncFailure()
        {
            // A terminal commit can fail while StreetView is still on the round. Suspending
            // clears StreetGame.Sim; move to the account hub before that leaves a blank scene.
            game?.SuspendPlayer();
            accountOpen = true;
            FindAnyObjectByType<StreetView>()?.ReturnToHubAfterAuthenticationRequired();
            Fail("No pudimos sincronizar con seguridad. Tus datos locales están protegidos.");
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
        public bool LeaderboardReady => State == PlayerSessionState.Ready && !offline && firestore != null && IsGoogleUser(auth?.CurrentUser);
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
                if (leaderboardNickname == null && auth?.CurrentUser != null)
                    leaderboardNickname = PlayerPrefs.GetString(LeaderboardNicknameKey + auth.CurrentUser.UserId, null);
                return string.IsNullOrEmpty(leaderboardNickname) ? null : leaderboardNickname;
            }
        }

        private void RememberNickname(string nickname)
        {
            leaderboardNickname = nickname;
            verifiedLevelRankingNicknameGeneration = generation;
            if (auth?.CurrentUser != null) PlayerPrefs.SetString(LeaderboardNicknameKey + auth.CurrentUser.UserId, nickname ?? "");
        }

        /// <summary>Last ranking read in this sign-in (startup prefetch or the last open), or null; the screen shows it at once and refreshes.</summary>
        public LeaderboardSnapshot CachedLeaderboard => cachedLeaderboardGeneration == generation ? cachedLeaderboard : null;

        /// <summary>Reads the top and the player's own position; a read already in flight for this sign-in is shared instead of repeated.</summary>
        public Task<LeaderboardSnapshot> LoadLeaderboardAsync()
        {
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

        public void OpenAccountMenu()
        {
            // Login, recovery and conflict resolution all live inside the main hub account panel.
            accountOpen = true;
        }
        public void SignOut()
        {
            if (game != null && !game.SuspendPlayer()) { Fail("No pudimos guardar. No cerramos tu sesión para proteger la partida."); return; }
            generation++; google.Cancel(); auth?.SignOut(); google.SignOut(); local = null; remote = null; conflictRemote = null;
            leaderboardNickname = null; publishedPoints = -1; publishedWonLevels = -1; // never carry one account's ranking row to the next
            accountOpen = true; initialSyncWaiting = false; State = PlayerSessionState.LoginRequired; message = "Iniciá sesión con Google para continuar.";
            FindAnyObjectByType<StreetView>()?.ReturnToHubAfterAuthenticationRequired();
        }
        private void Fail(string text) { State = PlayerSessionState.Error; message = text; }
        private static async Task<T> Within<T>(Task<T> task, int seconds = 20)
        {
            if (await Task.WhenAny(task, Task.Delay(TimeSpan.FromSeconds(seconds))) != task)
            { _ = task.ContinueWith(t => { var ignored = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted); throw new TimeoutException(); }
            return await task;
        }
        private void AccountButton(Rect rect, string caption, Action action, string tone = null)
        {
            var view = FindAnyObjectByType<StreetView>();
            if (view != null) view.DrawAccountButton(rect, caption, action, tone);
            else if (GUI.Button(rect, caption)) action();
        }
        private void OnGUI()
        {
#if UNITY_EDITOR
            if (StreetGame.AllowEditorTestInitialization) return;
#endif
            var view = FindAnyObjectByType<StreetView>();
            // 2026-11-24 (a pedido): the top-right "CUENTA" button is no longer drawn on the hub, badges, ranking or market.
            // The account panel still opens when a game destination is pressed without a session (StreetView.Input).
            if (State == PlayerSessionState.Ready && !accountOpen) return;

            // Never put a second full-screen Firebase cover in front of the three-phrase
            // startup presentation or the hub. The account panel is opened from the hub hotspot.
            if (!accountOpen || (view != null && !view.AccountMenuVisible)) return;

            Matrix4x4 oldMatrix = GUI.matrix;
            Color oldColor = GUI.color;
            int oldDepth = GUI.depth;
            GUI.depth = -1000;
            GUI.color = new Color(0f, 0f, 0f, .48f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            float scale = Mathf.Min(Screen.width / 540f, Screen.height / 960f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 540f * scale) * .5f,
                (Screen.height - 960f * scale) * .5f), Quaternion.identity, Vector3.one * scale);

            Rect card = new Rect(34, 245, 472, 470);
            GUI.color = new Color(.025f, .16f, .31f, .98f);
            GUI.DrawTexture(card, Texture2D.whiteTexture);
            GUI.color = new Color(.16f, .77f, 1f, 1f);
            GUI.DrawTexture(new Rect(card.x, card.y, card.width, 4), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(card.x, card.yMax - 4, card.width, 4), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(card.x, card.y, 4, card.height), Texture2D.whiteTexture);
            GUI.DrawTexture(new Rect(card.xMax - 4, card.y, 4, card.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            var title = new GUIStyle(GUI.skin.label) { fontSize = 29, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            title.normal.textColor = Color.white;
            GUI.Label(new Rect(card.x + 20, card.y + 20, card.width - 40, 48), "CUENTA", title);

            string shown;
            if (State == PlayerSessionState.Ready)
                shown = offline ? "Sesión de Google guardada. Progreso local pendiente de sincronizar."
                    : "Tu progreso está vinculado con Google.";
            else if (State == PlayerSessionState.LoginRequired && string.IsNullOrWhiteSpace(message))
                shown = "Iniciá sesión con Google para jugar y guardar tu progreso.";
            else
                shown = string.IsNullOrWhiteSpace(message) ? "Preparando tu cuenta…" : message;
            var text = new GUIStyle(GUI.skin.label) { fontSize = 21, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            text.normal.textColor = Color.white;
            GUI.Label(new Rect(card.x + 36, card.y + 82, card.width - 72, 132), shown, text);

            float buttonY = card.y + 278;
            if (State == PlayerSessionState.Ready)
            {
                AccountButton(new Rect(74, buttonY, 392, 52), "CERRAR SESIÓN", SignOut, "red");
                buttonY += 60;
            }
            else if (State == PlayerSessionState.LoginRequired)
            {
                if (view != null) view.DrawGoogleAccountButton(new Rect(70, buttonY, 400, 54),
                    "INICIAR SESIÓN CON GOOGLE", googleButton, SignIn);
                else if (GUI.Button(new Rect(70, buttonY, 400, 54), "INICIAR SESIÓN CON GOOGLE")) SignIn();
                buttonY += 60;
            }
            else if (State == PlayerSessionState.LegacyConsent)
            {
                AccountButton(new Rect(58, buttonY, 424, 54), "VINCULAR PROGRESO DE ESTE TELÉFONO", ConfirmLegacyImport, "orange");
                buttonY += 60;
            }
            else if (State == PlayerSessionState.Conflict && conflictRemote != null)
            {
                AccountButton(new Rect(58, buttonY, 424, 54), "USAR NUBE Y CONSERVAR COPIA LOCAL", UseRemotePreservingLocal, "orange");
                buttonY += 60;
            }
            else if (State == PlayerSessionState.Error)
            {
                AccountButton(new Rect(74, buttonY, 392, 52), "REINTENTAR", () => { _ = BootstrapAsync(); }, "orange");
                buttonY += 60;
            }
            else if (initialSyncWaiting && offline)
            {
                AccountButton(new Rect(58, buttonY, 424, 54), "REINTENTAR SINCRONIZACIÓN", () => { retryAt = 0; SyncPending(); }, "orange");
                buttonY += 60;
            }

            if (auth?.CurrentUser != null && State != PlayerSessionState.Ready && State != PlayerSessionState.Authenticating)
            {
                AccountButton(new Rect(74, buttonY, 392, 52), "CAMBIAR CUENTA GOOGLE", SignOut);
                buttonY += 60;
            }
            AccountButton(new Rect(74, buttonY, 392, 52), "VOLVER", () => accountOpen = false);

            GUI.matrix = oldMatrix;
            GUI.color = oldColor;
            GUI.depth = oldDepth;
        }
    }
}
