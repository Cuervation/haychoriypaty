using System.Collections.Generic;
using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>Catalog-derived kitchen geometry shared by rendering, pickup points, and worker routes.</summary>
    public sealed class StreetKitchenLayout
    {
        public const float SourceWidth = 760f;
        public const float Scale = StreetSceneLayout.Width / SourceWidth;
        public const float TiledPlayfieldBottom = 665f;
        public const float ActivePlayfieldBottom = TiledPlayfieldBottom + 70f;
        public const float GrillBottomClearance = 5f;
        public const float GrillVerticalGap = 4f;
        public const float TableWidth = 196f * Scale, TableHeight = 98f * Scale;
        // Food tables use a compact, separate board-and-trestle composition while keeping
        // the same front/service edge used by workers and deposits.
        public const float SandwichTableHeight = 80f;
        public const float TableSolidBaseDepth = 20f * Scale;
        public const float BarrelAuthoredWidth = 72f * 1.15f * 1.10f, BarrelAuthoredHeight = 117.6f;
        public const float BarrelWidth = BarrelAuthoredWidth * Scale, BarrelHeight = BarrelAuthoredHeight * Scale;
        public const float StandardGrillWidth = 352f * Scale, StandardGrillHeight = 117.3333f * Scale;
        public const float TableY = TiledPlayfieldBottom - GrillBottomClearance - StandardGrillHeight - TableHeight - GrillVerticalGap;
        // Align taller barrels to table bottoms so the complete row shares its grill clearance.
        public const float BarrelY = TableY + TableHeight - BarrelHeight;
        public const float WorkerLaneY = 450f;
        public const int MaxCookStationsPerGrill = 4;
        /// <summary>Distance between neighbouring cook deposit slots on one table edge (above the 28 px foot clearance).</summary>
        public const float DepositSlotSpacing = 30f;
        public const float TablePickupY = TableY + 36f;
        public const float GrillPickupY = TableY + TableHeight + GrillVerticalGap + 14.4f;
        // Cocacoleros step the final two points forward and meet the visible barrel front edge.
        public const float BarrelPickupClearance = 0f;
        public const float BarrelPickupY = BarrelY - BarrelPickupClearance;
        // Keep the logical post outside the grill; the renderer compensates for the remaining art gap.
        public const float GrillWorkClearance = 2f;
        // Anchor the rendered cook near the fitted grill's rear/cook-side edge so the
        // feet meet the cooking line while the upper body remains visible. Route post stays put.
        public const float GrillVisualContactDepth = .30f;
        // The imported empty-grill Sprite rect is 2131x606 px; FitStation preserves
        // that 3.516:1 artwork inside the 3:1 logical bounds, leaving top/bottom padding.
        private const float GrillArtworkAspect = 2131f / 606f;
        public const float TableSandwichScale = 1.5f, PremiumTableSandwichScaleMultiplier = 1.10f;
        private const float TableSandwichDisplayScale = .72f;
        public const float SandwichVisualScaleMultiplier = 1.10f;
        public const float SandwichTableTopDepthRatio = .35f;
        public const float CompactSandwichGap = 1.25f;
        // Trimmed empty-table sprite is 1727 x 740; match Fernet visually, not its padded logical bounds.
        private const float FernetArtworkAspect = 1727f / 740f;
        private const float TableSandwichWoodTopDepth = SandwichTableTopDepthRatio;
        public const float SandwichTableSupportWidthFraction = .23f;
        public const float SandwichTableSupportCenterFraction = .14f;
        public const float SandwichTableSupportOverlap = .6f;
        private const float TableSandwichStackStep = .75f, TableSandwichMaxStackOffset = 6f;
        public const float GrillBottomLimit = TiledPlayfieldBottom - GrillBottomClearance;
        private const float GrillSurfaceTop = .115f, GrillSurfaceBottom = .46f;
        private const float GrillBackLeft = .145f, GrillBackRight = .855f;
        private const float GrillFrontLeft = .035f, GrillFrontRight = .965f;

        private readonly bool hasNormal, hasPremium, hasFernet, hasCoca, hasBeer;
        private readonly bool activeCooks;
        private float LayoutTableY => TableY;
        private float LayoutSandwichTableY => LayoutTableY + TableHeight - SandwichTableHeight;
        private float LayoutBarrelY => LayoutTableY + TableHeight - BarrelHeight;
        public float PlayfieldBottom => activeCooks ? ActivePlayfieldBottom : TiledPlayfieldBottom;
        private float LayoutGrillGap => activeCooks ? 70f : GrillVerticalGap;
        private readonly Rect normalTable, premiumTable, fernetTable, cocaBarrel, beerBarrel;
        private readonly Rect normalGrill, premiumGrill;
        // Route obstacles describe the actual solid bases expanded by the worker's 36x12 foot collider.
        private readonly List<Rect> routeObstacles = new List<Rect>();
        private readonly List<Vector2> routeVertices = new List<Vector2>();
        private const float RouteClearance = 0f;
        private const float RouteVertexOffset = .05f;
        private static readonly Vector2[] BarrelDrinkScatter =
        {
            new Vector2(.18f, .055f), new Vector2(.31f, .085f), new Vector2(.44f, .05f),
            new Vector2(.57f, .095f), new Vector2(.70f, .06f), new Vector2(.82f, .085f),
            new Vector2(.22f, .15f), new Vector2(.35f, .18f), new Vector2(.48f, .145f),
            new Vector2(.61f, .18f), new Vector2(.74f, .15f), new Vector2(.84f, .17f)
        };
        private static readonly float[] BarrelDrinkRotations = { -18f, 64f, 6f, -72f, 28f, 95f, -38f, 12f, 72f, -5f, 106f, 43f };

        public bool HasNormalGrill { get { return hasNormal; } }
        public bool HasPremiumGrill { get { return hasPremium; } }
        public bool HasNormalTable { get { return hasNormal; } }
        public bool HasPremiumTable { get { return hasPremium; } }
        public bool HasFernetTable { get { return hasFernet; } }
        public bool HasCocaBarrel { get { return hasCoca; } }
        public bool HasBeerBarrel { get { return hasBeer; } }
        public bool NarrowGrills { get; private set; }
        /// <summary>Sandwich tables three quarters as wide (one column of sandwiches per product): they come with the narrow grills (La Renga, and Los Redondos' active kitchen).</summary>
        public bool NarrowTables { get; private set; }
        /// <summary>
        /// Tower Defense on La Renga's C-shaped fence (2026-11-23): drinks are taken from the barrel's right side, with the workers
        /// spread upward along it, exactly as in the narrow (La Renga) layout, without changing any size or the food capacity.
        /// </summary>
        public bool SideBarrelPickup { get; set; }
        public bool BarrelsFromTheSide { get { return NarrowGrills || NarrowTables || SideBarrelPickup; } }
        /// <summary>The barrel stack is left of the tables and its side pickup is on the barrel's left (Los Redondos).</summary>
        public bool BarrelsBeforeTables { get; private set; }
        /// <summary>Top edge of the span the kitchen is fitted with (narrow layout only; 0 = use the pieces).</summary>
        public float KitchenSpanTop { get; private set; }
        public Rect NormalGrillBounds { get { return normalGrill; } }
        public Rect PremiumGrillBounds { get { return premiumGrill; } }
        public Rect NormalTableBounds { get { return normalTable; } }
        public Rect PremiumTableBounds { get { return premiumTable; } }
        public Rect FernetTableBounds { get { return fernetTable; } }
        public Rect BeerBarrelBounds { get { return beerBarrel; } }
        public Rect CocaBarrelBounds { get { return cocaBarrel; } }

        public StreetKitchenLayout(int[] availableProducts) : this(availableProducts, false) { }

        public StreetKitchenLayout(int[] availableProducts, bool activeCooks) : this(availableProducts, activeCooks, false) { }

        /// <summary>When <paramref name="narrowGrills"/> is true the grills hold two columns less of food: 2 instead of 3 per product on a shared grill, 4 instead of 6 for a solo Bondiola row.</summary>
        public StreetKitchenLayout(int[] availableProducts, bool activeCooks, bool narrowGrills) : this(availableProducts, activeCooks, narrowGrills, false) { }

        /// <summary>
        /// <paramref name="barrelsBeforeTables"/> (Los Redondos, 2026-11-25): the barrel stack stands to the LEFT of the tables instead of the right and is
        /// served from its left side, so the table row can sit against the right margin of the pocket and the free lane stays on the other side.
        /// </summary>
        public StreetKitchenLayout(int[] availableProducts, bool activeCooks, bool narrowGrills, bool barrelsBeforeTables)
        {
            this.activeCooks = activeCooks;
            BarrelsBeforeTables = barrelsBeforeTables;
            NarrowGrills = narrowGrills;
            NarrowTables = narrowGrills;
            bool[] available = new bool[7];
            if (availableProducts != null)
                for (int i = 0; i < availableProducts.Length; i++)
                    if (availableProducts[i] >= 0 && availableProducts[i] < available.Length) available[availableProducts[i]] = true;

            hasNormal = available[0] || available[1];
            hasPremium = available[2] || available[3];
            hasCoca = available[4];
            hasFernet = available[5];
            hasBeer = available[6];
            Rect normal, premium, fernet, coca, beer;
            PackUpperRow(out normal, out premium, out fernet, out coca, out beer);
            // La Renga: the sandwich tables are three quarters as wide (one column of sandwiches per product instead of two). They keep
            // Ferro's separation (26.4), the barrels sit NarrowTableBarrelGap from the right table and next to each other
            // with Ferro's own separation, as in the original row.
            if (NarrowTables && hasNormal && hasPremium)
            {
                float tableGap = premium.xMin - normal.xMax;
                float barrelGap = hasCoca && hasBeer ? beer.xMin - coca.xMax : tableGap;
                normal.width *= NarrowTableWidthFraction;
                premium.width *= NarrowTableWidthFraction;
                premium.x = normal.xMax + tableGap;
                // The Fernet table is narrowed like the sandwich tables: with it the row (and the barrels' side pickup lane) would not fit the pocket.
                if (hasFernet) { fernet.width *= NarrowTableWidthFraction; fernet.x = premium.xMax + tableGap; }
                if (BarrelsBeforeTables && hasCoca)
                {
                    // The barrels take the left end of the row (where the normal table started) and the tables slide right by the barrels' width.
                    float rowStart = normal.xMin, shift = coca.width * NarrowBarrelScale + FernetBarrelGap;
                    normal.x += shift; premium.x += shift; if (hasFernet) fernet.x += shift;
                    coca.x = rowStart;
                }
                else if (hasCoca) coca.x = hasFernet ? fernet.xMax + FernetBarrelGap : premium.xMax + NarrowTableBarrelGap;
                // The barrels are 15% smaller, standing on the same base line as before.
                float spanTop = Mathf.Min(hasCoca ? coca.yMin : float.MaxValue, hasBeer ? beer.yMin : float.MaxValue);
                if (hasCoca) coca = ShrinkBarrel(coca);
                if (hasBeer) beer = ShrinkBarrel(beer);
                if (hasCoca && hasBeer)
                {
                    // The beer barrel stands on top of the Coca barrel and both are served from the right. The kitchen keeps the
                    // vertical span it had with a single row of barrels, so nothing else moves.
                    KitchenSpanTop = spanTop;
                    beer.x = coca.x;
                    beer.y = coca.yMin - beer.height - NarrowBarrelStackGap;
                }
            }
            normalTable = normal; premiumTable = premium; fernetTable = fernet; cocaBarrel = coca; beerBarrel = beer;
            Rect normalG, premiumG;
            PackGrills(out normalG, out premiumG);
            if (narrowGrills)
            {
                normalG = ShrinkToFitFood(normalG); premiumG = ShrinkToFitFood(premiumG);
                // The grills are aligned to the left edge of the sandwich tables and sit 3 layout px apart.
                if (hasNormal) normalG.x = normalTable.xMin;
                if (hasNormal && hasPremium)
                    premiumG.x = normalG.xMax + NarrowGrillGap;
            }
            normalGrill = normalG; premiumGrill = premiumG;
            if (BarrelsBeforeTables && hasNormal && hasPremium)
            {
                // The row of tables (with the barrels in front of it) ends where the grills end, so both stand against the same right margin.
                float tablesRight = Mathf.Max(normalTable.xMax, Mathf.Max(premiumTable.xMax, hasFernet ? fernetTable.xMax : float.NegativeInfinity));
                float slide = Mathf.Max(0f, premiumGrill.xMax - tablesRight);
                if (slide > 0f)
                {
                    normalTable = SlideRight(normalTable, slide); premiumTable = SlideRight(premiumTable, slide);
                    if (hasFernet) fernetTable = SlideRight(fernetTable, slide);
                    if (hasCoca) cocaBarrel = SlideRight(cocaBarrel, slide);
                    if (hasBeer) beerBarrel = SlideRight(beerBarrel, slide);
                }
            }
            BuildRouteGeometry(available);
        }

        /// <summary>
        /// Narrow grills (two columns less of food) shrink the grill itself so its food fills it: the surface half then holds two
        /// 36.4 px sausage columns edge to edge. Same centre and same top edge, so the cook strip under the tables is unchanged.
        /// </summary>
        public const float NarrowGrillScale = .73f, NarrowBarrelScale = .85f;
        private static Rect SlideRight(Rect rect, float distance) { rect.x += distance; return rect; }
        private static Rect ShrinkBarrel(Rect barrel)
        {
            float width = barrel.width * NarrowBarrelScale, height = barrel.height * NarrowBarrelScale;
            return new Rect(barrel.x, barrel.yMax - height, width, height);
        }
        public const float NarrowGrillGap = 3f;
        /// <summary>Los Redondos (with a Fernet table): the barrels stand almost against it (3 px), 2026-11-25.</summary>
        public const float FernetBarrelGap = 3f;
        public const float NarrowTableBarrelGap = 23.4f, NarrowTableWidthFraction = .75f, NarrowBarrelStackGap = 1f, NarrowBarrelSideStandoff = 24f;
        private static Rect ShrinkToFitFood(Rect grill)
        {
            if (grill.width <= 0f) return grill;
            float width = grill.width * NarrowGrillScale, height = grill.height * NarrowGrillScale;
            return new Rect(grill.center.x - width * .5f, grill.y, width, height);
        }

        private void PackUpperRow(out Rect normal, out Rect premium, out Rect fernet, out Rect coca, out Rect beer)
        {
            int count = (hasNormal ? 1 : 0) + (hasPremium ? 1 : 0) + (hasFernet ? 1 : 0) + (hasCoca ? 1 : 0) + (hasBeer ? 1 : 0);
            float totalWidth = ((hasNormal ? 196f : 0f) + (hasPremium ? 196f : 0f) + (hasFernet ? 196f : 0f)
                + (hasCoca ? BarrelAuthoredWidth : 0f) + (hasBeer ? BarrelAuthoredWidth : 0f));
            float gap = count > 0 ? (SourceWidth - totalWidth) / (count + 1) : 0f;
            float x = gap;
            normal = PlaceUpper(ref x, gap, hasNormal, 196f, LayoutSandwichTableY, SandwichTableHeight);
            premium = PlaceUpper(ref x, gap, hasPremium, 196f, LayoutSandwichTableY, SandwichTableHeight);
            fernet = PlaceUpper(ref x, gap, hasFernet, 196f, LayoutTableY, TableHeight);
            coca = PlaceUpper(ref x, gap, hasCoca, BarrelAuthoredWidth, LayoutBarrelY, BarrelHeight);
            beer = PlaceUpper(ref x, gap, hasBeer, BarrelAuthoredWidth, LayoutBarrelY, BarrelHeight);
        }

        private Rect PlaceUpper(ref float x, float gap, bool active, float nativeWidth, float y, float height)
        {
            if (!active) return Rect.zero;
            float scaledWidth = nativeWidth * Scale;
            Rect result = new Rect(x * Scale, y, scaledWidth, height);
            x += nativeWidth + gap;
            return result;
        }

        private void PackGrills(out Rect normal, out Rect premium)
        {
            bool active = hasNormal || hasPremium;
            if (!active) { normal = premium = Rect.zero; return; }

            float upperBottom = LayoutTableY;
            if (hasNormal) upperBottom = Mathf.Max(upperBottom, normalTable.yMax);
            if (hasPremium) upperBottom = Mathf.Max(upperBottom, premiumTable.yMax);
            if (hasFernet) upperBottom = Mathf.Max(upperBottom, fernetTable.yMax);
            if (hasCoca) upperBottom = Mathf.Max(upperBottom, cocaBarrel.yMax);
            if (hasBeer) upperBottom = Mathf.Max(upperBottom, beerBarrel.yMax);
            // Keep the entire station block between the requested four-point upper and two-point lower margins.
            float grillY = upperBottom + LayoutGrillGap;
            float nativeWidth = 352f;
            if (hasNormal && hasPremium)
            {
                normal = new Rect(14f * Scale, grillY, StandardGrillWidth, StandardGrillHeight);
                premium = new Rect(394f * Scale, grillY, StandardGrillWidth, StandardGrillHeight);
                return;
            }
            float availableHeight = Mathf.Max(0f, PlayfieldBottom - GrillBottomClearance - grillY);
            nativeWidth = Mathf.Min(SourceWidth - 28f, availableHeight / Scale * 3f);
            float width = nativeWidth * Scale;
            float height = width / 3f;
            float x = (StreetSceneLayout.Width - width) * .5f;
            Rect only = new Rect(x, grillY, width, height);
            if (hasNormal) { normal = only; premium = Rect.zero; }
            else { normal = Rect.zero; premium = only; }
        }

        public Rect BoundsForProduct(int product)
        {
            switch (product)
            {
                case 0: case 1: return normalTable;
                case 2: case 3: return premiumTable;
                case 4: return cocaBarrel;
                case 5: return fernetTable;
                case 6: return beerBarrel;
                default: return Rect.zero;
            }
        }

        public Rect GrillBoundsForProduct(int product) => product < 2 ? normalGrill : product < 4 ? premiumGrill : Rect.zero;

        /// <summary>Inset from the logical top edge to the aspect-fitted visible grill sprite.</summary>
        public float GrillVisibleTopInset(int product)
        {
            Rect grill = GrillBoundsForProduct(product);
            if (grill.width <= 0f || grill.height <= 0f) return 0f;
            float fittedHeight = Mathf.Min(grill.height, grill.width / GrillArtworkAspect);
            return Mathf.Max(0f, (grill.height - fittedHeight) * .5f);
        }

        /// <summary>Render-only offset from the safe post to the cook-side edge of fitted grill art.</summary>
        public float GrillVisualContactOffset(int product)
        {
            Rect grill = GrillBoundsForProduct(product);
            if (grill.width <= 0f || grill.height <= 0f) return 0f;
            float visibleHeight = Mathf.Max(0f, grill.height - 2f * GrillVisibleTopInset(product));
            return GrillWorkClearance + visibleHeight * GrillVisualContactDepth;
        }

        private static float GrillWorkY(Rect grill) => grill.yMin - GrillWorkClearance;

        /// <summary>Solid base/front collision only. The tabletop/food overhang remains reachable.</summary>
        public Rect FootprintForProduct(int product)
        {
            Rect station = BoundsForProduct(product);
            if (station.width <= 0f) return Rect.zero;
            if (product == 0 || product == 1 || product == 2 || product == 3 || product == 5)
                return new Rect(station.x, station.yMax - TableSolidBaseDepth, station.width, TableSolidBaseDepth);
            return station;
        }

        public Vector2 BarrelPickupPosition(int product)
        {
            Rect barrel = product == 4 ? cocaBarrel : product == 6 ? beerBarrel : Rect.zero;
            if (barrel.width <= 0f) return Vector2.zero;
            if (BarrelsFromTheSide) return NarrowBarrelSidePickup(barrel, 0, 1);
            float safeX = Mathf.Clamp(barrel.center.x, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            return new Vector2(safeX, barrel.yMin - (BarrelY - BarrelPickupY));
        }

        /// <summary>
        /// La Renga's barrels are taken from the right: the worker stands beside the barrel with the feet near its base;
        /// several workers spread upward along the barrel's right edge.
        /// </summary>
        private Vector2 NarrowBarrelSidePickup(Rect barrel, int index, int count)
        {
            float step = count > 1 ? Mathf.Min(24f, Mathf.Max(0f, barrel.height - 30f) / (count - 1)) : 0f;
            float x = BarrelsBeforeTables ? barrel.xMin - NarrowBarrelSideStandoff : barrel.xMax + NarrowBarrelSideStandoff;
            return new Vector2(x, barrel.yMax - 4f - index * step);
        }

        /// <summary>One of a few front-side access points for concurrent workers at the same station.</summary>
        public Vector2 BarrelPickupPosition(int product, int accessIndex, int accessCount)
        {
            Rect barrel = product == 4 ? cocaBarrel : product == 6 ? beerBarrel : Rect.zero;
            if (barrel.width <= 0f) return Vector2.zero;
            int count = Mathf.Clamp(accessCount, 1, 3);
            int index = Mathf.Clamp(accessIndex, 0, count - 1);
            if (BarrelsFromTheSide) return NarrowBarrelSidePickup(barrel, index, count);
            float inset = Mathf.Min(15f, barrel.width * .2f);
            float left = Mathf.Clamp(barrel.xMin + inset, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            float right = Mathf.Clamp(barrel.xMax - inset, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            float minSpread = (count - 1) * 24f;
            if (right - left < minSpread)
            {
                float center = Mathf.Clamp((left + right) * .5f,
                    StreetWorkstationLayout.WorkerHalfWidth + minSpread * .5f,
                    StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth - minSpread * .5f);
                left = center - minSpread * .5f;
                right = center + minSpread * .5f;
            }
            float safeCenter = Mathf.Clamp(barrel.center.x, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            float x = count == 1 ? safeCenter : Mathf.Lerp(left, right, index / (float)(count - 1));
            return new Vector2(x, barrel.yMin - (BarrelY - BarrelPickupY));
        }

        public Vector2 PickupPosition(int product)
        {
            if (product == 4 || product == 6) return BarrelPickupPosition(product);
            Rect r = BoundsForProduct(product);
            if (NarrowGrills && product >= 0 && product < 4 && r.width > 0f)
            {
                // Narrow tables are solid: the pickup point is on the strip between the table and its grill.
                Rect grill = GrillBoundsForProduct(product);
                float stripX = Mathf.Clamp(r.center.x, StreetWorkstationLayout.WorkerHalfWidth, StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
                if (grill.width > 0f) return new Vector2(stripX, GrillWorkY(grill));
            }
            float y = product < 4 || product == 5 ? LayoutTableY + 36f : LayoutBarrelY - BarrelPickupClearance;
            float safeX = Mathf.Clamp(r.center.x, StreetWorkstationLayout.WorkerHalfWidth, StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            return new Vector2(safeX, y);
        }

        /// <summary>Spreads simultaneous pickups across the accessible front edge of a shared station.</summary>
        public Vector2 PickupPosition(int product, int accessIndex, int accessCount)
        {
            if (product == 4 || product == 6) return BarrelPickupPosition(product, accessIndex, accessCount);
            Vector2 standard = PickupPosition(product);
            Rect station = BoundsForProduct(product);
            if (station.width <= 0f) return standard;
            int count = Mathf.Clamp(accessCount, 1, 4);
            int index = Mathf.Clamp(accessIndex, 0, count - 1);
            float inset = Mathf.Min(24f, station.width * .2f);
            float left = Mathf.Clamp(station.xMin + inset, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            float right = Mathf.Clamp(station.xMax - inset, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            float x = count == 1 ? standard.x : Mathf.Lerp(left, right, index / (float)(count - 1));
            return new Vector2(x, standard.y);
        }

        // Narrow tables hold one column of sandwiches per product instead of two (half the base slots per product).
        private int TableBaseCount(bool companionAvailable) => NarrowTables ? (companionAvailable ? 3 : 6) : (companionAvailable ? 6 : 12);
        private int TableColumnCount(bool companionAvailable) => NarrowTables ? (companionAvailable ? 1 : 2) : (companionAvailable ? 2 : 4);

        /// <summary>Front-side pickup point aligned to the exact reserved sandwich slot.</summary>
        public Vector2 TableSlotPickupPosition(int product, int slot, bool companionAvailable, int capacity)
        {
            Vector2 standard = PickupPosition(product);
            Rect table = BoundsForProduct(product);
            if (product < 0 || product > 3 || table.width <= 0f) return standard;
            Vector2 firstItem = TableSlotPosition(product, 0, companionAvailable, capacity);
            Vector2 item = TableSlotPosition(product, slot, companionAvailable, capacity);
            int basePositionCount = TableBaseCount(companionAvailable);
            int baseSlot = Mathf.Clamp(slot, 0, Mathf.Max(0, capacity - 1)) % basePositionCount;
            Vector2 baseItem = TableSlotPosition(product, baseSlot, companionAvailable, capacity);
            int lastBaseSlot = Mathf.Min(basePositionCount - 1, Mathf.Max(0, capacity - 1));
            float maximumRowOffset = TableSlotPosition(product, lastBaseSlot, companionAvailable, capacity).y - firstItem.y;
            // Keep every row's Mozo approach outside the table's solid front/base while
            // still tracking the reserved item's depth; the front row sets the safe limit.
            float defaultApproachY = standard.y;
            if (activeCooks && NarrowTables)
            {
                // Redondos uses smaller tables. Preserve the campaign reach from the food's
                // first row, not the grille-side pickup point used by passive narrow kitchens.
                Rect standardTable = new Rect(table.x, table.y, TableWidth, table.height);
                defaultApproachY = LayoutTableY + 36f + SandwichRowContactY(FoodTableVisualBounds(table), 0)
                    - SandwichRowContactY(FoodTableVisualBounds(standardTable), 0);
            }
            float safeFrontApproachY = table.yMax - TableSolidBaseDepth - 2f;
            float pickupBaseY = Mathf.Min(defaultApproachY, safeFrontApproachY - maximumRowOffset);
            float safeX = Mathf.Clamp(item.x, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            // Stack height/scatter is cosmetic: feet approach the base row, not an upper layer.
            return new Vector2(safeX, pickupBaseY + baseItem.y - firstItem.y);
        }

        /// <summary>Stable grill-side station for one worker in a role-specific cook team.</summary>
        public Vector2 GrillWorkPosition(int product, int workerIndex, int workerCount)
        {
            Rect grill = GrillBoundsForProduct(product);
            if (grill.width <= 0f) return Vector2.zero;
            int count = Mathf.Clamp(workerCount, 1, MaxCookStationsPerGrill);
            int safeIndex = Mathf.Clamp(workerIndex, 0, count - 1);
            // Reserve the measured visible body width at each real grill edge. Four workers
            // fit one row with a small arm overlap, while the neighboring Premium grill stays clear.
            const float visibleHalfWidth = 30f;
            float left = Mathf.Clamp(grill.xMin + visibleHalfWidth, 54f, StreetSceneLayout.Width - 54f);
            float right = Mathf.Clamp(grill.xMax - visibleHalfWidth, 54f, StreetSceneLayout.Width - 54f);
            // 2026-12-07 (a pedido): a team is always centered on the grill, each cook keeping his own place. The gap between
            // neighbors is the one four cooks have across the whole grill, so fewer cooks cluster in the middle instead of at the ends.
            float step = (right - left) / (MaxCookStationsPerGrill - 1);
            float x = grill.center.x + (safeIndex - (count - 1) * .5f) * step;
            // La Renga: the Premium grill lies under the barrels, which its cooks must not stand beneath: their post is at the grill's left end.
            // Los Redondos (barrels before the tables, 2026-11-26): nothing stands over its premium grill, so its cook works at the middle of it.
            if (NarrowGrills && product >= 2 && !BarrelsBeforeTables) x = grill.xMin + 14f + safeIndex * 6f;
            float y = GrillWorkY(grill);
            return new Vector2(x, y);
        }

        /// <summary>Reachable front-edge post aligned with a specific real item on the grill.</summary>
        public Vector2 GrillSlotWorkPosition(int product, Vector2 slotPosition)
        {
            Rect grill = GrillBoundsForProduct(product);
            if (grill.width <= 0f) return Vector2.zero;
            const float visibleHalfWidth = 30f;
            float left = Mathf.Clamp(grill.xMin + visibleHalfWidth, 54f, StreetSceneLayout.Width - 54f);
            float right = Mathf.Clamp(grill.xMax - visibleHalfWidth, 54f, StreetSceneLayout.Width - 54f);
            float sideOffset = (product & 1) == 0 ? -16f : 16f;
            float x = Mathf.Clamp(slotPosition.x + sideOffset, left, right);
            return new Vector2(x, GrillWorkY(grill));
        }

        /// <summary>Compact, visible waiting row for cooks that do not currently own one of the four grill posts.</summary>
        public Vector2 CookQueuePosition(int product, int queueIndex, int queueCount)
        {
            Rect grill = GrillBoundsForProduct(product);
            if (grill.width <= 0f) return Vector2.zero;
            int count = Mathf.Max(1, queueCount);
            float queueY = Mathf.Max(18f, grill.yMin - 55f);
            if (product < 2 && !NarrowGrills && !BarrelsBeforeTables)
            {
                // 2026-12-05 (user request): normal cooks wait at their own table, never under the Premium one.
                // One stands at its center; two or more spread from the screen's left edge (partly cut off,
                // which is fine) to the table's right end, all within the table.
                Rect table = BoundsForProduct(product);
                if (table.width > 0f)
                {
                    const float edgeInset = 20f, rightInset = 30f; // 20: the safe-route boundary keeps the feet (18) on screen.
                    float left = Mathf.Max(0f, table.xMin) + edgeInset;
                    float right = Mathf.Max(left, table.xMax - rightInset);
                    float x = count == 1 ? table.center.x
                        : Mathf.Lerp(left, right, Mathf.Clamp(queueIndex, 0, count - 1) / (float)(count - 1));
                    return new Vector2(x, queueY);
                }
            }
            // Tables and grills have different columns. Even a two-cook queue must use
            // its specialty's grill span, never the table edges or the neighboring grill.
            int columns = Mathf.Min(MaxCookStationsPerGrill, count);
            int column = Mathf.Max(0, queueIndex) % columns;
            Vector2 station = GrillWorkPosition(product, column, columns);
            if (product < 2 && count == 2)
            {
                // The normal table is narrower and offset from its grill. Keep both
                // waiting normals below their own table, without leaving their grill span.
                Rect table = BoundsForProduct(product);
                const float halfBody = 30f;
                float left = Mathf.Max(54f, Mathf.Max(grill.xMin + halfBody, table.xMin + halfBody));
                float right = Mathf.Min(StreetSceneLayout.Width - 54f,
                    Mathf.Min(grill.xMax - halfBody, table.xMax - halfBody));
                if (table.width > 0f && right >= left)
                    station.x = Mathf.Lerp(left, right, column);
            }
            // Queue in the clear apron between the table bases and grill. The old lower lane
            // was separated from the grill by a continuous row of route obstacles.
            return new Vector2(station.x, queueY);
        }

        /// <summary>Reserved-item deposit side of the specialty table.</summary>
        public Vector2 DepositPosition(int product)
        {
            Rect table = BoundsForProduct(product);
            if (table.width <= 0f) return Vector2.zero;
            float x = Mathf.Clamp(table.center.x, StreetWorkstationLayout.WorkerHalfWidth, StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            return new Vector2(x, table.yMax + 14f);
        }

        /// <summary>Distributes deposits across the table's service edge without moving the table or grill.</summary>
        public Vector2 DepositPosition(int product, int accessIndex, int accessCount)
        {
            Rect table = BoundsForProduct(product);
            if (table.width <= 0f) return Vector2.zero;
            int count = Mathf.Clamp(accessCount, 1, MaxCookStationsPerGrill);
            int index = Mathf.Clamp(accessIndex, 0, count - 1);
            float inset = Mathf.Min(24f, table.width * .2f);
            float left = Mathf.Clamp(table.xMin + inset, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            float right = Mathf.Clamp(table.xMax - inset, StreetWorkstationLayout.WorkerHalfWidth,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth);
            if (count == MaxCookStationsPerGrill)
            {
                // 2026-12-03 (user: every cook puts the sandwich down at the same distance from the table): one row along
                // the table's front edge, 14 px from it, instead of a second row 30 px further back. Feet stay 30 px apart:
                // the first two cooks take the middle slots and the third and fourth the outer ones, and the group slides
                // as a whole to stay on screen (the left table touches the screen edge).
                return DepositSlot(table, index == 0 ? -.5f : index == 1 ? .5f : index == 2 ? -1.5f : 1.5f);
            }
            float accessX = count == 1 ? table.center.x : Mathf.Lerp(left, right, index / (float)(count - 1));
            return new Vector2(accessX, table.yMax + 14f);
        }

        /// <summary>Since 2026-12-03 (user: "si es paty lo guarda donde están los patys"): when the table shows both of its
        /// sandwiches side by side, a cook carrying one of them puts it down in front of that product's half. The same four
        /// one-row slots as <see cref="DepositPosition(int,int,int)"/> are used; <paramref name="preference"/> 0 and 1 are the
        /// two in front of the product (nearest to its sandwiches first) and 2 and 3 the other half's, used only when both
        /// are taken. Without the companion the product spans the whole table and the index rule applies unchanged.</summary>
        public Vector2 ProductDepositPosition(int product, int preference, bool companionAvailable)
        {
            if (!companionAvailable || product < 0 || product > 3)
                return DepositPosition(product, preference, MaxCookStationsPerGrill);
            Rect table = BoundsForProduct(product);
            if (table.width <= 0f) return Vector2.zero;
            bool first = product == (product & ~1);
            float inner = first ? -.5f : .5f, outer = first ? -1.5f : 1.5f;
            float cluster = ProductClusterX(product);
            bool innerFirst = Mathf.Abs(DepositSlot(table, inner).x - cluster) <= Mathf.Abs(DepositSlot(table, outer).x - cluster);
            float near = innerFirst ? inner : outer, far = innerFirst ? outer : inner;
            switch (Mathf.Clamp(preference, 0, MaxCookStationsPerGrill - 1))
            {
                case 0: return DepositSlot(table, near);
                case 1: return DepositSlot(table, far);
                case 2: return DepositSlot(table, -inner);
                default: return DepositSlot(table, -outer);
            }
        }

        private static Vector2 DepositSlot(Rect table, float slot)
        {
            float halfSpan = 1.5f * DepositSlotSpacing;
            float center = Mathf.Clamp(table.center.x, StreetWorkstationLayout.WorkerHalfWidth + halfSpan,
                StreetSceneLayout.Width - StreetWorkstationLayout.WorkerHalfWidth - halfSpan);
            return new Vector2(center + slot * DepositSlotSpacing, table.yMax + 14f);
        }

        /// <summary>Middle of the sandwiches a product shows when it shares the table with its companion.</summary>
        private float ProductClusterX(int product)
        {
            int count = TableBaseCount(true);
            float sum = 0f;
            for (int slot = 0; slot < count; slot++) sum += TableSlotPosition(product, slot, true, count).x;
            return sum / count;
        }

        /// <summary>Shortest safe route from the initial counter position to this product's pickup.</summary>
        public Vector2[] ApproachRoute(int product)
        {
            return FindShortestSafeRoute(new Vector2(433f, StreetSceneLayout.WorkerServiceY), PickupPosition(product));
        }

        /// <summary>Returns waypoints excluding start and including destination; return paths are queried independently.</summary>
        public Vector2[] FindShortestSafeRoute(Vector2 start, Vector2 destination)
        {
            if (start == destination) return new Vector2[0];
            if (IsRouteSegmentClear(start, destination)) return new[] { destination };

            var points = new List<Vector2>(routeVertices.Count + 2) { start };
            points.AddRange(routeVertices);
            points.Add(destination);
            int last = points.Count - 1;
            var distances = new float[points.Count];
            var previous = new int[points.Count];
            var visited = new bool[points.Count];
            for (int i = 0; i < distances.Length; i++) { distances[i] = float.PositiveInfinity; previous[i] = -1; }
            distances[0] = 0f;

            for (int iteration = 0; iteration < points.Count; iteration++)
            {
                int current = -1;
                float best = float.PositiveInfinity;
                for (int i = 0; i < points.Count; i++)
                    if (!visited[i] && distances[i] < best) { current = i; best = distances[i]; }
                if (current < 0 || current == last) break;
                visited[current] = true;
                for (int next = 1; next < points.Count; next++)
                {
                    if (visited[next] || next == current || !IsRouteSegmentClear(points[current], points[next])) continue;
                    float candidate = best + Vector2.Distance(points[current], points[next]);
                    if (candidate + .0001f < distances[next]) { distances[next] = candidate; previous[next] = current; }
                }
            }

            if (previous[last] < 0) return null;
            var reversed = new List<Vector2>();
            for (int at = last; at > 0; at = previous[at])
            {
                if (at < 0) return null;
                reversed.Add(points[at]);
            }
            reversed.Reverse();
            return SimplifyRoute(reversed);
        }

        /// <summary>Checks the complete swept feet-center segment against all active solid bases.</summary>
        public bool IsRouteSegmentClear(Vector2 start, Vector2 end)
        {
            float halfWidth = StreetWorkstationLayout.FootHalfWidth;
            if (start.x < halfWidth || start.x > StreetSceneLayout.Width - halfWidth ||
                end.x < halfWidth || end.x > StreetSceneLayout.Width - halfWidth ||
                start.y < 12f || start.y > StreetSceneLayout.Height ||
                end.y < 12f || end.y > StreetSceneLayout.Height) return false;
            for (int i = 0; i < routeObstacles.Count; i++)
                if (SegmentEntersOpenRect(start, end, routeObstacles[i])) return false;
            return true;
        }

        private void BuildRouteGeometry(bool[] available)
        {
            var solidBases = new List<Rect>();
            for (int product = 0; product < available.Length; product++)
            {
                if (!available[product]) continue;
                Rect footprint = FootprintForProduct(product);
                if (footprint.width > 0f && !solidBases.Contains(footprint)) solidBases.Add(footprint);
            }
            if (hasNormal && normalGrill.width > 0f) solidBases.Add(normalGrill);
            if (hasPremium && premiumGrill.width > 0f) solidBases.Add(premiumGrill);
            for (int i = 0; i < solidBases.Count; i++)
            {
                Rect solid = solidBases[i];
                routeObstacles.Add(new Rect(
                    solid.xMin - StreetWorkstationLayout.FootHalfWidth - RouteClearance,
                    solid.yMin - RouteClearance,
                    solid.width + StreetWorkstationLayout.FootHalfWidth * 2f + RouteClearance * 2f,
                    solid.height + 12f + RouteClearance * 2f));
            }
            BuildVisibilityVertices();
        }

        // A shortest path around axis-aligned solids only turns at exposed convex vertices of their union.
        private void BuildVisibilityVertices()
        {
            var xs = new List<float>();
            var ys = new List<float>();
            for (int i = 0; i < routeObstacles.Count; i++)
            {
                AddUnique(xs, routeObstacles[i].xMin); AddUnique(xs, routeObstacles[i].xMax);
                AddUnique(ys, routeObstacles[i].yMin); AddUnique(ys, routeObstacles[i].yMax);
            }
            xs.Sort(); ys.Sort();
            const float sample = .01f;
            for (int xi = 0; xi < xs.Count; xi++)
            for (int yi = 0; yi < ys.Count; yi++)
            {
                float x = xs[xi], y = ys[yi];
                int occupied = 0, blockedX = 0, blockedY = 0;
                for (int sx = -1; sx <= 1; sx += 2)
                for (int sy = -1; sy <= 1; sy += 2)
                    if (IsInsideObstacle(new Vector2(x + sx * sample, y + sy * sample)))
                    { occupied++; blockedX = sx; blockedY = sy; }
                if (occupied != 1) continue;
                Vector2 vertex = new Vector2(x - blockedX * RouteVertexOffset, y - blockedY * RouteVertexOffset);
                if (!IsRoutePointClear(vertex)) continue;
                bool duplicate = false;
                for (int i = 0; i < routeVertices.Count; i++)
                    if ((routeVertices[i] - vertex).sqrMagnitude < .0001f) { duplicate = true; break; }
                if (!duplicate) routeVertices.Add(vertex);
            }
        }

        private static void AddUnique(List<float> values, float value)
        {
            for (int i = 0; i < values.Count; i++) if (Mathf.Abs(values[i] - value) < .001f) return;
            values.Add(value);
        }

        private bool IsInsideObstacle(Vector2 point)
        {
            for (int i = 0; i < routeObstacles.Count; i++)
                if (point.x > routeObstacles[i].xMin && point.x < routeObstacles[i].xMax &&
                    point.y > routeObstacles[i].yMin && point.y < routeObstacles[i].yMax) return true;
            return false;
        }

        private bool IsRoutePointClear(Vector2 point) =>
            point.x >= StreetWorkstationLayout.FootHalfWidth && point.x <= StreetSceneLayout.Width - StreetWorkstationLayout.FootHalfWidth &&
            point.y >= 12f && point.y <= StreetSceneLayout.Height && !IsInsideObstacle(point);

        private static bool SegmentEntersOpenRect(Vector2 start, Vector2 end, Rect rect)
        {
            float minT = 0f, maxT = 1f;
            if (!ClipSegmentAxis(start.x, end.x - start.x, rect.xMin, rect.xMax, ref minT, ref maxT) ||
                !ClipSegmentAxis(start.y, end.y - start.y, rect.yMin, rect.yMax, ref minT, ref maxT)) return false;
            return maxT - minT > .000001f && maxT > 0f && minT < 1f;
        }

        private static bool ClipSegmentAxis(float origin, float delta, float min, float max, ref float minT, ref float maxT)
        {
            if (Mathf.Abs(delta) < .000001f) return origin > min && origin < max;
            float first = (min - origin) / delta, second = (max - origin) / delta;
            if (first > second) { float swap = first; first = second; second = swap; }
            minT = Mathf.Max(minT, first); maxT = Mathf.Min(maxT, second);
            return maxT > minT;
        }

        private static Vector2[] SimplifyRoute(List<Vector2> route)
        {
            if (route.Count < 3) return route.ToArray();
            var result = new List<Vector2>(route.Count);
            for (int i = 0; i < route.Count; i++)
            {
                while (result.Count >= 2)
                {
                    Vector2 a = result[result.Count - 2], b = result[result.Count - 1], c = route[i];
                    if (Mathf.Abs((b.x - a.x) * (c.y - b.y) - (b.y - a.y) * (c.x - b.x)) > .001f) break;
                    result.RemoveAt(result.Count - 1);
                }
                result.Add(route[i]);
            }
            return result.ToArray();
        }

        public Vector2 TableSlotPosition(int product, int slot) => TableSlotPosition(product, slot, true, product == 5 ? 45 : 24);

        public Vector2 TableSlotPosition(int product, int slot, bool companionAvailable, int capacity)
        {
            Rect r = BoundsForProduct(product);
            if (r.width <= 0f) return Vector2.zero;
            int index = Mathf.Clamp(slot, 0, Mathf.Max(0, capacity - 1));
            // Only sandwich products use more tabletop depth; all beverage stations keep
            // their established positions.
            float woodTopDepth = r.height * (product >= 0 && product <= 3 ? TableSandwichWoodTopDepth : .35f);
            if (product == 5)
            {
                int item = index % 15, layer = index / 15;
                int col = item % 5, row = item / 5;
                float x = r.x + r.width * (.10f + .20f * col);
                float baseY = r.y + woodTopDepth * (.28f + .28f * row);
                float dx = layer == 1 ? (col % 2 == 0 ? 2f : -2f) : layer == 2 ? (col % 2 == 0 ? -2f : 2f) : 0f;
                float dy = layer * 1.5f;
                return new Vector2(x + dx, baseY - 16f + dy);
            }

            Rect visual = FoodTableVisualBounds(r);
            Vector2 footprint = TableServingFootprint(product);
            int baseCount = TableBaseCount(companionAvailable);
            int columns = TableColumnCount(companionAvailable);
            int baseSlot = index % baseCount;
            int rowIndex = baseSlot / columns;
            int localColumn = baseSlot % columns;
            int column = companionAvailable ? localColumn
                : (localColumn % 2 == 0 ? localColumn / 2 : columns - 1 - localColumn / 2);
            float itemX;
            if (companionAvailable)
            {
                int firstProduct = product & ~1;
                float firstWidth = TableServingFootprint(firstProduct).x;
                float secondWidth = TableServingFootprint(firstProduct + 1).x;
                float clusterWidth = columns * (firstWidth + secondWidth) + (2f * columns - 1f) * CompactSandwichGap;
                float start = visual.center.x - clusterWidth * .5f;
                itemX = product == firstProduct
                    ? start + firstWidth * .5f + column * (firstWidth + CompactSandwichGap)
                    : start + columns * firstWidth + columns * CompactSandwichGap + secondWidth * .5f
                        + column * (secondWidth + CompactSandwichGap);
            }
            else
            {
                float clusterWidth = columns * footprint.x + (columns - 1f) * CompactSandwichGap;
                itemX = visual.center.x - clusterWidth * .5f + footprint.x * .5f
                    + column * (footprint.x + CompactSandwichGap);
            }
            // Extra real inventory fans inward within its own product group, never into its companion.
            int stackLayer = index / baseCount;
            float stackOffset = Mathf.Min(stackLayer * TableSandwichStackStep, TableSandwichMaxStackOffset);
            // Stable pseudo-random offsets make extra servings look casually hand-stacked,
            // without per-frame randomness or moving a sandwich off its supporting layer.
            float scatterXOffset = stackLayer == 0 ? 0f
                : StableStackJitter(baseSlot, stackLayer, product, 0xA511E9B3u) * footprint.x * .22f;
            float scatterYOffset = stackLayer == 0 ? 0f
                : StableStackJitter(baseSlot, stackLayer, product, 0x63D83595u) * footprint.y * .038f;
            bool pairedInnerColumn = companionAvailable &&
                ((product & 1) == 0 ? localColumn == columns - 1 : localColumn == 0);
            if (pairedInnerColumn) scatterXOffset = ((product & 1) == 0 ? -1f : 1f) * Mathf.Abs(scatterXOffset);
            itemX += (column < columns * .5f ? stackOffset : -stackOffset) + scatterXOffset;
            float contactY = SandwichRowContactY(visual, rowIndex);
            // Canvas Y points down: upper sandwiches rise above their supporting layer.
            float stackRise = stackLayer * footprint.y * .62f;
            return new Vector2(itemX, contactY - footprint.y * .5f - stackRise + scatterYOffset);
        }

        private static float SandwichRowContactY(Rect visual, int row) =>
            visual.y + visual.height * SandwichTableTopDepthRatio * (.14f + .28f * row);

        /// <summary>Small repeatable in-plane rotation for the loose upper sandwiches on a table.</summary>
        public static float TableSlotRotation(int product, int slot, bool companionAvailable) =>
            TableSlotRotation(product, slot, companionAvailable, false);

        public static float TableSlotRotation(int product, int slot, bool companionAvailable, bool narrowTables)
        {
            if (product < 0 || product > 3) return 0f;
            int baseCount = narrowTables ? (companionAvailable ? 3 : 6) : (companionAvailable ? 6 : 12);
            int baseSlot = Mathf.Max(0, slot) % baseCount;
            int stackLayer = Mathf.Max(0, slot) / baseCount;
            float amount = stackLayer == 0 ? 5f : 16f;
            return StableStackJitter(baseSlot, stackLayer, product, 0xB5297A4Du) * amount;
        }

        private static float StableStackJitter(int baseSlot, int stackLayer, int product, uint salt)
        {
            unchecked
            {
                uint hash = (uint)(baseSlot + 1) * 0x9E3779B9u;
                hash ^= (uint)(stackLayer + 1) * 0x85EBCA6Bu;
                hash ^= (uint)(product + 1) * 0xC2B2AE35u;
                hash ^= salt;
                hash ^= hash >> 16;
                hash *= 0x7FEB352Du;
                hash ^= hash >> 15;
                hash *= 0x846CA68Bu;
                hash ^= hash >> 16;
                return (hash & 0x00FFFFFFu) / 8388607.5f - 1f;
            }
        }

        /// <summary>Approved visible furniture fit; logical obstacles/service edges remain unchanged.</summary>
        public static Rect FoodTableVisualBounds(Rect station)
        {
            float height = Mathf.Min(station.height, station.width / FernetArtworkAspect);
            return new Rect(station.x, station.yMax - TableHeight * .5f - height * .5f, station.width, height);
        }

        /// <summary>Aspect-preserved food silhouette, matching the existing trimmed Sprite assets.</summary>
        public static Vector2 TableServingFootprint(int product)
        {
            Vector2 target = TableServingSize(product);
            if (product < 0 || product > 3) return target;
            float aspect = product == 0 ? 1824f / 791f : product == 1 ? 1478f / 761f
                : product == 2 ? 1704f / 787f : 1752f / 709f;
            float width = Mathf.Min(target.x, target.y * aspect);
            return new Vector2(width, width / aspect);
        }

        /// <summary>On-table serving footprint, shared by slot layout and the native renderer.</summary>
        public static Vector2 TableServingSize(int product)
        {
            if (product <= 3 && product >= 0)
            {
                Vector2 baseSize = product == 0 ? new Vector2(26f, 14f) : new Vector2(20f, 14f);
                return baseSize * (TableSandwichScale * (product >= 2 ? PremiumTableSandwichScaleMultiplier : 1f) * TableSandwichDisplayScale * SandwichVisualScaleMultiplier);
            }
            return product == 5 ? new Vector2(18f, 28f) : product == 4 || product == 6 ? new Vector2(9f, 20f) : Vector2.zero;
        }

        /// <summary>Stable back-to-front order for the three sandwich rows and their small stacks.</summary>
        public static int TableSlotDepthOrder(int slot, bool companionAvailable)
        {
            int index = Mathf.Max(0, slot);
            int basePositionCount = companionAvailable ? 6 : 12;
            int columnCount = companionAvailable ? 2 : 4;
            int basePosition = index % basePositionCount;
            int row = basePosition / columnCount; // Rear, middle, then foreground.
            int column = basePosition % columnCount;
            int stackLayer = index / basePositionCount;
            return row * 100 + stackLayer * 10 + column;
        }

        public static int TableSlotDepthOrder(int slot) => TableSlotDepthOrder(slot, true);

        public Vector2 GrillSlotPosition(int product, int slot) => GrillSlotPosition(product, slot, true, product < 2 ? 12 : 4);

        /// <summary>Visual meat footprint adapted to the actual surface of the scaled grill.</summary>

        // 2026-11-25 (a pedido): on the narrow grills (La Renga, Los Redondos) the cuts form one filled, symmetric grid: every column the same width,
        // every row evenly spread over the grate, and nothing past the grate's REAR edges (the narrowest ones), so no cut hangs over a side at any depth.
        // Chori 2x4 and Paty 3x2 share the grill (left and right half); a lone Bondiola grill is 4x2. Rows overlap (perspective) so each cut is as big as its column allows.
        // NarrowMeatGap is the seam between cuts; the grate bars run a little further front than GrillSurfaceBottom, so the filled grid uses all of them.
        private const float NarrowMeatGap = 1f, NarrowGridSurfaceBottom = .50f;

        // Chori|Paty and Bondiola|Vacío each split the grill in half; a lone Bondiola takes all of it. (A lone Chori/Vacío keeps the old layout.)
        private bool UsesFilledNarrowGrid(int product, bool companionAvailable) =>
            NarrowGrills && (product == 2 || (companionAvailable && product < 4));

        // pitch = how much of a cut's height the next row advances (the rest overlaps it).
        private static void NarrowGridShape(int product, bool companionAvailable, out int columns, out int rows, out float aspect, out float pitch)
        {
            pitch = .5f;
            switch (product)
            {
                case 0: columns = 2; rows = 4; aspect = 36.4f / 14f; pitch = .28f; break;
                case 1: columns = 3; rows = 2; aspect = 1.2f; break; // the patty art is round: its box is nearly square
                case 2: columns = companionAvailable ? 2 : 4; rows = 2; aspect = 2.1f; break;
                default: columns = 2; rows = 2; aspect = 2001f / 786f; break; // Vacío art box (the old 3.4 left it two thirds of its cell)
            }
        }

        private void NarrowGridZone(int product, bool companionAvailable, out float left, out float right, out float top, out float bottom)
        {
            Rect r = GrillBoundsForProduct(product);
            left = r.x + r.width * Mathf.Max(LeftEdgeAt(0f), LeftEdgeAt(1f));
            right = r.x + r.width * Mathf.Min(RightEdgeAt(0f), RightEdgeAt(1f));
            float middle = (left + right) * .5f;
            if (companionAvailable && (product == 0 || product == 2)) right = middle - NarrowMeatGap * .5f;
            else if (companionAvailable && (product == 1 || product == 3)) left = middle + NarrowMeatGap * .5f;
            top = r.y + r.height * GrillSurfaceTop;
            bottom = r.y + r.height * NarrowGridSurfaceBottom;
        }

        private Vector2 NarrowGridMeatSize(int product, bool companionAvailable)
        {
            NarrowGridShape(product, companionAvailable, out int columns, out int rows, out float aspect, out float pitch);
            NarrowGridZone(product, companionAvailable, out float left, out float right, out float top, out float bottom);
            float cellWidth = (right - left) / columns;
            float tallest = (bottom - top) / (1f + (rows - 1) * pitch);
            float height = Mathf.Max(1f, Mathf.Min(tallest, (cellWidth - NarrowMeatGap) / aspect));
            return new Vector2(height * aspect, height);
        }

        private Vector2 NarrowGridSlotPosition(int product, int slot, bool companionAvailable)
        {
            NarrowGridShape(product, companionAvailable, out int columns, out int rows, out _, out _);
            NarrowGridZone(product, companionAvailable, out float left, out float right, out float top, out float bottom);
            Vector2 size = NarrowGridMeatSize(product, companionAvailable);
            int index = Mathf.Max(0, slot);
            int column = index % columns, row = (index / columns) % rows;
            float x = left + (right - left) / columns * (column + .5f);
            float y = rows <= 1 ? (top + bottom) * .5f : Mathf.Lerp(top + size.y * .5f, bottom - size.y * .5f, row / (float)(rows - 1));
            return new Vector2(x, y);
        }

        public Vector2 GrillMeatSize(int product, bool companionAvailable)
        {
            if (UsesFilledNarrowGrid(product, companionAvailable)) return NarrowGridMeatSize(product, companionAvailable);
            Rect grill = GrillBoundsForProduct(product);
            if (product == 0 && !companionAvailable)
            {
                float width = Mathf.Min(62f, Mathf.Max(36.4f, grill.width * .12f));
                return new Vector2(width, width * 14f / 36.4f);
            }
            if (product == 2 && NarrowGrills && !companionAvailable)
            {
                // One row of four Bondiolas that fills the shrunken grate edge to edge (the surface is ~73% of the grill width).
                float surfaceHeight = grill.height * (GrillSurfaceBottom - GrillSurfaceTop);
                float width = grill.width * .73f / 4f - 1f;
                float height = Mathf.Min(width / 2.1f, surfaceHeight - 1.2f);
                return new Vector2(height * 2.1f, height);
            }
            if (product == 2)
            {
                float surfaceHeight = grill.height * (GrillSurfaceBottom - GrillSurfaceTop);
                // Maximize whole-roast size for a tightly filled 3x2 premium half (or 6x1 solo row).
                // Exact 2x growth cannot fit two full-height rows and three columns inside the trapezoidal grate.
                float height = Mathf.Min(15.4f, Mathf.Max(1f, (surfaceHeight - 1.2f) * 0.5f));
                return new Vector2(height * 2.1f, height);
            }
            if (product == 3 && companionAvailable)
            {
                // Four cuts in a 2x2 block: maximize depth as before, and give each
                // Vacío a broad, flat footprint that nearly fills its half-width.
                float height = GrillMeatSize(2, true).y * 1.10f;
                return new Vector2(height * 3.4f, height);
            }
            return product == 0 ? new Vector2(36.4f, 14f)
                : product == 1 ? new Vector2(34f, 20f)
                : product == 2 ? new Vector2(34f, 38f)
                : new Vector2(90f, 14f);
        }

        public Vector2 GrillSlotPosition(int product, int slot, bool companionAvailable, int capacity)
        {
            if (UsesFilledNarrowGrid(product, companionAvailable)) return NarrowGridSlotPosition(product, slot, companionAvailable);
            Rect r = GrillBoundsForProduct(product);
            int index = Mathf.Max(0, slot);
            Vector2 meatSize = GrillMeatSize(product, companionAvailable);
            int columns, rows, col, row;
            if (product == 2)
            {
                columns = companionAvailable ? (NarrowGrills ? 2 : 3) : (NarrowGrills ? 4 : 6);
                rows = companionAvailable ? 2 : 1;
                col = index % columns; row = index / columns;
            }
            else if (companionAvailable && product < 2)
            {
                columns = NarrowGrills ? 2 : 3;
                rows = product == 0 ? 4 : 2;
                col = index % columns; row = (index / columns) % rows;
            }
            else if (product == 3 && companionAvailable)
            {
                columns = 2; rows = 2;
                col = index % columns; row = index / columns;
            }
            else if (companionAvailable && product >= 2)
            {
                columns = 1; rows = Mathf.Max(1, capacity);
                col = index % columns; row = index / columns;
            }
            else
            {
                columns = product == 3 ? Mathf.Min(2, Mathf.Max(1, capacity))
                    : product == 2 ? Mathf.Max(1, capacity) : 6;
                rows = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(1, capacity) / (float)columns));
                col = index % columns; row = index / columns;
            }

            float surfaceTop = r.y + r.height * GrillSurfaceTop;
            float surfaceBottom = r.y + r.height * GrillSurfaceBottom;
            float firstY = surfaceTop + meatSize.y * .5f;
            float lastY = surfaceBottom - meatSize.y * .5f;
            float y = rows <= 1 || lastY <= firstY ? (firstY + lastY) * .5f
                : Mathf.Lerp(firstY, lastY, row / (float)(rows - 1));

            // The rendered grill is perspective-trapezoidal: narrow at the rear and wider at the front.
            // Use the narrower edge across the meat's full depth so no slot can hang over the grate sides.
            float topT = Mathf.Clamp01((y - meatSize.y * .5f - surfaceTop) / (surfaceBottom - surfaceTop));
            float bottomT = Mathf.Clamp01((y + meatSize.y * .5f - surfaceTop) / (surfaceBottom - surfaceTop));
            float leftEdge = r.x + r.width * Mathf.Max(LeftEdgeAt(topT), LeftEdgeAt(bottomT));
            float rightEdge = r.x + r.width * Mathf.Min(RightEdgeAt(topT), RightEdgeAt(bottomT));
            float zoneStart = companionAvailable
                ? product == 1 ? .5f : product == 3 ? .5f : 0f
                : 0f;
            float zoneEnd = companionAvailable
                ? product == 0 ? .5f : product == 2 ? .5f : 1f
                : 1f;
            float zonePadding = companionAvailable && (product == 0 || product == 1 || product == 2 || product == 3) ? 1f : 0f;
            float zoneLeft = Mathf.Lerp(leftEdge, rightEdge, zoneStart) + meatSize.x * .5f
                + (companionAvailable && (product == 1 || product == 3) ? zonePadding : 0f);
            float zoneRight = Mathf.Lerp(leftEdge, rightEdge, zoneEnd) - meatSize.x * .5f
                - (companionAvailable && (product == 0 || product == 2) ? zonePadding : 0f);
            float x;
            if (product == 3 && companionAvailable && columns > 1)
            {
                // Anchor the first broad Vacío inside the right half and leave only a
                // one-unit seam before the second cut, using almost all of the width.
                x = zoneLeft + col * (meatSize.x + 1f);
            }
            else
            {
                x = columns <= 1 || zoneRight <= zoneLeft ? (zoneLeft + zoneRight) * .5f
                    : Mathf.Lerp(zoneLeft, zoneRight, col / (float)(columns - 1));
            }
            return new Vector2(x, y);
        }

        private static float LeftEdgeAt(float depth) => Mathf.Lerp(GrillBackLeft, GrillFrontLeft, depth);
        private static float RightEdgeAt(float depth) => Mathf.Lerp(GrillBackRight, GrillFrontRight, depth);

        public Vector2 BarrelSlotPosition(int product, int slot)
        {
            Rect r = BoundsForProduct(product);
            Vector2 normalized = BarrelDrinkScatter[Mathf.Max(0, slot) % BarrelDrinkScatter.Length];
            return new Vector2(r.x + r.width * normalized.x, r.y + r.height * normalized.y);
        }

        /// <summary>Stable loose-pile orientation for each real beverage slot; never changes inventory.</summary>
        public float BarrelSlotRotation(int slot) => BarrelDrinkRotations[Mathf.Max(0, slot) % BarrelDrinkRotations.Length];
    }
}
