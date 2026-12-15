using UnityEngine;
using System;

namespace HayChoriYPaty
{
    /// <summary>Bounded, snapshot-owned ticket wallet and one-attempt worker reservations.</summary>
    [Serializable]
    public sealed class StreetTicketData
    {
        public int schemaVersion = 1;
        public long balance, totalEarned, totalSpent;
        public long[] pendingWorkersByRole = new long[5];
        public bool migrationApplied;
        public string lastAwardedAttemptId, lastRedeemOperationId;
        public int lastRedeemRole = -1;
        // Plan D (2026-12-06): Tower Defense pays tickets for active play time. The remainder below one
        // ticket is kept here for the next finished TD; the last award is kept for its closing screen.
        public long towerDefenseCarryMilliseconds;
        public string lastTowerDefenseAttemptId;
        public int lastTowerDefenseLevel = -1;
        public bool lastTowerDefenseWon;
        public long lastTowerDefenseActiveMilliseconds, lastTowerDefenseCarryBeforeMilliseconds;
        public long lastTowerDefenseBaseTickets, lastTowerDefenseAwardedTickets;
        public int lastTowerDefenseMultiplierNumerator;
        /// <summary>False until MULTIPLICAR was pressed on the closing screen; before that only the base tickets are credited.</summary>
        public bool lastTowerDefenseMultiplied;

        public bool IsValid()
        {
            if (schemaVersion != 1 || balance < 0 || totalEarned < 0 || totalSpent < 0 ||
                totalSpent > totalEarned || balance != totalEarned - totalSpent || totalSpent % 3 != 0 ||
                pendingWorkersByRole == null || pendingWorkersByRole.Length != 5 ||
                towerDefenseCarryMilliseconds < 0 || towerDefenseCarryMilliseconds >= StreetTowerDefenseTickets.MillisecondsPerTicket ||
                lastTowerDefenseActiveMilliseconds < 0 || lastTowerDefenseCarryBeforeMilliseconds < 0 ||
                lastTowerDefenseBaseTickets < 0 || lastTowerDefenseAwardedTickets < 0 ||
                (lastTowerDefenseMultiplierNumerator != 0 && !StreetTowerDefenseTickets.IsValidNumerator(lastTowerDefenseMultiplierNumerator))) return false;
            for (int i = 0; i < pendingWorkersByRole.Length; i++) if (pendingWorkersByRole[i] < 0) return false;
            return true;
        }
    }

    /// <summary>Unity lifecycle and isolated persistence wrapper for StreetSimulation.</summary>
    [DisallowMultipleComponent]
    public sealed class StreetGame : MonoBehaviour
    {
        public const string ProgressKey = "HayChoriYPaty.StreetGame.v1";
        private const string SaveKey = ProgressKey;
        [SerializeField] private StreetBalance balance = new StreetBalance();
        [SerializeField, Range(0, 14)] private int selectedLevel;
        private StreetSimulation sim;
        private OrderDeliverySound deliverySound;
        private SaveData save;
        private bool resultSaved;
        private bool resumedChulengoResult;
        private StreetMarket market;
        private TowerDefenseGameMode towerDefenseMode;
        private bool playerActive;
        private bool suspensionRequested;
        private Func<string, StreetMatchRecord, bool> persist;
        private string activeAttemptId;
        private long attemptHireSpendCents, attemptSpeedSpendCents, attemptEquipmentSpendCents;
        private readonly long[] attemptHiresByRole = new long[5];
#if UNITY_EDITOR
        /// <summary>Test-only opt-in to the pre-cloud PlayerPrefs boot path.</summary>
        public static bool AllowEditorTestInitialization;
#endif

        [System.Serializable]
        public sealed class SaveData
        {
            public int version = 9;
            public int unlockedLevel;
            // `unlockedLevel` remains the original stable-ID frontier; campaign order is separate.
            public bool huracanUnlocked, legacyRacingUnlocked, racingUnlockedByHuracan, argentinosUnlocked;
            // Explicit, stable-ID unlock state for the reorganized campaign. Never infer this set from a max ID.
            public bool[] unlockedLevelIds = new bool[15];
            // One-time repair for pre-v7 market snapshots, expressed in the old stable-ID frontier.
            public int legacyProgressionRepairLevel = -1;
            // Legacy ID10 wins/records are historical traditional Los Redondos, before ID10 became Tower Defense.
            public bool hasLegacyTraditionalLosRedondosResult;
            public string legacyTraditionalLosRedondosPendingAttemptId;
            public float price = 5f;
            public float[] prices;
            public int coins;
            public int staff = 1;
            public int speed;
            public int workerLevel = -1;
            public int parrilleros = -1;
            public int cocacoleros;
            public int premiumParrilleros;
            public int ferneteros;
            public int mozos;
            public StreetMarketData market;
            public StreetTicketData tickets;
            public StreetPlayerStatistics statistics = new StreetPlayerStatistics();
            public StreetBonusTrackProfile bonusTrack = new StreetBonusTrackProfile();
            public string activeAttemptId;
            // Checkpoint for cumulative metrics of a live attempt. It is snapshot-only, never history/outbox.
            public StreetMatchRecord activeAttemptSummary;
            public StreetMatchRecord pendingMatch;
            public StreetMatchRecord pendingVictoryMatch;
        }

        public StreetSimulation Sim { get { return playerActive ? sim : null; } }
        public StreetBalance Balance { get { return balance; } }
        public int SelectedLevel { get { return selectedLevel; } }
        public int UnlockedLevel { get { return save == null ? 0 : save.unlockedLevel; } }
        public bool IsBonusTrack => playerActive && sim != null && sim.IsBonusTrack;
        public bool IsTowerDefenseCampaignRun => playerActive && sim != null && sim.IsExternalCampaignRuntime;
        public bool CanAdvanceAfterResult
        {
            get
            {
                if (!playerActive || sim == null || (sim.Phase != RoundPhase.Won && !resumedChulengoResult)) return false;
                int next = StreetSimulation.NextCampaignLevelId(sim.LevelIndex);
                return next >= 0 && IsLevelUnlocked(next);
            }
        }
        public bool IsLevelUnlocked(int levelId)
        {
            if (save == null || levelId < 0 || levelId >= StreetSimulation.LevelNames.Length) return false;
            if (save.version >= 7 && save.unlockedLevelIds != null && save.unlockedLevelIds.Length == StreetSimulation.LevelNames.Length)
                return save.unlockedLevelIds[levelId];
            if (levelId == StreetSimulation.HuracanBonusLevelId)
                return save.huracanUnlocked || save.legacyRacingUnlocked;
            if (levelId == StreetSimulation.ArgentinosJuniorsLevelId)
                return save.argentinosUnlocked;
            if (levelId == 5)
                return save.legacyRacingUnlocked || save.racingUnlockedByHuracan || save.unlockedLevel >= 6;
            return levelId <= save.unlockedLevel;
        }
        private int FirstUnlockedCampaignLevel()
        {
            for (int position = 0; position < StreetSimulation.CampaignOrder.Length; position++)
            {
                int id = StreetSimulation.CampaignLevelAt(position);
                if (IsLevelUnlocked(id)) return id;
            }
            return 0;
        }
        public bool IsIngredientUnlocked(int ingredientId) => playerActive && market != null && save != null &&
            market.IsIngredientUnlocked(ingredientId, save.unlockedLevelIds, save.unlockedLevel);
        /// <summary>Statistics of the active profile (read-only use: Liga points for the ranking); null without a player.</summary>
        public StreetPlayerStatistics PlayerStatistics => playerActive ? save?.statistics : null;
        public int LevelRankingBestMilliseconds(int levelId) => StreetLevelRanking.BestMilliseconds(PlayerStatistics, levelId);
        public bool HasWonLevel(int levelIndex)
        {
            if (save == null || save.statistics == null || levelIndex < 0 || levelIndex >= StreetSimulation.LevelNames.Length ||
                save.statistics.winsByLevel == null || levelIndex >= save.statistics.winsByLevel.Length) return false;
            return save.statistics.winsByLevel[levelIndex] > 0;
        }
        /// <summary>
        /// A profile that already started an attempt (whose permits were consumed) but has no victory and
        /// only the first campaign level open: it has no won level to replay for money, so the permit
        /// bridge must repeat. Interrupted attempts count too, since they also consume the permits.
        /// </summary>
        internal bool IsBeforeFirstVictory
        {
            get
            {
                long[] wins = save?.statistics?.winsByLevel;
                if (save == null || wins == null || market == null || market.Data.nextAttemptId <= 1) return false;
                foreach (long count in wins) if (count > 0) return false;
                return !IsLevelUnlocked(StreetSimulation.CampaignLevelAt(1));
            }
        }
        /// <summary>Consolidated real deliveries, already persisted in the UID's v4 cloud snapshot.
        /// Pending Chulengo/live-attempt metrics are not added a second time.</summary>
        public long GetCumulativeProductSales(int product)
        {
            var totals = playerActive ? save?.statistics?.deliveredByProduct : null;
            return product < 0 || product >= StreetSalesBadges.ProductCount || totals == null || product >= totals.Length
                ? 0L : Math.Max(0L, totals[product]);
        }
        public bool HasProductSalesBadge(int product, int tier)
        {
            var badges = playerActive ? save?.statistics?.earnedProductSalesBadges : null;
            if (product < 0 || product >= StreetSalesBadges.ProductCount || tier < 0 || tier >= StreetSalesBadges.TierCount || badges == null) return false;
            int index = product * StreetSalesBadges.TierCount + tier;
            return index < badges.Length && badges[index];
        }
        internal int CampaignBadgeProgress(bool withoutExtras) =>
            PlayerStatistics?.CampaignBadgeProgress(withoutExtras) ?? 0;
        internal bool HasCampaignBadge(bool withoutExtras) =>
            CampaignBadgeProgress(withoutExtras) == StreetSimulation.CampaignOrder.Length;

        public bool HasIncompleteSalesHistory => playerActive && save?.statistics != null && save.statistics.legacyCoverageIncomplete;
        public StreetMarket Market => playerActive ? market : null;
        public StreetBonusTrackProfile BonusTrackProgress => playerActive ? save?.bonusTrack : null;
        public long TicketBalance => playerActive && save?.tickets != null ? save.tickets.balance : 0L;
        public long TicketTotalEarned => playerActive && save?.tickets != null ? save.tickets.totalEarned : 0L;
        public long TicketTotalSpent => playerActive && save?.tickets != null ? save.tickets.totalSpent : 0L;
        public bool TicketExtrasUnlocked => playerActive && IsLevelUnlocked(5);
        public string TicketRedemptionOperationId(StreetWorkerRole role)
        {
            int index = (int)role;
            return save?.tickets != null && index >= 0 && index < 5
                ? FormatTicketRedemptionOperationId(save.tickets.totalSpent / 3L, index) : null;
        }
        public long PendingTicketWorkers(StreetWorkerRole role)
        {
            int index = (int)role;
            return playerActive && save?.tickets?.pendingWorkersByRole != null && index >= 0 && index < 5
                ? save.tickets.pendingWorkersByRole[index] : 0L;
        }
        public bool TicketRewardAppliedForCurrentVictory => playerActive && sim != null && sim.Phase == RoundPhase.Won &&
            save?.tickets != null && save.statistics != null && !string.IsNullOrEmpty(save.tickets.lastAwardedAttemptId) &&
            save.tickets.lastAwardedAttemptId == save.statistics.lastAppliedAttemptId;
        public bool IsPlayerActive => playerActive;
        public string ActiveSaveJson => save == null ? null : JsonUtility.ToJson(save);
        public bool HasPendingChulengo => save != null && save.pendingVictoryMatch != null;
        public bool ShowChulengoResult => HasPendingChulengo || (playerActive && !IsBonusTrack && (resumedChulengoResult ||
            (sim != null && sim.Phase == RoundPhase.Won && market?.LastResult != null && market.LastResult.chulengoManaged)));
        public bool ChulengoChoiceLocked => market?.LastResult != null && market.LastResult.chulengoChoiceLocked;
        public int ChulengoSelectedSector => market?.LastResult == null ? -1 : market.LastResult.chulengoSector;
        public int ChulengoSelectedMultiplierNumerator => ChulengoChoiceLocked
            ? market.LastResult.chulengoMultiplierNumerator : StreetChulengo.BaseMultiplierNumerator;
        public float ChulengoSelectedPosition => market?.LastResult != null && market.LastResult.chulengoHasNeedlePosition
            ? market.LastResult.chulengoNeedlePosition : (ChulengoSelectedSector + .5f) / StreetChulengo.SectorCount;
        public long ChulengoBaseRewardCents => market?.LastResult == null ? 0L : market.LastResult.chulengoBaseRewardCents;
        public long ChulengoFinalRewardCents
        {
            get
            {
                StreetMarketResult result = market?.LastResult;
                if (result == null) return 0L;
                if (result.chulengoPending && result.chulengoChoiceLocked)
                    return StreetChulengo.ScaleCents(result.chulengoBaseRewardCents, result.chulengoMultiplierNumerator);
                return result.earnedCents;
            }
        }
        public bool HasRequiredPreparationPermits => playerActive && sim != null &&
            market != null && market.HasRequiredPreparationPermits(sim.LevelIndex);
        public bool IsReplayingCompletedLevel => playerActive && sim != null && HasWonLevel(sim.LevelIndex);
        internal bool NeedsPreparationPermits => !IsReplayingCompletedLevel && !HasRequiredPreparationPermits;
        public bool CanStartRound => !HasPendingChulengo && !resumedChulengoResult && playerActive &&
            sim != null && sim.Phase == RoundPhase.Ready && market != null && !market.Data.attemptActive &&
            (IsReplayingCompletedLevel || (HasRequiredPreparationPermits &&
                (sim.IsBonusTrack || market.CanMeetRequiredStockWithLevelOneFloor(sim))));

        private void OnEnable()
        {
            playerActive = false;
#if UNITY_EDITOR
            if (AllowEditorTestInitialization)
                ActivatePlayer(PlayerPrefs.HasKey(SaveKey) ? PlayerPrefs.GetString(SaveKey) : null,
                    (json, match) => { PlayerPrefs.SetString(SaveKey, json); PlayerPrefs.Save(); return true; });
#endif
        }

        /// <summary>Enables the game only after the caller has authorized an owner-specific save.</summary>
        public bool ActivatePlayer(string savedJson, Func<string, StreetMatchRecord, bool> saveDelegate)
        {
            if (playerActive || suspensionRequested) return false;
            if (balance == null) balance = new StreetBalance();
            bool hasPriorSave = savedJson != null;
            SaveData loaded;
            if (hasPriorSave)
            {
                if (!TryLoad(savedJson, out loaded)) return false; // Invalid data is never treated as a new profile.
            }
            else loaded = DefaultSave();
            persist = saveDelegate;
            save = loaded;
            bool missingStatistics = save.statistics == null || string.IsNullOrEmpty(save.statistics.instrumentationStartedAtUtc);
            if (save.statistics == null) save.statistics = new StreetPlayerStatistics();
            save.statistics.Normalize();
            if (save.bonusTrack == null) save.bonusTrack = new StreetBonusTrackProfile();
            save.bonusTrack.Normalize();
            if (!InitializeTicketData(save)) return false;
            if (missingStatistics)
            {
                save.statistics.instrumentationStartedAtUtc = DateTime.UtcNow.ToString("o");
                save.statistics.legacyCoverageIncomplete = hasPriorSave;
                if (hasPriorSave && save.market != null)
                {
                    save.statistics.knownLegacyIngredientSpendCents = Math.Max(0, save.market.cumulativePurchaseSpendCents);
                    save.statistics.knownLegacyPurchaseUnits = Math.Max(0, save.market.cumulativePurchaseUnits);
                    save.statistics.ingredientSpendTotalCents = Math.Max(save.statistics.ingredientSpendTotalCents,
                        save.statistics.knownLegacyIngredientSpendCents);
                }
            }
            activeAttemptId = save.activeAttemptId;
            SetTowerDefenseRuntime(null);
            bool hasPersistedMarket = save.market != null;
            market = new StreetMarket(save.market, balance);
            save.market = market.Data;
            if (!hasPriorSave) market.InitializeNewGameKit();
            else if (hasPersistedMarket) market.InitializeExistingSave(save.unlockedLevel);
            else market.Initialize(save.unlockedLevel); // One-time compatibility migration for pre-Mercado saves.
            bool hadInterruptedAttempt = market.Data.attemptActive;
            market.RecoverAbandonedAttempt();
            StreetMatchRecord recoveredAttempt = null;
            if (hadInterruptedAttempt && hasPersistedMarket && save.market != null && !save.market.attemptActive &&
                save.activeAttemptSummary != null && !string.IsNullOrEmpty(save.activeAttemptSummary.attemptId) &&
                save.activeAttemptSummary.attemptId == save.activeAttemptId)
            {
                recoveredAttempt = save.activeAttemptSummary;
                save.statistics.ApplyRecoveredAttemptMetrics(recoveredAttempt);
                save.activeAttemptSummary = null;
                save.activeAttemptId = null;
                activeAttemptId = null;
            }
            market.RecoverLegacyVictoryPayout();
            market.RecoverLegacyZeroPayoutTransition();
            resumedChulengoResult = save.pendingVictoryMatch != null;
            if (resumedChulengoResult && market.LastResult != null) selectedLevel = market.LastResult.level;
            else if (!market.Data.attemptActive && market.HasPreparationPermitPurchases &&
                market.Data.preparationLevelId >= 0 && market.Data.preparationLevelId < StreetSimulation.LevelNames.Length &&
                IsLevelUnlocked(market.Data.preparationLevelId))
                selectedLevel = market.Data.preparationLevelId;
            selectedLevel = Mathf.Clamp(selectedLevel, 0, StreetSimulation.LevelNames.Length - 1);
            if (!IsLevelUnlocked(selectedLevel)) selectedLevel = FirstUnlockedCampaignLevel();
            // A Bonus Track interrupted by app closure has no resumable simulation; discard only
            // its volatile attempt token. It never consumed stock or issued a ticket.
            if (!market.Data.attemptActive && selectedLevel == StreetSimulation.HuracanBonusLevelId &&
                !string.IsNullOrEmpty(save.activeAttemptId) && save.pendingMatch == null)
            {
                activeAttemptId = save.activeAttemptId = null;
            }
            sim = new StreetSimulation(balance, selectedLevel, save.price);
            if(save.prices!=null && save.prices.Length==7)for(int i=0;i<7;i++)sim.SetProductPrice(i,save.prices[i]);
            if (save.legacyProgressionRepairLevel > 0 && save.legacyProgressionRepairLevel < StreetSimulation.LevelNames.Length &&
                !market.Data.attemptActive)
            {
                // Preserve the bounded pre-v7 recovery once, using its old stable-ID frontier semantics.
                int legacyNextLevel = save.legacyProgressionRepairLevel;
                var nextUnlockedSimulation = new StreetSimulation(balance, legacyNextLevel, save.price);
                market.ReconcileLegacyProgressionBalance(nextUnlockedSimulation, legacyNextLevel);
                save.legacyProgressionRepairLevel = -1;
            }
            if (!market.Data.attemptActive && !resumedChulengoResult) market.SelectPreparationLevel(selectedLevel);
            if (!HasWonLevel(selectedLevel)) market.EnsureInitialRequiredPermitsCredit(selectedLevel, IsBeforeFirstVictory);
            if (!hasPriorSave) save.statistics.initialFreeMarketBalanceCents = market.BalanceCents;
            InitializeDeliverySound();
            resultSaved = false;
            playerActive = true;
            if (!Save())
            {
                playerActive = false; sim = null; market = null; return false;
            }
            return true;
        }

        // ---- Time away in the background (2026-11-26, a pedido: "que cuando la app esté en segundo plano continúe andando") ----
        // Android freezes the player while the app is in the background, so nothing can run there. Instead, the round that was being
        // played when the app left catches up on return: the clock, fans and workers advance by the time it was away, a few seconds
        // of simulation per frame (normal levels in StreetGame, Defense levels in StreetView). A player pause or the hub drops it.
        public const float MaxBackgroundCatchUpSeconds = 3600f;
        private DateTime? backgroundSinceUtc;
        private float backgroundCatchUpSeconds;
        public float PendingBackgroundCatchUpSeconds => backgroundCatchUpSeconds;

        /// <summary>Takes up to maxSeconds of the time still owed to the round after coming back from the background.</summary>
        public float TakeBackgroundCatchUp(float maxSeconds)
        {
            float taken = Mathf.Clamp(backgroundCatchUpSeconds, 0f, Mathf.Max(0f, maxSeconds));
            backgroundCatchUpSeconds -= taken;
            return taken;
        }

        private bool RoundIsRunning => playerActive && sim != null && (sim.IsExternalCampaignRuntime
            ? towerDefenseMode != null && towerDefenseMode.Phase == TowerDefenseRunPhase.Playing
            : sim.Phase == RoundPhase.Playing);

        private void RecordBackgroundTime(bool paused)
        {
            if (paused) { backgroundSinceUtc = DateTime.UtcNow; return; }
            if (!backgroundSinceUtc.HasValue) return;
            double away = (DateTime.UtcNow - backgroundSinceUtc.Value).TotalSeconds;
            backgroundSinceUtc = null;
            // A clock moved backwards gives nothing; a very long absence is capped.
            if (away > 0d && RoundIsRunning)
                backgroundCatchUpSeconds = Mathf.Min(MaxBackgroundCatchUpSeconds, backgroundCatchUpSeconds + (float)Math.Min(away, MaxBackgroundCatchUpSeconds));
        }

        private void Update()
        {
            // Owed time only belongs to the round that was running; paused, finished or left rounds drop it.
            if (backgroundCatchUpSeconds > 0f && !RoundIsRunning) backgroundCatchUpSeconds = 0f;
            if (!playerActive || sim == null || TowerDefenseGameMode.CampaignStepSuspended) return;
            sim.Step(Time.deltaTime);
            // Normal levels: up to 30 s of the time away per frame, in the simulation's own 10 s calls.
            for (int i = 0; i < 3 && backgroundCatchUpSeconds > 0f && !sim.IsExternalCampaignRuntime && sim.Phase == RoundPhase.Playing; i++)
                sim.Step(TakeBackgroundCatchUp(10f));
            ProcessRoundResult();
        }
        private void OnApplicationPause(bool paused)
        {
            RecordBackgroundTime(paused);
            if (!paused || (!playerActive && !suspensionRequested)) return;
            if (playerActive && sim != null && sim.IsExternalCampaignRuntime)
            {
                if (towerDefenseMode != null && towerDefenseMode.Phase == TowerDefenseRunPhase.Finished &&
                    (towerDefenseMode.HasWon || towerDefenseMode.HasLost))
                    CompleteTowerDefenseRound(towerDefenseMode);
                else if (sim.Phase == RoundPhase.Won || sim.Phase == RoundPhase.Lost) ProcessRoundResult();
                else if (towerDefenseMode != null) PersistTowerDefenseProgress(towerDefenseMode);
                else Save();
                if (sim.Phase == RoundPhase.Won || sim.Phase == RoundPhase.Lost) ProcessRoundResult();
                return;
            }
            if (!TowerDefenseGameMode.CampaignStepSuspended)
            {
                if (playerActive) ProcessRoundResult();
                Save();
            }
        }
        private void OnApplicationQuit() { if ((sim != null && sim.IsExternalCampaignRuntime) || !TowerDefenseGameMode.CampaignStepSuspended) FinishOrAbort(); }
        private void OnDisable() { if ((sim != null && sim.IsExternalCampaignRuntime) || !TowerDefenseGameMode.CampaignStepSuspended) FinishOrAbort(); }

        private void FinishOrAbort()
        {
            if (!playerActive || sim == null || market == null) return;
            if (sim.IsExternalCampaignRuntime)
            {
                // Preserve the attempt snapshot; the existing activation recovery rolls stock back
                // and applies this checkpoint once instead of inventing TD resume state.
                if (towerDefenseMode != null && towerDefenseMode.Phase == TowerDefenseRunPhase.Finished &&
                    (towerDefenseMode.HasWon || towerDefenseMode.HasLost))
                    CompleteTowerDefenseRound(towerDefenseMode);
                else if (sim.Phase == RoundPhase.Won || sim.Phase == RoundPhase.Lost) ProcessRoundResult();
                else if (towerDefenseMode != null) PersistTowerDefenseProgress(towerDefenseMode);
                else Save();
                return;
            }
            ProcessRoundResult();
            if (sim.IsBonusTrack && sim.Phase == RoundPhase.Playing)
            {
                activeAttemptId = null;
                if (save != null) save.activeAttemptId = null;
                ResetAttemptMetrics();
                Save();
                return;
            }
            if (sim.Phase == RoundPhase.Playing) market.AbortAttempt();
            Save();
        }

        public bool ProcessRoundResult()
        {
            if (save != null && save.pendingVictoryMatch != null)
            {
                // Persist the pending victory once; a chosen outcome can only retry without changing it.
                return resultSaved || (resultSaved = Save());
            }
            if (sim != null && sim.IsBonusTrack) return ProcessBonusTrackResult();
            if ((!playerActive && !suspensionRequested) || sim == null || save == null || resultSaved ||
                (sim.Phase != RoundPhase.Won && sim.Phase != RoundPhase.Lost)) return false;
            StreetMarketResult receipt = market?.SettleAttempt(sim);
            if (market != null && market.Data.attemptActive) return false; // Refuse progression if settlement was rejected.
            if (receipt == null) return false;
            int previousUnlocked = save.unlockedLevel;
            bool[] previousCampaignUnlocks = (bool[])save.unlockedLevelIds.Clone();
            bool previousHuracanUnlocked = save.huracanUnlocked;
            bool previousArgentinosUnlocked = save.argentinosUnlocked;
            bool previousLegacyRacingUnlocked = save.legacyRacingUnlocked;
            if (sim.Phase == RoundPhase.Won)
            {
                int nextLevel = StreetSimulation.NextCampaignLevelId(sim.LevelIndex);
                if (nextLevel >= 0) SetCampaignLevelUnlocked(nextLevel);
                save.unlockedLevel = Mathf.Max(save.unlockedLevel, Mathf.Min(10, sim.LevelIndex + 1));
                // Plan C (2026-12-05): no unlock allowance; replaying a won level refills the wallet.
            }
            // Plan D (2026-12-06): Tower Defense pays no coins, so it never opens the Chulengo.
            if (receipt.won && !receipt.chulengoManaged && !StreetSimulation.IsTowerDefenseLevel(receipt.level))
            {
                StreetMatchRecord victoryMatch = BuildMatchRecord(receipt);
                if (!market.PrepareChulengo())
                {
                    RestoreCampaignProgress(previousUnlocked, previousCampaignUnlocks, previousHuracanUnlocked,
                        previousArgentinosUnlocked, previousLegacyRacingUnlocked);
                    return false;
                }
                save.pendingVictoryMatch = victoryMatch;
                save.activeAttemptSummary = null;
                resultSaved = Save(); // No final match/history/statistics before the player chooses.
                if (!resultSaved)
                {
                    RestoreCampaignProgress(previousUnlocked, previousCampaignUnlocks, previousHuracanUnlocked,
                        previousArgentinosUnlocked, previousLegacyRacingUnlocked);
                }
                return resultSaved;
            }
            // Plan D (2026-12-06): a finished Tower Defense, won or not, pays tickets for its active play
            // time in the same snapshot as its match; a victory also opens the next level.
            if (save.pendingMatch == null) save.pendingMatch = BuildMatchRecord(receipt);
            bool ticketsReady = StreetSimulation.IsTowerDefenseLevel(save.pendingMatch.level)
                ? EnsureTowerDefenseTicketsAwarded(save.pendingMatch)
                : !save.pendingMatch.won || !VictoryEarnsTicket(save.pendingMatch) || EnsureVictoryTicketAwarded(save.pendingMatch);
            if (!ticketsReady)
            {
                RestoreCampaignProgress(previousUnlocked, previousCampaignUnlocks, previousHuracanUnlocked,
                    previousArgentinosUnlocked, previousLegacyRacingUnlocked);
                return false;
            }
            ApplyCampaignMatchStatistics(save.pendingMatch);
            resultSaved = SaveWithMatch(save.pendingMatch);
            if (!resultSaved)
            {
                RestoreCampaignProgress(previousUnlocked, previousCampaignUnlocks, previousHuracanUnlocked,
                    previousArgentinosUnlocked, previousLegacyRacingUnlocked);
            }
            else { ResetAttemptMetrics(); activeAttemptId = null; save.activeAttemptId = null; }
            return resultSaved;
        }

        private bool ProcessBonusTrackResult()
        {
            if ((!playerActive && !suspensionRequested) || sim == null || save == null || save.bonusTrack == null || resultSaved ||
                sim.Phase != RoundPhase.Won) return false;
            StreetBonusTrackState attempt = sim.BonusTrack;
            if (attempt == null) return false;
            StreetMatchRecord record = save.pendingMatch;
            if (record == null || record.level != StreetSimulation.HuracanBonusLevelId || record.attemptId != activeAttemptId)
            {
                record = BuildBonusMatchRecord(attempt);
                save.pendingMatch = record;
            }

            StreetBonusTrackProfile progress = save.bonusTrack;
            int previousUnlocked = save.unlockedLevel;
            bool[] previousCampaignUnlocks = (bool[])save.unlockedLevelIds.Clone();
            bool previousHuracanUnlocked = save.huracanUnlocked;
            bool previousLegacyRacingUnlocked = save.legacyRacingUnlocked;
            if (progress.lastAttemptId != record.attemptId)
            {
                progress.previousBestScore = progress.bestScore;
                progress.lastAttemptId = record.attemptId;
                progress.attemptsFinished++;
                progress.lastScore = record.bonusScore;
                progress.lastStars = record.bonusStars;
                progress.lastDeliveries = record.bonusDeliveries;
                progress.lastOrders = record.bonusCompletedOrders;
                progress.bestScore = Math.Max(progress.bestScore, record.bonusScore);
                progress.bestStars = Math.Max(progress.bestStars, record.bonusStars);
                progress.bestDeliveries = Math.Max(progress.bestDeliveries, record.bonusDeliveries);
                progress.bestOrders = Math.Max(progress.bestOrders, record.bonusCompletedOrders);
            }

            if (record.bonusStars > 0)
            {
                int nextLevel = StreetSimulation.NextCampaignLevelId(StreetSimulation.HuracanBonusLevelId);
                if (nextLevel >= 0) SetCampaignLevelUnlocked(nextLevel);
                if (!EnsureVictoryTicketAwarded(record))
                {
                    save.unlockedLevel = previousUnlocked;
                    save.unlockedLevelIds = previousCampaignUnlocks;
                    save.huracanUnlocked = previousHuracanUnlocked;
                    save.legacyRacingUnlocked = previousLegacyRacingUnlocked;
                    return false;
                }
                if (record.bonusTickets <= 0) record.bonusTickets = 1;
                if (record.bonusStars == 3 && !progress.threeStarTicketAwarded &&
                    save.tickets.balance < long.MaxValue && save.tickets.totalEarned < long.MaxValue)
                {
                    save.tickets.balance++;
                    save.tickets.totalEarned++;
                    progress.threeStarTicketAwarded = true;
                    record.bonusTickets = Math.Max(2, record.bonusTickets);
                }
            }
            else record.bonusTickets = 0;
            progress.lastTickets = record.bonusTickets;

            if (!save.statistics.HasApplied(record.attemptId)) ApplyCampaignMatchStatistics(record);
            resultSaved = SaveWithMatch(record);
            if (!resultSaved)
            {
                save.unlockedLevel = previousUnlocked;
                save.unlockedLevelIds = previousCampaignUnlocks;
                save.huracanUnlocked = previousHuracanUnlocked;
                save.legacyRacingUnlocked = previousLegacyRacingUnlocked;
                return false;
            }
            ResetAttemptMetrics();
            activeAttemptId = null;
            save.activeAttemptId = null;
            return true;
        }

        private void SetCampaignLevelUnlocked(int levelId)
        {
            if (save?.unlockedLevelIds == null || levelId < 0 || levelId >= save.unlockedLevelIds.Length) return;
            save.unlockedLevelIds[levelId] = true;
            if (levelId == StreetSimulation.HuracanBonusLevelId) save.huracanUnlocked = true;
            else if (levelId == StreetSimulation.ArgentinosJuniorsLevelId) save.argentinosUnlocked = true;
            else if (levelId == 5) save.legacyRacingUnlocked = true;
        }

        private void RestoreCampaignProgress(int legacyFrontier, bool[] unlocks, bool huracan, bool argentinos, bool racing)
        {
            save.unlockedLevel = legacyFrontier;
            save.unlockedLevelIds = unlocks;
            save.huracanUnlocked = huracan;
            save.argentinosUnlocked = argentinos;
            save.legacyRacingUnlocked = racing;
        }

        // Insignias ganadas por la partida que se acaba de sumar, para festejarlas sobre la persiana de COBRAR (2026-12-15, a pedido).
        // Solo en memoria: si la app se cierra antes de cobrar, la insignia queda ganada igual, sin festejo.
        private readonly System.Collections.Generic.List<int> pendingBadgeCelebrations = new System.Collections.Generic.List<int>();
        /// <summary>Badge ids: product * TierCount + tier for sales badges; then the two campaign cups (all levels, without extras).</summary>
        public const int CampaignBadgeCelebrationId = StreetSalesBadges.BadgeCount, BadgeCelebrationIdCount = StreetSalesBadges.BadgeCount + 2;

        private bool[] EarnedBadgeSnapshot()
        {
            var earned = new bool[BadgeCelebrationIdCount];
            for (int product = 0; product < StreetSalesBadges.ProductCount; product++)
                for (int tier = 0; tier < StreetSalesBadges.TierCount; tier++)
                    earned[product * StreetSalesBadges.TierCount + tier] = HasProductSalesBadge(product, tier);
            earned[CampaignBadgeCelebrationId] = HasCampaignBadge(false);
            earned[CampaignBadgeCelebrationId + 1] = HasCampaignBadge(true);
            return earned;
        }

        public static System.Collections.Generic.List<int> NewlyEarnedBadges(bool[] before, bool[] after)
        {
            var earned = new System.Collections.Generic.List<int>();
            if (after == null) return earned;
            for (int id = 0; id < after.Length; id++)
                if (after[id] && (before == null || id >= before.Length || !before[id])) earned.Add(id);
            return earned;
        }

        public bool HasPendingBadgeCelebrations => pendingBadgeCelebrations.Count > 0;

        /// <summary>Hands the queued celebrations to the view once, keeping only badges the current player still holds.</summary>
        public int[] TakeBadgeCelebrations()
        {
            bool[] earned = EarnedBadgeSnapshot();
            var result = new System.Collections.Generic.List<int>(pendingBadgeCelebrations.Count);
            foreach (int id in pendingBadgeCelebrations)
                if (id >= 0 && id < earned.Length && earned[id] && !result.Contains(id)) result.Add(id);
            pendingBadgeCelebrations.Clear();
            return result.ToArray();
        }

        private void ApplyCampaignMatchStatistics(StreetMatchRecord record)
        {
            bool[] before = EarnedBadgeSnapshot();
            ApplyCampaignMatchStatisticsAndLeague(record);
            pendingBadgeCelebrations.AddRange(NewlyEarnedBadges(before, EarnedBadgeSnapshot()));
        }

        private void ApplyCampaignMatchStatisticsAndLeague(StreetMatchRecord record)
        {
            if (IsLegacyTraditionalLosRedondosPending(record))
            {
                save.statistics.ApplyLegacyTraditionalLosRedondosMatch(record);
                return;
            }
            StreetLeague.Seed(save.statistics); // Before this win enters winsByLevel.
            if (!save.statistics.ApplyMatch(record) || !record.won || record.abandoned) return;
            lastWinLevel = record.level;
            lastWinStars = WinStars(record.level, record.elapsedSeconds);
            StreetLeague.AddWin(save.statistics, lastWinLevel, lastWinStars);
        }

        private int lastWinLevel = -1, lastWinStars;
        private int WinStars(int levelId, float elapsed) => StreetLeague.Stars(levelId, elapsed, sim.LevelDurationSeconds(levelId));

        /// <summary>Stars of the victory on screen: still waiting for COBRAR, or just settled.</summary>
        public int CurrentVictoryStars => save?.pendingVictoryMatch != null
            ? WinStars(save.pendingVictoryMatch.level, save.pendingVictoryMatch.elapsedSeconds) : lastWinStars;
        public int CurrentVictoryLeaguePoints => CurrentVictoryStars *
            StreetLeague.LevelNumber(save?.pendingVictoryMatch != null ? save.pendingVictoryMatch.level : lastWinLevel);

        private bool IsLegacyTraditionalLosRedondosPending(StreetMatchRecord match)
        {
            return save != null && save.hasLegacyTraditionalLosRedondosResult && match != null && match.level ==
                StreetSimulation.LosRedondosTowerDefenseCampaignLevelId &&
                !string.IsNullOrEmpty(save.legacyTraditionalLosRedondosPendingAttemptId) &&
                match.attemptId == save.legacyTraditionalLosRedondosPendingAttemptId;
        }

        public bool TryCollectVictoryReward() => playerActive && ResolveVictoryChoice(-1);
        /// <summary>Persists the stopped needle outcome but leaves its payout in escrow until COBRAR.</summary>
        public bool TrySelectVictoryRewardMultiplierAtPosition(float position)
        {
            if (!playerActive || float.IsNaN(position) || float.IsInfinity(position) || position < 0f || position > 1f ||
                !HasPendingChulengo || market == null || market.LastResult == null) return false;
            StreetMarketResult receipt = market.LastResult;
            if (receipt.chulengoChoiceLocked) return false;
            int sector = StreetChulengo.SectorAtPosition(position);
            if (!market.LockChulengoChoice(sector)) return false;
            receipt.chulengoHasNeedlePosition = true;
            receipt.chulengoNeedlePosition = position;
            return Save(); // Persist the exact outcome before presenting its claim action.
        }

        /// <summary>Commits the already-locked multiplier outcome without allowing another spin.</summary>
        public bool TryCollectSelectedVictoryReward()
        {
            StreetMarketResult receipt = market?.LastResult;
            if (!playerActive || !HasPendingChulengo || receipt == null || !receipt.chulengoChoiceLocked || receipt.chulengoSector < 0)
                return false;
            return ResolveVictoryChoice(receipt.chulengoSector);
        }

        public bool TryMultiplyVictoryReward(int sector)
        {
            if (!playerActive || sector < 0 || sector >= StreetChulengo.SectorCount) return false;
            return ResolveVictoryChoice(sector);
        }

        public bool TryMultiplyVictoryRewardAtPosition(float position)
        {
            if (!playerActive || float.IsNaN(position) || float.IsInfinity(position) || position < 0f || position > 1f) return false;
            return ResolveVictoryChoice(StreetChulengo.SectorAtPosition(position), position);
        }

        private bool ResolveVictoryChoice(int sector, float exactPosition = -1f)
        {
            if ((!playerActive && !suspensionRequested) || !HasPendingChulengo || market == null || market.LastResult == null) return false;
            StreetMarketResult receipt = market.LastResult;
            // A failed durable write cannot become a second spin: retry only the frozen choice.
            if (receipt.chulengoChoiceLocked && receipt.chulengoSector != sector) return false;
            if (!receipt.chulengoChoiceLocked)
            {
                if (!market.LockChulengoChoice(sector)) return false;
                if (sector >= 0 && exactPosition >= 0f)
                {
                    receipt.chulengoHasNeedlePosition = true;
                    receipt.chulengoNeedlePosition = exactPosition;
                }
            }
            if (receipt.chulengoPending && !Save()) return false; // durable outcome before credit
            if (!market.ResolveChulengo()) return false;
            StreetMatchRecord record = save.pendingVictoryMatch;
            record.halfSalesRewardCents = receipt.recognizedSalesCents;
            record.leftoverBonusCents = receipt.bonusCents;
            record.progressionBonusCents = receipt.progressionBonusCents;
            record.rewardCents = receipt.earnedCents;
            save.pendingMatch = record;
            if (VictoryEarnsTicket(record) && !EnsureVictoryTicketAwarded(record)) return false;
            ApplyCampaignMatchStatistics(record);
            save.pendingVictoryMatch = null;
            resultSaved = SaveWithMatch(record);
            if (!resultSaved) { save.pendingVictoryMatch = record; return false; }
            ResetAttemptMetrics(); activeAttemptId = null; save.activeAttemptId = null;
            return true;
        }

        private bool EnsureResultSaved() => !HasPendingChulengo && (resultSaved ||
            (sim.Phase != RoundPhase.Won && sim.Phase != RoundPhase.Lost) || ProcessRoundResult());

        public bool SelectLevel(int level)
        {
            if (!playerActive || sim == null || sim.Phase == RoundPhase.Playing || level < 0 ||
                level >= StreetSimulation.LevelNames.Length || !IsLevelUnlocked(level)) return false;
            if (!EnsureResultSaved()) return false;
            string previousSave = JsonUtility.ToJson(save);
            StreetSimulation previousSimulation = sim;
            bool previousHadMarketResult = market.Data.lastResult != null;
            int previousSelectedLevel = selectedLevel;
            bool previousResultSaved = resultSaved, previousResumedChulengoResult = resumedChulengoResult;
            resumedChulengoResult = false;
            selectedLevel = level;
            if (!market.Data.attemptActive) market.SelectPreparationLevel(level);
            // The one-time permit credit lands on the first paid level selected (All Boys and TD are free).
            if (!HasWonLevel(level)) market.EnsureInitialRequiredPermitsCredit(level, IsBeforeFirstVictory);
            ResetAttemptMetrics();
            sim = NewReadySimulation(level); resultSaved = false;
            InitializeDeliverySound();
            if (Save()) return true;

            // A preparation change clears its old permits only when the new selection is durable.
            save = JsonUtility.FromJson<SaveData>(previousSave);
            if (StreetMatchRecord.IsAbsent(save.pendingMatch)) save.pendingMatch = null;
            if (StreetMatchRecord.IsAbsent(save.pendingVictoryMatch)) save.pendingVictoryMatch = null;
            if (StreetMatchRecord.IsAbsent(save.activeAttemptSummary)) save.activeAttemptSummary = null;
            if (!previousHadMarketResult && save.market != null) save.market.lastResult = null;
            market = new StreetMarket(save.market, balance);
            sim = previousSimulation;
            selectedLevel = previousSelectedLevel;
            resultSaved = previousResultSaved;
            resumedChulengoResult = previousResumedChulengoResult;
            InitializeDeliverySound();
            return false;
        }
        public void SetPrice(float value)
        {
            if (!playerActive || sim == null || sim.Phase != RoundPhase.Ready) return;
            sim.SetPrice(value);
        }
        public void SetProductPrice(int product,float value) { if(playerActive && sim!=null && sim.Phase==RoundPhase.Ready)sim.SetProductPrice(product,value); }
        public void StartRound() { TryStartRound(); }
        public bool TryStartRound() => TryStartRoundWithSaveFeedback(out _);

        // This reports only a rejected initial write, whose existing rollback makes a retry safe.
        internal bool TryStartRoundWithSaveFeedback(out bool initialSaveRejected)
        {
            initialSaveRejected = false;
            // Both stable TD IDs are owned by the external mode, never the traditional simulation.
            if (sim == null || StreetSimulation.IsTowerDefenseLevel(sim.LevelIndex)) return false;
            return TryStartRoundCore(false, out initialSaveRejected);
        }

        public bool TryStartTowerDefenseRound() => TryStartTowerDefenseRoundWithSaveFeedback(out _);

        internal bool TryStartTowerDefenseRoundWithSaveFeedback(out bool initialSaveRejected)
        {
            initialSaveRejected = false;
            return sim != null && StreetSimulation.IsTowerDefenseLevel(sim.LevelIndex) &&
                IsLevelUnlocked(sim.LevelIndex) && TryStartRoundCore(true, out initialSaveRejected);
        }

        private bool TryStartRoundCore(bool externalTowerDefense, out bool initialSaveRejected)
        {
            initialSaveRejected = false;
            if (!playerActive || !CanStartRound) return false;
            if (sim.IsBonusTrack) return TryStartBonusRound();
            long[] ticketGrants = new long[5];
            bool eligibleLevel = StreetSimulation.IsRacingOrLaterLevel(sim.LevelIndex) && !externalTowerDefense;
            if (eligibleLevel) Array.Copy(save.tickets.pendingWorkersByRole, ticketGrants, ticketGrants.Length);
            if (!sim.CanStartRoundWithTicketWorkers(ticketGrants)) return false;

            string previousMarket = JsonUtility.ToJson(market.Data);
            string previousTickets = JsonUtility.ToJson(save.tickets);
            bool replay = IsReplayingCompletedLevel;
            if (!replay) market.EnsureLevelOneStartingStock(sim);
            if (!(replay ? market.BeginReplayAttempt(sim) : market.BeginAttempt(sim)))
            {
                RestoreMarketAfterFailedStart(previousMarket);
                return false;
            }
            if (!replay) market.ConsumePreparationPermits(sim.LevelIndex);
            if (eligibleLevel)
                for (int role = 0; role < ticketGrants.Length; role++)
                    save.tickets.pendingWorkersByRole[role] -= ticketGrants[role];
            activeAttemptId = Guid.NewGuid().ToString("N");
            save.activeAttemptId = activeAttemptId;
            save.statistics.attemptsStarted++;
            // The same durable snapshot confirms the attempt and consumes eligible reservations.
            if (!Save())
            {
                initialSaveRejected = true;
                save.statistics.attemptsStarted--;
                save.activeAttemptId = null; activeAttemptId = null;
                save.tickets = JsonUtility.FromJson<StreetTicketData>(previousTickets);
                market.AbortAttempt();
                RestoreMarketAfterFailedStart(previousMarket);
                return false;
            }
            sim.BindIngredientStock(replay ? null : market);
            resultSaved = false;
            if (!sim.StartRound(ticketGrants) || (externalTowerDefense && !sim.BeginExternalCampaignRuntime()))
            {
                // Preflight and StartRound share the same role/count checks; this is a defensive recovery path.
                save.statistics.attemptsStarted--;
                save.activeAttemptId = null; activeAttemptId = null;
                save.tickets = JsonUtility.FromJson<StreetTicketData>(previousTickets);
                market.AbortAttempt();
                RestoreMarketAfterFailedStart(previousMarket);
                if (!Save()) FreezeAfterUnpersistedMutation();
                return false;
            }
            // The ranking compares every new victory on the same board, including first clears and ticket workers.
            if (!externalTowerDefense) sim.EnableLevelRankingClock();
            if (!Save())
            {
                FreezeAfterUnpersistedMutation();
                return false;
            }
            return true;
        }

        public bool AttachTowerDefenseRuntime(TowerDefenseGameMode mode)
        {
            if (!playerActive || sim == null || !sim.IsExternalCampaignRuntime || mode == null) return false;
            mode.EnableLevelRankingClock();
            SetTowerDefenseRuntime(mode);
            return PersistTowerDefenseProgress(mode);
        }

        public void DetachTowerDefenseRuntime(TowerDefenseGameMode mode)
        {
            if (ReferenceEquals(towerDefenseMode, mode)) SetTowerDefenseRuntime(null);
        }

        private void SetTowerDefenseRuntime(TowerDefenseGameMode mode)
        {
            towerDefenseMode = mode;
            if (deliverySound != null) deliverySound.BindTowerDefense(mode);
        }

        public bool PersistTowerDefenseProgress(TowerDefenseGameMode mode)
        {
            if (!playerActive || sim == null || mode == null || !sim.IsExternalCampaignRuntime ||
                sim.Phase != RoundPhase.Playing || !ImportTowerDefenseState(mode, false, false)) return false;
            if (Save()) return true;
            FreezeAfterUnpersistedMutation();
            return false;
        }

        public bool CompleteTowerDefenseRound(TowerDefenseGameMode mode)
        {
            if (!playerActive || sim == null || mode == null || !sim.IsExternalCampaignRuntime ||
                mode.Phase != TowerDefenseRunPhase.Finished || (!mode.HasWon && !mode.HasLost)) return false;
            if (sim.Phase == RoundPhase.Playing && !ImportTowerDefenseState(mode, true, mode.HasWon)) return false;
            bool saved = ProcessRoundResult();
            if (saved) SetTowerDefenseRuntime(null);
            return saved;
        }

        public bool ExitTowerDefenseRound(TowerDefenseGameMode mode)
        {
            if (!playerActive || sim == null || mode == null || !sim.IsExternalCampaignRuntime) return false;
            // A terminal TD run must never be converted into a user-abandoned result merely
            // because the exit action wins the same-frame race with UpdateTowerDefenseFrame.
            if (mode.Phase == TowerDefenseRunPhase.Finished && (mode.HasWon || mode.HasLost))
                return CompleteTowerDefenseRound(mode);
            if (sim.Phase == RoundPhase.Won || sim.Phase == RoundPhase.Lost)
            {
                bool resultSaved = ProcessRoundResult();
                if (resultSaved) SetTowerDefenseRuntime(null);
                return resultSaved;
            }
            if (sim.Phase != RoundPhase.Playing || !ImportTowerDefenseState(mode, false, false)) return false;
            bool saved = ReturnToLevels();
            if (saved) SetTowerDefenseRuntime(null);
            return saved;
        }

        private bool ImportTowerDefenseState(TowerDefenseGameMode mode, bool terminal, bool won)
        {
            int[] hires = mode.HiresByRole == null ? new int[0] : Array.ConvertAll(mode.HiresByRole, value => (int)Math.Min(int.MaxValue, Math.Max(0L, value)));
            int[] delivered = mode.DeliveredByProduct;
            if (!sim.ImportTowerDefenseState(mode.Elapsed, mode.Coins, mode.CoinsEarned, mode.SpeedLevel,
                    mode.WorkerCountsByRole, delivered, mode.CustomersAttended, mode.OrdersCompleted, terminal, won)) return false;
            attemptHireSpendCents = mode.HireSpendCents;
            attemptEquipmentSpendCents = mode.EquipmentSpendCents;
            attemptSpeedSpendCents = mode.SpeedSpendCents;
            Array.Clear(attemptHiresByRole, 0, attemptHiresByRole.Length);
            for (int role = 0; role < Math.Min(hires.Length, attemptHiresByRole.Length); role++)
                attemptHiresByRole[role] = hires[role];
            return true;
        }

        public bool TryHireTowerDefense(TowerDefenseGameMode mode, StreetWorkerRole role, int zone)
        {
            int index = (int)role;
            if (!playerActive || sim == null || mode == null || !sim.IsExternalCampaignRuntime || index < 0 || index >= 5) return false;
            if (!mode.CanPlaceWorker(role, zone)) return false;
            int cost = mode.HireCost(role);
            if (cost <= 0 || !mode.TryHire(role, zone)) return false;
            long costCents = (long)cost * 100L;
            save.statistics.paidHiresByRole[index]++;
            save.statistics.hireSpendCentsByRole[index] += costCents;
            save.statistics.hireSpendTotalCents += costCents;
            if (!PersistTowerDefenseProgress(mode)) return false;
            return true;
        }

        public bool TryHireTowerDefenseAtPost(TowerDefenseGameMode mode, StreetWorkerRole role)
        {
            int index = (int)role;
            if (!playerActive || sim == null || mode == null || !sim.IsExternalCampaignRuntime ||
                mode != towerDefenseMode || index < 0 || index >= 5 || !mode.CanHireAtPost(role)) return false;
            int cost = mode.HireCost(role);
            if (cost <= 0 || !mode.TryHireAtPost(role)) return false;
            long cents = (long)cost * 100L;
            save.statistics.paidHiresByRole[index]++;
            save.statistics.hireSpendCentsByRole[index] += cents;
            save.statistics.hireSpendTotalCents += cents;
            return PersistTowerDefenseProgress(mode);
        }

        public bool TryUpgradeTowerDefenseSpeed(TowerDefenseGameMode mode)
        {
            if (!playerActive || sim == null || mode == null || !sim.IsExternalCampaignRuntime) return false;
            int cost = mode.SpeedUpgradeCost;
            if (cost <= 0 || !mode.TryUpgradeSpeed()) return false;
            long costCents = (long)cost * 100L;
            save.statistics.speedUpgrades++;
            save.statistics.speedSpendCents += costCents;
            save.statistics.speedSpendTotalCents += costCents;
            if (!PersistTowerDefenseProgress(mode)) return false;
            return true;
        }

        private bool TryStartBonusRound()
        {
            if (!playerActive || sim == null || !sim.IsBonusTrack || !CanStartRound || save.bonusTrack == null) return false;
            string previousMarket = JsonUtility.ToJson(market.Data);
            if (!IsReplayingCompletedLevel) market.ConsumePreparationPermits(sim.LevelIndex);
            string previousAttempt = save.activeAttemptId;
            long previousStarted = save.statistics.attemptsStarted;
            long previousBonusStarted = save.bonusTrack.attemptsStarted;
            activeAttemptId = Guid.NewGuid().ToString("N");
            save.activeAttemptId = activeAttemptId;
            save.statistics.attemptsStarted++;
            save.bonusTrack.attemptsStarted++;
            int seed = balance.randomSeed ^ (int)(save.bonusTrack.attemptsStarted * 7919L);
            if (!Save())
            {
                save.statistics.attemptsStarted = previousStarted;
                save.bonusTrack.attemptsStarted = previousBonusStarted;
                save.activeAttemptId = activeAttemptId = previousAttempt;
                RestoreMarketAfterFailedStart(previousMarket);
                return false;
            }
            resultSaved = false;
            if (!sim.StartBonusRound(seed))
            {
                save.statistics.attemptsStarted = previousStarted;
                save.bonusTrack.attemptsStarted = previousBonusStarted;
                save.activeAttemptId = activeAttemptId = previousAttempt;
                RestoreMarketAfterFailedStart(previousMarket);
                if (!Save()) FreezeAfterUnpersistedMutation();
                return false;
            }
            Save();
            return true;
        }

        public bool ChooseBonusCard(int index) => playerActive && sim != null && sim.ChooseBonusCard(index);
        public bool ChooseBonusEmergencyRole(StreetWorkerRole role) => playerActive && sim != null && sim.ChooseBonusEmergencyRole(role);
        public bool ActivateBonusAguante() => playerActive && sim != null && sim.ActivateBonusAguante();

        // Eligibility for the current preparation, before checking the chosen role or available tickets.
        internal bool CanPrepareTicketExtras =>
            playerActive && save?.tickets != null && market != null && sim != null &&
            IsLevelUnlocked(sim.LevelIndex) && StreetSimulation.IsRacingOrLaterLevel(sim.LevelIndex) && !sim.IsBonusTrack && sim.Phase == RoundPhase.Ready &&
            !HasPendingChulengo && !resumedChulengoResult && !market.Data.attemptActive &&
            !StreetSimulation.IsTowerDefenseLevel(sim.LevelIndex);

        public bool CanRedeemTicketWorker(StreetWorkerRole role)
        {
            int index = (int)role;
            return CanPrepareTicketExtras && index >= 0 && index < 5 && sim.HasRole(role) && save.tickets.balance >= 3 &&
                save.tickets.totalSpent <= long.MaxValue - 3 && save.tickets.pendingWorkersByRole[index] < long.MaxValue;
        }

        public bool TryRedeemTicketWorker(StreetWorkerRole role, string operationId)
        {
            int index = (int)role;
            if (string.IsNullOrEmpty(operationId) || operationId.Length > 64 || index < 0 || index >= 5 || save?.tickets == null ||
                !TryParseTicketRedemptionOperationId(operationId, out long sequence, out int operationRole) || operationRole != index) return false;
            long nextSequence = save.tickets.totalSpent / 3L;
            // Sequences are contiguous because every successful redemption costs exactly three.
            // This recognizes any delayed replay without retaining an unbounded operation-ID list.
            if (sequence < nextSequence) return true;
            if (sequence != nextSequence || !CanRedeemTicketWorker(role)) return false;
            string before = JsonUtility.ToJson(save.tickets);
            save.tickets.balance -= 3;
            save.tickets.totalSpent += 3;
            save.tickets.pendingWorkersByRole[index]++;
            save.tickets.lastRedeemOperationId = operationId;
            save.tickets.lastRedeemRole = index;
            if (Save()) return true;
            save.tickets = JsonUtility.FromJson<StreetTicketData>(before);
            return false;
        }

        private static string FormatTicketRedemptionOperationId(long sequence, int role) =>
            "ticket-redeem/" + sequence.ToString(System.Globalization.CultureInfo.InvariantCulture) + "/" +
            role.ToString(System.Globalization.CultureInfo.InvariantCulture);

        private static bool TryParseTicketRedemptionOperationId(string operationId, out long sequence, out int role)
        {
            sequence = -1; role = -1;
            string[] fields = operationId.Split('/');
            return fields.Length == 3 && fields[0] == "ticket-redeem" &&
                long.TryParse(fields[1], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out sequence) && sequence >= 0 &&
                int.TryParse(fields[2], System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out role) && role >= 0 && role < 5;
        }

        private void RestoreMarketAfterFailedStart(string serializedMarket)
        {
            market = new StreetMarket(JsonUtility.FromJson<StreetMarketData>(serializedMarket), balance);
            save.market = market.Data;
        }
        private bool CanPurchaseIngredients() => playerActive && !HasPendingChulengo && !resumedChulengoResult &&
            market != null && sim != null && sim.Phase == RoundPhase.Ready && UnlockedLevel > 0;

        private void TrackIngredientPurchase(int ingredient, int packs)
        {
            save.statistics.purchasedUnitsByIngredient[ingredient] += (long)packs * StreetIngredientCatalog.PackUnits[ingredient];
            long purchaseCost = (long)packs * market.PackPriceCents(ingredient);
            save.statistics.purchaseSpendCentsByIngredient[ingredient] += purchaseCost;
            save.statistics.ingredientSpendTotalCents += purchaseCost;
        }

        public bool TryBuyIngredient(int ingredient, int packs, long operationId = 0)
        {
            if (!CanPurchaseIngredients()) return false;
            string before = JsonUtility.ToJson(market.Data);
            if (!market.TryBuy(sim, ingredient, packs, UnlockedLevel,
                operationId == 0 ? market.NextPurchaseId : operationId)) return false;
            TrackIngredientPurchase(ingredient, packs);
            if (Save()) return true;
            TrackIngredientPurchase(ingredient, -packs);
            RestoreMarketAfterFailedStart(before);
            return false;
        }

        public bool TryBuyMissingIngredients()
        {
            if (IsReplayingCompletedLevel || !CanPurchaseIngredients() || market.Data.attemptActive ||
                market.MinimumPurchaseCostCents(sim) > market.BalanceCents) return false;
            var nextMarket = new StreetMarket(JsonUtility.FromJson<StreetMarketData>(JsonUtility.ToJson(market.Data)), balance);
            var boughtPacks = new int[StreetIngredientCatalog.Names.Length];
            bool hasPurchase = false;
            for (int ingredient = 0; ingredient < boughtPacks.Length; ingredient++)
            {
                int packs = nextMarket.MissingPacks(sim, ingredient);
                if (packs <= 0) continue;
                if (!nextMarket.TryBuy(sim, ingredient, packs, UnlockedLevel, nextMarket.NextPurchaseId)) return false;
                boughtPacks[ingredient] = packs;
                hasPurchase = true;
            }
            if (!hasPurchase) return false;

            // Preserve per-ingredient counters, but never persist a prefix of the batch.
            StreetMarket previousMarket = market;
            market = nextMarket;
            for (int ingredient = 0; ingredient < boughtPacks.Length; ingredient++)
                if (boughtPacks[ingredient] > 0) TrackIngredientPurchase(ingredient, boughtPacks[ingredient]);
            if (Save()) return true;
            for (int ingredient = 0; ingredient < boughtPacks.Length; ingredient++)
                if (boughtPacks[ingredient] > 0) TrackIngredientPurchase(ingredient, -boughtPacks[ingredient]);
            market = previousMarket;
            save.market = previousMarket.Data;
            return false;
        }
        public bool IsPreparationPermitPurchased(int itemId) => playerActive && market != null && sim != null &&
            market.IsPreparationPermitPurchased(itemId, sim.LevelIndex);
        /// <summary>Price of one permit for the level being prepared (Plan C, 2026-12-05).</summary>
        public long PreparationPermitPriceCents(int itemId) => market != null && sim != null ?
            market.PreparationPermitPriceCents(itemId, sim.LevelIndex) : 0L;
        /// <summary>All Boys and the Tower Defense levels need no permits.</summary>
        public bool PreparationPermitsExempt => market != null && sim != null && market.PreparationPermitsExempt(sim.LevelIndex);

        private bool CanBuyPreparationPermits() => playerActive && !IsReplayingCompletedLevel && !HasPendingChulengo &&
            !resumedChulengoResult && market != null && sim != null && sim.Phase == RoundPhase.Ready &&
            !market.Data.attemptActive && market.Data.preparationLevelId == sim.LevelIndex;
        /// <summary>What the permits still missing cost together; 0 when both are owned or none is asked for.</summary>
        public long MissingPreparationPermitsCostCents
        {
            get
            {
                long total = 0L;
                for (int item = 0; item < StreetMarketPreparationCatalog.ItemCount; item++)
                    if (!IsPreparationPermitPurchased(item)) total += PreparationPermitPriceCents(item);
                return total;
            }
        }
        /// <summary>Buys every missing permit at once, or none of them.</summary>
        public bool TryBuyMissingPreparationPermits()
        {
            long cost = MissingPreparationPermitsCostCents;
            if (!CanBuyPreparationPermits() || cost <= 0L || market.BalanceCents < cost) return false;
            string before = JsonUtility.ToJson(market.Data);
            for (int item = 0; item < StreetMarketPreparationCatalog.ItemCount; item++)
                if (!IsPreparationPermitPurchased(item) && !market.TryBuyPreparationPermit(item, sim.LevelIndex))
                {
                    RestoreMarketAfterFailedStart(before);
                    return false;
                }
            save.market = market.Data;
            if (Save()) return true;
            RestoreMarketAfterFailedStart(before);
            return false;
        }
        public bool TryBuyPreparationPermit(int itemId)
        {
            if (!CanBuyPreparationPermits()) return false;
            string before = JsonUtility.ToJson(market.Data);
            if (!market.TryBuyPreparationPermit(itemId, sim.LevelIndex)) return false;
            save.market = market.Data;
            if (Save()) return true;
            RestoreMarketAfterFailedStart(before);
            return false;
        }
        public bool BuyMissingIngredient(int ingredient) => !IsReplayingCompletedLevel && market != null &&
            TryBuyIngredient(ingredient, market.MissingPacks(sim, ingredient));
        public bool TryHire() { return TryHireParrillero(); }
        public bool TryHireParrillero() { return HireRole(StreetWorkerRole.Parrillero); }
        public bool TryHireCocacolero() { return HireRole(StreetWorkerRole.Cocacolero); }
        public bool TryHireParrilleroPremium() { return HireRole(StreetWorkerRole.ParrilleroPremium); }
        public bool TryHireFernetero() { return HireRole(StreetWorkerRole.Fernetero); }
        public bool TryHireMozo() { return HireRole(StreetWorkerRole.Mozo); }
        public bool TryHire(StreetWorkerRole role) { return HireRole(role); }
        private bool HireRole(StreetWorkerRole role)
        {
            if (!playerActive || sim == null) return false;
            int cost = sim.HireCostForRole(role); if (!sim.TryHire(role)) return false;
            save.statistics.paidHiresByRole[(int)role]++;
            long costCents = (long)cost * 100L;
            save.statistics.hireSpendCentsByRole[(int)role] += costCents;
            save.statistics.hireSpendTotalCents += costCents;
            attemptHiresByRole[(int)role]++;
            attemptHireSpendCents += costCents;
            if (Save()) return true;
            save.statistics.paidHiresByRole[(int)role]--;
            save.statistics.hireSpendCentsByRole[(int)role] -= costCents;
            save.statistics.hireSpendTotalCents -= costCents;
            attemptHiresByRole[(int)role]--;
            attemptHireSpendCents -= costCents;
            FreezeAfterUnpersistedMutation();
            return false;
        }
        public bool TryUpgradeSpeed()
        {
            if (!playerActive || sim == null) return false;
            int cost = sim.SpeedCost; if (!sim.TryUpgradeSpeed()) return false;
            long costCents = (long)cost * 100L;
            save.statistics.speedUpgrades++; save.statistics.speedSpendCents += costCents;
            save.statistics.speedSpendTotalCents += costCents;
            attemptSpeedSpendCents += costCents;
            if (Save()) return true;
            save.statistics.speedUpgrades--; save.statistics.speedSpendCents -= costCents;
            save.statistics.speedSpendTotalCents -= costCents; attemptSpeedSpendCents -= costCents;
            FreezeAfterUnpersistedMutation();
            return false;
        }
        public bool NextLevel()
        {
            if (!playerActive || sim == null || (sim.Phase != RoundPhase.Won && !resumedChulengoResult)) return false;
            if (!EnsureResultSaved()) return false;
            int next = StreetSimulation.NextCampaignLevelId(sim.LevelIndex);
            if (next < 0 || !IsLevelUnlocked(next)) return false;
            resumedChulengoResult = false;
            selectedLevel = next;
            if (!market.Data.attemptActive) market.SelectPreparationLevel(next);
            ResetAttemptMetrics();
            sim = NewReadySimulation(selectedLevel); InitializeDeliverySound(); Save(); return true;
        }
        public bool Retry()
        {
            if (!playerActive || sim == null || !sim.IsBonusTrack ||
                (sim.Phase != RoundPhase.Won && sim.Phase != RoundPhase.Lost) || !EnsureResultSaved()) return false;
            resultSaved = false;
            ResetAttemptMetrics();
            sim = NewReadySimulation(StreetSimulation.HuracanBonusLevelId);
            InitializeDeliverySound();
            return TryStartBonusRound();
        }
        public bool ReturnToLevels()
        {
            if (!playerActive || sim == null || (!sim.IsBonusTrack && market == null)) return false;
            if (!EnsureResultSaved()) return false;
            if (sim.IsBonusTrack && sim.Phase == RoundPhase.Playing)
            {
                // Abandonment records no result or reward; the round owns no market stock.
                activeAttemptId = null;
                save.activeAttemptId = null;
                ResetAttemptMetrics();
                resultSaved = false;
                sim = NewReadySimulation(selectedLevel);
                InitializeDeliverySound();
                return Save();
            }
            if (sim.Phase == RoundPhase.Playing && market.Data.attemptActive)
            {
                StreetMatchRecord abandoned = BuildAbandonedMatchRecord();
                market.AbandonAttempt(); // Plan C (2026-12-05): quitting is a defeat; cooked stock is not returned.
                for (int i = 0; i < 10; i++) abandoned.stockRemaining[i] = market.Units(i);
                save.pendingMatch = abandoned;
                save.statistics.ApplyMatch(abandoned);
                if (!SaveWithMatch(abandoned)) { FreezeAfterUnpersistedMutation(); return false; }
                ResetAttemptMetrics(); activeAttemptId = null; save.activeAttemptId = null;
            }
            else market?.AbortAttempt();
            ResetAttemptMetrics();
            resumedChulengoResult = false;
            resultSaved = false; sim = NewReadySimulation(selectedLevel); InitializeDeliverySound(); Save(); return true;
        }

        /// <summary>Saves the authorized owner's state, then drops all live gameplay references.</summary>
        public bool SuspendPlayer()
        {
            if (!playerActive && !suspensionRequested) return true;
            if (playerActive && sim != null && sim.IsExternalCampaignRuntime && towerDefenseMode != null &&
                !PersistTowerDefenseProgress(towerDefenseMode)) return false;
            if (!HasPendingChulengo && sim != null && (sim.Phase == RoundPhase.Won || sim.Phase == RoundPhase.Lost) && !EnsureResultSaved())
            { playerActive = false; suspensionRequested = true; return false; }
            // Block simulation and all public gameplay commands even if durable save must be retried.
            playerActive = false; suspensionRequested = true;
            if (!Save()) return false;
            if (deliverySound != null) deliverySound.Initialize(null);
            sim = null; market = null; persist = null; activeAttemptId = null; SetTowerDefenseRuntime(null);
            suspensionRequested = false;
            return true;
        }

        private void InitializeDeliverySound()
        {
            if (deliverySound == null)
            {
                deliverySound = GetComponent<OrderDeliverySound>();
                if (deliverySound == null) deliverySound = gameObject.AddComponent<OrderDeliverySound>();
            }
            deliverySound.Initialize(sim);
        }

        private StreetSimulation NewReadySimulation(int level)
        {
            var next = new StreetSimulation(balance, level, sim.Price);
            for(int i=0;i<7;i++)next.SetProductPrice(i,sim.GetProductPrice(i));return next;
        }

        private void ResetAttemptMetrics()
        {
            attemptHireSpendCents = attemptSpeedSpendCents = attemptEquipmentSpendCents = 0;
            Array.Clear(attemptHiresByRole, 0, attemptHiresByRole.Length);
        }

        private bool TryLoad(string json, out SaveData data)
        {
            data = null;
            if (string.IsNullOrWhiteSpace(json) || !json.TrimStart().StartsWith("{")) return false;
            try
            {
                // JsonUtility fills omitted fields with defaults; require a real legacy version marker.
                if (!System.Text.RegularExpressions.Regex.IsMatch(json, "^\\s*\\{\\s*\\\"version\\\"\\s*:\\s*[1-9](?:\\s*[,}])")) return false;
                data = MigrateSaveData(JsonUtility.FromJson<SaveData>(json));
                // Unity serializes inline null DTOs as empty objects; never interpret them as results.
                if (data != null && StreetMatchRecord.IsAbsent(data.pendingMatch)) data.pendingMatch = null;
                if (data != null && StreetMatchRecord.IsAbsent(data.pendingVictoryMatch)) data.pendingVictoryMatch = null;
                if (data != null && StreetMatchRecord.IsAbsent(data.activeAttemptSummary)) data.activeAttemptSummary = null;
                if (data == null || data.version != 9 || data.unlockedLevelIds == null ||
                    data.unlockedLevelIds.Length != StreetSimulation.LevelNames.Length ||
                    !data.unlockedLevelIds[0] ||
                    (data.tickets != null && !data.tickets.IsValid())) { data = null; return false; }
                data.unlockedLevel = Mathf.Clamp(data.unlockedLevel, 0, 10);
                // 2026-12-03 order (… River, Luján, Boca): River now opens Luján and Luján opens Boca.
                // A profile that reached Boca under the old order (River → Boca) keeps it and also gets Luján, never a locked gap.
                if (data.unlockedLevelIds[8] && !data.unlockedLevelIds[StreetSimulation.PeregrinacionTowerDefenseCampaignLevelId])
                    data.unlockedLevelIds[StreetSimulation.PeregrinacionTowerDefenseCampaignLevelId] = true;
                data.price = Mathf.Clamp(data.price, balance.minPrice, balance.maxPrice);
                data.staff = Mathf.Max(1, data.staff);
                data.speed = Mathf.Max(0, data.speed);
                return true;
            }
            catch { data = null; return false; }
        }

        private static SaveData MigrateSaveData(SaveData data)
        {
            if (data == null) return null;
            if (data.version == 1)
            {
                // Development started from an inflated save; retain its established migration.
                data.staff = 1;
                data.speed = 0;
                data.version = 2;
            }
            if (data.version == 2)
            {
                // Old saves only recorded the first two roles. Composition is never restored,
                // but retain their progress fields and initialize new role counters safely.
                data.premiumParrilleros = 0;
                data.ferneteros = 0;
                data.version = 3;
            }
            if (data.version == 3) data.version = 4; // Market.Initialize performs the one-time stock migration.
            if (data.version == 4)
            {
                // Preserve legacy Racing and later-level access while the visible campaign gains Huracán.
                data.legacyRacingUnlocked = data.unlockedLevel >= 5;
                data.huracanUnlocked = data.unlockedLevel >= 5;
                data.racingUnlockedByHuracan = false;
                if (data.bonusTrack == null) data.bonusTrack = new StreetBonusTrackProfile();
                data.version = 5;
            }
            if (data.version == 5)
            {
                // Do not infer a completed ID10 from unlockedLevel==10: that only proves access.
                // Unlock ID12 only when legacy data contains an actual ID10 victory record.
                bool wonArgentinosPredecessor = data.statistics != null && data.statistics.winsByLevel != null &&
                    data.statistics.winsByLevel.Length > 10 && data.statistics.winsByLevel[10] > 0;
                wonArgentinosPredecessor |= data.pendingMatch != null && data.pendingMatch.level == 10 && data.pendingMatch.won;
                wonArgentinosPredecessor |= data.pendingVictoryMatch != null && data.pendingVictoryMatch.level == 10 && data.pendingVictoryMatch.won;
                data.argentinosUnlocked = wonArgentinosPredecessor;
                data.version = 6;
            }
            if (data.version == 6)
            {
                // Freeze the exact legacy stable-ID access set; do not fill a prefix of the new visual order.
                // Materialize the established v7 campaign shape first; v7→v8 appends ID13 below.
                var legacyAccess = new bool[13];
                legacyAccess[0] = true;
                for (int id = 1; id <= 10; id++) legacyAccess[id] = id <= Mathf.Clamp(data.unlockedLevel, 0, 10);
                legacyAccess[5] |= data.legacyRacingUnlocked || data.racingUnlockedByHuracan || data.unlockedLevel >= 6;
                legacyAccess[StreetSimulation.HuracanBonusLevelId] = data.huracanUnlocked || data.legacyRacingUnlocked;
                legacyAccess[StreetSimulation.ArgentinosJuniorsLevelId] = data.argentinosUnlocked;
                data.unlockedLevelIds = legacyAccess;
                data.legacyProgressionRepairLevel = data.unlockedLevel;
                if (data.statistics != null) data.statistics.ArchiveLegacyTraditionalLosRedondosRecords();

                // The old terminal Redondos record remains historical. Keep a pending token so v7
                // result persistence cannot apply the new campaign successor to that legacy win.
                if ((data.pendingMatch != null && data.pendingMatch.level == StreetSimulation.LosRedondosTowerDefenseCampaignLevelId) ||
                    (data.pendingVictoryMatch != null && data.pendingVictoryMatch.level == StreetSimulation.LosRedondosTowerDefenseCampaignLevelId))
                {
                    data.hasLegacyTraditionalLosRedondosResult = true;
                    var legacyRecord = data.pendingVictoryMatch != null ? data.pendingVictoryMatch : data.pendingMatch;
                    data.legacyTraditionalLosRedondosPendingAttemptId = legacyRecord == null || string.IsNullOrEmpty(legacyRecord.attemptId)
                        ? null : legacyRecord.attemptId;
                }
                data.version = 7;
            }
            if (data.version == 7)
            {
                var prior = data.unlockedLevelIds;
                if (prior == null || prior.Length != 13) return null;
                var expanded = new bool[14];
                Array.Copy(prior, expanded, 13);
                bool laterCampaignAccess = false;
                for (int id = 4; id <= 8 && id < expanded.Length; id++) laterCampaignAccess |= expanded[id];
                bool nonLegacyRedondosWin = data.statistics != null && data.statistics.winsByLevel != null && data.statistics.winsByLevel.Length > 10 &&
                    data.statistics.winsByLevel[10] > 0;
                if (!nonLegacyRedondosWin)
                {
                    bool legacyAttempt = data.hasLegacyTraditionalLosRedondosResult &&
                        !string.IsNullOrEmpty(data.legacyTraditionalLosRedondosPendingAttemptId);
                    nonLegacyRedondosWin = (data.pendingMatch != null && data.pendingMatch.level == 10 && data.pendingMatch.won &&
                        (!legacyAttempt || data.pendingMatch.attemptId != data.legacyTraditionalLosRedondosPendingAttemptId)) ||
                        (data.pendingVictoryMatch != null && data.pendingVictoryMatch.level == 10 && data.pendingVictoryMatch.won &&
                        (!legacyAttempt || data.pendingVictoryMatch.attemptId != data.legacyTraditionalLosRedondosPendingAttemptId));
                }
                expanded[StreetSimulation.LaRengaTowerDefenseCampaignLevelId] = laterCampaignAccess || nonLegacyRedondosWin;
                data.unlockedLevelIds = expanded;
                data.version = 8;
            }
            if (data.version == 8)
            {
                bool[] prior = data.unlockedLevelIds;
                if (prior == null || prior.Length != 14) return null;
                var expanded = new bool[15];
                Array.Copy(prior, expanded, 14);
                bool laterAccess = false;
                for (int id = 4; id <= 8; id++) laterAccess |= prior[id];
                bool rengaWon = data.statistics != null && data.statistics.winsByLevel != null &&
                    data.statistics.winsByLevel.Length > 13 && data.statistics.winsByLevel[13] > 0;
                rengaWon |= data.pendingMatch != null && data.pendingMatch.level == 13 && data.pendingMatch.won;
                rengaWon |= data.pendingVictoryMatch != null && data.pendingVictoryMatch.level == 13 && data.pendingVictoryMatch.won;
                expanded[StreetSimulation.PeregrinacionTowerDefenseCampaignLevelId] = laterAccess || rengaWon;
                data.unlockedLevelIds = expanded;
                data.version = 9;
            }
            return data;
        }

        private bool InitializeTicketData(SaveData data)
        {
            if (data == null) return false;
            if (data.tickets == null) data.tickets = new StreetTicketData();
            if (!data.tickets.IsValid()) return false;
            if (!data.tickets.migrationApplied)
            {
                long migrated = InferLegacyTicketWins(data);
                long room = Math.Min(long.MaxValue - data.tickets.balance, long.MaxValue - data.tickets.totalEarned);
                migrated = Math.Min(migrated, room);
                data.tickets.balance += migrated;
                data.tickets.totalEarned += migrated;
                // A pending old-style terminal record is already reflected in win statistics and migration.
                if (data.pendingMatch != null && data.pendingMatch.won && !string.IsNullOrEmpty(data.pendingMatch.attemptId))
                    data.tickets.lastAwardedAttemptId = data.pendingMatch.attemptId;
                data.tickets.migrationApplied = true;
            }
            return data.tickets.IsValid();
        }

        private static long InferLegacyTicketWins(SaveData data)
        {
            if (data == null) return 0L;
            long impliedFirstWins = Math.Max(0, Math.Min(StreetSimulation.LevelNames.Length, data.unlockedLevel));
            long[] wins = data.statistics != null ? data.statistics.winsByLevel : null;
            StreetMatchRecord pending = data.pendingVictoryMatch;
            int pendingLevel = pending == null ? -1 : pending.level;
            if (pending != null && pending.won && pendingLevel == impliedFirstWins - 1 &&
                At(wins, pendingLevel) == 0 && impliedFirstWins > 0)
                impliedFirstWins--; // ProcessRoundResult raised the unlock before the Chulengo result was finalized.

            long total = impliedFirstWins;
            for (int level = 0; level < StreetSimulation.LevelNames.Length; level++)
            {
                long recordedWins = At(wins, level);
                long additional = level < impliedFirstWins ? Math.Max(0L, recordedWins - 1L) : recordedWins;
                total = additional > 0 && total > long.MaxValue - additional ? long.MaxValue : total + additional;
            }
            return total;
        }

        /// <summary>Plan D (2026-12-06): traditional levels pay only coins; tickets come from Tower Defense.</summary>
        private static bool VictoryEarnsTicket(StreetMatchRecord record) => false;

        /// <summary>Plan D (2026-12-06): no traditional victory shows a ticket on the Chulengo.</summary>
        public bool CurrentVictoryEarnsTicket => false;

        /// <summary>Plan D: credits a finished Tower Defense once per attempt, together with its match snapshot.</summary>
        private bool EnsureTowerDefenseTicketsAwarded(StreetMatchRecord record)
        {
            if (record == null || record.abandoned || string.IsNullOrEmpty(record.attemptId) || save?.tickets == null) return false;
            StreetTicketData tickets = save.tickets;
            if (tickets.lastTowerDefenseAttemptId == record.attemptId) return true;
            long carryBefore = tickets.towerDefenseCarryMilliseconds;
            long active = StreetTowerDefenseTickets.ActiveMillisecondsFromSeconds(record.elapsedSeconds);
            // 2026-12-07 (a pedido): the result credits the plain tickets (×1, "cobrar"); the figurita is drawn only if MULTIPLICAR is pressed.
            int numerator = StreetTowerDefenseTickets.NoMultiplierNumerator;
            if (!StreetTowerDefenseTickets.TryCompute(carryBefore, active, numerator,
                    out long baseTickets, out long awarded, out long carryAfter) ||
                tickets.balance > long.MaxValue - awarded || tickets.totalEarned > long.MaxValue - awarded) return false;
            tickets.balance += awarded;
            tickets.totalEarned += awarded;
            tickets.towerDefenseCarryMilliseconds = carryAfter;
            tickets.lastTowerDefenseAttemptId = record.attemptId;
            tickets.lastTowerDefenseLevel = record.level;
            tickets.lastTowerDefenseWon = record.won;
            tickets.lastTowerDefenseActiveMilliseconds = active;
            tickets.lastTowerDefenseCarryBeforeMilliseconds = carryBefore;
            tickets.lastTowerDefenseBaseTickets = baseTickets;
            tickets.lastTowerDefenseAwardedTickets = awarded;
            tickets.lastTowerDefenseMultiplierNumerator = numerator;
            tickets.lastTowerDefenseMultiplied = false;
            return true;
        }

        /// <summary>
        /// MULTIPLICAR on the Tower Defense closing screen: draws the figurita once, credits the difference over the
        /// base tickets already collected and saves it. Pressing it again (or after a reload) never draws twice.
        /// </summary>
        public bool TryMultiplyCurrentTowerDefenseTickets(out StreetTowerDefenseTicketAward award)
        {
            if (!TryGetCurrentTowerDefenseTicketAward(out award)) return false;
            StreetTicketData tickets = save.tickets;
            if (tickets.lastTowerDefenseMultiplied) return true;
            if (award.BaseTickets <= 0) return false;
            int numerator = StreetTowerDefenseTickets.DrawFiguritaNumerator();
            if (!StreetTowerDefenseTickets.TryCompute(tickets.lastTowerDefenseCarryBeforeMilliseconds, tickets.lastTowerDefenseActiveMilliseconds,
                    numerator, out long baseTickets, out long awarded, out _) || baseTickets != tickets.lastTowerDefenseBaseTickets) return false;
            long extra = awarded - tickets.lastTowerDefenseAwardedTickets;
            if (extra < 0L || tickets.balance > long.MaxValue - extra || tickets.totalEarned > long.MaxValue - extra) return false;
            long balance = tickets.balance, earned = tickets.totalEarned, previousAwarded = tickets.lastTowerDefenseAwardedTickets;
            int previousNumerator = tickets.lastTowerDefenseMultiplierNumerator;
            tickets.balance += extra;
            tickets.totalEarned += extra;
            tickets.lastTowerDefenseAwardedTickets = awarded;
            tickets.lastTowerDefenseMultiplierNumerator = numerator;
            tickets.lastTowerDefenseMultiplied = true;
            if (!Save())
            {
                tickets.balance = balance; tickets.totalEarned = earned; tickets.lastTowerDefenseAwardedTickets = previousAwarded;
                tickets.lastTowerDefenseMultiplierNumerator = previousNumerator; tickets.lastTowerDefenseMultiplied = false;
                return false;
            }
            return TryGetCurrentTowerDefenseTicketAward(out award);
        }

        /// <summary>The Tower Defense result on screen and the tickets it already credited.</summary>
        public bool TryGetCurrentTowerDefenseTicketAward(out StreetTowerDefenseTicketAward award)
        {
            award = default;
            StreetTicketData tickets = save?.tickets;
            if (!playerActive || sim == null || tickets == null || !resultSaved ||
                (sim.Phase != RoundPhase.Won && sim.Phase != RoundPhase.Lost) ||
                !StreetSimulation.IsTowerDefenseLevel(sim.LevelIndex) || tickets.lastTowerDefenseLevel != sim.LevelIndex ||
                string.IsNullOrEmpty(tickets.lastTowerDefenseAttemptId)) return false;
            award = new StreetTowerDefenseTicketAward(tickets.lastTowerDefenseAttemptId, tickets.lastTowerDefenseLevel,
                tickets.lastTowerDefenseWon, tickets.lastTowerDefenseActiveMilliseconds, tickets.lastTowerDefenseCarryBeforeMilliseconds,
                tickets.towerDefenseCarryMilliseconds, tickets.lastTowerDefenseBaseTickets, tickets.lastTowerDefenseAwardedTickets,
                tickets.lastTowerDefenseMultiplierNumerator, tickets.lastTowerDefenseMultiplied);
            return true;
        }

        private bool EnsureVictoryTicketAwarded(StreetMatchRecord record)
        {
            if (record == null || !record.won || record.abandoned || string.IsNullOrEmpty(record.attemptId) || save?.tickets == null) return false;
            if (save.tickets.lastAwardedAttemptId == record.attemptId) return true;
            if (save.tickets.balance == long.MaxValue || save.tickets.totalEarned == long.MaxValue) return false;
            save.tickets.balance++;
            save.tickets.totalEarned++;
            save.tickets.lastAwardedAttemptId = record.attemptId;
            return true;
        }

        private SaveData DefaultSave()
        {
            var data = new SaveData { price = balance.initialPrice };
            data.unlockedLevelIds[0] = true;
            return data;
        }

        private StreetMatchRecord BuildMatchRecord(StreetMarketResult receipt)
        {
            int level = Mathf.Clamp(sim.LevelIndex, 0, StreetSimulation.LevelNames.Length - 1);
            string attemptId = string.IsNullOrEmpty(activeAttemptId) ? save.activeAttemptId : activeAttemptId;
            if (string.IsNullOrEmpty(attemptId))
            {
                attemptId = Guid.NewGuid().ToString("N");
                activeAttemptId = save.activeAttemptId = attemptId;
            }
            bool towerDefense = sim.IsExternalCampaignRuntime && towerDefenseMode != null && StreetLevelRanking.IsTowerDefenseLevel(level);
            var record = new StreetMatchRecord {
                id = attemptId, attemptId = attemptId,
                utc = DateTime.UtcNow.ToString("o"), level = level, club = StreetSimulation.LevelDisplayNames[level],
                won = receipt.won, result = receipt.won ? "won" : "lost", elapsedSeconds = sim.Elapsed, grossSalesCents = receipt.grossSalesCents,
                WonWithoutTicketExtras = receipt.won && Array.TrueForAll(sim.TicketWorkerCountsByRole, count => count == 0L),
                hireSpendCents = attemptHireSpendCents, speedSpendCents = attemptSpeedSpendCents, equipmentSpendCents = attemptEquipmentSpendCents,
                initialCoinsCents = (long)StreetSimulation.GetStartingCoinsForLevel(balance, level) * 100L,
                leftoverCents = receipt.leftoverCents, halfSalesRewardCents = receipt.recognizedSalesCents,
                leftoverBonusCents = receipt.bonusCents, progressionBonusCents = receipt.progressionBonusCents,
                rewardCents = receipt.earnedCents,
                customersAttended = sim.CustomersAttended, customersLost = sim.CustomersLost,
                ordersCompleted = towerDefense ? towerDefenseMode.OrdersCompleted : sim.OrdersCompleted
            };
            if (towerDefense)
            {
                int milliseconds = towerDefenseMode.RankedElapsedMilliseconds;
                if (StreetLevelRanking.IsValidTowerDefenseMark(level, towerDefenseMode.OrdersCompleted, milliseconds))
                {
                    record.levelRankingVersion = StreetLevelRanking.TowerDefenseRankingVersion;
                    record.levelRankingMilliseconds = milliseconds;
                }
            }
            else if (receipt.won)
            {
                int milliseconds = sim.RankedWinMilliseconds;
                if (StreetLevelRanking.IsValidMark(milliseconds))
                {
                    record.levelRankingVersion = StreetLevelRanking.BalanceVersion;
                    record.levelRankingMilliseconds = milliseconds;
                }
            }
            for (int i = 0; i < 7; i++) record.salesByProduct[i] = sim.GetProductDelivered(i);
            for (int i = 0; i < 10; i++) { record.stockConsumed[i] = At(receipt.consumedUnits, i); record.stockRemaining[i] = At(receipt.remainingUnits, i); }
            record.hiresByRole = (long[])attemptHiresByRole.Clone();
            return record;
        }

        public bool TryGetTowerDefenseRankingBest(int levelId, out int customers, out int milliseconds)
        {
            return StreetLevelRanking.TryGetTowerDefenseBest(PlayerStatistics, levelId, out customers, out milliseconds);
        }

        private StreetMatchRecord BuildBonusMatchRecord(StreetBonusTrackState attempt)
        {
            string attemptId = string.IsNullOrEmpty(activeAttemptId) ? save.activeAttemptId : activeAttemptId;
            if (string.IsNullOrEmpty(attemptId)) attemptId = activeAttemptId = save.activeAttemptId = Guid.NewGuid().ToString("N");
            var record = new StreetMatchRecord
            {
                id = attemptId, attemptId = attemptId, utc = DateTime.UtcNow.ToString("o"),
                level = StreetSimulation.HuracanBonusLevelId, club = StreetSimulation.LevelDisplayNames[StreetSimulation.HuracanBonusLevelId],
                won = attempt.Stars > 0, result = attempt.Stars > 0 ? "won" : "lost", elapsedSeconds = sim.Elapsed,
                grossSalesCents = 0, rewardCents = 0, bonusScore = attempt.Score, bonusStars = attempt.Stars,
                bonusDeliveries = attempt.Deliveries, bonusCompletedOrders = attempt.CompletedOrders, bonusTickets = attempt.TicketsAwardedThisRun,
                bonusUpgrades = string.Join(" | ", new System.Collections.Generic.List<string>(attempt.ChoiceHistory).ToArray()),
                customersAttended = sim.CustomersAttended, customersLost = 0, ordersCompleted = attempt.CompletedOrders,
                salesByProduct = new long[7], stockConsumed = new long[10], stockRemaining = new long[10], hiresByRole = new long[5]
            };
            for (int i = 0; i < 7; i++) record.salesByProduct[i] = sim.GetProductDelivered(i);
            for (int i = 0; i < 10; i++) record.stockRemaining[i] = market?.Units(i) ?? 0;
            return record;
        }

        private StreetMatchRecord BuildAbandonedMatchRecord()
        {
            int level = Mathf.Clamp(sim.LevelIndex, 0, StreetSimulation.LevelNames.Length - 1);
            string attemptId = string.IsNullOrEmpty(activeAttemptId) ? save.activeAttemptId : activeAttemptId;
            if (string.IsNullOrEmpty(attemptId)) attemptId = activeAttemptId = save.activeAttemptId = Guid.NewGuid().ToString("N");
            var record = new StreetMatchRecord {
                id = attemptId, attemptId = attemptId, utc = DateTime.UtcNow.ToString("o"),
                level = level, club = StreetSimulation.LevelDisplayNames[level], result = "abandoned", abandoned = true,
                elapsedSeconds = sim.Elapsed, grossSalesCents = (long)Math.Max(0, sim.CoinsEarned) * 100L,
                hireSpendCents = attemptHireSpendCents, speedSpendCents = attemptSpeedSpendCents, equipmentSpendCents = attemptEquipmentSpendCents,
                initialCoinsCents = (long)StreetSimulation.GetStartingCoinsForLevel(balance, level) * 100L,
                leftoverCents = (long)Math.Max(0, sim.Coins) * 100L,
                customersAttended = sim.CustomersAttended, customersLost = sim.CustomersLost, ordersCompleted = sim.OrdersCompleted,
                salesByProduct = new long[7], stockConsumed = new long[10], stockRemaining = new long[10], hiresByRole = (long[])attemptHiresByRole.Clone()
            };
            for (int product = 0; product < 7; product++)
            {
                long delivered = sim.GetProductDelivered(product);
                record.salesByProduct[product] = delivered;
                if (!IsReplayingCompletedLevel && !sim.IsExternalCampaignRuntime && !(sim.UsesActiveCooks && product < 4))
                    foreach (int ingredient in StreetIngredientCatalog.Recipe(product))
                        record.stockConsumed[ingredient] += delivered;
            }
            if (sim.IsExternalCampaignRuntime)
            {
                int[] actual = market.AttemptConsumedUnits;
                for (int i = 0; i < 10; i++) record.stockConsumed[i] = At(actual, i);
            }
            for (int i = 0; i < 10; i++) record.stockRemaining[i] = market.Units(i);
            return record;
        }

        private static long At(int[] values, int index) => values != null && index >= 0 && index < values.Length ? Math.Max(0, values[index]) : 0;
        private static long At(long[] values, int index) => values != null && index >= 0 && index < values.Length ? Math.Max(0L, values[index]) : 0L;

        private bool Save()
        {
            if (save != null && save.pendingVictoryMatch != null && market?.LastResult != null &&
                market.LastResult.chulengoChoiceLocked && !market.LastResult.chulengoPending)
            {
                // Final-credit write failed earlier: retry full atomic finalization on shutdown/pause.
                return ResolveVictoryChoice(market.LastResult.chulengoSector);
            }
            return SaveWithMatch(null);
        }

        private int FinishedTowerDefenseLossSuccessor(StreetMatchRecord match)
        {
            if (match == null || match.won || match.abandoned || match.result != "lost" ||
                !StreetSimulation.IsTowerDefenseLevel(match.level) || IsLegacyTraditionalLosRedondosPending(match))
                return -1;
            bool currentDefenseLoss = sim.IsExternalCampaignRuntime && sim.LevelIndex == match.level && sim.Phase == RoundPhase.Lost;
            if (!currentDefenseLoss && match.levelRankingVersion != StreetLevelRanking.TowerDefenseRankingVersion)
                return -1;
            return StreetSimulation.NextCampaignLevelId(match.level);
        }

        private bool SaveWithMatch(StreetMatchRecord match)
        {
            if (sim == null || save == null || (!playerActive && !suspensionRequested)) return false;
            if (!sim.IsBonusTrack)
            {
                if(save.prices==null || save.prices.Length!=7)save.prices=new float[7];
                for(int i=0;i<7;i++)save.prices[i]=sim.GetProductPrice(i);
                save.price = sim.Price; save.coins = sim.Coins; save.staff = sim.StaffCount; save.speed = sim.SpeedLevel;
                save.workerLevel = sim.LevelIndex; save.parrilleros = sim.ParrilleroCount; save.cocacoleros = sim.CocacoleroCount;
                save.premiumParrilleros = sim.ParrilleroPremiumCount; save.ferneteros = sim.FerneteroCount; save.mozos = sim.MozoCount;
                save.unlockedLevel = Mathf.Max(save.unlockedLevel, Mathf.Min(10, sim.LevelIndex));
            }
            save.market = market?.Data ?? save.market;
            if (save.pendingMatch != null && save.pendingMatch.won)
            {
                StreetMatchRecord pending = save.pendingMatch;
                if (!IsLegacyTraditionalLosRedondosPending(pending))
                {
                    if (pending.level != StreetSimulation.HuracanBonusLevelId || pending.bonusStars > 0)
                    {
                        int next = StreetSimulation.NextCampaignLevelId(pending.level);
                        if (next >= 0) SetCampaignLevelUnlocked(next);
                    }
                    save.unlockedLevel = Mathf.Max(save.unlockedLevel, Mathf.Min(10, pending.level + 1));
                }
            }
            StreetMatchRecord pendingToRestore = null;
            StreetMatchRecord summaryToRestore = null;
            string activeAttemptToRestore = null;
            StreetMatchRecord outputMatch = match ?? (HasPendingChulengo ? null : save.pendingMatch);
            int bonusSuccessor = FinishedTowerDefenseLossSuccessor(outputMatch);
            bool unlockOnBonusClose = bonusSuccessor >= 0 && !IsLevelUnlocked(bonusSuccessor);
            bool bonusUnlockSaved = false;
            bool previousHuracanUnlocked = save.huracanUnlocked;
            bool previousArgentinosUnlocked = save.argentinosUnlocked;
            bool previousLegacyRacingUnlocked = save.legacyRacingUnlocked;
            try
            {
                // Include the next level in the same durable write as the completed bonus.
                if (unlockOnBonusClose) SetCampaignLevelUnlocked(bonusSuccessor);
                if (outputMatch != null && ReferenceEquals(save.pendingMatch, outputMatch))
                {
                    // Outbox owns the match separately; the committed v4 snapshot must not requeue it.
                    pendingToRestore = save.pendingMatch;
                    save.pendingMatch = null;
                }
                if (outputMatch != null)
                {
                    // Terminal record owns these metrics now; never persist the checkpoint beside it.
                    summaryToRestore = save.activeAttemptSummary;
                    save.activeAttemptSummary = null;
                }
                else if (sim.Phase == RoundPhase.Playing && market != null && market.Data.attemptActive)
                {
                    // Checkpoint only on existing persistence events (pause, purchases, hires, etc.).
                    save.activeAttemptSummary = BuildActiveAttemptSummary();
                }
                if (outputMatch != null && save.activeAttemptId == outputMatch.attemptId)
                {
                    activeAttemptToRestore = save.activeAttemptId;
                    save.activeAttemptId = null;
                }
                string json = JsonUtility.ToJson(save);
                bool ok = persist != null && persist(json, outputMatch);
#if UNITY_EDITOR
                if (persist == null && AllowEditorTestInitialization)
                { PlayerPrefs.SetString(SaveKey, json); PlayerPrefs.Save(); ok = true; }
#endif
                bonusUnlockSaved = ok;
                if (ok && outputMatch != null)
                {
                    resultSaved = true;
                    if (pendingToRestore != null) save.pendingMatch = null;
                    if (activeAttemptId == outputMatch.attemptId)
                    { ResetAttemptMetrics(); activeAttemptId = null; save.activeAttemptId = null; }
                }
                else if (pendingToRestore != null) save.pendingMatch = pendingToRestore;
                if (!ok && summaryToRestore != null) save.activeAttemptSummary = summaryToRestore;
                if (!ok && activeAttemptToRestore != null) save.activeAttemptId = activeAttemptToRestore;
                return ok;
            }
            catch (System.Exception error)
            {
                if (save.pendingMatch == null && pendingToRestore != null) save.pendingMatch = pendingToRestore;
                else if (save.pendingMatch == null && match != null) save.pendingMatch = match;
                if (save.activeAttemptId == null && activeAttemptToRestore != null) save.activeAttemptId = activeAttemptToRestore;
                if (save.activeAttemptSummary == null && summaryToRestore != null) save.activeAttemptSummary = summaryToRestore;
                Debug.LogError("No se pudo guardar Mercado y progreso: " + error.Message);
                return false;
            }
            finally
            {
                if (unlockOnBonusClose && !bonusUnlockSaved)
                {
                    save.unlockedLevelIds[bonusSuccessor] = false;
                    save.huracanUnlocked = previousHuracanUnlocked;
                    save.argentinosUnlocked = previousArgentinosUnlocked;
                    save.legacyRacingUnlocked = previousLegacyRacingUnlocked;
                }
            }
        }

        private StreetMatchRecord BuildActiveAttemptSummary()
        {
            StreetMatchRecord summary = BuildAbandonedMatchRecord();
            summary.result = "incomplete";
            summary.abandoned = false;
            summary.won = false;
            summary.rewardCents = 0;
            summary.halfSalesRewardCents = 0;
            summary.leftoverBonusCents = 0;
            summary.progressionBonusCents = 0;
            summary.recordsReached = 0;
            return summary;
        }

        private void FreezeAfterUnpersistedMutation()
        {
            // The simulation mutation cannot be acknowledged. Freeze all commands and retain it for retry.
            playerActive = false;
            suspensionRequested = true;
        }
    }
}
