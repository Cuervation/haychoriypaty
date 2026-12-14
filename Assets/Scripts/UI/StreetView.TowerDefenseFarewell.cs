using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>
    /// 2026-12-14 (a pedido): a lost Tower Defense no longer cuts straight to the tickets. The fan who left unserved peeks
    /// back in through the same side, complains, walks out again and the stall's shutter closes over the screen, with the
    /// closing screen under it. Presentation only: the result is already settled when this starts; a tap skips ahead.
    /// </summary>
    public sealed partial class StreetView
    {
        /// <summary>Tests that only care about the settled result go straight to the closing screen.</summary>
        internal static bool TowerDefenseFarewellDisabledForTesting;
        private const float TowerDefenseFarewellEnterSeconds = .7f, TowerDefenseFarewellTalkSeconds = 1.4f;
        private const float TowerDefenseFarewellLeaveSeconds = .5f, TowerDefenseFarewellSkipAfterSeconds = .4f;
        private const float TowerDefenseFarewellFanScale = 1.9f;
        private TowerDefenseFanState towerDefenseFarewellFan;
        private float towerDefenseFarewellStartedAt;
        private bool towerDefenseFarewellClosing;
        private string rewardShutterCaption;
        private GUIStyle towerDefenseFarewellStyle;

        private bool TowerDefenseFarewellActive => towerDefenseFarewellFan != null;

        private bool TryStartTowerDefenseFarewell()
        {
            TowerDefenseFanState fan = towerDefenseMode != null ? towerDefenseMode.EscapedUnservedFan : null;
            if (TowerDefenseFarewellDisabledForTesting || fan == null || towerDefensePresentation == null) return false;
            towerDefenseFarewellFan = fan;
            towerDefenseFarewellStartedAt = Time.unscaledTime;
            towerDefenseFarewellClosing = false;
            towerDefenseSelectedRole = -1;
            towerDefenseTutorialActive = false;
            pressedAction = 0;
            return true;
        }

        private void UpdateTowerDefenseFarewell()
        {
            if (Time.unscaledTime - towerDefenseFarewellStartedAt >=
                TowerDefenseFarewellEnterSeconds + TowerDefenseFarewellTalkSeconds + TowerDefenseFarewellLeaveSeconds)
                CloseTowerDefenseFarewell();
        }

        private void SkipTowerDefenseFarewell()
        {
            // The release of a tap that was already down when the fan got away must not swallow the farewell.
            if (Time.unscaledTime - towerDefenseFarewellStartedAt >= TowerDefenseFarewellSkipAfterSeconds)
                CloseTowerDefenseFarewell();
        }

        private void CloseTowerDefenseFarewell()
        {
            if (!TowerDefenseFarewellActive || towerDefenseFarewellClosing || RewardShutterActive) return;
            towerDefenseFarewellClosing = true;
            StartRewardShutter(LeaveTowerDefenseForClosing);
            rewardShutterCaption = "SE CERRÓ EL PUESTO";
        }

        private void LeaveTowerDefenseForClosing()
        {
            EndTowerDefenseRun();
            hubActive = false; marketActive = false; marketFromSelector = false; levelSelectActive = false;
        }

        private GUIStyle TowerDefenseFarewellStyle(int fontSize)
        {
            if (towerDefenseFarewellStyle == null)
            {
                towerDefenseFarewellStyle = new GUIStyle(GUI.skin.label)
                    { alignment = TextAnchor.MiddleCenter, wordWrap = true, clipping = TextClipping.Overflow };
                if (menuFont != null) towerDefenseFarewellStyle.font = menuFont;
                Color ink = new Color(.08f, .035f, .018f);
                towerDefenseFarewellStyle.normal.textColor = ink;
                towerDefenseFarewellStyle.hover.textColor = ink;
            }
            towerDefenseFarewellStyle.fontSize = fontSize;
            return towerDefenseFarewellStyle;
        }

        private void DrawTowerDefenseFarewell(Rect viewport, float logicalHeight)
        {
            if (!TowerDefenseFarewellActive || towerDefensePresentation == null || viewport.width <= 0f) return;
            float elapsed = Time.unscaledTime - towerDefenseFarewellStartedAt;
            Color color = GUI.color;
            GUI.color = new Color(0f, 0f, 0f, .74f * Mathf.Clamp01(elapsed / .3f));
            GUI.DrawTexture(new Rect(0f, 0f, W, logicalHeight), Texture2D.whiteTexture);
            GUI.color = color;

            Camera camera = Camera.main;
            if (camera == null) return;
            float canvasScale = viewport.width / W;
            Vector2 exit = towerDefenseFarewellFan.RouteFollower.Position;
            Vector3 projected = camera.WorldToScreenPoint(new Vector3(exit.x, exit.y, 0f));
            float exitX = (projected.x - viewport.x) / canvasScale;
            if (TowerDefenseMirrored) exitX = W - exitX;
            float y = (Screen.height - projected.y - viewport.y) / canvasScale - TowerDefenseResponsiveLayout.VisualStageLift;

            // Back in from the side the fan left by, a few words, and out again the same way.
            bool fromLeft = exitX < W * .5f;
            float outside = fromLeft ? -90f : W + 90f, stand = fromLeft ? 125f : W - 125f;
            float leaveAt = TowerDefenseFarewellEnterSeconds + TowerDefenseFarewellTalkSeconds;
            bool entering = elapsed < TowerDefenseFarewellEnterSeconds, leaving = elapsed >= leaveAt;
            bool walking = entering || leaving;
            float x = entering
                ? Mathf.Lerp(outside, stand, Mathf.SmoothStep(0f, 1f, elapsed / TowerDefenseFarewellEnterSeconds))
                : leaving ? Mathf.Lerp(stand, outside,
                    Mathf.SmoothStep(0f, 1f, (elapsed - leaveAt) / TowerDefenseFarewellLeaveSeconds))
                : stand;
            float talked = elapsed - TowerDefenseFarewellEnterSeconds;
            float bob = walking ? -Mathf.Abs(Mathf.Sin(elapsed * 14f)) * 6f : 0f;
            if (!walking && talked < .4f) x += Mathf.Sin(talked * 45f) * 4f;

            Sprite sprite = towerDefensePresentation.FarewellFanSprite(towerDefenseFarewellFan, walking, elapsed);
            if (sprite == null) return;
            float height = TowerDefenseWorldPresentation.FarewellFanHeightLogical(sprite) * TowerDefenseFarewellFanScale;
            float width = height * sprite.rect.width / Mathf.Max(1f, sprite.rect.height);
            // At the height of the exit, but never over the footer's title and cards.
            y = Mathf.Clamp(y, logicalHeight * .34f, logicalHeight * .69f - height * .5f);
            Texture2D texture = sprite.texture;
            Rect source = new Rect(sprite.rect.x / texture.width, sprite.rect.y / texture.height,
                sprite.rect.width / texture.width, sprite.rect.height / texture.height);
            // The walking art faces right; standing uses the front art.
            if (walking && (leaving ? fromLeft : !fromLeft)) source = new Rect(source.xMax, source.y, -source.width, source.height);
            Rect body = new Rect(x - width * .5f, y - height * .5f + bob, width, height);
            GUI.DrawTextureWithTexCoords(body, texture, source, true);
            if (walking) return;

            DrawTowerDefenseAngerMark(new Vector2(x + (fromLeft ? 1f : -1f) * width * .42f, body.y + 14f),
                13f + Mathf.Sin(elapsed * 14f) * 1.5f);
            float pop = Mathf.SmoothStep(.4f, 1f, talked / .18f);
            Rect bubble = new Rect(0f, body.y - 112f, 330f, 104f);
            bubble.x = Mathf.Clamp(x - bubble.width * .5f, 8f, W - bubble.width - 8f);
            Matrix4x4 matrix = GUI.matrix;
            Vector2 anchor = new Vector2(x, bubble.yMax);
            GUI.matrix = matrix * Matrix4x4.TRS(anchor, Quaternion.identity, new Vector3(pop, pop, 1f)) *
                Matrix4x4.TRS(-anchor, Quaternion.identity, Vector3.one);
            DrawTowerDefenseOrderBubbleArt(bubble, fromLeft);
            GUI.Label(new Rect(bubble.x + 14f, bubble.y + 8f, bubble.width - 28f, bubble.height * .7f),
                "¡ME VOY SIN COMER!", TowerDefenseFarewellStyle(27));
            GUI.matrix = matrix;
        }

        /// <summary>The cartoon vein of an angry face: four red corners around an empty cross.</summary>
        private static void DrawTowerDefenseAngerMark(Vector2 center, float size)
        {
            Color color = GUI.color;
            GUI.color = new Color(.9f, .1f, .08f, 1f);
            float gap = size * .28f, thick = size * .28f;
            for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                {
                    float x = sx < 0 ? center.x - size : center.x + gap, y = sy < 0 ? center.y - size : center.y + gap;
                    float innerX = sx < 0 ? center.x - gap - thick : center.x + gap;
                    float innerY = sy < 0 ? center.y - gap - thick : center.y + gap;
                    GUI.DrawTexture(new Rect(x, innerY, size - gap, thick), Texture2D.whiteTexture);
                    GUI.DrawTexture(new Rect(innerX, y, thick, size - gap), Texture2D.whiteTexture);
                }
            GUI.color = color;
        }

        private void DrawRewardShutterCaption(float width, float height, float progress)
        {
            float logo = Mathf.Min(width * (196f / 432f), height * .38f);
            float signWidth = Mathf.Min(width * .8f, height * .5f), signHeight = signWidth * .22f;
            Rect sign = new Rect((width - signWidth) * .5f, height * .5f + logo * .5f + signHeight * .15f, signWidth, signHeight);
            float alpha = Mathf.Clamp01((progress - .52f) / .32f), border = signHeight * .09f, radius = signHeight * .2f;
            Color color = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTexture(sign, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f,
                new Color(.08f, .035f, .018f, alpha), 0f, radius);
            GUI.DrawTexture(new Rect(sign.x + border, sign.y + border, sign.width - border * 2f, sign.height - border * 2f),
                Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, new Color(.98f, .89f, .62f, alpha), 0f, radius - border);
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.Label(sign, rewardShutterCaption, TowerDefenseFarewellStyle(Mathf.RoundToInt(signWidth * .083f)));
            GUI.color = color;
        }
    }
}
