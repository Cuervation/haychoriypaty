using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>Cached outfit palette variants; never resize or regenerate original worker poses.</summary>
    public static class StreetWorkerAppearance
    {
        private static bool IsApronRed(Color c) => c.r > .20f && c.g < c.r*.35f && c.b < c.r*.30f;
        public static Color OutfitColor(Color color, StreetWorkerRole role, float bodyY)
        {
            if (color.a <= .01f || bodyY < .36f || bodyY > .88f) return color;
            if (role == StreetWorkerRole.ParrilleroPremium && color.r > .38f &&
                color.g >= color.r*.78f && color.b >= color.g*.78f &&
                Mathf.Max(color.r,Mathf.Max(color.g,color.b))-Mathf.Min(color.r,Mathf.Min(color.g,color.b)) < .27f)
                return new Color(color.r*.34f, color.g*.60f, color.b*.95f, color.a);
            if (role == StreetWorkerRole.Fernetero && IsApronRed(color))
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
                // Before the apron pass: that one darkens the red apron into the same range as the shirt.
                if (role == StreetWorkerRole.Fernetero)
                    foreach (Rect original in poses)
                        DressFerneteroShirt(pixels, width, height, Scaled(original, width, height, authoredSize));
                foreach (Rect original in poses)
                {
                    Rect pose = Scaled(original, width, height, authoredSize);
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
        private static Rect Scaled(Rect pose, int width, int height, Vector2 authoredSize) =>
            new Rect(pose.x*width/authoredSize.x, pose.y*height/authoredSize.y,
                pose.width*width/authoredSize.x, pose.height*height/authoredSize.y);

        // The Fernetero shares the Cocacolero's drawings, so a mustard shirt tells them apart. Shirt and trousers are the
        // same charcoal: each connected patch counts as shirt by where its middle sits in the pose (the tall first-level
        // server wears it higher than the others). Red that belongs to the apron, or edges the collar, turns black with it.
        private static void DressFerneteroShirt(Color[] pixels, int width, int height, Rect pose)
        {
            int left = Mathf.Max(0,Mathf.FloorToInt(pose.x)), right = Mathf.Min(width,Mathf.CeilToInt(pose.xMax));
            int top = Mathf.Max(0,Mathf.FloorToInt(pose.y)), bottom = Mathf.Min(height,Mathf.CeilToInt(pose.yMax));
            int w = right-left, h = bottom-top;
            if (w <= 0 || h <= 0) return;
            const byte Charcoal = 1, Red = 2, Visited = 3, Shirt = 4, WarmCharcoal = 5;
            var state = new byte[w*h];
            for (int y=0; y<h; y++)
                for (int x=0; x<w; x++)
                {
                    Color c = pixels[(height-1-top-y)*width+left+x];
                    float max = Mathf.Max(c.r,Mathf.Max(c.g,c.b)), min = Mathf.Min(c.r,Mathf.Min(c.g,c.b));
                    if (c.a > .5f && max > .13f && max < .42f && max-min < .075f) // hair shadows are the warmer ones
                        state[y*w+x] = c.r-c.b < .045f ? Charcoal : WarmCharcoal;
                    else if (c.a > .5f && IsApronRed(c)) state[y*w+x] = Red;
                }
            var patch = new int[w*h];
            var shirt = new bool[w*h];
            foreach (byte kind in new[] { Charcoal, Red })
                for (int start=0; start<state.Length; start++)
                {
                    if (state[start] != kind) continue;
                    int count = 1, lowest = 0; long rows = 0;
                    bool edgesShirt = false;
                    patch[0] = start; state[start] = Visited;
                    for (int next=0; next<count; next++)
                    {
                        int at = patch[next], x = at%w, y = at/w;
                        rows += y; lowest = Mathf.Max(lowest,y);
                        if (kind == Red && !edgesShirt) edgesShirt = Near(shirt,w,h,x,y);
                        if (x > 0 && state[at-1] == kind) { state[at-1] = Visited; patch[count++] = at-1; }
                        if (x < w-1 && state[at+1] == kind) { state[at+1] = Visited; patch[count++] = at+1; }
                        if (y > 0 && state[at-w] == kind) { state[at-w] = Visited; patch[count++] = at-w; }
                        if (y < h-1 && state[at+w] == kind) { state[at+w] = Visited; patch[count++] = at+w; }
                    }
                    if (kind == Charcoal)
                    {
                        // Hair shadows end above the shoulders; trousers seen between the apron ties start below the chest.
                        float first = (top+start/w-pose.y)/pose.height, last = (top+lowest-pose.y)/pose.height;
                        float middle = (top+(float)rows/count-pose.y)/pose.height;
                        if (count < w*h*.0015f || first > .46f || last < .28f || middle > .57f) continue;
                        for (int i=0; i<count; i++) shirt[patch[i]] = true;
                    }
                    else if (edgesShirt || (top+lowest-pose.y)/pose.height >= .36f)
                        for (int i=0; i<count; i++) state[patch[i]] = Shirt; // apron red above the band the apron pass covers
                }
            // Warm folds inside the shirt: take the ones touching it, so they do not stay as grey freckles.
            for (int pass=0; pass<3; pass++)
            {
                var grow = new System.Collections.Generic.List<int>();
                for (int at=0; at<state.Length; at++)
                {
                    int x = at%w, y = at/w;
                    if (!shirt[at] && state[at] == WarmCharcoal && ((x > 0 && shirt[at-1]) || (x < w-1 && shirt[at+1]) ||
                        (y > 0 && shirt[at-w]) || (y < h-1 && shirt[at+w]))) grow.Add(at);
                }
                foreach (int at in grow) shirt[at] = true;
            }
            for (int at=0; at<state.Length; at++)
            {
                int x = at%w, y = at/w, i = (height-1-top-y)*width+left+x;
                float bodyY = (top+y-pose.y)/pose.height;
                Color c = pixels[i];
                if (shirt[at] && bodyY <= .66f)
                {
                    float shade = Mathf.Min(1.12f, c.r/.245f);
                    pixels[i] = new Color(.93f*shade, .69f*shade, .12f*shade, c.a);
                }
                else if (state[at] == Shirt && bodyY < .36f)
                    pixels[i] = new Color(c.r*.16f, c.r*.17f, c.r*.18f, c.a);
            }
        }
        private static bool Near(bool[] mask, int w, int h, int x, int y)
        {
            for (int ny=Mathf.Max(0,y-4); ny<=Mathf.Min(h-1,y+4); ny++)
                for (int nx=Mathf.Max(0,x-4); nx<=Mathf.Min(w-1,x+4); nx++)
                    if (mask[ny*w+nx]) return true;
            return false;
        }
    }
}
