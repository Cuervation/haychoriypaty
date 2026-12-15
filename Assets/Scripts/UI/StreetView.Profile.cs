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
        // 2026-12-15 (a pedido, opción 2 «Chapa de madera»): no outer frame. The gold title over the darkened barrio, the chapa
        // (medallion in the porthole, Liga points over the planks, apodo on the brass plate), four riveted planks (jugadas,
        // ganadas, vendidos, clientes), two brass bars (canchas ganadas, insignias) and the Google account at the foot.
        // Everything scales with k = unit (0,5 – 1) so it fits from an unfolded foldable (~670) to 20:9 phones; spare height is
        // shared between the gaps.
        private const float ProfileContentTop = 74f, ProfileChapaHeight = 248f, ProfileTileUnit = 96f, ProfileBarUnit = 50f;
        private const float ProfileNoteGap = 26f, ProfileFixedGaps = ProfileNoteGap + 12f + 16f + 10f;
        private const float ProfileScaledHeight = ProfileChapaHeight + ProfileTileUnit * 2f + ProfileBarUnit * 2f;
        private static Rect ProfileSignOutBounds(float height) => new Rect(W * .5f - 150f, height - 148f, 300f, 56f);
        private static Rect ProfileEmailBounds(float height) { Rect s = ProfileSignOutBounds(height); return new Rect(24f, s.y - 10f - 46f, W - 48f, 46f); }
        private static float ProfileContentBottom(float height) => ProfileEmailBounds(height).y - 36f;
        private static float ProfileUnit(float height) =>
            Mathf.Clamp((ProfileContentBottom(height) - ProfileContentTop - ProfileFixedGaps) / ProfileScaledHeight, .5f, 1f);
        private static float ProfileSpare(float height) =>
            Mathf.Max(0f, ProfileContentBottom(height) - ProfileContentTop - ProfileFixedGaps - ProfileScaledHeight * ProfileUnit(height)) * .25f;
        private static Rect ProfileChapaBounds(float height) =>
            ChapaFit(new Rect(12f, ProfileContentTop + ProfileSpare(height), W - 24f, ProfileChapaHeight * ProfileUnit(height)));
        private static Rect ProfileNoteBounds(float height) { Rect c = ProfileChapaBounds(height); return new Rect(24f, c.yMax + 2f, W - 48f, 22f); }
        private static float ProfileTilesTop(float height) => ProfileChapaBounds(height).yMax + ProfileNoteGap + ProfileSpare(height);
        // 0 jugadas, 1 ganadas, 2 productos vendidos, 3 clientes atendidos.
        private static Rect ProfileTileBounds(float height, int index)
        {
            float tile = ProfileTileUnit * ProfileUnit(height), width = (W - 36f) * .5f;
            return new Rect(12f + (index % 2) * (width + 12f), ProfileTilesTop(height) + (index / 2) * (tile + 12f), width, tile);
        }
        // 0 canchas ganadas, 1 insignias.
        private static Rect ProfileBarBounds(float height, int index)
        {
            float k = ProfileUnit(height), bar = ProfileBarUnit * k;
            float top = ProfileTilesTop(height) + ProfileTileUnit * k * 2f + 12f + 16f + ProfileSpare(height);
            return new Rect(12f, top + index * (bar + 10f), W - 24f, bar);
        }
        private static Rect ProfileNameBounds(float height) => ChapaPlate(ProfileChapaBounds(height));
        private static Rect ProfileEditBounds(float height)
        {
            Rect upper = ChapaUpper(ProfileChapaBounds(height));
            float h = Mathf.Min(38f, upper.height * .44f);
            return new Rect(upper.x, upper.y + upper.height * .04f, 118f, h);
        }
        // While editing, GUARDAR / CANCELAR take the place of the first row of planks.
        private static Rect ProfileSaveBounds(float height) { Rect t = ProfileTileBounds(height, 0); return new Rect(W * .5f - 160f, t.y + 6f, 150f, 52f); }
        private static Rect ProfileCancelEditBounds(float height) { Rect s = ProfileSaveBounds(height); return new Rect(s.xMax + 20f, s.y, 150f, 52f); }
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
            DrawChapaTitle("MI PERFIL");
            DrawProfileCard(height);
            if (!profileEditing) DrawProfileStats(height);
            DrawProfileAccount(height);
            DrawStandardButton(BadgeBackBounds(height), ProfileBackAction, "VOLVER AL BARRIO", !profileConfirmSignOut);
            if (profileConfirmSignOut) DrawProfileSignOutConfirm(height);
        }

        // Gold outlined title between two stars, over the darkened barrio (shared with the Ranking).
        private void DrawChapaTitle(string title)
        {
            float star = 32f;
            DrawRankingStar(new Rect(34f, 22f, star, star));
            DrawRankingStar(new Rect(W - 34f - star, 22f, star, star));
            RankingOutlined(new Rect(74f, 12f, W - 148f, 52f), title, 40, RankingGold, new Color(.16f, .06f, .01f), TextAnchor.MiddleCenter, 1.3f);
        }

        // The chapa: medallion in the porthole, the Liga points over the planks and the apodo on the brass plate (tap to edit).
        private void DrawProfileCard(float height)
        {
            Rect chapa = ProfileChapaBounds(height);
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            string nickname = ProfileNickname;
            string plate = nickname ?? (ProfileSignedIn && FirebasePlayerSession.PublicRankingsEnabled ? "SIN APODO" : "HINCHA");
            bool canEdit = !profileEditing && ProfileSession?.LeaderboardReady == true;
            string points = ProfileNumber(StreetLeague.Points(stats)) + " PUNTOS DE LIGA";
            DrawChapaCard(chapa, ProfileEntry(), RankingGold, profileEditing ? "" : plate, points);
            Rect name = ProfileNameBounds(height);
            if (profileEditing)
            {
                RankingPill(name, RankingRowFace, 8f);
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
            else if (canEdit)
            {
                DrawProfilePillButton(ProfileEditBounds(height), ProfileEditAction, nickname == null ? "ELEGIR" : "EDITAR", ProfileGreen, true);
                if (GUI.Button(name, "", invisible)) NativeAction(ProfileEditAction);
            }
            string note = profileNicknameError ?? (profileEditing ? "3 a 16 letras, números, espacio, punto o guion. Es el que ven en el Ranking."
                : ProfileSignedIn && !FirebasePlayerSession.PublicRankingsEnabled
                    ? "Apodos pausados. Tu progreso sigue disponible." : null);
            if (note != null)
                MarketText(ProfileNoteBounds(height), note, 13, profileNicknameError != null ? new Color(1f, .58f, .48f) : new Color(.98f, .90f, .74f));
        }

        // Four riveted planks (jugadas, ganadas, vendidos, clientes) and two brass bars (canchas ganadas, insignias).
        private void DrawProfileStats(float height)
        {
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            long sold = 0;
            for (int product = 0; product < StreetSalesBadges.ProductCount; product++) sold += game.GetCumulativeProductSales(product);
            string[] values = {
                ProfileNumber(stats != null ? stats.attemptsFinished : 0), ProfileNumber(stats != null ? stats.wins : 0),
                ProfileNumber(sold), ProfileNumber(stats != null ? stats.customersAttended : 0) };
            string[] labels = { "PARTIDAS JUGADAS", "PARTIDAS GANADAS", "PRODUCTOS VENDIDOS", "CLIENTES ATENDIDOS" };
            for (int i = 0; i < values.Length; i++)
            {
                Rect tile = ProfileTileBounds(height, i);
                DrawChapaPlank(tile, ChapaPlankFace, tile.height >= 60f);
                float face = tile.height - 7f;
                RankingOutlined(new Rect(tile.x + 14, tile.y + face * .08f, tile.width - 28, face * .56f), values[i],
                    Mathf.RoundToInt(Mathf.Clamp(face * .42f, 16f, 40f)), ProfileNumberFill, ProfileNumberOutline, TextAnchor.MiddleCenter, 1.35f);
                RankingOutlined(new Rect(tile.x + 14, tile.y + face * .62f, tile.width - 28, face * .30f), labels[i],
                    Mathf.RoundToInt(Mathf.Clamp(face * .16f, 10f, 15f)), Color.white, ChapaGoldOutline);
            }
            DrawChapaBrassRow(ProfileBarBounds(height, 0), "CANCHAS GANADAS", StreetLeague.WonLevels(stats) + "/" + StreetLeague.MaxWonLevels);
            DrawChapaBrassRow(ProfileBarBounds(height, 1), "INSIGNIAS", EarnedBadgeCount() + "/" + TotalBadgeCount);
        }

        // The Google account: its mail (only shown to its owner, in the game's body font) and CERRAR SESIÓN, or a way to sign in.
        private void DrawProfileAccount(float height)
        {
            Rect email = ProfileEmailBounds(height);
            MarketText(new Rect(email.x, email.y - 28, email.width, 24), "TU CUENTA DE GOOGLE", 16, RankingGold);
            RankingPill(email, new Color(0f, 0f, 0f, .45f), 14f);
            string mail = ProfileEmail;
            string offlineStatus = ProfileSession?.OfflineProfileStatus;
            BoleteriaText(new Rect(email.x + 14, email.y + 3, email.width - 28, offlineStatus == null ? email.height - 6 : 22),
                !string.IsNullOrEmpty(mail) ? mail : ProfileSignedIn ? "Cuenta de Google sin mail visible" : "Iniciá sesión con Google para ver tu progreso.",
                !string.IsNullOrEmpty(mail) ? 19 : 15, Color.white, true, false);
            if (offlineStatus != null)
                BoleteriaText(new Rect(email.x + 14, email.y + 24, email.width - 28, 19), offlineStatus, 13, new Color(.98f, .90f, .74f), true, false);
            if (ProfileSignedIn)
                DrawStandardButton(ProfileSignOutBounds(height), ProfileSignOutAction, "CERRAR SESIÓN", !profileConfirmSignOut && !profileSaving, null, null, null, buttonRed);
            else
                DrawStandardButton(ProfileSignOutBounds(height), ProfileSignInAction, "INICIAR SESIÓN", !profileConfirmSignOut, null, null, null, buttonGreen);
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
