using System.Globalization;
using HayChoriYPaty.Cloud;
using UnityEngine;

namespace HayChoriYPaty
{
    // Ranking de la hinchada (2026-11-25, a pedido): podio con los tres primeros, el resto del Top 10 y la fila propia fija abajo.
    // Rediseño visual del mismo día: tarjeta de podio, medallones y filas redondeadas (arte en StreetView.RankingArt.cs).
    // Los datos vienen del servidor (colección leaderboard); sin sesión o sin conexión se muestra el progreso propio.
    public sealed partial class StreetView
    {
        private enum RankingState { Idle, Loading, Ready, NeedNickname, Unavailable, Error, Paused }
        private enum RankingTab { General, Level }
        private const int RankingRetryAction = 211, RankingNicknameSaveAction = 212;
        private const int RankingGeneralTabAction = 213, RankingLevelTabAction = 214;
        private const int RankingPreviousLevelAction = 215, RankingNextLevelAction = 216;
        private const int RankingListRows = 7;
        private RankingState rankingState;
        private LeaderboardSnapshot rankingSnapshot;
        private string rankingNicknameInput = "", rankingNicknameError;
        private int rankingLoadToken;
        private GUIStyle rankingFieldStyle;
        private RankingTab rankingTab;
        private int rankingLevelPosition, levelRankingLoadToken;
        private LevelLeaderboardSnapshot levelRankingSnapshot;
        private RankingState levelRankingState;

        private static readonly Color RankingGold = new Color(1f, .84f, .38f), RankingSilver = new Color(.80f, .84f, .90f), RankingBronze = new Color(.84f, .54f, .28f);
        private static readonly Color RankingMine = new Color(.62f, .86f, .36f), RankingRowFace = new Color(.93f, .86f, .68f);

        private static Rect RankingPrimaryBounds(float height) => new Rect(110, height - 148, 320, 56);

        private void OpenRanking()
        {
            hubActive = false; rankingActive = true;
            rankingTab = RankingTab.General;
            rankingLevelPosition = 0;
            rankingNicknameError = null;
            if (!FirebasePlayerSession.PublicRankingsEnabled)
            {
                rankingLoadToken++; levelRankingLoadToken++;
                rankingSnapshot = null; levelRankingSnapshot = null;
                rankingState = RankingState.Paused;
                return;
            }
            // Prefetched at startup (2026-11-26): show the last read at once and refresh it silently behind the board.
            LeaderboardSnapshot cached = FirebasePlayerSession.Instance?.CachedLeaderboard;
            if (cached != null) { rankingSnapshot = cached; rankingState = cached.me == null ? RankingState.NeedNickname : RankingState.Ready; }
            LoadRanking(cached != null);
        }

        private static Rect RankingTabBounds(Rect panel, bool second) =>
            new Rect(panel.x + 16f + (second ? (panel.width - 40f) * .5f : 0f),
                panel.y + 91f, (panel.width - 40f) * .5f, 36f);

        private static Rect RankingLevelPreviousBounds(Rect panel) =>
            new Rect(panel.x + 22f, panel.y + 132f, 48f, 36f);

        private static Rect RankingLevelNextBounds(Rect panel) =>
            new Rect(panel.xMax - 70f, panel.y + 132f, 48f, 36f);

        private static Rect RankingLevelHeaderBounds(Rect panel) =>
            new Rect(panel.x + 76f, panel.y + 132f, panel.width - 152f, 36f);

        private static Rect RankingLevelRetryBounds(Rect panel) =>
            new Rect(panel.center.x - 126f, Mathf.Min(panel.y + 358f, panel.yMax - 62f), 252f, 54f);

        private static Rect RankingBoardBounds(float height) =>
            new Rect(12f, 16f, W - 24f, height - 16f - 92f);

        private static Rect RankingLevelOwnBounds(Rect panel) =>
            new Rect(panel.x + 8f, panel.yMax - 82f, panel.width - 16f, 62f);

        // Two columns on short/square screens, without truncating the Top 10.
        private static int RankingLevelRowsPerColumn(Rect panel) =>
            RankingLevelOwnBounds(panel).y - 24f - (panel.y + 202f) < 330f ? 5 : 10;

        private static Rect RankingLevelColumnHeaderBounds(Rect panel, int column)
        {
            Rect firstRow = RankingLevelRowBounds(panel, column * RankingLevelRowsPerColumn(panel));
            return new Rect(firstRow.x, panel.y + 174f, firstRow.width, 24f);
        }

        private static Rect RankingLevelRowBounds(Rect panel, int index)
        {
            float listTop = panel.y + 202f;
            float available = RankingLevelOwnBounds(panel).y - 24f - listTop;
            int perColumn = RankingLevelRowsPerColumn(panel);
            float rowWidth = (panel.width - 32f - (perColumn == 5 ? 8f : 0f)) / (perColumn == 5 ? 2f : 1f);
            float pitch = Mathf.Clamp(available / perColumn, 16f, 55f);
            return new Rect(panel.x + 16f + (index / perColumn) * (rowWidth + 8f),
                listTop + (index % perColumn) * pitch, rowWidth, pitch - 3f);
        }

        private int CurrentRankingLevel => StreetSimulation.CampaignLevelAt(rankingLevelPosition);

        private void OpenLevelRanking()
        {
            if (rankingTab == RankingTab.Level) return;
            rankingTab = RankingTab.Level;
            LoadLevelRanking();
        }

        private async void LoadLevelRanking()
        {
            int token = ++levelRankingLoadToken;
            int levelId = CurrentRankingLevel;
            levelRankingSnapshot = null;
            FirebasePlayerSession session = FirebasePlayerSession.Instance;
            if (session == null || !session.LeaderboardReady)
            {
                levelRankingState = RankingState.Unavailable;
                return;
            }
            levelRankingState = RankingState.Loading;
            try
            {
                LevelLeaderboardSnapshot snapshot = await session.LoadLevelLeaderboardAsync(levelId);
                if (this == null || token != levelRankingLoadToken || levelId != CurrentRankingLevel) return;
                levelRankingSnapshot = snapshot;
                levelRankingState = RankingState.Ready;
            }
            catch (System.Exception)
            {
                if (this != null && token == levelRankingLoadToken && levelId == CurrentRankingLevel)
                    levelRankingState = RankingState.Error;
            }
        }

        // silent: a board is already on screen, so a failure keeps it instead of switching to Cargando/Error.
        private async void LoadRanking(bool silent = false)
        {
            int token = ++rankingLoadToken;
            FirebasePlayerSession session = FirebasePlayerSession.Instance;
            if (session == null || !session.LeaderboardReady) { if (!silent) rankingState = RankingState.Unavailable; return; }
            if (!silent) rankingState = RankingState.Loading;
            try
            {
                LeaderboardSnapshot snapshot = await session.LoadLeaderboardAsync();
                if (this == null || token != rankingLoadToken) return;
                rankingSnapshot = snapshot;
                rankingState = snapshot.me == null ? RankingState.NeedNickname : RankingState.Ready;
            }
            catch (System.Exception)
            {
                // The session already logs provider failures without account data; the screen only offers a retry.
                if (!silent && this != null && token == rankingLoadToken) rankingState = RankingState.Error;
            }
        }

        private async void SubmitRankingNickname()
        {
            if (!StreetLeague.TryNormalizeNickname(rankingNicknameInput, out string nickname))
            {
                rankingNicknameError = "3 a 16 letras, números, espacio, punto o guion.";
                return;
            }
            FirebasePlayerSession session = FirebasePlayerSession.Instance;
            if (session == null || !session.LeaderboardReady) { rankingState = RankingState.Unavailable; return; }
            rankingNicknameError = null; rankingState = RankingState.Loading;
            int token = ++rankingLoadToken; // a silent refresh must not reopen the form
            bool saved = await session.SaveLeaderboardNicknameAsync(nickname);
            if (this == null || token != rankingLoadToken) return;
            if (saved) LoadRanking();
            else { rankingNicknameError = "No pudimos guardar el apodo. Probá de nuevo."; rankingState = RankingState.NeedNickname; }
        }

        private int HitRankingAction(Vector2 p)
        {
            float height = logicalCanvasHeight;
            if (RankingBackBounds(height).Contains(p)) return RankingBackAction;
            if (rankingState == RankingState.Paused) return 0;
            Rect primary = RankingPrimaryBounds(height);
            Rect panel = RankingBoardBounds(height);
            if (RankingTabBounds(panel, false).Contains(p)) return RankingGeneralTabAction;
            if (RankingTabBounds(panel, true).Contains(p)) return RankingLevelTabAction;
            if (rankingTab == RankingTab.Level)
            {
                if (RankingLevelPreviousBounds(panel).Contains(p)) return RankingPreviousLevelAction;
                if (RankingLevelNextBounds(panel).Contains(p)) return RankingNextLevelAction;
                if ((levelRankingState == RankingState.Error || levelRankingState == RankingState.Unavailable) &&
                    RankingLevelRetryBounds(panel).Contains(p)) return RankingRetryAction;
                if (PromptLevelRankingNickname && RankingLevelOwnBounds(panel).Contains(p)) return RankingGeneralTabAction;
                return 0;
            }
            if (rankingState == RankingState.NeedNickname && primary.Contains(p)) return RankingNicknameSaveAction;
            if ((rankingState == RankingState.Error || rankingState == RankingState.Unavailable) && primary.Contains(p)) return RankingRetryAction;
            return 0;
        }

        private void DispatchRankingAction(int action)
        {
            if (action == RankingBackAction) { rankingActive = false; hubActive = true; rankingLoadToken++; levelRankingLoadToken++; }
            else if (rankingState == RankingState.Paused) return;
            else if (action == RankingRetryAction)
            {
                if (rankingTab == RankingTab.Level) LoadLevelRanking();
                else LoadRanking();
            }
            else if (action == RankingNicknameSaveAction) SubmitRankingNickname();
            else if (action == RankingGeneralTabAction)
            {
                rankingTab = RankingTab.General;
                levelRankingLoadToken++;
            }
            else if (action == RankingLevelTabAction) OpenLevelRanking();
            else if (action == RankingPreviousLevelAction)
            {
                rankingLevelPosition = (rankingLevelPosition - 1 + StreetSimulation.CampaignOrder.Length) %
                    StreetSimulation.CampaignOrder.Length;
                LoadLevelRanking();
            }
            else if (action == RankingNextLevelAction)
            {
                rankingLevelPosition = (rankingLevelPosition + 1) % StreetSimulation.CampaignOrder.Length;
                LoadLevelRanking();
            }
        }

        private static string RankingNumber(long value) => value.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));

        private void DrawRankingScreen()
        {
            DrawIntroScreen(hubBackdrop, new Color(.42f, .42f, .42f, 1f), ScaleMode.ScaleAndCrop);
            DrawIntroScreen(Texture2D.whiteTexture, new Color(.025f, .018f, .012f, .72f), ScaleMode.StretchToFill);
            float height = logicalCanvasHeight;
            // Screens with a main button keep room for it above "VOLVER AL BARRIO" instead of overlapping the frame.
            bool mainButton = rankingTab == RankingTab.General &&
                (rankingState == RankingState.NeedNickname || rankingState == RankingState.Unavailable || rankingState == RankingState.Error);
            Rect panel = RankingBoardBounds(height);
            if (mainButton) panel.height -= 64f;
            DrawRankingHeader(panel);
            if (rankingState != RankingState.Paused) DrawRankingTabs(panel);

            if (rankingTab == RankingTab.Level)
            {
                DrawLevelRanking(panel);
            }
            else
            {
                switch (rankingState)
                {
                    case RankingState.Ready: DrawRankingBoard(panel); break;
                    case RankingState.NeedNickname: DrawRankingNicknameForm(panel, height); break;
                    case RankingState.Loading: case RankingState.Idle:
                        RankingOutlined(new Rect(panel.x + 20, panel.y + 190, panel.width - 40, 40), "CARGANDO POSICIONES…", 24, Color.white, MarketInk); break;
                    default: DrawRankingUnavailable(panel, height); break;
                }
            }
            DrawStandardButton(RankingBackBounds(height), RankingBackAction, "VOLVER AL BARRIO");
        }

        private void DrawRankingTabs(Rect panel)
        {
            DrawRankingTab(RankingTabBounds(panel, false), "GENERAL", rankingTab == RankingTab.General,
                RankingGeneralTabAction);
            DrawRankingTab(RankingTabBounds(panel, true), "POR NIVEL", rankingTab == RankingTab.Level,
                RankingLevelTabAction);
        }

        private void DrawRankingTab(Rect bounds, string label, bool selected, int action)
        {
            // Orange for the selected tab and dark plank for the other, as in the chapa design (2026-12-15).
            RankingPill(bounds, selected ? new Color(.97f, .62f, .11f) : Srgb(.43f, .24f, .12f, .95f));
            RankingOutlined(new Rect(bounds.x + 6, bounds.y, bounds.width - 12, bounds.height), label,
                17, selected ? Color.white : new Color(.98f, .88f, .70f), ChapaGoldOutline);
            if (GUI.Button(LayoutRect(bounds), GUIContent.none, invisible)) NativeAction(action);
        }

        private bool PromptLevelRankingNickname => levelRankingState == RankingState.Ready &&
            levelRankingSnapshot?.me == null && FirebasePlayerSession.Instance?.LeaderboardNickname == null;

        private void DrawLevelRanking(Rect panel)
        {
            int levelId = CurrentRankingLevel;
            bool towerDefense = StreetSimulation.IsTowerDefenseLevel(levelId);
            int localCustomers = 0, localMilliseconds = 0;
            if (game != null)
            {
                if (towerDefense)
                {
                    if (!game.TryGetTowerDefenseRankingBest(levelId, out localCustomers, out localMilliseconds))
                        localCustomers = localMilliseconds = 0;
                }
                else
                    localMilliseconds = game.LevelRankingBestMilliseconds(levelId);
            }
            Rect previous = RankingLevelPreviousBounds(panel), next = RankingLevelNextBounds(panel);
            DrawRankingLevelArrow(previous, "‹", RankingPreviousLevelAction);
            DrawRankingLevelArrow(next, "›", RankingNextLevelAction);
            string club = StreetSimulation.LevelDisplayNames[levelId].Split('/')[0].Trim().ToUpperInvariant();
            club = CampaignLevelCaption(levelId) + " · " + club;
            // Chapa style (2026-12-15): the level name sits on a dark plank between two light-plank arrows.
            Rect header = RankingLevelHeaderBounds(panel);
            DrawChapaPlank(header, ChapaDarkPlankFace, false);
            RankingOutlined(new Rect(header.x + 8f, header.y, header.width - 16f, header.height - 5f), club, 18,
                RankingGold, ChapaGoldOutline);

            if (levelRankingState == RankingState.Loading || levelRankingState == RankingState.Idle)
            {
                RankingOutlined(new Rect(panel.x + 22f, panel.y + 214f, panel.width - 44f, 40f),
                    "CARGANDO MARCAS…", 22, Color.white, MarketInk);
                return;
            }
            if (levelRankingState == RankingState.Unavailable || levelRankingState == RankingState.Error)
            {
                bool failed = levelRankingState == RankingState.Error;
                RankingOutlined(new Rect(panel.x + 22f, panel.y + 204f, panel.width - 44f, 50f),
                    failed ? "NO PUDIMOS CARGAR LAS MARCAS" : "RANKING SIN CONEXIÓN",
                    21, Color.white, MarketInk);
                MarketText(new Rect(panel.x + 30f, panel.y + 258f, panel.width - 60f, 42f),
                    failed ? "Revisá tu conexión y probá de nuevo." : "Necesitás conexión y tu sesión de Google.",
                    15, new Color(.95f, .87f, .72f));
                if (localMilliseconds > 0)
                {
                    string mark = towerDefense ? RankingNumber(localCustomers) + " CLIENTES · " +
                        StreetLevelRanking.FormatMilliseconds(localMilliseconds) : StreetLevelRanking.FormatMilliseconds(localMilliseconds);
                    MarketText(new Rect(panel.x + 28f, panel.y + 320f, panel.width - 56f, 30f),
                        "TU MARCA LOCAL · " + mark, 17, RankingMine);
                }
                DrawRankingTab(RankingLevelRetryBounds(panel), "REINTENTAR", true, RankingRetryAction);
                return;
            }

            Rect ownRow = RankingLevelOwnBounds(panel);
            float listTop = panel.y + 202f;
            LevelLeaderboardSnapshot snapshot = levelRankingSnapshot;
            int count = Mathf.Min(snapshot?.top.Count ?? 0, LeaderboardSnapshot.TopSize);
            DrawRankingLevelColumnHeaders(panel, 0, towerDefense);
            if (count > RankingLevelRowsPerColumn(panel))
                DrawRankingLevelColumnHeaders(panel, 1, towerDefense);
            if (count == 0)
                MarketText(new Rect(panel.x + 18f, listTop + 16f, panel.width - 36f, 40f),
                    towerDefense ? "SIN MARCAS · TERMINÁ UNA PARTIDA PARA REGISTRAR LA TUYA"
                        : "SIN MARCAS · GANÁ PARA REGISTRAR LA TUYA", 15, new Color(.95f, .87f, .72f));
            for (int i = 0; i < count; i++)
            {
                LevelLeaderboardEntry entry = snapshot.top[i];
                DrawLevelRankingRow(RankingLevelRowBounds(panel, i), i + 1, entry, entry.uid == snapshot.me?.uid, towerDefense);
            }

            LevelLeaderboardEntry mine = snapshot?.me;
            string noRecord = towerDefense ? "TODAVÍA SIN MARCA EN ESTA CANCHA" : "TODAVÍA SIN RÉCORD EN ESTA CANCHA";
            bool localIsBetter = localMilliseconds > 0 && (mine == null || (towerDefense
                ? StreetLevelRanking.IsBetterTowerDefenseMark(localCustomers, localMilliseconds, mine.customers, mine.milliseconds)
                : localMilliseconds < mine.milliseconds));
            if (PromptLevelRankingNickname)
                DrawRankingTab(ownRow, localMilliseconds > 0
                    ? LevelRankingMarkText(towerDefense, localCustomers, localMilliseconds) + " · ELEGÍ UN APODO PARA PUBLICAR"
                    : "ELEGÍ UN APODO PARA PUBLICAR TU MARCA", true, RankingGeneralTabAction);
            else if (localIsBetter)
            {
                var local = new LevelLeaderboardEntry
                    { nickname = "TU MARCA LOCAL", customers = localCustomers, milliseconds = localMilliseconds };
                DrawLevelRankingRow(ownRow, 0, local, true, towerDefense);
                MarketText(new Rect(panel.x + 18f, ownRow.y - 23f, panel.width - 36f, 20f),
                    "PENDIENTE DE PUBLICAR", 13, new Color(.95f, .87f, .72f));
            }
            else if (mine != null)
                DrawLevelRankingRow(ownRow, snapshot.myRank, mine, true, towerDefense);
            else
            {
                DrawChapaBrass(ownRow);
                MarketText(new Rect(ownRow.x + 24f, ownRow.y, ownRow.width - 48f, ownRow.height - 6f), noRecord, 16, ChapaBrassInk);
            }
        }

        private void DrawRankingLevelArrow(Rect bounds, string glyph, int action)
        {
            DrawChapaPlank(bounds, ChapaPlankFace, false);
            RankingOutlined(new Rect(bounds.x, bounds.y - 2f, bounds.width, bounds.height - 3f), glyph, 34, Color.white, ChapaGoldOutline);
            if (GUI.Button(LayoutRect(bounds), GUIContent.none, invisible)) NativeAction(action);
        }

        private static string LevelRankingMarkText(bool towerDefense, long customers, long milliseconds)
        {
            string time = StreetLevelRanking.FormatMilliseconds(milliseconds);
            return towerDefense ? RankingNumber(customers) + " · " + time : time;
        }

        private static (Rect place, Rect name, Rect metric) RankingLevelRowColumns(Rect row, bool towerDefense, int placeDigits)
        {
            bool compact = row.width < 300f;
            float placeWidth = compact ? 28f : Mathf.Max(47f, placeDigits * 11f);
            Rect place = new Rect(row.x + 4f, row.y, placeWidth, row.height);
            float timeWidth = towerDefense ? (compact ? 110f : 148f) : (compact ? 78f : 108f);
            Rect metric = new Rect(row.xMax - timeWidth - 8f, row.y, timeWidth, row.height);
            Rect name = new Rect(place.xMax + 3f, row.y, metric.x - place.xMax - 8f, row.height);
            return (place, name, metric);
        }

        private void DrawRankingLevelColumnHeaders(Rect panel, int index, bool towerDefense)
        {
            Rect header = RankingLevelColumnHeaderBounds(panel, index);
            header.width -= 10f; // same right inset as the plank rows' times
            var columns = RankingLevelRowColumns(header, towerDefense, 1);
            Color ink = new Color(.98f, .90f, .74f);
            int size = header.width < 300f ? 13 : 15;
            RankingOutlined(columns.name, "NOMBRE", size, ink, ChapaGoldOutline, TextAnchor.MiddleLeft);
            RankingOutlined(columns.metric, towerDefense ? "CLIENTES · TIEMPO" : "TIEMPO", size, ink, ChapaGoldOutline, TextAnchor.MiddleRight);
        }

        private void DrawLevelRankingRow(Rect row, long rank, LevelLeaderboardEntry entry, bool mine, bool towerDefense)
        {
            // Same planks as the general table (2026-12-15): podium on light planks with a metal coin, the rest on dark
            // planks, and the player's own mark on the brass bar.
            bool top3 = !mine && rank >= 1 && rank <= 3;
            bool rivets = top3 && row.height >= 44f;
            if (mine) DrawChapaBrass(row);
            else DrawChapaPlank(row, top3 ? ChapaPlankFace : ChapaDarkPlankFace, rivets);
            int font = row.width < 300f ? 13 : 17;
            string place = rank > 0 ? (mine ? "#" : "") + rank : "—";
            string name = string.IsNullOrEmpty(entry.nickname) ? "HINCHA" : entry.nickname;
            // The brass bar has a screw at each end: its text starts and ends clear of them.
            Rect face = mine ? new Rect(row.x + 14f, row.y, row.width - 32f, row.height - 6f)
                : new Rect(row.x, row.y, row.width - (rivets ? 22f : 10f), row.height - 7f); // clear of the iron rim and rivets
            var columns = RankingLevelRowColumns(face, towerDefense, place.Length);
            string mark = LevelRankingMarkText(towerDefense, entry.customers, entry.milliseconds);
            if (top3)
            {
                float coin = Mathf.Min(columns.place.width - 4f, face.height - 6f);
                DrawChapaPlaceCoin(new Rect(columns.place.center.x - coin * .5f, face.y + (face.height - coin) * .5f + 1f, coin, coin), (int)rank);
            }
            else if (mine) MarketText(columns.place, place, font, ChapaBrassInk);
            else RankingOutlined(columns.place, place, font + 2, rank > 0 ? RankingGold : new Color(.85f, .76f, .62f), ChapaGoldOutline);
            if (mine)
            {
                MarketText(columns.name, name, font, ChapaBrassInk, TextAnchor.MiddleLeft);
                MarketText(columns.metric, mark, font, ChapaBrassInk, TextAnchor.MiddleRight);
            }
            else
            {
                RankingOutlined(columns.name, name, font, Color.white, ChapaGoldOutline, TextAnchor.MiddleLeft);
                RankingOutlined(columns.metric, mark, font, RankingGold, ChapaGoldOutline, TextAnchor.MiddleRight);
            }
        }

        // Title in outlined gold between two stars, and the "Puntos de Liga" chip underneath.
        private void DrawRankingHeader(Rect panel)
        {
            float star = 30f;
            DrawRankingStar(new Rect(panel.x + 22, panel.y + 22, star, star));
            DrawRankingStar(new Rect(panel.xMax - 22 - star, panel.y + 22, star, star));
            string title = rankingTab == RankingTab.Level ? "RANKING POR NIVEL" : "RANKING GENERAL";
            RankingOutlined(new Rect(panel.x + 58, panel.y + 14, panel.width - 116, 46), title, 32, RankingGold, new Color(.16f, .06f, .01f), TextAnchor.MiddleCenter, 1.3f);
            Rect chip = new Rect(panel.center.x - 150, panel.y + 62, 300, 24);
            RankingPill(chip, new Color(0f, 0f, 0f, .42f));
            string caption = rankingTab == RankingTab.Level ? "TOP 10 · RÉCORD PERSONAL" : "PUNTOS DE LIGA · TODOS LOS TIEMPOS";
            MarketText(new Rect(chip.x + 10, chip.y, chip.width - 20, chip.height), caption, 14, new Color(.98f, .90f, .74f));
        }

        // 2026-12-15 (a pedido, opción 2 «Chapa de madera»): the 1st place takes the chapa (medallion in the porthole, place and
        // points over the planks, apodo on the plate); 2nd to 10th are riveted planks (darker from the 4th), the player's own
        // row is a brass bar fixed at the foot. Short screens show fewer rows instead of shrinking them below 36 units.
        private void DrawRankingBoard(Rect panel)
        {
            LeaderboardSnapshot snapshot = rankingSnapshot;
            const float ownRowHeight = 62f;
            float ownRowTop = panel.yMax - 14 - ownRowHeight;
            float top = panel.y + 134, bottom = ownRowTop - 36f;
            Rect chapa = ChapaFit(new Rect(panel.x + 14, top, panel.width - 28, Mathf.Clamp((bottom - top) * .30f, 120f, 220f)));
            LeaderboardEntryView leader = LeaderboardEntryView.From(snapshot.top.Count > 0 ? snapshot.top[0] : null);
            DrawChapaCard(chapa, leader, RankingGold, leader.empty ? "LIBRE" : leader.nickname,
                leader.empty ? null : RankingNumber(leader.points), leader.empty ? null : "1º");

            float rowsTop = chapa.yMax + 10;
            const int listed = LeaderboardSnapshot.TopSize - 1;
            float pitch = Mathf.Clamp((bottom - rowsTop) / listed, 36f, 70f);
            int fit = Mathf.Clamp(Mathf.FloorToInt((bottom - rowsTop + 6f) / pitch), 0, listed);
            for (int i = 0; i < fit; i++)
            {
                int index = 1 + i;
                Rect row = new Rect(panel.x + 14, rowsTop + i * pitch, panel.width - 28, pitch - 6f);
                LeaderboardEntry entry = index < snapshot.top.Count ? snapshot.top[index] : null;
                // Unused places stay visible as "puesto libre" so the table reads as a table, never as made-up players.
                DrawRankingRow(row, index + 1, LeaderboardEntryView.From(entry), entry != null && entry.uid == snapshot.me?.uid);
            }
            if (snapshot.me != null)
            {
                string gap = RankingGapText(snapshot);
                float gapWidth = Mathf.Min(panel.width - 40, 22f + gap.Length * 9.2f);
                Rect chip = new Rect(panel.center.x - gapWidth * .5f, ownRowTop - 32, gapWidth, 26);
                RankingPill(chip, new Color(0f, 0f, 0f, .55f));
                MarketText(new Rect(chip.x + 10, chip.y, chip.width - 20, chip.height), gap, 15, new Color(.52f, 1f, .47f));
                DrawRankingRow(new Rect(panel.x + 8, ownRowTop, panel.width - 16, ownRowHeight), snapshot.myRank, LeaderboardEntryView.From(snapshot.me), true);
            }
        }

        private static string RankingGapText(LeaderboardSnapshot snapshot)
        {
            if (snapshot.me == null) return "";
            if (snapshot.myRank == 1) return "SOS EL Nº 1 DE LA HINCHADA";
            if (snapshot.myRank > 1 && snapshot.myRank <= snapshot.top.Count)
            {
                long missing = snapshot.top[(int)snapshot.myRank - 2].points - snapshot.me.points + 1;
                return "TE FALTAN " + RankingNumber(System.Math.Max(1, missing)) + " PUNTOS PARA EL PUESTO " + (snapshot.myRank - 1);
            }
            if (snapshot.top.Count >= LeaderboardSnapshot.TopSize)
            {
                long missing = snapshot.top[snapshot.top.Count - 1].points - snapshot.me.points + 1;
                return "TE FALTAN " + RankingNumber(System.Math.Max(1, missing)) + " PUNTOS PARA ENTRAR AL TOP " + LeaderboardSnapshot.TopSize;
            }
            return "GANÁ CANCHAS PARA SUBIR EN LA TABLA";
        }

        private void DrawRankingRow(Rect row, long rank, LeaderboardEntryView entry, bool mine)
        {
            bool top3 = !entry.empty && rank >= 1 && rank <= 3;
            if (mine) DrawChapaBrass(row);
            else DrawChapaPlank(row, top3 ? ChapaPlankFace : ChapaDarkPlankFace, top3 && row.height >= 44f);
            if (entry.empty && !mine) RankingPill(new Rect(row.x + 4, row.y + 4, row.width - 8, row.height - 11), new Color(0f, 0f, 0f, .35f), 9f);
            string place = rank > 0 ? (mine ? "#" : "") + rank : "—";
            // Positions into the thousands (a long way down the table) get a wider block so they never touch the avatar.
            float faceHeight = row.height - 7f;
            float block = place.Length > 4 ? 96f : place.Length > 3 ? 80f : 58f;
            Color ink = mine ? ChapaBrassInk : Color.white;
            if (top3 && !mine)
            {
                float coin = Mathf.Min(38f, faceHeight - 8f);
                DrawChapaPlaceCoin(new Rect(row.x + 14, row.y + (faceHeight - coin) * .5f + 1f, coin, coin), (int)rank);
            }
            else if (mine) MarketText(new Rect(row.x + 14, row.y, block - 14, faceHeight), place, faceHeight > 50 ? 26 : 22, ChapaBrassInk);
            else RankingOutlined(new Rect(row.x + 10, row.y, block - 14, faceHeight), place, faceHeight > 50 ? 28 : 22,
                entry.empty ? new Color(.85f, .76f, .62f) : RankingGold, ChapaGoldOutline, TextAnchor.MiddleCenter, 1.2f);

            float avatar = Mathf.Min(42f, faceHeight - 8f);
            Rect medallion = new Rect(row.x + block + 8, row.y + (faceHeight - avatar) * .5f + 1, avatar, avatar);
            Color ring = mine ? new Color(.30f, .78f, .22f) : entry.empty ? new Color(.52f, .42f, .30f) : top3 ? RankingMetal((int)rank - 1) : new Color(.94f, .88f, .74f);
            DrawRankingMedallion(medallion, ring, entry, false);

            float nameX = medallion.xMax + 10, nameWidth = row.xMax - nameX - 118;
            if (entry.empty)
            {
                MarketText(new Rect(nameX, row.y, nameWidth, faceHeight), "PUESTO LIBRE", 17, new Color(.86f, .76f, .62f), TextAnchor.MiddleLeft);
                return;
            }
            bool twoLines = faceHeight >= 40f;
            Rect nameRect = twoLines ? new Rect(nameX, row.y + 2, nameWidth, faceHeight * .60f) : new Rect(nameX, row.y, nameWidth, faceHeight);
            int nameSize = faceHeight > 50 ? 22 : 19;
            if (mine) MarketText(nameRect, "VOS · " + entry.nickname, nameSize, ChapaBrassInk, TextAnchor.MiddleLeft);
            else RankingOutlined(nameRect, entry.nickname, nameSize, Color.white, ChapaGoldOutline, TextAnchor.MiddleLeft);
            if (twoLines)
                MarketText(new Rect(nameX, row.y + faceHeight * .60f, nameWidth, faceHeight * .34f),
                    entry.wonLevels + " / " + StreetLeague.MaxWonLevels + " CANCHAS", 12, mine ? ChapaBrassInk : new Color(.98f, .88f, .70f), TextAnchor.MiddleLeft);
            // The brass bar has a screw at each end: keep the points clear of it.
            float right = row.xMax - (mine ? 34 : 16), star = Mathf.Min(22f, faceHeight * .45f);
            string points = RankingNumber(entry.points);
            if (mine) MarketText(new Rect(right - 100, row.y, 100, faceHeight), points, 22, ChapaBrassInk, TextAnchor.MiddleRight);
            else RankingOutlined(new Rect(right - 100, row.y, 100, faceHeight), points, 21, RankingGold, ChapaGoldOutline, TextAnchor.MiddleRight);
            DrawRankingStar(new Rect(right - 100 - star, row.y + (faceHeight - star) * .5f, star, star));
        }

        private void DrawRankingNicknameForm(Rect panel, float height)
        {
            RankingOutlined(new Rect(panel.x + 24, panel.y + 134, panel.width - 48, 40), "ELEGÍ TU APODO", 30, Color.white, MarketInk);
            MarketText(new Rect(panel.x + 28, panel.y + 174, panel.width - 56, 48),
                "Es lo único que ven los otros hinchas. Nunca publicamos tu nombre ni tu mail de Google.", 15, new Color(.95f, .87f, .72f));
            Rect field = new Rect(panel.x + 56, panel.y + 232, panel.width - 112, 56);
            FillRect(new Rect(field.x - 3, field.y - 3, field.width + 6, field.height + 6), RankingGold);
            FillRect(field, RankingRowFace);
            if (rankingFieldStyle == null)
            {
                // A bare style: the skin's text field paints its own grey box over the wood-and-cream field drawn above.
                rankingFieldStyle = new GUIStyle { alignment = TextAnchor.MiddleCenter, fontSize = 26, clipping = TextClipping.Clip };
                rankingFieldStyle.normal.textColor = rankingFieldStyle.focused.textColor = rankingFieldStyle.hover.textColor = rankingFieldStyle.active.textColor = MarketInk;
                if (menuTitle != null) rankingFieldStyle.font = menuTitle.font;
            }
            rankingNicknameInput = GUI.TextField(field, rankingNicknameInput ?? "", StreetLeague.NicknameMaxLength, rankingFieldStyle);
            MarketText(new Rect(panel.x + 28, field.yMax + 14, panel.width - 56, 26),
                string.IsNullOrEmpty(rankingNicknameError) ? "3 a 16 letras, números, espacio, punto o guion." : rankingNicknameError, 15,
                string.IsNullOrEmpty(rankingNicknameError) ? new Color(.95f, .87f, .72f) : new Color(1f, .55f, .45f));
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            MarketText(new Rect(panel.x + 28, field.yMax + 60, panel.width - 56, 28),
                "TUS PUNTOS: ★ " + RankingNumber(StreetLeague.Points(stats)) + " · " + StreetLeague.WonLevels(stats) + " / " + StreetLeague.MaxWonLevels + " CANCHAS", 17, RankingGold);
            DrawStandardButton(RankingPrimaryBounds(height), RankingNicknameSaveAction, "ENTRAR AL RANKING", true, null, null, null, buttonOrange);
        }

        // Paused, offline or failed: the player's own chapa and progress (2026-12-15, opción 2 «Chapa de madera»).
        private void DrawRankingUnavailable(Rect panel, float height)
        {
            bool paused = rankingState == RankingState.Paused;
            bool failed = rankingState == RankingState.Error;
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            float top = panel.y + (paused ? 100f : 134f);
            float room = panel.yMax - 14f - top;
            // Paused (the usual case): three brass bars of personal progress; offline/failed keep one and the retry objective.
            int bars = paused ? 3 : 1;
            float reserved = 102f + bars * 60f - 10f + (paused ? 0f : 46f);
            Rect chapa = ChapaFit(new Rect(panel.x + 14, top, panel.width - 28, Mathf.Clamp(room - reserved, 110f, 236f)));
            chapa.y += Mathf.Max(0f, room - reserved - chapa.height) * .4f;
            FirebasePlayerSession session = FirebasePlayerSession.Instance;
            string nickname = session != null ? session.LeaderboardNickname : profilePreviewNickname;
            var own = new LeaderboardEntryView { uid = session?.AccountUid ?? "local", nickname = nickname ?? "?" };
            DrawChapaCard(chapa, own, RankingGold, nickname ?? "HINCHA", RankingNumber(StreetLeague.Points(stats)) + " PUNTOS DE LIGA");

            float y = chapa.yMax + 10f;
            string title = paused ? "RANKING PAUSADO" : failed ? "NO PUDIMOS CARGAR EL RANKING" : "RANKING SIN CONEXIÓN";
            RankingOutlined(new Rect(panel.x + 22, y, panel.width - 44, 36), title, 26, Color.white, MarketInk);
            MarketText(new Rect(panel.x + 28, y + 38, panel.width - 56, 48),
                paused
                    ? "El ranking público está pausado mientras protegemos las marcas. Tu progreso personal sigue disponible."
                    : failed ? "Revisá tu conexión y probá de nuevo." : "Necesitás conexión y tu sesión de Google para ver las posiciones.",
                16, new Color(.95f, .87f, .72f));
            string[] captions = { "CANCHAS GANADAS", "PARTIDAS GANADAS", "INSIGNIAS" };
            string[] values = { StreetLeague.WonLevels(stats) + "/" + StreetLeague.MaxWonLevels,
                RankingNumber(stats != null ? stats.wins : 0), EarnedBadgeCount() + "/" + TotalBadgeCount };
            for (int i = 0; i < bars; i++)
                DrawChapaBrassRow(new Rect(panel.x + 14, y + 92 + i * 60f, panel.width - 28, 50), captions[i], values[i]);
            if (!paused)
            {
                MarketText(new Rect(panel.x + 26, y + 148, panel.width - 52, 40), RankingObjectiveText(out int _), 16, new Color(.52f, 1f, .47f));
                DrawStandardButton(RankingPrimaryBounds(height), RankingRetryAction, "REINTENTAR", true, null, null, null, buttonOrange);
            }
        }
    }
}
