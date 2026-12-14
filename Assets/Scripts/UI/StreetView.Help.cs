using System.Collections.Generic;
using UnityEngine;

namespace HayChoriYPaty
{
    // Ayuda del Barrio (2026-12-14, a pedido): un botón «? AYUDA» en el Barrio abre un índice de temas; cada tema es una
    // lista de fichas que se desliza con el dedo, con SIGUIENTE para leerla de corrido. Solo presentación: no cambia datos.
    // Los textos están en StreetView.HelpContent.cs.
    public sealed partial class StreetView
    {
        private const int HelpOpenAction = 600, HelpCloseAction = 601, HelpIndexAction = 602, HelpNextAction = 603, HelpTopicAction = 610;
        private bool helpActive;
        private int helpTopic = -1;
        private float helpScroll, helpContentHeight, helpPointerDownY, helpPointerDownScroll;
        private bool helpPointerHeld, helpDragging, helpTouchHeld, helpTouchDragging;
        private float helpTouchDownY, helpTouchDownScroll;
        private int helpIgnoreNativeTapUntilFrame = -1;
        private List<HelpTopic> helpTopics;
        private GUIStyle helpBodyStyle;

        private static Rect HubHelpButtonScreenBounds(Vector2 screenSize, Rect safeArea)
        {
            // Under the music button, in the same top-right column.
            Rect music = HubTopMusicButtonScreenBounds(screenSize, safeArea);
            if (music.width <= 0f) return Rect.zero;
            float scale = HubControlScale(screenSize), size = 64f * scale;
            return new Rect(music.xMax - size, music.yMax + 8f * scale, size, size);
        }

        private static Rect HubHelpButtonLayoutBounds(Vector2 screenSize, Rect safeArea) =>
            HubScreenRectToLayout(HubHelpButtonScreenBounds(screenSize, safeArea), screenSize, safeArea);

        private void DrawHubHelpButton()
        {
            Vector2 screen = new Vector2(Screen.width, Screen.height);
            Rect bounds = HubHelpButtonScreenBounds(screen, Screen.safeArea);
            if (bounds.width <= 0f) return;
            Matrix4x4 previousMatrix = GUI.matrix;
            float previousScale = layoutVerticalScale;
            try
            {
                GUI.matrix = Matrix4x4.identity;
                layoutVerticalScale = 1f;
                DrawStandardButton(bounds, HelpOpenAction, string.Empty);
                Rect drawn = StandardButtonVisualBounds(bounds, pressedAction == HelpOpenAction);
                float unit = drawn.width / 64f;
                RankingOutlined(new Rect(drawn.x, drawn.y + 2f * unit, drawn.width, drawn.height * .62f), "?",
                    Mathf.RoundToInt(38f * unit), Color.white, MarketInk);
                RankingOutlined(new Rect(drawn.x, drawn.y + drawn.height * .60f, drawn.width, drawn.height * .30f), "AYUDA",
                    Mathf.RoundToInt(15f * unit), RankingGold, MarketInk);
            }
            finally
            {
                GUI.matrix = previousMatrix;
                layoutVerticalScale = previousScale;
            }
        }

        private void OpenHelp()
        {
            helpTopics = BuildHelpTopics();
            hubActive = false; helpActive = true;
            ShowHelpTopic(-1);
        }

        private void CloseHelp() { helpActive = false; helpTopics = null; }

        private void ShowHelpTopic(int topic)
        {
            helpTopic = topic; helpScroll = 0f; helpContentHeight = 0f;
            helpPointerHeld = helpDragging = helpTouchHeld = helpTouchDragging = false;
        }

        private void DispatchHelpAction(int action)
        {
            if (action == HelpCloseAction) { CloseHelp(); hubActive = true; return; }
            if (action == HelpIndexAction) { ShowHelpTopic(-1); return; }
            if (action == HelpNextAction)
            {
                if (helpTopic >= 0 && helpTopic + 1 < helpTopics.Count) ShowHelpTopic(helpTopic + 1);
                else { CloseHelp(); hubActive = true; }
                return;
            }
            int picked = action - HelpTopicAction;
            if (helpTopic < 0 && helpTopics != null && picked >= 0 && picked < helpTopics.Count) ShowHelpTopic(picked);
        }

        // ---- Layout (canvas-logical, drawn with layoutVerticalScale = 1) ----
        private static Rect HelpPanelBounds(float height) => new Rect(12, 16, W - 24, height - 32);
        private static Rect HelpViewportBounds(float height)
        {
            Rect panel = HelpPanelBounds(height);
            return new Rect(panel.x + 14f, panel.y + 108f, panel.width - 28f, panel.height - 108f - 108f);
        }
        private static Rect HelpCloseBounds(float height)
        {
            Rect panel = HelpPanelBounds(height);
            return new Rect(panel.x + 44f, panel.yMax - 94f, panel.width - 88f, 70f);
        }
        private static Rect HelpIndexBounds(float height)
        {
            Rect panel = HelpPanelBounds(height);
            return new Rect(panel.x + 18f, panel.yMax - 94f, (panel.width - 48f) * .5f, 70f);
        }
        private static Rect HelpNextBounds(float height)
        {
            Rect index = HelpIndexBounds(height);
            return new Rect(index.xMax + 12f, index.y, index.width, index.height);
        }
        private static Rect HelpTileBounds(int topic, int count, float height)
        {
            Rect viewport = HelpViewportBounds(height);
            int rows = (count + 1) / 2;
            float tileHeight = Mathf.Min(112f, (viewport.height - (rows - 1) * 10f) / rows);
            float width = (viewport.width - 12f) * .5f;
            return new Rect(viewport.x + (topic % 2) * (width + 12f), viewport.y + (topic / 2) * (tileHeight + 10f), width, tileHeight);
        }
        private float HelpMaxScroll(float height) => Mathf.Max(0f, helpContentHeight - HelpViewportBounds(height).height);

        private int HitHelpAction(Vector2 p)
        {
            float height = logicalCanvasHeight;
            if (helpTopic < 0)
            {
                if (HelpCloseBounds(height).Contains(p)) return HelpCloseAction;
                for (int topic = 0; helpTopics != null && topic < helpTopics.Count; topic++)
                    if (HelpTileBounds(topic, helpTopics.Count, height).Contains(p)) return HelpTopicAction + topic;
                return 0;
            }
            if (HelpIndexBounds(height).Contains(p)) return HelpIndexAction;
            return HelpNextBounds(height).Contains(p) ? HelpNextAction : 0;
        }

        // ---- Drawing ----
        private void DrawHelpScreen()
        {
            if (helpTopics == null) return;
            DrawIntroScreen(hubBackdrop, new Color(.42f, .42f, .42f, 1f), ScaleMode.ScaleAndCrop);
            DrawIntroScreen(Texture2D.whiteTexture, new Color(.025f, .018f, .012f, .72f), ScaleMode.StretchToFill);
            float height = logicalCanvasHeight;
            Rect panel = HelpPanelBounds(height);
            DrawMarketWoodPanel(panel, new Color(.11f, .065f, .036f, .97f));

            bool index = helpTopic < 0;
            string title = index ? "AYUDA" : helpTopics[helpTopic].Title;
            RankingOutlined(new Rect(panel.x + 20, panel.y + 18, panel.width - 40, 48), title, index ? 40 : 30, RankingGold,
                new Color(.16f, .06f, .01f), TextAnchor.MiddleCenter, 1.3f);
            MarketText(new Rect(panel.x + 20, panel.y + 70, panel.width - 40, 24),
                index ? "TOCÁ UN TEMA" : (helpTopic + 1) + " DE " + helpTopics.Count, 16, new Color(.98f, .90f, .74f));

            if (index) DrawHelpIndex(height);
            else DrawHelpTopicPage(height);
        }

        private void DrawHelpIndex(float height)
        {
            for (int topic = 0; topic < helpTopics.Count; topic++)
            {
                Rect tile = HelpTileBounds(topic, helpTopics.Count, height);
                DrawStandardButton(tile, HelpTopicAction + topic, string.Empty);
                Rect drawn = StandardButtonVisualBounds(tile, pressedAction == HelpTopicAction + topic);
                float icon = Mathf.Min(56f, drawn.height - 22f);
                DrawHelpIcon(new Rect(drawn.x + 14f, drawn.center.y - icon * .5f - 3f, icon, icon),
                    helpTopics[topic].Icon, helpTopics[topic].Id);
                RankingOutlined(new Rect(drawn.x + 18f + icon, drawn.y, drawn.width - icon - 28f, drawn.height - 8f),
                    helpTopics[topic].Tile, 19, Color.white, MarketInk, TextAnchor.MiddleCenter);
            }
            DrawStandardButton(HelpCloseBounds(height), HelpCloseAction, "VOLVER AL BARRIO");
        }

        private void DrawHelpTopicPage(float height)
        {
            if (helpBodyStyle == null)
            {
                helpBodyStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 18, fontStyle = FontStyle.Bold, wordWrap = true, alignment = TextAnchor.UpperLeft,
                    padding = new RectOffset(), margin = new RectOffset()
                };
                if (googleSansFont != null) helpBodyStyle.font = googleSansFont;
                helpBodyStyle.normal.textColor = helpBodyStyle.hover.textColor = MarketBlueInk;
            }

            Rect viewport = HelpViewportBounds(height);
            Event evt = Event.current;
            if (evt.type == EventType.ScrollWheel)
            {
                Vector2 point = ScreenToLayoutPoint(evt.mousePosition, new Vector2(Screen.width, Screen.height),
                    CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea));
                point.y *= height / H;
                if (viewport.Contains(point)) { helpScroll += evt.delta.y * 28f; evt.Use(); }
            }
            helpScroll = Mathf.Clamp(helpScroll, 0f, HelpMaxScroll(height));

            GUI.BeginGroup(LayoutRect(viewport));
            try
            {
                float y = 0f, width = viewport.width - 10f;
                foreach (HelpBlock block in helpTopics[helpTopic].Blocks)
                {
                    float body = helpBodyStyle.CalcHeight(new GUIContent(block.Body), width - 28f);
                    Rect card = new Rect(0f, y - helpScroll, width, 62f + body + 16f);
                    y += card.height + 10f;
                    if (card.yMax <= 0f || card.y >= viewport.height) continue;
                    DrawMarketBluePanel(card, MarketIce);
                    bool hasIcon = block.Icon != HelpIcon.None;
                    if (hasIcon) DrawHelpIcon(new Rect(card.x + 12f, card.y + 9f, 46f, 46f), block.Icon, block.Id);
                    MarketText(new Rect(card.x + (hasIcon ? 68f : 14f), card.y + 14f, card.width - (hasIcon ? 80f : 28f), 34f),
                        block.Title, 21, MarketRoyalBlue, TextAnchor.MiddleLeft);
                    GUI.Label(new Rect(card.x + 14f, card.y + 62f, width - 28f, body), block.Body, helpBodyStyle);
                }
                helpContentHeight = Mathf.Max(0f, y - 10f);
            }
            finally { GUI.EndGroup(); }

            float max = HelpMaxScroll(height);
            if (max > 0f)
            {
                Rect track = new Rect(viewport.xMax - 5f, viewport.y + 4f, 5f, viewport.height - 8f);
                RankingPill(track, new Color(.12f, .10f, .075f, .55f), 2.5f);
                float thumb = Mathf.Max(30f, track.height * track.height / (track.height + max));
                RankingPill(new Rect(track.x, track.y + (track.height - thumb) * helpScroll / max, track.width, thumb),
                    new Color(1f, .95f, .79f, .97f), 2.5f);
            }
            DrawStandardButton(HelpIndexBounds(height), HelpIndexAction, "TEMAS");
            DrawStandardButton(HelpNextBounds(height), HelpNextAction,
                helpTopic + 1 < helpTopics.Count ? "SIGUIENTE" : "¡LISTO!", true, null, null, null, buttonGreen);
        }

        private void DrawHelpIcon(Rect bounds, HelpIcon icon, int id)
        {
            switch (icon)
            {
                case HelpIcon.Product: DrawProductIcon(bounds, id); break;
                case HelpIcon.Worker: DrawHelpWorker(bounds, (StreetWorkerRole)id); break;
                case HelpIcon.Coin: DrawHelpTexture(bounds, gameCoin); break;
                case HelpIcon.Ticket: DrawHelpTexture(bounds, chulengoTicketTexture); break;
                case HelpIcon.Permit: DrawHelpTexture(bounds, municipalPermitIcon); break;
                case HelpIcon.Police: DrawHelpTexture(bounds, policeContributionIcon); break;
                case HelpIcon.Star: DrawRankingStar(bounds); break;
                case HelpIcon.Crest: DrawLevelCrest(LayoutRect(bounds), LevelCrestForLevel(id)); break;
            }
        }

        // The standing pose of each job; unlike the Mercado's card, it does not depend on a level being prepared.
        private void DrawHelpWorker(Rect bounds, StreetWorkerRole role)
        {
            Texture2D texture;
            Rect source = ParrilleroPoses[0];
            switch (role)
            {
                case StreetWorkerRole.Cocacolero: texture = CocacoleroArtForLevel(0); source = CocacoleroPoseForLevel(0, 0); break;
                case StreetWorkerRole.ParrilleroPremium: texture = premiumWorker; break;
                case StreetWorkerRole.Fernetero:
                    texture = UsesMatchedCocacoleroArt(0) ? fernetWorkerLater : fernetWorker;
                    source = UsesMatchedCocacoleroArt(0) ? MatchedCocacoleroPoses[0] : ChicagoCocacoleroPoses[0];
                    break;
                case StreetWorkerRole.Mozo: texture = mozoWorker; break;
                default: texture = parrillero; break;
            }
            if (texture == null || source.width <= 0f || source.height <= 0f) return;
            float scale = Mathf.Min(bounds.width / source.width, bounds.height / source.height);
            Vector2 size = new Vector2(source.width * scale, source.height * scale);
            DrawRaw(new Rect(bounds.center - size * .5f, size), texture, source, true, false);
        }

        private void DrawHelpTexture(Rect bounds, Texture2D texture)
        {
            if (texture != null) GUI.DrawTexture(LayoutRect(bounds), texture, ScaleMode.ScaleToFit, true);
        }

        // ---- Input: drag to scroll on touch and mouse; taps on tiles and footer buttons. ----
        private bool SuppressHelpNativeTap => helpActive && (helpTouchDragging || Time.frameCount <= helpIgnoreNativeTapUntilFrame);

        private void HandleHelpTouchScroll(Vector2 pixel, bool down, bool held, bool up)
        {
            if (!helpActive || game == null) return;
            Rect viewport = CanvasViewport(new Vector2(Screen.width, Screen.height), Screen.safeArea);
            if (viewport.width <= 0f) return;
            logicalCanvasHeight = CanvasLogicalHeight(viewport);
            layoutVerticalScale = logicalCanvasHeight / H;
            Vector2 point = ScreenToLayoutPoint(pixel, new Vector2(Screen.width, Screen.height), viewport);
            point.y *= layoutVerticalScale;
            if (down)
            {
                helpTouchHeld = helpTopic >= 0 && HelpViewportBounds(logicalCanvasHeight).Contains(point);
                helpTouchDownY = point.y; helpTouchDownScroll = helpScroll;
                helpTouchDragging = false; helpIgnoreNativeTapUntilFrame = -1;
            }
            if (held && helpTouchHeld)
            {
                float delta = helpTouchDownY - point.y;
                if (Mathf.Abs(delta) > 8f) helpTouchDragging = true;
                if (helpTouchDragging) helpScroll = Mathf.Clamp(helpTouchDownScroll + delta, 0f, HelpMaxScroll(logicalCanvasHeight));
            }
            if (up)
            {
                if (helpTouchDragging) helpIgnoreNativeTapUntilFrame = Time.frameCount + 1;
                helpTouchHeld = false; helpTouchDragging = false;
            }
        }

        private void HandleHelpPointer(Vector2 p, bool down, bool up)
        {
            float height = logicalCanvasHeight;
            int hit = HitHelpAction(p);
            if (down)
            {
                helpPointerHeld = helpTopic >= 0 && HelpViewportBounds(height).Contains(p);
                helpPointerDownY = p.y; helpPointerDownScroll = helpScroll; helpDragging = false;
                pressedAction = hit;
            }
            if (!down && !up && helpPointerHeld)
            {
                float delta = helpPointerDownY - p.y;
                if (Mathf.Abs(delta) > 8f) { helpDragging = true; pressedAction = 0; }
                if (helpDragging) helpScroll = Mathf.Clamp(helpPointerDownScroll + delta, 0f, HelpMaxScroll(height));
            }
            if (up)
            {
                if (!helpDragging && pressedAction != 0 && pressedAction == hit) DispatchAction(pressedAction);
                pressedAction = 0; helpPointerHeld = false; helpDragging = false;
            }
        }
    }
}
