using UnityEngine;

namespace HayChoriYPaty
{
    public sealed partial class StreetView
    {
        // The cleaned full master remains authoritative. Animate its own local
        // pixels, never the older sign cutouts or painted/runtime sparkle overlays.
        internal static int HubSignageAnimationCount => HubArtworkActions.Length;
#if UNITY_EDITOR
        private float hubSignageAnimationTimeForTesting = -1f;
#endif
        private static Rect HubSignagePatchSourceBounds(int action)
        {
            switch (action)
            {
                case HubRankingAction: return new Rect(479f, 440f, 250f, 143f);
                case HubPlayAction: return new Rect(112f, 827f, 242f, 133f);
                case HubMarketAction: return new Rect(78f, 1194f, 315f, 151f);
                case HubBadgesAction: return new Rect(585f, 827f, 256f, 162f);
                default: return Rect.zero;
            }
        }

        // Preserve the canonical artwork anchors used by the hub layout contract.
        internal static Rect HubSignageArtworkSourceBounds(int signIndex) =>
            HubArtActionSourceRect(signIndex == 0 ? HubMarketAction : signIndex == 1 ? HubBadgesAction : 0);

        internal static float HubSignagePulseScale(int action, float elapsed, bool pressed)
        {
            int index = System.Array.IndexOf(HubArtworkActions, action);
            if (index < 0) return 1f;
            if (pressed) return .95f;
            float pulse = .5f - .5f * Mathf.Cos(elapsed * (Mathf.PI * 2f / 2.8f) + index * Mathf.PI * .5f);
            return 1f + .08f * pulse;
        }

        internal static Rect HubSignagePulseBounds(int action, float elapsed, bool pressed)
        {
            Rect source = HubSignagePatchSourceBounds(action);
            float scale = HubSignagePulseScale(action, elapsed, pressed);
            return new Rect(source.center.x - source.width * scale * .5f,
                source.center.y - source.height * scale * .5f, source.width * scale, source.height * scale);
        }

        // The complete animated envelope is a stable target: never chase a moving
        // button, and a press/release remains valid at either end of its pulse.
        internal static Rect HubSignageTouchSourceBounds(int action)
        {
            Rect source = HubSignagePatchSourceBounds(action);
            return new Rect(source.center.x - source.width * 1.08f * .5f,
                source.center.y - source.height * 1.08f * .5f, source.width * 1.08f, source.height * 1.08f);
        }

        private void DrawHubSignage()
        {
            if (Event.current == null || Event.current.type != EventType.Repaint || hubBackdrop == null) return;
            float elapsed = Time.unscaledTime;
#if UNITY_EDITOR
            if (hubSignageAnimationTimeForTesting >= 0f) elapsed = hubSignageAnimationTimeForTesting;
#endif
            Matrix4x4 previousMatrix = GUI.matrix;
            Color previousColor = GUI.color;
            try
            {
                GUI.matrix = Matrix4x4.identity;
                GUI.color = Color.white;
                Vector2 screenSize = new Vector2(Screen.width, Screen.height);
                foreach (int action in HubArtworkActions)
                {
                    Rect animated = HubSignagePulseBounds(action, elapsed, pressedAction == action);
                    GUI.DrawTexture(HubLayeredArtworkScreenRect(animated, screenSize), HubSignageSprite(action),
                        ScaleMode.StretchToFill, true);
                }
            }
            finally { GUI.matrix = previousMatrix; GUI.color = previousColor; }
        }

        // Only the sign itself may grow: a rectangular cutout drags the wall and fence around it, and their
        // misaligned copy showed as a box around the sign. Outlines are in patch-local master pixels.
        private static Vector2[] HubSignageOutline(int action)
        {
            float[] p;
            switch (action)
            {
                case HubRankingAction:
                    p = new[] { 16.5f,27f, 21f,22f, 28f,19f, 217.5f,4.5f, 223.5f,7f, 227f,12.5f, 227f,57f, 237.5f,58f,
                        240.5f,62.5f, 241.5f,106f, 239f,112f, 234.5f,114f, 15.5f,130f, 10.5f,128f, 7.5f,123f, 6.5f,81f,
                        10f,78.5f, 16f,77.5f }; break;
                case HubPlayAction:
                    p = new[] { 12f,54f, 14f,48f, 21f,42f, 217.5f,12.5f, 223f,14f, 226.5f,19f, 228f,72.5f, 226f,78f,
                        221f,81.5f, 26f,121f, 20f,120f, 16f,116f, 11f,58f }; break;
                case HubMarketAction:
                    p = new[] { 9.5f,24f, 12f,19f, 18f,15.5f, 24f,16f, 295f,64.5f, 301f,68f, 304f,74f, 303f,136f,
                        300f,141.5f, 294f,143.5f, 285f,142.5f, 17.5f,105f, 12.5f,102f, 10f,96f }; break;
                case HubBadgesAction:
                    p = new[] { 27f,11f, 42.5f,22f, 75f,36f, 112.5f,45f, 140f,48.5f, 175f,45f, 215f,35f, 227f,40f,
                        231f,71f, 233f,105f, 230f,140f, 222.5f,141.5f, 190f,147.5f, 147.5f,154.5f, 105f,155.5f,
                        65f,150f, 30f,135f, 10f,114f, 9f,105f, 15f,75f, 19f,45f, 22.5f,20f }; break;
                default: return System.Array.Empty<Vector2>();
            }
            var outline = new Vector2[p.Length / 2];
            for (int i = 0; i < outline.Length; i++) outline[i] = new Vector2(p[i * 2], p[i * 2 + 1]);
            return outline;
        }

        private static float HubSignageCoverage(Vector2[] outline, Vector2 point)
        {
            bool inside = false;
            float nearest = float.MaxValue;
            for (int i = 0, j = outline.Length - 1; i < outline.Length; j = i++)
            {
                Vector2 a = outline[j], b = outline[i], edge = b - a;
                if ((a.y > point.y) != (b.y > point.y) && point.x < a.x + edge.x * (point.y - a.y) / edge.y)
                    inside = !inside;
                float along = Mathf.Clamp01(Vector2.Dot(point - a, edge) / Mathf.Max(.0001f, edge.sqrMagnitude));
                nearest = Mathf.Min(nearest, (point - a - edge * along).magnitude);
            }
            return Mathf.Clamp01(.5f + (inside ? nearest : -nearest) / 1.5f);
        }

        private readonly System.Collections.Generic.Dictionary<int, Texture2D> hubSignageSprites =
            new System.Collections.Generic.Dictionary<int, Texture2D>();

        // Built once from the live master (which is not CPU readable), so no second copy of the art is shipped.
        private Texture2D HubSignageSprite(int action)
        {
            if (hubSignageSprites.TryGetValue(action, out Texture2D sprite) && sprite != null) return sprite;
            Rect source = HubSignagePatchSourceBounds(action);
            int width = Mathf.RoundToInt(source.width), height = Mathf.RoundToInt(source.height);
            RenderTexture target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32,
                RenderTextureReadWrite.sRGB);
            RenderTexture previous = RenderTexture.active;
            sprite = new Texture2D(width, height, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            try
            {
                Graphics.Blit(hubBackdrop, target,
                    new Vector2(source.width / HubLayeredCanvasWidth, source.height / HubLayeredCanvasHeight),
                    new Vector2(source.x / HubLayeredCanvasWidth, 1f - source.yMax / HubLayeredCanvasHeight));
                RenderTexture.active = target;
                sprite.ReadPixels(new Rect(0f, 0f, width, height), 0, 0);
                Color32[] pixels = sprite.GetPixels32();
                Vector2[] outline = HubSignageOutline(action);
                for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                    // Texture rows run bottom-up; the outline is authored top-down.
                    pixels[y * width + x].a = (byte)Mathf.RoundToInt(255f *
                        HubSignageCoverage(outline, new Vector2(x + .5f, height - y - .5f)));
                sprite.SetPixels32(pixels);
                sprite.Apply(false, true);
            }
            finally { RenderTexture.active = previous; RenderTexture.ReleaseTemporary(target); }
            hubSignageSprites[action] = sprite;
            return sprite;
        }

        partial void ReleaseHubSignageResources();
        partial void ReleaseHubSignageResources()
        {
            foreach (Texture2D sprite in hubSignageSprites.Values)
                if (sprite != null) { if (Application.isPlaying) Destroy(sprite); else DestroyImmediate(sprite); }
            hubSignageSprites.Clear();
        }
    }
}
