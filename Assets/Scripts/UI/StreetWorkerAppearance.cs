using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>Cached outfit palette variants; never resize or regenerate original worker poses.</summary>
    public static class StreetWorkerAppearance
    {
        public static Color OutfitColor(Color color, StreetWorkerRole role, float bodyY)
        {
            if (color.a <= .01f || bodyY < .36f || bodyY > .88f) return color;
            if (role == StreetWorkerRole.ParrilleroPremium && color.r > .38f &&
                color.g >= color.r*.78f && color.b >= color.g*.78f &&
                Mathf.Max(color.r,Mathf.Max(color.g,color.b))-Mathf.Min(color.r,Mathf.Min(color.g,color.b)) < .27f)
                return new Color(color.r*.34f, color.g*.60f, color.b*.95f, color.a);
            if (role == StreetWorkerRole.Fernetero && color.r > .20f && color.g < color.r*.35f && color.b < color.r*.30f)
                return new Color(color.r*.16f, color.r*.17f, color.r*.18f, color.a);
            // Recolor only light neutral apron/workwear pixels forest green. Keep skin,
            // face, dark outlines and transparent atlas padding byte-for-byte unchanged.
            if (role == StreetWorkerRole.Mozo && bodyY > .36f && bodyY < .88f && color.r > .38f &&
                color.g >= color.r*.78f && color.b >= color.g*.78f &&
                Mathf.Max(color.r,Mathf.Max(color.g,color.b))-Mathf.Min(color.r,Mathf.Min(color.g,color.b)) < .27f)
                return new Color(color.r*.17f, color.g*.42f, color.b*.23f, color.a);
            return color;
        }
        public static Texture2D CreateVariant(Texture2D source, StreetWorkerRole role, Rect[] poses, Vector2 authoredSize)
        {
            if (source == null) return null;
            // Texture.width/height are native calls: reading them per pixel cost ~7 million calls per variant (about a
            // second and a half frozen on a phone when a round starts), so read them once.
            int width = source.width, height = source.height;
            RenderTexture previous = RenderTexture.active;
            RenderTexture staging = RenderTexture.GetTemporary(width,height,0,RenderTextureFormat.ARGB32);
            var result = new Texture2D(width,height,TextureFormat.RGBA32,false);
            try
            {
                Graphics.Blit(source,staging);
                RenderTexture.active = staging;
                result.ReadPixels(new Rect(0,0,width,height),0,0);
                Color[] pixels = result.GetPixels();
                foreach (Rect original in poses)
                {
                    Rect pose = new Rect(original.x*width/authoredSize.x,original.y*height/authoredSize.y,
                        original.width*width/authoredSize.x,original.height*height/authoredSize.y);
                    int firstY = Mathf.Max(0,Mathf.FloorToInt(pose.y)), endY = Mathf.Min(height,Mathf.CeilToInt(pose.yMax));
                    int firstX = Mathf.Max(0,Mathf.FloorToInt(pose.x)), endX = Mathf.Min(width,Mathf.CeilToInt(pose.xMax));
                    for (int topY=firstY; topY<endY; topY++)
                    {
                        float bodyY = (topY-pose.y)/pose.height;
                        // OutfitColor returns every pixel unchanged outside this body band: skip those rows entirely.
                        if (bodyY < .36f || bodyY > .88f) continue;
                        int row = (height-1-topY)*width;
                        for (int x=firstX; x<endX; x++)
                            pixels[row+x]=OutfitColor(pixels[row+x],role,bodyY);
                    }
                }
                result.SetPixels(pixels); result.Apply(false,true);
                result.name=source.name+"-"+role; result.filterMode=source.filterMode; result.wrapMode=TextureWrapMode.Clamp;
                return result;
            }
            finally { RenderTexture.active=previous; RenderTexture.ReleaseTemporary(staging); }
        }
    }
}
