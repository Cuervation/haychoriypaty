using System.Globalization;
using HayChoriYPaty.Cloud;
using UnityEngine;

namespace HayChoriYPaty
{
    // Perfil del hincha (2026-11-26, a pedido; referencia: la tarjeta de jugador y la ficha de perfil de un juego móvil,
    // llevadas a la estética del juego). En el barrio, una tarjeta arriba con el medallón, el apodo y los Puntos de Liga;
    // al tocarla se abre la ficha: apodo editable (el mismo del Ranking), estadísticas, el mail de la cuenta de Google y
    // CERRAR SESIÓN con confirmación. No cambia datos ni reglas: el apodo se guarda con el mismo camino que el Ranking.
    public sealed partial class StreetView
    {
        private const int HubProfileAction = 240, ProfileBackAction = 241, ProfileEditAction = 242, ProfileSaveAction = 243,
            ProfileCancelEditAction = 244, ProfileSignOutAction = 245, ProfileConfirmSignOutAction = 246,
            ProfileCancelSignOutAction = 247, ProfileSignInAction = 248;
        // 2026-12-15 (a pedido): the stat numbers use a more orange gold and a thicker outline, because RankingGold on the cream tiles is 1.05-1.28:1.
        private static readonly Color ProfileNumberFill = new Color(.95f, .62f, .05f), ProfileNumberOutline = new Color(.20f, .08f, .01f);
        private static readonly Color ProfileRed = new Color(.86f, .20f, .14f), ProfileGreen = new Color(.36f, .74f, .20f);
        private bool profileActive, profileEditing, profileSaving, profileConfirmSignOut;
        private string profileNicknameInput = "", profileNicknameError;
        private TouchScreenKeyboard profileKeyboard;
        private GUIStyle profileFieldStyle;

        // Editor captures without a Firebase session read these instead (never set in the game, where the session always exists).
        private string profilePreviewNickname, profilePreviewEmail;
        private bool profilePreviewSignedIn;

        private static FirebasePlayerSession ProfileSession => FirebasePlayerSession.Instance;
        private string ProfileNickname => ProfileSession != null ? ProfileSession.LeaderboardNickname : profilePreviewNickname;
        private bool ProfileSignedIn => ProfileSession != null ? ProfileSession.ProfileSignedIn : profilePreviewSignedIn;
        private string ProfileEmail => ProfileSession != null ? ProfileSession.AccountEmail : profilePreviewEmail;
        private static string ProfileNumber(long value) => value.ToString("N0", CultureInfo.GetCultureInfo("es-AR"));

        // ---- Hub card ----
        // Canvas-logical bounds (y in logicalCanvasHeight units), at the top left.
        private Rect HubProfileCardBounds()
        {
            Rect card = new Rect(10f, 8f, 300f, 54f);
            // Never cover the button column on the right.
            Rect top = HubTopMusicButtonLayoutBounds(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            top.y *= layoutVerticalScale; top.height *= layoutVerticalScale;
            if (top.width > 0f && top.yMin < card.yMax + 2f && top.yMax > card.yMin - 2f && top.xMin < card.xMax + 8f && top.xMax > card.x)
                card.width = Mathf.Max(210f, top.xMin - 8f - card.x);
            return card;
        }

        private LeaderboardEntryView ProfileEntry() => new LeaderboardEntryView {
            uid = ProfileSession?.AccountUid ?? "local", nickname = ProfileNickname ?? "?" };

        private void DrawHubProfileCard()
        {
            float previousScale = layoutVerticalScale;
            Rect card = HubProfileCardBounds();
            layoutVerticalScale = 1f;
            try
            {
                DrawRankingRowBase(card, RankingRowKind.Normal, 0f);
                DrawRankingMedallion(new Rect(card.x + 7, card.y + 5, 42, 42), RankingGold, ProfileEntry(), false);
                string name = ProfileNickname ?? (ProfileSignedIn && FirebasePlayerSession.PublicRankingsEnabled ? "ELEGÍ TU APODO" : "MI PERFIL");
                RankingOutlined(new Rect(card.x + 58, card.y + 3, card.width - 68, 28), name, 22, Color.white, MarketInk, TextAnchor.MiddleLeft);
                StreetPlayerStatistics stats = game?.PlayerStatistics;
                DrawRankingStar(new Rect(card.x + 58, card.y + 30, 16, 16));
                MarketText(new Rect(card.x + 78, card.y + 29, card.width - 90, 18),
                    ProfileNumber(StreetLeague.Points(stats)) + " PUNTOS · " + StreetLeague.WonLevels(stats) + "/" + StreetLeague.MaxWonLevels + " CANCHAS",
                    13, MarketInk, TextAnchor.MiddleLeft);
                if (GUI.Button(card, "", invisible)) NativeAction(HubProfileAction);
            }
            finally { layoutVerticalScale = previousScale; }
        }

        // ---- Profile screen layout (canvas-logical, drawn with layoutVerticalScale = 1) ----
        private static Rect ProfilePanelBounds(float height) => new Rect(12, 16, W - 24, height - 16 - 92);
        // The card shrinks on short screens (an unfolded foldable's near-square canvas is ~670 px tall) and everything inside scales with it
        // (k = card height / 170), so the six tiles and the Google account still fit (2026-11-26 resolution review).
        private static float ProfileCardHeight(float height) => Mathf.Clamp(170f - (780f - height) * .5f, 124f, 170f);
        private static Rect ProfileCardBounds(float height) { Rect p = ProfilePanelBounds(height); return new Rect(p.x + 14, p.y + 70, p.width - 28, ProfileCardHeight(height)); }
        private static float ProfileCardScale(float height) => ProfileCardHeight(height) / 170f;
        private static Rect ProfileNameBounds(float height) { Rect c = ProfileCardBounds(height); float k = ProfileCardScale(height); return new Rect(c.x + 150 * k, c.y + 30 * k, c.width - 166 * k, 54 * k); }
        private static Rect ProfileEditBounds(float height) { Rect c = ProfileCardBounds(height); float k = ProfileCardScale(height); return new Rect(c.xMax - 138, c.y + 100 * k, 120, 40 * k); }
        private static Rect ProfileSaveBounds(float height) { Rect c = ProfileCardBounds(height); float k = ProfileCardScale(height); return new Rect(c.x + 150 * k, c.y + 100 * k, 150, 42 * k); }
        private static Rect ProfileCancelEditBounds(float height) { Rect c = ProfileCardBounds(height); float k = ProfileCardScale(height); return new Rect(c.x + 150 * k + 160, c.y + 100 * k, 150, 42 * k); }
        // The tiles take the room left between the card and the Google account (2026-11-26 resolution review): shorter on 3:4 tablets, where
        // they used to run under the mail row. The "next objective" row was removed on 2026-12-15 (a pedido).
        private static float ProfileTileRoom(float height)
        {
            Rect c = ProfileCardBounds(height), email = ProfileEmailBounds(height);
            return (email.y - 34f) - (c.yMax + 34f);
        }
        // 2026-12-15 (a pedido, opción A): where the room allows, CANCHAS GANADAS is one wide hero tile (1,3 units tall) above a row of
        // three (jugadas, ganadas, insignias) and a row of two (vendidos, clientes). Short screens keep the former 3 x 2 grid.
        private const float ProfileHeroUnits = 1.3f, ProfileMinUnit = 60f;
        private const int ProfileHeroIndex = 2;
        private static bool ProfileUsesHero(float height) => (ProfileTileRoom(height) - 24f) / (2f + ProfileHeroUnits) >= ProfileMinUnit;
        private static float ProfileTileHeight(float height)
        {
            float room = ProfileTileRoom(height);
            return ProfileUsesHero(height) ? Mathf.Min(124f, (room - 24f) / (2f + ProfileHeroUnits)) : Mathf.Clamp((room - 12f) * .5f, 60f, 100f);
        }
        private static Rect ProfileTileBounds(float height, int index)
        {
            Rect c = ProfileCardBounds(height);
            float tile = ProfileTileHeight(height), top = c.yMax + 34f;
            if (ProfileUsesHero(height)) top += Mathf.Max(0f, ProfileTileRoom(height) - (tile * (2f + ProfileHeroUnits) + 24f)) * .5f; // centred in the room
            if (!ProfileUsesHero(height))
            {
                float third = (c.width - 20f) / 3f;
                return new Rect(c.x + (index % 3) * (third + 10f), top + (index / 3) * (tile + 12f), third, tile);
            }
            float hero = tile * ProfileHeroUnits;
            if (index == ProfileHeroIndex) return new Rect(c.x, top, c.width, hero);
            if (index == 4 || index == 5)
            {
                float half = (c.width - 10f) * .5f;
                return new Rect(c.x + (index - 4) * (half + 10f), top + hero + tile + 24f, half, tile);
            }
            float width = (c.width - 20f) / 3f, column = index == 3 ? 2 : index;
            return new Rect(c.x + column * (width + 10f), top + hero + 12f, width, tile);
        }
        // The Google account sits at the foot of the panel, below the stats.
        private static Rect ProfileSignOutBounds(float height) { Rect p = ProfilePanelBounds(height); return new Rect(W * .5f - 150f, p.yMax - 24f - 56f, 300f, 56f); }
        private static Rect ProfileEmailBounds(float height) { Rect s = ProfileSignOutBounds(height); Rect c = ProfileCardBounds(height); return new Rect(c.x, s.y - 16f - 50f, c.width, 50f); }
        private static Rect ProfileConfirmPanelBounds(float height) => new Rect(36, height * .5f - 130f, W - 72, 250);
        private static Rect ProfileConfirmYesBounds(float height) { Rect p = ProfileConfirmPanelBounds(height); return new Rect(p.x + 22, p.yMax - 80, (p.width - 56) * .5f, 56); }
        private static Rect ProfileConfirmNoBounds(float height) { Rect y = ProfileConfirmYesBounds(height); return new Rect(y.xMax + 12, y.y, y.width, y.height); }

        private void OpenProfile()
        {
            hubActive = false; profileActive = true;
            profileEditing = profileSaving = profileConfirmSignOut = false;
            profileNicknameError = null; profileKeyboard = null;
        }

        private void CloseProfile()
        {
            profileActive = false; profileEditing = false; profileConfirmSignOut = false;
            if (profileKeyboard != null) { profileKeyboard.active = false; profileKeyboard = null; }
        }

        private void DrawProfileScreen()
        {
            DrawIntroScreen(hubBackdrop, new Color(.42f, .42f, .42f, 1f), ScaleMode.ScaleAndCrop);
            DrawIntroScreen(Texture2D.whiteTexture, new Color(.025f, .018f, .012f, .72f), ScaleMode.StretchToFill);
            float height = logicalCanvasHeight;
            Rect panel = ProfilePanelBounds(height);
            DrawMarketWoodPanel(panel, new Color(.11f, .065f, .036f, .97f));
            float star = 30f;
            DrawRankingStar(new Rect(panel.x + 22, panel.y + 22, star, star));
            DrawRankingStar(new Rect(panel.xMax - 22 - star, panel.y + 22, star, star));
            RankingOutlined(new Rect(panel.x + 58, panel.y + 14, panel.width - 116, 46), "PERFIL", 32, RankingGold, new Color(.16f, .06f, .01f), TextAnchor.MiddleCenter, 1.3f);

            DrawProfileCard(height);
            DrawProfileStats(height);
            DrawProfileAccount(height);
            DrawStandardButton(BadgeBackBounds(height), ProfileBackAction, "VOLVER AL BARRIO", !profileConfirmSignOut);
            if (profileConfirmSignOut) DrawProfileSignOutConfirm(height);
        }

        // Sky card like the ranking podium: medallion with laurels, the apodo (tap to edit) and the Liga points.
        private void DrawProfileCard(float height)
        {
            Rect card = ProfileCardBounds(height);
            DrawRankingPodiumCard(card);
            float k = ProfileCardScale(height);
            DrawRankingMedallion(new Rect(card.x + 28 * k, card.y + 34 * k, 104 * k, 104 * k), RankingGold, ProfileEntry(), true);
            Rect name = ProfileNameBounds(height);
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            if (profileEditing)
            {
                RankingPill(new Rect(name.x - 3, name.y - 3, name.width + 6, name.height + 6), RankingGold, 12f);
                RankingPill(name, RankingRowFace, 10f);
                bool nativeKeyboard = profileKeyboard != null;
                if (nativeKeyboard || profileSaving)
                {
                    MarketText(name, string.IsNullOrEmpty(profileNicknameInput) ? "TU APODO" : profileNicknameInput, 26,
                        string.IsNullOrEmpty(profileNicknameInput) ? new Color(.55f, .45f, .35f) : MarketInk);
                }
                else if (TouchScreenKeyboard.isSupported && !Application.isEditor)
                {
                    MarketText(name, string.IsNullOrEmpty(profileNicknameInput) ? "TOCÁ PARA ESCRIBIR" : profileNicknameInput, 24, MarketInk);
                    if (GUI.Button(name, "", invisible)) OpenProfileKeyboard();
                }
                else
                {
                    if (profileFieldStyle == null)
                    {
                        profileFieldStyle = new GUIStyle { alignment = TextAnchor.MiddleCenter, fontSize = 26, clipping = TextClipping.Clip };
                        profileFieldStyle.normal.textColor = profileFieldStyle.focused.textColor = profileFieldStyle.hover.textColor = profileFieldStyle.active.textColor = MarketInk;
                        if (menuTitle != null) profileFieldStyle.font = menuTitle.font;
                    }
                    GUI.SetNextControlName("ProfileNickname");
                    profileNicknameInput = GUI.TextField(name, profileNicknameInput ?? "", StreetLeague.NicknameMaxLength, profileFieldStyle);
                    if (GUI.GetNameOfFocusedControl() != "ProfileNickname") GUI.FocusControl("ProfileNickname");
                }
                DrawProfilePillButton(ProfileSaveBounds(height), ProfileSaveAction, profileSaving ? "GUARDANDO…" : "GUARDAR", ProfileGreen, !profileSaving);
                DrawProfilePillButton(ProfileCancelEditBounds(height), ProfileCancelEditAction, "CANCELAR", new Color(.30f, .22f, .15f), !profileSaving);
            }
            else
            {
                string nickname = ProfileNickname;
                RankingOutlined(name, nickname ?? (ProfileSignedIn && FirebasePlayerSession.PublicRankingsEnabled ? "SIN APODO" : "HINCHA"), Mathf.RoundToInt(38 * k), Color.white, MarketNavy, TextAnchor.MiddleLeft, 1.2f);
                Rect chip = new Rect(name.x, card.y + 104 * k, 196, 32 * k);
                RankingPill(chip, new Color(0f, .03f, .12f, .55f));
                DrawRankingStar(new Rect(chip.x + 8, chip.y + (chip.height - 20f) * .5f, 20, 20));
                MarketText(new Rect(chip.x + 32, chip.y, chip.width - 40, chip.height), ProfileNumber(StreetLeague.Points(stats)) + " PUNTOS DE LIGA", 14, Color.white, TextAnchor.MiddleLeft);
                if (ProfileSession?.LeaderboardReady == true)
                {
                    DrawProfilePillButton(ProfileEditBounds(height), ProfileEditAction, nickname == null ? "ELEGIR" : "EDITAR", ProfileGreen, true);
                    if (GUI.Button(name, "", invisible)) NativeAction(ProfileEditAction);
                }
            }
            string note = profileNicknameError ?? (profileEditing ? "3 a 16 letras, números, espacio, punto o guion. Es el que ven en el Ranking."
                : ProfileSignedIn && !FirebasePlayerSession.PublicRankingsEnabled
                    ? "Apodos pausados. Tu progreso sigue disponible." : null);
            if (note != null)
                MarketText(new Rect(card.x, card.yMax + 4, card.width, 22), note, 13, profileNicknameError != null ? new Color(1f, .58f, .48f) : new Color(.98f, .90f, .74f));
        }

        // Six cream tiles: matches, wins, courts, badges, products sold, customers served.
        private void DrawProfileStats(float height)
        {
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            long sold = 0;
            for (int product = 0; product < StreetSalesBadges.ProductCount; product++) sold += game.GetCumulativeProductSales(product);
            string[] values = {
                ProfileNumber(stats != null ? stats.attemptsFinished : 0), ProfileNumber(stats != null ? stats.wins : 0),
                StreetLeague.WonLevels(stats) + "/" + StreetLeague.MaxWonLevels, EarnedBadgeCount() + "/" + TotalBadgeCount,
                ProfileNumber(sold), ProfileNumber(stats != null ? stats.customersAttended : 0) };
            string[] labels = { "PARTIDAS JUGADAS", "PARTIDAS GANADAS", "CANCHAS GANADAS", "INSIGNIAS", "PRODUCTOS VENDIDOS", "CLIENTES ATENDIDOS" };
            for (int i = 0; i < values.Length; i++)
            {
                Rect tile = ProfileTileBounds(height, i);
                DrawRankingRowBase(tile, RankingRowKind.Normal, 0f);
                if (i == ProfileHeroIndex && ProfileUsesHero(height))
                {
                    // The hero tile: the progress of the whole campaign, with a bar of won courts.
                    float unit = tile.height / ProfileHeroUnits, bigScale = Mathf.Clamp(unit / 100f, .7f, 1.3f);
                    RankingOutlined(new Rect(tile.x + 6, tile.y + tile.height * .06f, tile.width - 12, tile.height * .44f), values[i], Mathf.RoundToInt(52 * bigScale), ProfileNumberFill, ProfileNumberOutline, TextAnchor.MiddleCenter, 1.35f);
                    MarketText(new Rect(tile.x + 6, tile.y + tile.height * .50f, tile.width - 12, 24), labels[i], 14, MarketInk);
                    Rect track = new Rect(tile.x + tile.width * .15f, tile.yMax - tile.height * .20f, tile.width * .70f, 10f);
                    GUI.DrawTexture(LayoutRect(track), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0f, new Color(.20f, .09f, .02f, .85f), 0f, 5f);
                    float won = StreetLeague.MaxWonLevels > 0 ? Mathf.Clamp01(StreetLeague.WonLevels(stats) / (float)StreetLeague.MaxWonLevels) : 0f;
                    if (won > 0f)
                        GUI.DrawTexture(LayoutRect(new Rect(track.x + 2, track.y + 2, (track.width - 4) * won, track.height - 4)), Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0f, RankingGold, 0f, 3f);
                    continue;
                }
                float scale = Mathf.Clamp(tile.height / 100f, .7f, 1.2f);
                RankingOutlined(new Rect(tile.x + 6, tile.y + tile.height * .1f, tile.width - 12, tile.height * .46f), values[i], Mathf.RoundToInt(34 * scale), ProfileNumberFill, ProfileNumberOutline, TextAnchor.MiddleCenter, 1.35f);
                MarketText(new Rect(tile.x + 6, tile.y + tile.height * .6f, tile.width - 12, 24), labels[i], 12, MarketInk);
            }
        }

        // The Google account: its mail (only shown to its owner) and CERRAR SESIÓN, or a way to sign in.
        private void DrawProfileAccount(float height)
        {
            Rect email = ProfileEmailBounds(height);
            MarketText(new Rect(email.x, email.y - 28, email.width, 24), "TU CUENTA DE GOOGLE", 16, RankingGold);
            DrawRankingRowBase(email, RankingRowKind.Normal, 0f);
            string mail = ProfileEmail;
            string offlineStatus = ProfileSession?.OfflineProfileStatus;
            MarketText(new Rect(email.x + 14, email.y + 4, email.width - 28, offlineStatus == null ? email.height - 12 : 20),
                !string.IsNullOrEmpty(mail) ? mail : ProfileSignedIn ? "Cuenta de Google sin mail visible" : "Iniciá sesión con Google para ver tu progreso.",
                !string.IsNullOrEmpty(mail) ? 18 : 13, MarketInk);
            if (offlineStatus != null)
                BoleteriaText(new Rect(email.x + 14, email.y + 24, email.width - 28, 19), offlineStatus, 13, BoleteriaInk, true, false);
            if (ProfileSignedIn) DrawProfilePillButton(ProfileSignOutBounds(height), ProfileSignOutAction, "CERRAR SESIÓN", ProfileRed, !profileConfirmSignOut && !profileSaving);
            else DrawProfilePillButton(ProfileSignOutBounds(height), ProfileSignInAction, "INICIAR SESIÓN", ProfileGreen, !profileConfirmSignOut);
        }

        private void DrawProfileSignOutConfirm(float height)
        {
            DrawIntroScreen(Texture2D.whiteTexture, new Color(0f, 0f, 0f, .55f), ScaleMode.StretchToFill);
            Rect panel = ProfileConfirmPanelBounds(height);
            DrawBoleteriaFrame(panel);
            BoleteriaText(new Rect(panel.x + 20, panel.y + 40, panel.width - 40, 44), "¿CERRAR SESIÓN?", 30, BoleteriaInk);
            BoleteriaText(new Rect(panel.x + 44, panel.y + 94, panel.width - 88, 54),
                "El progreso sigue asociado a esta cuenta. Para volver a jugar, iniciá sesión de nuevo.", 18, BoleteriaInk, true);
            DrawStandardButton(ProfileConfirmYesBounds(height), ProfileConfirmSignOutAction, "CERRAR SESIÓN", true, null, null, null, buttonRed);
            DrawStandardButton(ProfileConfirmNoBounds(height), ProfileCancelSignOutAction, "CANCELAR");
        }

        // Rounded game-style button (dark rim, coloured face, top gloss, outlined caption) for colours the standard button lacks.
        private void DrawProfilePillButton(Rect bounds, int action, string caption, Color face, bool enabled)
        {
            bool pressed = enabled && pressedAction == action;
            Rect drawn = pressed ? new Rect(bounds.x, bounds.y + 2, bounds.width, bounds.height) : bounds;
            Color tint = enabled ? Color.white : new Color(.6f, .6f, .6f, .85f);
            Color dark = new Color(face.r * .38f, face.g * .38f, face.b * .38f, tint.a);
            RankingPill(new Rect(drawn.x, drawn.y + 3, drawn.width, drawn.height), new Color(0f, 0f, 0f, .35f * tint.a));
            RankingPill(drawn, dark);
            RankingPill(new Rect(drawn.x + 3, drawn.y + 3, drawn.width - 6, drawn.height - 6), face * tint);
            RankingPill(new Rect(drawn.x + 7, drawn.y + 5, drawn.width - 14, (drawn.height - 10) * .45f), new Color(1f, 1f, 1f, .22f * tint.a));
            RankingOutlined(drawn, caption, Mathf.RoundToInt(drawn.height * .42f), Color.white, dark);
            if (enabled && GUI.Button(bounds, "", invisible)) NativeAction(action);
        }

        // ---- Input ----
        private int HitProfileAction(Vector2 p)
        {
            float height = logicalCanvasHeight;
            if (profileConfirmSignOut)
            {
                if (ProfileConfirmYesBounds(height).Contains(p)) return ProfileConfirmSignOutAction;
                return ProfileConfirmNoBounds(height).Contains(p) ? ProfileCancelSignOutAction : 0;
            }
            if (profileEditing)
            {
                if (profileSaving) return 0;
                if (ProfileSaveBounds(height).Contains(p)) return ProfileSaveAction;
                if (ProfileCancelEditBounds(height).Contains(p)) return ProfileCancelEditAction;
            }
            else if (ProfileSession?.LeaderboardReady == true && (ProfileEditBounds(height).Contains(p) || ProfileNameBounds(height).Contains(p))) return ProfileEditAction;
            if (ProfileSignOutBounds(height).Contains(p)) return ProfileSignedIn ? ProfileSignOutAction : ProfileSignInAction;
            return BadgeBackBounds(height).Contains(p) ? ProfileBackAction : 0;
        }

        private void DispatchProfileAction(int action)
        {
            switch (action)
            {
                case ProfileBackAction: if (!profileConfirmSignOut) { CloseProfile(); hubActive = true; } break;
                case ProfileEditAction:
                    if (ProfileSession?.LeaderboardReady != true) break;
                    profileEditing = true; profileNicknameInput = ProfileNickname ?? ""; profileNicknameError = null;
                    if (TouchScreenKeyboard.isSupported && !Application.isEditor) OpenProfileKeyboard();
                    break;
                case ProfileSaveAction: SubmitProfileNickname(); break;
                case ProfileCancelEditAction:
                    if (profileSaving) break;
                    profileEditing = false; profileNicknameError = null;
                    if (profileKeyboard != null) { profileKeyboard.active = false; profileKeyboard = null; }
                    break;
                case ProfileSignOutAction: if (ProfileSignedIn) profileConfirmSignOut = true; break;
                case ProfileCancelSignOutAction: profileConfirmSignOut = false; break;
                case ProfileConfirmSignOutAction:
                    profileConfirmSignOut = false;
                    CloseProfile(); hubActive = true;
                    ProfileSession?.SignOut();
                    break;
                case ProfileSignInAction: CloseProfile(); hubActive = true; ProfileSession?.OpenAccountMenu(AccountEntry.Profile); break;
            }
        }

        // Android: the native keyboard with its own input line, like the reference; "Aceptar" saves.
        private void OpenProfileKeyboard()
        {
            profileKeyboard = TouchScreenKeyboard.Open(profileNicknameInput ?? "", TouchScreenKeyboardType.Default, false, false, false, false,
                "Tu apodo", StreetLeague.NicknameMaxLength);
        }

        private void UpdateProfileKeyboard()
        {
            if (profileKeyboard == null) return;
            if (!profileActive || !profileEditing) { profileKeyboard.active = false; profileKeyboard = null; return; }
            if (profileKeyboard.text != null) profileNicknameInput = profileKeyboard.text;
            switch (profileKeyboard.status)
            {
                case TouchScreenKeyboard.Status.Done: profileKeyboard = null; SubmitProfileNickname(); break;
                case TouchScreenKeyboard.Status.Canceled: profileKeyboard = null; break;
                case TouchScreenKeyboard.Status.LostFocus: profileKeyboard = null; break;
            }
        }

        private async void SubmitProfileNickname()
        {
            if (profileSaving) return;
            if (!StreetLeague.TryNormalizeNickname(profileNicknameInput, out string nickname))
            {
                profileNicknameError = "3 a 16 letras, números, espacio, punto o guion.";
                return;
            }
            FirebasePlayerSession session = ProfileSession;
            if (session == null || !session.LeaderboardReady) { profileNicknameError = "Necesitás conexión y tu sesión de Google para cambiar el apodo."; return; }
            if (nickname == session.LeaderboardNickname) { profileEditing = false; profileNicknameError = null; return; }
            profileSaving = true; profileNicknameError = null;
            bool saved = await session.SaveLeaderboardNicknameAsync(nickname);
            if (this == null) return;
            profileSaving = false;
            if (saved) { profileEditing = false; profileNicknameError = null; }
            else profileNicknameError = "No pudimos guardar el apodo. Probá de nuevo.";
        }
    }
}
