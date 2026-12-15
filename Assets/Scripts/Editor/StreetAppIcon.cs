#if UNITY_EDITOR && UNITY_ANDROID
using System.IO;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEngine;

namespace HayChoriYPaty.Editor
{
    /// <summary>Reuse the exact presentation logo in adaptive launcher icons without repainting it.</summary>
    public sealed class StreetAppIcon : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 100;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            // Unity passes the unityLibrary root; resources belong to its sibling launcher.
            string launcher = Path.GetFullPath(Path.Combine(path, "../launcher"));
            string logo = Path.Combine(Application.dataPath, "Art/Street/Resources/street-logo.png");
            if (!Directory.Exists(launcher) || !File.Exists(logo))
                throw new BuildFailedException("Hay Chori y Paty app icon: launcher or presentation logo missing.");

            string resources = Path.Combine(launcher, "src/main/res");
            string artwork = Path.Combine(resources, "drawable-nodpi");
            string drawables = Path.Combine(resources, "drawable");
            string adaptive = Path.Combine(resources, "mipmap-anydpi-v26");
            string values = Path.Combine(resources, "values");
            Directory.CreateDirectory(artwork);
            Directory.CreateDirectory(drawables);
            Directory.CreateDirectory(adaptive);
            Directory.CreateDirectory(values);

            // Native XML supplies padding/scale. The logo art is unchanged, only its launcher copy is downsampled:
            // the 108 dp adaptive canvas is 432 px at xxxhdpi and the badge fills 60% of it (~260 px), so the
            // 1274 px original (1.7 MB in the APK) is shipped at 512 px wide (2026-12-15).
            File.WriteAllBytes(Path.Combine(artwork, "hay_chori_paty_logo.png"), LauncherLogoPng(File.ReadAllBytes(logo)));
            File.WriteAllText(Path.Combine(drawables, "hay_chori_paty_foreground.xml"), ForegroundXml);
            File.WriteAllText(Path.Combine(values, "hay_chori_paty_icon.xml"), BackgroundXml);
            File.WriteAllText(Path.Combine(adaptive, "app_icon.xml"), AdaptiveXml);
        }

        internal const int LauncherLogoWidth = 512;

        /// <summary>Area-averaged (box filter, premultiplied alpha) copy of the logo at most LauncherLogoWidth wide.
        /// CPU only, so it also works in batch builds without a graphics device.</summary>
        internal static byte[] LauncherLogoPng(byte[] sourcePng)
        {
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!source.LoadImage(sourcePng)) throw new BuildFailedException("Hay Chori y Paty app icon: logo PNG unreadable.");
                int sw = source.width, sh = source.height;
                if (sw <= LauncherLogoWidth) return sourcePng;
                int tw = LauncherLogoWidth, th = Mathf.Max(1, Mathf.RoundToInt(sh * (float)tw / sw));
                Color32[] src = source.GetPixels32();
                var dst = new Color32[tw * th];
                float sx = (float)sw / tw, sy = (float)sh / th;
                for (int y = 0; y < th; y++)
                {
                    float y0 = y * sy, y1 = y0 + sy;
                    for (int x = 0; x < tw; x++)
                    {
                        float x0 = x * sx, x1 = x0 + sx, r = 0f, g = 0f, b = 0f, a = 0f, weight = 0f;
                        for (int py = (int)y0; py < Mathf.Min(sh, Mathf.CeilToInt(y1)); py++)
                        {
                            float wy = Mathf.Min(y1, py + 1) - Mathf.Max(y0, py);
                            for (int px = (int)x0; px < Mathf.Min(sw, Mathf.CeilToInt(x1)); px++)
                            {
                                float w = wy * (Mathf.Min(x1, px + 1) - Mathf.Max(x0, px));
                                Color32 c = src[py * sw + px];
                                float alpha = c.a / 255f * w;
                                r += c.r * alpha; g += c.g * alpha; b += c.b * alpha; a += alpha; weight += w;
                            }
                        }
                        float outA = weight > 0f ? a / weight : 0f;
                        dst[y * tw + x] = a > 0f
                            ? new Color32((byte)Mathf.Clamp(Mathf.RoundToInt(r / a), 0, 255), (byte)Mathf.Clamp(Mathf.RoundToInt(g / a), 0, 255),
                                (byte)Mathf.Clamp(Mathf.RoundToInt(b / a), 0, 255), (byte)Mathf.Clamp(Mathf.RoundToInt(outA * 255f), 0, 255))
                            : new Color32(0, 0, 0, 0);
                    }
                }
                var result = new Texture2D(tw, th, TextureFormat.RGBA32, false);
                try { result.SetPixels32(dst); result.Apply(false); return result.EncodeToPNG(); }
                finally { Object.DestroyImmediate(result); }
            }
            finally { Object.DestroyImmediate(source); }
        }

        // A 60% wide inset preserves the entire circular badge within the adaptive mask.
        // Height follows the original 1274x1235 aspect ratio instead of stretching to a square.
        private const string ForegroundXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<inset xmlns:android=""http://schemas.android.com/apk/res/android""
    android:insetLeft=""20%"" android:insetRight=""20%""
    android:insetTop=""20.92%"" android:insetBottom=""20.92%"">
    <bitmap android:src=""@drawable/hay_chori_paty_logo""
        android:gravity=""fill"" android:filter=""true"" />
</inset>
";
        private const string BackgroundXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<resources>
    <color name=""hay_chori_paty_icon_background"">#FFF1D0</color>
</resources>
";
        private const string AdaptiveXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<adaptive-icon xmlns:android=""http://schemas.android.com/apk/res/android"">
    <background android:drawable=""@color/hay_chori_paty_icon_background"" />
    <foreground android:drawable=""@drawable/hay_chori_paty_foreground"" />
</adaptive-icon>
";
    }
}
#endif
