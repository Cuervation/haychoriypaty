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
            Rect card = new Rect(10f, 8f, 300f, HubTopButtonSize);
            // Never cover the music and help row on the right.
            card.width = Mathf.Min(card.width, HubTopControlCanvasBounds(0).x - 8f - card.x);
            return card;
        }

        private static float DistanceToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector2.Distance(p, a + ab * t);
        }

        private LeaderboardEntryView ProfileEntry() => new LeaderboardEntryView {
            uid = ProfileSession?.AccountUid ?? "local", nickname = ProfileNickname ?? "?" };

        // 2026-12-16 (a pedido): light yellow, AA contrast on the blue slats. Given as is: a text colour passed through
        // Srgb() comes out darker on screen, which turned the gold orange and hard to read here.
        private static readonly Color HubPointsText = new Color(1f, .93f, .6f);

        private void DrawHubProfileCard()
        {
            float previousScale = layoutVerticalScale;
            Rect card = HubProfileCardBounds();
            layoutVerticalScale = 1f;
            try
            {
                // 2026-12-15 (a pedido, opción B «Persiana azul»): same shutter panel as the Perfil screen, the apodo and only the league points.
                DrawPersianaPanel(card);
                DrawRankingMedallion(new Rect(card.x + 12, card.y + 8, 38, 38), RankingGold, ProfileEntry(), false);
                string name = ProfileNickname ?? (ProfileSignedIn && FirebasePlayerSession.PublicRankingsEnabled ? "ELEGÍ TU APODO" : "MI PERFIL");
                float textRight = card.xMax - 40f;
                RankingOutlined(new Rect(card.x + 58, card.y + 3, textRight - card.x - 58, 29), name, 23, Color.white, PersianaBlueOutline,
                    TextAnchor.MiddleLeft, 1.3f);
                StreetPlayerStatistics stats = game?.PlayerStatistics;
                RankingOutlined(new Rect(card.x + 58, card.y + 29, textRight - card.x - 58, 20), ProfileNumber(StreetLeague.Points(stats)) + " PUNTOS", 16,
                    HubPointsText, PersianaBlueOutline, TextAnchor.MiddleLeft, 1.3f);
                // Tap affordance: a cream disc with an arrow, as the level arrows of the ranking.
                Rect arrow = new Rect(card.xMax - 34f, card.center.y - 11f, 22f, 22f);
                RankingDraw(arrow, RankingDisc(), PersianaNavyRim);
                RankingDraw(new Rect(arrow.x + 2f, arrow.y + 2f, 18f, 18f), RankingDisc(), PersianaCream);
                Texture2D chevron = RankingTexture("hubProfileChevron", 32, 32, (x, y) =>
                {
                    Vector2 p = new Vector2(x + .5f, y + .5f), a = new Vector2(11f, 7f), b = new Vector2(22f, 16f), c = new Vector2(11f, 25f);
                    float d = Mathf.Min(DistanceToSegment(p, a, b), DistanceToSegment(p, b, c));
                    return new Color(1f, 1f, 1f, Mathf.Clamp01(3.3f - d));
                });
                RankingDraw(new Rect(arrow.x + 3f, arrow.y + 3f, 16f, 16f), chevron, PersianaNavyRim);
                if (GUI.Button(card, "", invisible)) NativeAction(HubProfileAction);
            }
            finally { layoutVerticalScale = previousScale; }
        }

        // ---- Profile screen layout (canvas-logical, drawn with layoutVerticalScale = 1) ----
        // 2026-12-15 (a pedido, opción 6 «Persiana metálica», replacing the «Chapa de madera»): everything sits on the blue
        // shutter panel. Everything scales with k = unit (0,5 – 1,3) so it fits from an unfolded foldable (~670) to 20:9 phones;
        // spare height is shared between the gaps.
        // «Persiana metálica» sheet (2026-12-15, opción 6): title plate, player card, canchas card with its bar, four tiles,
        // insignias card, mail and CERRAR SESIÓN, all inside the shutter panel; unit sizes scale with the screen height.
        private const float ProfileCardUnit = 124f, ProfileCanchasUnit = 84f, ProfileTileUnit = 96f, ProfileBadgesUnit = 58f;
        private const float ProfileNoteGap = 26f, ProfileFixedGaps = ProfileNoteGap + 12f + 12f + 12f;
        private const float ProfileScaledHeight = ProfileCardUnit + ProfileCanchasUnit + ProfileTileUnit * 2f + ProfileBadgesUnit;
        private const float ProfileInset = 18f;
        private static Rect ProfileTitleBounds(float height) { Rect p = PersianaPanelBounds(height); return new Rect(p.center.x - 150f, p.y + 14f, 300f, 60f); }
        private static Rect ProfileSignOutBounds(float height) { Rect p = PersianaPanelBounds(height); return new Rect(W * .5f - 150f, p.yMax - 18f - 56f, 300f, 56f); }
        private static Rect ProfileEmailBounds(float height)
        {
            Rect p = PersianaPanelBounds(height), s = ProfileSignOutBounds(height);
            return new Rect(p.x + ProfileInset, s.y - 10f - 46f, p.width - ProfileInset * 2f, 46f);
        }
        private static float ProfileContentTop(float height) => ProfileTitleBounds(height).yMax + 12f;
        private static float ProfileContentBottom(float height) => ProfileEmailBounds(height).y - 12f;
        private static float ProfileUnit(float height) =>
            Mathf.Clamp((ProfileContentBottom(height) - ProfileContentTop(height) - ProfileFixedGaps) / ProfileScaledHeight, .5f, 1.3f);
        private static float ProfileSpare(float height) =>
            Mathf.Max(0f, ProfileContentBottom(height) - ProfileContentTop(height) - ProfileFixedGaps - ProfileScaledHeight * ProfileUnit(height)) * .25f;
        private static Rect ProfileContentRow(float height, float y, float rowHeight)
        {
            Rect p = PersianaPanelBounds(height);
            return new Rect(p.x + ProfileInset, y, p.width - ProfileInset * 2f, rowHeight);
        }
        private static Rect ProfileCardBounds(float height) =>
            ProfileContentRow(height, ProfileContentTop(height) + ProfileSpare(height), ProfileCardUnit * ProfileUnit(height));
        private static Rect ProfileNoteBounds(float height) { Rect c = ProfileCardBounds(height); return new Rect(c.x, c.yMax + 2f, c.width, 22f); }
        // 0 canchas ganadas (with its bar), 1 insignias.
        private static Rect ProfileBarBounds(float height, int index)
        {
            if (index == 0)
                return ProfileContentRow(height, ProfileCardBounds(height).yMax + ProfileNoteGap + ProfileSpare(height), ProfileCanchasUnit * ProfileUnit(height));
            Rect last = ProfileTileBounds(height, 3);
            return ProfileContentRow(height, last.yMax + 12f + ProfileSpare(height), ProfileBadgesUnit * ProfileUnit(height));
        }
        private static float ProfileTilesTop(float height) => ProfileBarBounds(height, 0).yMax + 12f + ProfileSpare(height);
        // 0 jugadas, 1 ganadas, 2 productos vendidos, 3 clientes atendidos.
        private static Rect ProfileTileBounds(float height, int index)
        {
            Rect row = ProfileContentRow(height, 0f, 0f);
            float tile = ProfileTileUnit * ProfileUnit(height), width = (row.width - 12f) * .5f;
            return new Rect(row.x + (index % 2) * (width + 12f), ProfileTilesTop(height) + (index / 2) * (tile + 12f), width, tile);
        }
        private static Rect ProfileEditBounds(float height)
        {
            Rect card = ProfileCardBounds(height);
            float h = Mathf.Min(42f, card.height * .36f);
            return new Rect(card.xMax - 16f - 116f, card.y + 14f, 116f, h);
        }
        private static Rect ProfileNameBounds(float height) => PersianaNameBounds(ProfileCardBounds(height), ProfileEditBounds(height).x - 10f);
        // While editing, the name field spans the card and GUARDAR / CANCELAR take the place of the canchas card.
        private static Rect ProfileNameFieldBounds(float height)
        {
            Rect name = ProfileNameBounds(height), card = ProfileCardBounds(height);
            return new Rect(name.x - 6f, name.y, card.xMax - 16f - name.x + 6f, Mathf.Max(name.height, 40f));
        }
        private static Rect ProfileSaveBounds(float height) { Rect t = ProfileBarBounds(height, 0); return new Rect(W * .5f - 160f, t.y + 4f, 150f, 52f); }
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
            DrawIntroScreen(Texture2D.whiteTexture, new Color(.025f, .018f, .012f, .55f), ScaleMode.StretchToFill);
            float height = logicalCanvasHeight;
            DrawPersianaPanel(PersianaPanelBounds(height));
            DrawPersianaTitle(ProfileTitleBounds(height), "MI PERFIL", 38);
            DrawProfileCard(height);
            if (!profileEditing) DrawProfileStats(height);
            DrawProfileAccount(height);
            DrawStandardButton(BadgeBackBounds(height), ProfileBackAction, "VOLVER AL BARRIO", !profileConfirmSignOut);
            if (profileConfirmSignOut) DrawProfileSignOutConfirm(height);
        }

        // The player card: medallion with laurels, the apodo (tap to edit) and the Liga points.
        private void DrawProfileCard(float height)
        {
            Rect card = ProfileCardBounds(height);
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            string nickname = ProfileNickname;
            string plate = nickname ?? (ProfileSignedIn && FirebasePlayerSession.PublicRankingsEnabled ? "SIN APODO" : "HINCHA");
            bool canEdit = !profileEditing && ProfileSession?.LeaderboardReady == true;
            string points = ProfileNumber(StreetLeague.Points(stats)) + " PUNTOS DE LIGA";
            float nameRight = canEdit ? ProfileEditBounds(height).x - 10f : card.xMax - 16f;
            DrawPersianaPlayerCard(card, ProfileEntry(), profileEditing ? "" : plate, points, nameRight);
            Rect name = profileEditing ? ProfileNameFieldBounds(height) : ProfileNameBounds(height);
            if (profileEditing)
            {
                RankingPill(name, Color.white, 8f);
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
                DrawProfilePillButton(ProfileCancelEditBounds(height), ProfileCancelEditAction, "CANCELAR", PersianaNavy, !profileSaving);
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
            {
                Rect noteBounds = ProfileNoteBounds(height);
                RankingPill(new Rect(noteBounds.x + 20f, noteBounds.y, noteBounds.width - 40f, noteBounds.height), new Color(0f, .02f, .08f, .55f));
                MarketText(noteBounds, note, 13, profileNicknameError != null ? new Color(1f, .58f, .48f) : new Color(.98f, .90f, .74f));
            }
        }

        // Canchas ganadas with its bar, four cream tiles (jugadas, ganadas, vendidos, clientes) and the insignias card.
        private void DrawProfileStats(float height)
        {
            StreetPlayerStatistics stats = game?.PlayerStatistics;
            float k = ProfileUnit(height);
            Rect canchas = ProfileBarBounds(height, 0);
            DrawPersianaCard(canchas, PersianaCardRim, true);
            int won = StreetLeague.WonLevels(stats);
            float face = canchas.height - 6f;
            Rect top = new Rect(canchas.x + 22f, canchas.y + face * .08f, canchas.width - 44f, face * .50f);
            MarketText(new Rect(top.x, top.y, top.width * .7f, top.height), "CANCHAS GANADAS", Mathf.RoundToInt(Mathf.Clamp(20f * k, 12f, 24f)), PersianaLabel, TextAnchor.MiddleLeft);
            MarketText(new Rect(top.x + top.width * .5f, top.y, top.width * .5f, top.height), won + "/" + StreetLeague.MaxWonLevels,
                Mathf.RoundToInt(Mathf.Clamp(32f * k, 16f, 40f)), PersianaAmber, TextAnchor.MiddleRight);
            float bar = Mathf.Clamp(18f * k, 10f, 22f);
            DrawPersianaBar(new Rect(top.x, canchas.y + face * .66f - bar * .5f, top.width, bar), (float)won / StreetLeague.MaxWonLevels);

            long sold = 0;
            for (int product = 0; product < StreetSalesBadges.ProductCount; product++) sold += game.GetCumulativeProductSales(product);
            string[] values = {
                ProfileNumber(stats != null ? stats.attemptsFinished : 0), ProfileNumber(stats != null ? stats.wins : 0),
                ProfileNumber(sold), ProfileNumber(stats != null ? stats.customersAttended : 0) };
            string[] labels = { "PARTIDAS JUGADAS", "PARTIDAS GANADAS", "PRODUCTOS VENDIDOS", "CLIENTES ATENDIDOS" };
            for (int i = 0; i < values.Length; i++)
            {
                Rect tile = ProfileTileBounds(height, i);
                DrawPersianaCard(tile, PersianaCardRim, tile.height >= 56f);
                float tileFace = tile.height - 6f;
                MarketText(new Rect(tile.x + 14, tile.y + tileFace * .10f, tile.width - 28, tileFace * .52f), values[i],
                    Mathf.RoundToInt(Mathf.Clamp(tileFace * .40f, 16f, 44f)), PersianaAmber);
                MarketText(new Rect(tile.x + 14, tile.y + tileFace * .62f, tile.width - 28, tileFace * .28f), labels[i],
                    Mathf.RoundToInt(Mathf.Clamp(tileFace * .17f, 10f, 17f)), PersianaLabel);
            }
            DrawPersianaStatRow(ProfileBarBounds(height, 1), "INSIGNIAS", EarnedBadgeCount() + "/" + TotalBadgeCount);
        }

        // The Google account: its mail (only shown to its owner, in the game's body font) and CERRAR SESIÓN, or a way to sign in.
        private void DrawProfileAccount(float height)
        {
            Rect email = ProfileEmailBounds(height);
            RankingPill(email, Srgb(.04f, .118f, .216f, .78f), 12f);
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
