using System;
using System.Collections.Generic;
using UnityEngine;

namespace HayChoriYPaty
{
    /// <summary>Pooled native cutout animation in the existing kitchen camera, not a second simulation.</summary>
    internal sealed class StreetWorkerProjection : IDisposable
    {
        internal const float Height = 98f, Width = 90f, Waist = .76f;
        private const float WaistOverlap = .025f;
        // Cooks and mozos meet torso and legs below the hands of every walk pose (the hands end about 20 % up),
        // so no loose fingers or apron steps show when the two cutouts come from different poses.
        private const float CookTorsoShare = .805f, CookLegShare = .205f;
        // The drinks servers' aprons all end above the bottom 17 % of the drawing: joining there leaves only trousers and
        // shoes in the leg cutout, so no apron edge is cut. A pickup moves the torso and keeps the higher join that covers it.
        private const float DrinkTorsoShare = .835f, DrinkLegShare = .18f;
        private static float TorsoShare(StreetWorkerRole role, bool reaching) =>
            !Beverage(role) ? CookTorsoShare : reaching ? Waist + WaistOverlap : DrinkTorsoShare;
        private static float LegShare(StreetWorkerRole role, bool reaching) =>
            !Beverage(role) ? CookLegShare : reaching ? 1f - Waist + WaistOverlap : DrinkLegShare;
        // Shared active-kitchen depth: keep food's local stack ordering within a small
        // foot-depth band instead of letting it outrank characters across the whole aisle.
        internal static int SceneDepth(float canvasY) =>
            Mathf.Clamp(Mathf.RoundToInt(canvasY * 32f) - 24000, -32000, 32000);

        // Transparent atlas pixels below the shoes in each cooking crop; compensated to keep one stable foot baseline.
        private static readonly float[] CookingPoseFootInsetPixels = { 21f, 20f, 22f, 22f };
        private const float GrillContactTransitionDistance = 60f;
        private struct Art
        {
            public Texture2D Texture;
            public Rect Bounds;
            public bool Flip;
            public Vector2 Palm;
        }
        private sealed class Visual
        {
            public Transform Root;
            public SpriteRenderer Torso, LeftLeg, RightLeg, Fingers, CookingPose, AngryCue;
            public Vector2 Palm;
            public int ProductOrder;
        }
        private readonly Transform parent;
        private readonly Material material;
        private readonly Dictionary<int, Visual> workers = new Dictionary<int, Visual>();
        private struct SpriteKey : IEquatable<SpriteKey>
        {
            public Texture2D Texture;
            public Rect Bounds;
            public bool Equals(SpriteKey other) => Texture == other.Texture && Bounds == other.Bounds;
            public override bool Equals(object obj) => obj is SpriteKey && Equals((SpriteKey)obj);
            public override int GetHashCode() => unchecked(Texture.GetHashCode()*397 ^ Bounds.GetHashCode());
        }
        private readonly Dictionary<SpriteKey, Sprite> sprites = new Dictionary<SpriteKey, Sprite>();
        private readonly HashSet<int> liveIds = new HashSet<int>();
        private readonly List<int> stale = new List<int>();
        private readonly Texture2D extension, premiumExtension, fernetExtension;
        private readonly Texture2D cookingPoses;
        private Texture2D premiumCookingPoses;
        private Texture2D angryCueTexture;
        private Sprite angryCueSprite;
        private Texture2D normal, diagonal, premium, premiumDiagonal, drink, fernet, mozo, mozoDiagonal, mozoExtension;
        private Texture2D mozoSource, mozoDiagonalSource;
        private bool matched;
        // One same-sized window per cooking pose, centred on the shoes: the whole figure (hair, both arms, tongs, feet) fits
        // and neither the size nor the feet move between frames. Tighter, uneven crops used to cut the hair and an arm.
        internal static readonly Rect[] CookingPoseBounds = {
            new Rect(61,0,506,662), new Rect(602,0,506,662),
            new Rect(61,669,506,662), new Rect(602,669,506,662)
        };
        // Alpha-tight top inset of the hair inside each reviewed source crop, in source pixels.
        // Measured from street-parrillero-cooking-arms-v1.png (alpha > 0); palette variants keep alpha.
        private static readonly float[] CookingPoseHairTopInsetPixels = { 7f, 7f, 8f, 7f };
        internal static readonly Vector2 CookingPoseAtlasSize = new Vector2(1175f,1338f);
        private static readonly Rect[] ExtensionBounds = { new Rect(28,11,206,279),new Rect(298,11,195,278),new Rect(562,11,213,277),new Rect(848,11,209,277),new Rect(34,299,226,280),new Rect(296,299,208,280),new Rect(557,299,217,280),new Rect(831,299,223,280),new Rect(41,588,218,281),new Rect(290,588,222,281),new Rect(564,588,217,281),new Rect(835,588,212,281),new Rect(38,876,173,272),new Rect(306,881,195,265),new Rect(598,883,176,268),new Rect(887,878,173,272),new Rect(37,1158,180,272),new Rect(326,1158,187,269),new Rect(567,1158,191,269),new Rect(866,1158,186,267) };
        // In-between walk step of the drinks servers (tools/art/make_apron_passing_poses.swift): the stride drawings with
        // the shins and shoes standing under the hips, in the same atlas layout.
        private readonly Texture2D extensionPassing, fernetExtensionPassing;
        private Texture2D drinkPassing, fernetPassing;
        private bool drinkPassingMatched;
        // Same idea for the cooks' and waiter's diagonal walk (tools/art/make_cook_diagonal_passing.swift): both authored
        // strides have the same foot forward, so between them the feet come back under the hips.
        private readonly Texture2D diagonalPassing;
        private Texture2D premiumDiagonalPassing, mozoDiagonalPassing;
        public bool Ready => normal != null && diagonal != null && drink != null && extension != null;
        internal StreetWorkerProjection(Transform parent, Material material)
        {
            this.parent = parent; this.material = material;
            extension = Resources.Load<Texture2D>("street-worker-direction-extension-v1");
            extensionPassing = Resources.Load<Texture2D>("street-worker-direction-extension-passing-v1");
            diagonalPassing = Resources.Load<Texture2D>("street-parrillero-diagonal-passing-v1");
            if (diagonalPassing != null)
                premiumDiagonalPassing = StreetWorkerAppearance.CreateVariant(diagonalPassing, StreetWorkerRole.ParrilleroPremium,
                    PassingRecolorBounds(), new Vector2(1536,1024));
            cookingPoses = Resources.Load<Texture2D>("street-parrillero-cooking-arms-v1");
            if (cookingPoses != null)
                premiumCookingPoses = StreetWorkerAppearance.CreateVariant(cookingPoses, StreetWorkerRole.ParrilleroPremium,
                    CookingPoseBounds, CookingPoseAtlasSize);
            if (extension != null)
            {
                Rect[] food = new Rect[4], beverage = new Rect[16];
                Array.Copy(ExtensionBounds, 0, food, 0, 4); Array.Copy(ExtensionBounds, 4, beverage, 0, 16);
                var size = new Vector2(extension.width, extension.height);
                premiumExtension = StreetWorkerAppearance.CreateVariant(extension, StreetWorkerRole.ParrilleroPremium, food, size);
                fernetExtension = StreetWorkerAppearance.CreateVariant(extension, StreetWorkerRole.Fernetero, beverage, size);
                if (extensionPassing != null)
                    fernetExtensionPassing = StreetWorkerAppearance.CreateVariant(extensionPassing, StreetWorkerRole.Fernetero, beverage, size);
            }
        }
        // The role tint covers 36%..88% of a pose and reaches the soles of the raised feet of a stride. With both feet down the
        // soles sit lower, so stretch the band to the bottom of the cell (same upper edge) and they do not flicker white.
        private static Rect[] PassingRecolorBounds() => Array.ConvertAll(StreetView.WorkerDiagonalPoseBounds, pose =>
        {
            float height = pose.height * (1f - .36f) / (.88f - .36f);
            return new Rect(pose.x, pose.y + .36f * (pose.height - height), pose.width, height);
        });
        public void SetArt(Texture2D normal, Texture2D diagonal, Texture2D premium, Texture2D premiumDiagonal,
            Texture2D drink, Texture2D fernet, bool matched)
        {
            this.normal = normal; this.diagonal = diagonal; this.premium = premium; this.premiumDiagonal = premiumDiagonal;
            this.drink = drink; this.fernet = fernet; this.matched = matched;
            if (drink != null && (drinkPassing == null || drinkPassingMatched != matched))
            {
                if (fernetPassing != null) UnityEngine.Object.Destroy(fernetPassing);
                drinkPassingMatched = matched;
                drinkPassing = Resources.Load<Texture2D>(matched ? "street-cocacolero-levels3-5-passing-v1" : "street-cocacolero-passing-v1");
                fernetPassing = drinkPassing != null ? StreetWorkerAppearance.CreateVariant(drinkPassing, StreetWorkerRole.Fernetero,
                    StreetView.WorkerDrinkPoseBounds(matched), new Vector2(1247,1261)) : null;
            }
            if (mozoSource != normal && normal != null)
            {
                DestroyMozoVariants();
                mozoSource = normal; mozo = StreetWorkerAppearance.CreateVariant(normal, StreetWorkerRole.Mozo, StreetView.WorkerFoodPoseBounds, new Vector2(1315,1197));
            }
            if (mozoDiagonalSource != diagonal && diagonal != null)
            {
                if (mozoDiagonal != null) UnityEngine.Object.Destroy(mozoDiagonal);
                mozoDiagonalSource = diagonal; mozoDiagonal = StreetWorkerAppearance.CreateVariant(diagonal, StreetWorkerRole.Mozo, StreetView.WorkerDiagonalPoseBounds, new Vector2(1536,1024));
                if (diagonalPassing != null && mozoDiagonalPassing == null)
                    mozoDiagonalPassing = StreetWorkerAppearance.CreateVariant(diagonalPassing, StreetWorkerRole.Mozo, PassingRecolorBounds(), new Vector2(1536,1024));
            }
            if (extension != null && mozoExtension == null)
                mozoExtension = StreetWorkerAppearance.CreateVariant(extension, StreetWorkerRole.Mozo, new[] { ExtensionBounds[0], ExtensionBounds[1], ExtensionBounds[2], ExtensionBounds[3] }, new Vector2(extension.width, extension.height));
        }
        private void DestroyMozoVariants()
        {
            if (mozo != null) UnityEngine.Object.Destroy(mozo);
            if (mozoDiagonal != null) UnityEngine.Object.Destroy(mozoDiagonal);
            if (mozoExtension != null) UnityEngine.Object.Destroy(mozoExtension);
            mozo = mozoDiagonal = mozoExtension = null;
        }
        private static bool Beverage(StreetWorker w) => Beverage(w.Role);
        private static bool Beverage(StreetWorkerRole role) => role == StreetWorkerRole.Cocacolero || role == StreetWorkerRole.Fernetero;
        internal static bool IsObscuredIdleWorker(IReadOnlyList<StreetWorker> allWorkers, StreetWorker candidate, float verticalScale, bool activeCooks = false)
        {
            if (candidate == null || candidate.State != StreetWorkerState.Idle || candidate.Role == StreetWorkerRole.Mozo) return false;
            if (activeCooks && IsCook(candidate.Role)) return false;
            // Only suppress genuine legacy duplicates sharing precisely one idle anchor.
            // Bounding-box overlap is expected for a dense horizontal cook row and must not hide staff.
            for (int i = 0; i < allWorkers.Count; i++)
            {
                StreetWorker other = allWorkers[i];
                if (other == null || other == candidate || other.Id >= candidate.Id || other.State != StreetWorkerState.Idle) continue;
                if (Vector2.Distance(other.Position, candidate.Position) <= .5f) return true;
            }
            return false;
        }
        private static bool IsCook(StreetWorkerRole role) => role == StreetWorkerRole.Parrillero || role == StreetWorkerRole.ParrilleroPremium;

        private static bool IsUnoccupiedIdle(StreetWorker worker) =>
            worker != null && worker.State == StreetWorkerState.Idle && !worker.ReturningToWaitPosition &&
            !worker.VisualCooking && worker.CarriedItemId <= 0 && worker.CookingItemId <= 0;

        internal static bool IsWaitingAtPost(StreetWorker worker) =>
            IsUnoccupiedIdle(worker) && (worker.Position - worker.WaitPosition).sqrMagnitude <= 1f;

        internal static bool ShouldFaceCounterAtRest(StreetSimulation simulation, StreetWorker worker)
        {
            if (simulation == null || StreetSimulation.IsTowerDefenseLevel(simulation.LevelIndex) || !IsUnoccupiedIdle(worker))
                return false;
            // Since 2026-12-05 queued cooks watch the grill for a free post instead (IsQueuedCookAtRest).
            if (simulation.UsesActiveCooks && IsCook(worker.Role)) return false;
            return IsWaitingAtPost(worker) && !IsIdleAtGrill(simulation, worker);
        }

        /// <summary>A cook without a grill post standing still at its current queue point (2026-12-05: it faces the grill).</summary>
        internal static bool IsQueuedCookAtRest(StreetSimulation simulation, StreetWorker worker) =>
            simulation != null && !StreetSimulation.IsTowerDefenseLevel(simulation.LevelIndex) && IsUnoccupiedIdle(worker) &&
            simulation.UsesActiveCooks && IsCook(worker.Role) && worker.CookStationIndex < 0 &&
            worker.Position == worker.Target && (worker.Position - simulation.CookQueueWaitPosition(worker)).sqrMagnitude <= 1f;

        internal static StreetWorkerPose SamplePresentationPose(StreetSimulation simulation, StreetWorker worker, out bool showAngryCue)
        {
            StreetWorkerPose pose = StreetWorkerAnimation.Sample(worker, IsIdleAtGrill(simulation, worker));
            showAngryCue = TryGetMozoWaitingSandwichTable(simulation, worker, out Vector2 missingTable);
            if (showAngryCue) pose.Facing = StreetWorkerAnimation.ResolveFacing(missingTable - worker.Position, pose.Facing);
            // The customer counter spans the scene: look straight across it from the existing post.
            else if (ShouldFaceCounterAtRest(simulation, worker)) pose.Facing = StreetFacing.Up;
            // Waiting for a free grill post: look at the grill, which lies below the queue.
            else if (IsQueuedCookAtRest(simulation, worker)) pose.Facing = StreetFacing.Down;
            if (IsFinalBarrelDrinkApproach(simulation, worker)) pose.Facing = StreetFacing.Down;
            // Setting the sandwich down: turn to the table in the rear diagonal, on the side the cook walked in from.
            if (IsTableFacingDeposit(simulation, worker)) pose.Facing = TableDepositFacing(worker.FacingVector.x > .0001f);
            return pose;
        }

        /// <summary>Since 2026-12-03 (tried in Racing, then extended to every level): cooks put the sandwich down facing the table.
        /// Only levels whose cooks walk the sandwich to the table reach this state; Tower Defense has its own equivalent.</summary>
        internal static StreetFacing TableDepositFacing(bool arrivedMovingRight) => arrivedMovingRight ? StreetFacing.UpRight : StreetFacing.UpLeft;
        /// <summary>Seen from behind, the sandwich goes on the table side of the body: it rests on the outer edge of the extended fist and
        /// peeks out past it, drawn behind the figure (measured fist in the diagonal carry cells: x 0–.2 / .8–1, y .45–.66).</summary>
        internal static Vector2 TableDepositPalm(StreetFacing facing) => facing == StreetFacing.UpRight ? new Vector2(.94f, .55f) : new Vector2(.06f, .55f);

        internal static bool IsTableFacingDeposit(StreetSimulation simulation, StreetWorker worker) =>
            simulation != null && worker != null && IsCook(worker.Role) &&
            worker.State == StreetWorkerState.Deposit && worker.CarriedItemId > 0;

        private static bool IsIdleAtGrill(StreetSimulation simulation, StreetWorker worker)
        {
            if (simulation == null || worker == null || worker.State != StreetWorkerState.Idle || !IsCook(worker.Role)) return false;
            int product = worker.Role == StreetWorkerRole.Parrillero ? 0 : 2;
            if (!simulation.UsesActiveCooks)
            {
                Rect legacyGrill = simulation.KitchenLayout.GrillBoundsForProduct(product);
                Vector2 legacyAnchor = simulation.KitchenLayout.GrillWorkPosition(product, 0, 1);
                return legacyGrill.width > 0f && Mathf.Abs(worker.Position.y - legacyAnchor.y) <= 1f &&
                    worker.Position.x >= legacyGrill.xMin - 1f && worker.Position.x <= legacyGrill.xMax + 1f;
            }
            if (worker.CookStationIndex < 0) return false;
            int count = Mathf.Min(StreetKitchenLayout.MaxCookStationsPerGrill, simulation.WorkerCount(worker.Role));
            Vector2 anchor = simulation.KitchenLayout.GrillWorkPosition(product, worker.CookStationIndex, count);
            return Vector2.Distance(worker.Position, anchor) <= 1f;
        }
        internal static bool TryGetMozoWaitingSandwichTable(StreetSimulation simulation, StreetWorker worker, out Vector2 tableCenter)
        {
            tableCenter = default;
            if (simulation == null || worker == null || simulation.Kitchen == null || simulation.KitchenLayout == null ||
                !simulation.UsesActiveCooks || simulation.Phase != RoundPhase.Playing ||
                worker.Role != StreetWorkerRole.Mozo || worker.State != StreetWorkerState.Idle ||
                worker.ReturningToWaitPosition || worker.CarriedItemId > 0 ||
                Vector2.Distance(worker.Position, worker.WaitPosition) > 1f) return false;

            int product = simulation.MissingMozoSandwichProduct(worker);
            if (product < 0) return false;
            Rect table = simulation.KitchenLayout.BoundsForProduct(product);
            if (table.width <= 0f) return false;
            tableCenter = table.center;
            return true;
        }

        private static bool TryCookingPresentationTarget(StreetSimulation simulation, StreetWorker worker,
            out int product, out int slot, out Vector2 target)
        {
            product = -1;
            slot = 0;
            target = Vector2.zero;
            if (simulation == null || simulation.Kitchen == null || worker == null) return false;
            if (worker.CookingItemId > 0)
            {
                StreetFoodUnit unit = simulation.Kitchen.Find(worker.CookingItemId);
                if (unit == null || unit.Location != StreetFoodLocation.Grill || unit.Product < 0 || unit.Product > 3) return false;
                product = unit.Product;
                slot = unit.Slot;
            }
            else if (worker.VisualCooking && worker.VisualCookingProduct >= 0 && worker.VisualCookingProduct < 4)
            {
                product = worker.VisualCookingProduct;
                int firstProduct = worker.Role == StreetWorkerRole.Parrillero ? 0 : 2;
                if (product < firstProduct || product > firstProduct + 1) return false;
            }
            else return false;

            bool companionAvailable = simulation.IsProductAvailable(product ^ 1);
            target = simulation.KitchenLayout.GrillSlotPosition(product, slot, companionAvailable,
                simulation.Kitchen.GrillCapacity(product));
            return true;
        }
        private static float RemainingRouteDistance(StreetWorker worker, Vector2 destination)
        {
            Vector2[] route = worker.Route;
            if (route == null || route.Length == 0) return Vector2.Distance(worker.Position, destination);
            int first = Mathf.Clamp(worker.RouteIndex, 0, route.Length);
            Vector2 previous = worker.Position;
            float distance = 0f;
            for (int i = first; i < route.Length; i++)
            {
                distance += Vector2.Distance(previous, route[i]);
                previous = route[i];
            }
            return distance;
        }

        private static float TravelledRouteDistance(StreetWorker worker, Vector2 start)
        {
            Vector2[] route = worker.Route;
            if (route == null || route.Length == 0) return Vector2.Distance(start, worker.Position);
            int completed = Mathf.Clamp(worker.RouteIndex, 0, route.Length);
            Vector2 previous = start;
            float distance = 0f;
            for (int i = 0; i < completed; i++)
            {
                distance += Vector2.Distance(previous, route[i]);
                previous = route[i];
            }
            return distance + Vector2.Distance(previous, worker.Position);
        }

        private static float GrillContactBlend(StreetSimulation simulation, StreetWorker worker, StreetWorkerPose pose)
        {
            bool cook = IsCook(worker.Role);
            if (!cook) return 0f;
            if (pose.WorkingAtGrill) return 1f;
            if (!simulation.UsesActiveCooks) return 0f;

            int firstProduct = worker.Role == StreetWorkerRole.Parrillero ? 0 : 2;
            if (worker.State == StreetWorkerState.ToGrill)
            {
                Vector2 destination;
                if (worker.CookingItemId > 0) destination = worker.CookingWorkPosition;
                else if (worker.CookStationIndex >= 0)
                {
                    int count = Mathf.Max(1, Mathf.Min(StreetKitchenLayout.MaxCookStationsPerGrill,
                        simulation.WorkerCount(worker.Role)));
                    destination = simulation.KitchenLayout.GrillWorkPosition(firstProduct, worker.CookStationIndex, count);
                }
                else return 0f;

                float remaining = RemainingRouteDistance(worker, destination);
                float blend = 1f - Mathf.SmoothStep(0f, 1f, remaining / GrillContactTransitionDistance);
                return Mathf.Max(worker.GrillContactBlendStart, blend);
            }
            if (worker.State == StreetWorkerState.ToTable && worker.CookingItemId > 0 && worker.CarriedItemId > 0)
            {
                float travelled = TravelledRouteDistance(worker, worker.CookingWorkPosition);
                return 1f - Mathf.SmoothStep(0f, 1f, travelled / GrillContactTransitionDistance);
            }
            return 0f;
        }

        internal static Vector2 PresentationPosition(StreetSimulation simulation, StreetWorker worker)
        {
            if (worker == null) return Vector2.zero;
            Vector2 position = worker.Position;
            if (simulation == null) return position;

            // Keep the rendered root on the real route while walking. A route-distance-dependent
            // vertical correction changed the projected travel vector and looked like acceleration.
            // The stationary reach is handled on the upper-body cutout instead.

            // Share the contact correction between native sprites and the legacy IMGUI fallback,
            // fading it over the route so ToGrill/ToTable state changes cannot teleport the worker.
            StreetWorkerPose pose = StreetWorkerAnimation.Sample(worker, IsIdleAtGrill(simulation, worker));
            float blend = GrillContactBlend(simulation, worker, pose);
            if (blend <= 0f) return position;
            int product = worker.Role == StreetWorkerRole.Parrillero ? 0 : 2;
            float contactOffset = simulation.KitchenLayout.GrillVisibleTopInset(product) +
                simulation.KitchenLayout.GrillVisualContactOffset(product);
            position.y += contactOffset * blend;
            return position;
        }

        internal const float BarrelDrinkApproachFacingDistance = 48f;

        internal static bool IsFinalBarrelDrinkApproach(StreetSimulation simulation, StreetWorker worker)
        {
            if (simulation == null || worker == null || worker.Role != StreetWorkerRole.Cocacolero ||
                worker.State != StreetWorkerState.ToStation || (worker.Product != 4 && worker.Product != 6)) return false;
            return RemainingRouteDistance(worker, simulation.KitchenLayout.PickupPosition(worker.Product)) <=
                BarrelDrinkApproachFacingDistance;
        }

        internal static float BarrelDrinkPickupBodyLift(StreetSimulation simulation, StreetWorker worker)
        {
            if (simulation == null || worker == null || worker.Role != StreetWorkerRole.Cocacolero ||
                worker.State != StreetWorkerState.Pickup || (worker.Product != 4 && worker.Product != 6)) return 0f;
            Rect barrel = simulation.KitchenLayout.BoundsForProduct(worker.Product);
            if (barrel.width <= 0f) return 0f;
            // Animate only while stopped. The torso reaches over the barrel while the feet/root
            // remain fixed; the zero-at-ends curve also avoids a jump when walking resumes.
            return BarrelDrinkTorsoSink(barrel.height, worker.PickupProgress);
        }

        private static float BarrelDrinkTorsoSink(float barrelHeight, float progress) =>
            Mathf.Max(0f, barrelHeight - 24f) * Mathf.Sin(Mathf.Clamp01(progress) * Mathf.PI);
        internal static float PresentationScale(StreetSimulation simulation, StreetWorker worker)
        {
            // Staff density is solved by assigning only four cooks to physical posts; sprites
            // retain their original responsive scale regardless of the waiting queue length.
            return 1f;
        }
        private static int RowSortBias(StreetSimulation simulation, StreetWorker worker, Vector2 displayPosition)
        {
            if (simulation == null || worker == null || !simulation.UsesActiveCooks || !IsCook(worker.Role))
                return Mathf.Clamp(Mathf.RoundToInt(displayPosition.x / StreetSceneLayout.Width * 4f), 0, 4);
            int index = 0, count = 0;
            foreach (StreetWorker other in simulation.Workers)
            {
                if (other.Role != worker.Role) continue;
                if (other.Id == worker.Id) index = count;
                count++;
            }
            return count <= 1 ? 0 : Mathf.RoundToInt(Mathf.Lerp(-4f, 4f, index / (float)(count - 1)));
        }
        private Texture2D BaseTexture(StreetWorkerRole role) => role == StreetWorkerRole.Mozo && mozo != null ? mozo : Beverage(role) ? (role == StreetWorkerRole.Fernetero ? fernet : drink)
            : role == StreetWorkerRole.ParrilleroPremium ? premium : normal;
        private Texture2D Extension(StreetWorkerRole role) => role == StreetWorkerRole.Mozo && mozoExtension != null ? mozoExtension : role == StreetWorkerRole.ParrilleroPremium ? premiumExtension
            : role == StreetWorkerRole.Fernetero ? fernetExtension : extension;
        private static bool Diagonal(StreetFacing f) => ((int)f & 1) == 1;
        private static bool SideOn(StreetFacing f) => f == StreetFacing.Left || f == StreetFacing.Right;
        private static int Quarter(StreetFacing f) => f == StreetFacing.DownLeft ? 0 : f == StreetFacing.DownRight ? 1 : f == StreetFacing.UpLeft ? 2 : 3;
        private Art Original(StreetWorker w, int frame, bool flip) => Original(w.Role, frame, flip);
        private Art Original(StreetWorkerRole w, int frame, bool flip)
        {
            Texture2D texture = BaseTexture(w);
            Rect source = Beverage(w) ? StreetView.WorkerDrinkPoseBounds(matched)[frame] : StreetView.WorkerFoodPoseBounds[frame];
            Vector2 authored = Beverage(w) ? new Vector2(1247,1261) : new Vector2(1315,1197);
            source = new Rect(source.x * texture.width / authored.x, source.y * texture.height / authored.y,
                source.width * texture.width / authored.x, source.height * texture.height / authored.y);
            return new Art { Texture = texture, Bounds = source, Flip = flip, Palm = new Vector2(.5f,.58f) };
        }
        private Art Supplemental(StreetWorkerRole w, int index, bool flip, Vector2 palm)
            => new Art { Texture = Extension(w), Bounds = ExtensionBounds[index], Flip = flip, Palm = palm };
        private Art CookPoseArt(StreetWorker worker, int frame)
        {
            Texture2D texture = worker.Role == StreetWorkerRole.ParrilleroPremium && premiumCookingPoses != null
                ? premiumCookingPoses : cookingPoses;
            Rect source = CookingPoseBounds[Mathf.Clamp(frame, 0, CookingPoseBounds.Length - 1)];
            Vector2 scale = new Vector2(texture.width / CookingPoseAtlasSize.x, texture.height / CookingPoseAtlasSize.y);
            Rect bounds = new Rect(source.x * scale.x, source.y * scale.y, source.width * scale.x, source.height * scale.y);
            return new Art { Texture = texture, Bounds = bounds, Palm = new Vector2(.5f, 1f) };
        }
        private Art Walk(StreetWorker w, StreetFacing facing, int contact, bool moving) => Walk(w.Role, facing, contact, moving);
        private Art Walk(StreetWorkerRole w, StreetFacing facing, int contact, bool moving)
        {
            if (Diagonal(facing))
            {
                int quarter = Quarter(facing);
                if (Beverage(w)) return Supplemental(w, 4 + quarter * 2 + contact, false, Vector2.zero);
                Texture2D texture = w == StreetWorkerRole.Mozo && mozoDiagonal != null ? mozoDiagonal : w == StreetWorkerRole.ParrilleroPremium ? premiumDiagonal : diagonal;
                // Both authored front diagonals step to the lower right: mirror the down-left one so the foot leads the walk.
                return new Art { Texture = texture, Bounds = StreetView.WorkerDiagonalPoseBounds[quarter * 2 + contact],
                    Flip = facing == StreetFacing.DownLeft };
            }
            int first = facing == StreetFacing.Down ? 0 : facing == StreetFacing.Up ? 4 : 8;
            bool flip = first == 8 && (Beverage(w) ? facing == StreetFacing.Left : facing == StreetFacing.Right);
            return Original(w, first + (moving ? 1 + contact : 0), flip);
        }
        private Art Passing(Art stride)
        {
            Texture2D texture = stride.Texture == drink ? drinkPassing : stride.Texture == fernet ? fernetPassing
                : stride.Texture == diagonal ? diagonalPassing : stride.Texture == premiumDiagonal ? premiumDiagonalPassing
                : stride.Texture == mozoDiagonal ? mozoDiagonalPassing : stride.Texture == extension ? extensionPassing : stride.Texture == fernetExtension ? fernetExtensionPassing : null;
            if (texture != null) stride.Texture = texture;
            return stride;
        }
        // Cooks and mozos wear a long apron: torso and legs come from the same drawing whenever there is one,
        // so nothing comes loose at the waist. Only a carrying stride still pairs two drawings.
        // Drinks servers stand with hands on hips, so their passing step is its own drawing (see Passing) instead.
        // Carrying, they join below the apron; only a diagonal carry needs legs that point its way.
        private void JoinCutouts(StreetWorkerRole role, StreetFacing facing, int contact, bool moving, bool passing, bool carrying,
            ref Art upper, ref Art legs)
        {
            if (Beverage(role))
            {
                if (carrying)
                {
                    if (!Diagonal(facing)) return;
                    legs = !moving ? upper : passing ? Passing(Walk(role, facing, contact, true)) : Walk(role, facing, contact, true);
                }
                else if (moving)
                {
                    if (passing) upper = Passing(upper);
                    legs = upper; // one whole drawing per step: stride, in-between, other stride, in-between
                }
                else upper = legs;
            }
            else if (carrying) { if (passing) legs = upper; }
            else if (moving && Diagonal(facing))
            {
                if (passing) upper = Passing(upper);
                legs = upper; // one whole drawing per step: stride, feet together, stride, feet together
            }
            else if (passing) upper = legs; // cardinal passing step and standing: the whole standing figure
        }
        private Art Carry(StreetWorker w, StreetFacing facing) => Carry(w.Role, facing, w.State == StreetWorkerState.ToTable);
        private Art Carry(StreetWorkerRole w, StreetFacing facing, bool toTable)
        {
            if (!Beverage(w))
            {
                if (!Diagonal(facing))
                {
                    Art a = Original(w, facing == StreetFacing.Down ? 12 : facing == StreetFacing.Up ? 13 : 7, facing == StreetFacing.Right);
                    a.Palm = facing == StreetFacing.Down ? new Vector2(.5f,.68f) : facing == StreetFacing.Up ? new Vector2(.68f,.65f) : new Vector2(.23f,.67f);
                    // Keep the real unit beside the hand/forearm at waist height, not near the face.
                    if (facing == StreetFacing.Up && (w == StreetWorkerRole.Mozo || toTable))
                        a.Palm = new Vector2(.98f, .65f);
                    return a;
                }
                int q = Quarter(facing), index = q < 2 ? 1 - q : q;
                return Supplemental(w, index, false, new Vector2(q < 2 ? .36f : q == 2 ? .21f : .81f, q < 2 ? .68f : .65f));
            }
            if (Diagonal(facing))
            {
                int q = Quarter(facing);
                Vector2 palm = new Vector2(q == 0 ? .75f : q == 1 ? .69f : q == 2 ? .22f : .81f, q < 2 ? .68f : .65f);
                return Supplemental(w, 16 + q, q == 0, palm);
            }
            int cell = facing == StreetFacing.Down ? 12 : facing == StreetFacing.Up ? 13 : facing == StreetFacing.Left ? 14 : 15;
            return Supplemental(w, cell, facing == StreetFacing.Left,
                new Vector2(facing == StreetFacing.Down ? .25f : facing == StreetFacing.Up ? .83f : .80f, facing == StreetFacing.Up ? .65f : .68f));
        }
        /// <summary>One cutout of the campaign's split crew body, in logical pixels with Y up from the feet.</summary>
        internal struct BodyPart
        {
            public Sprite Sprite;
            public bool Flip;
            public Vector2 Offset;
            public float Scale;
        }

        /// <summary>
        /// Samples the same torso-over-legs cutouts that <see cref="Sync"/> draws for the campaign crew
        /// (eight gait directions, carry, pickup reach) for presentations that are not driven by
        /// <see cref="StreetSimulation"/>. Offsets/scales are in campaign logical pixels; the palm is
        /// relative to the feet. Presentation only.
        /// </summary>
        internal bool TrySampleBody(StreetWorkerRole role, StreetFacing facing, bool moving, int frame, bool carrying,
            bool pickingUp, bool pickupFlip, bool barrelPickup, float frontBarrelHeight, float pickupProgress, float bob, bool tableDeposit,
            out BodyPart torso, out BodyPart leftLeg, out BodyPart rightLeg, out Vector2 palm, out bool rear, bool toTable = false)
        {
            torso = leftLeg = rightLeg = default(BodyPart);
            palm = Vector2.zero;
            rear = facing == StreetFacing.Up || facing == StreetFacing.UpLeft || facing == StreetFacing.UpRight;
            if (!Ready) return false;
            int contact = frame >= 2 ? 1 : 0;
            Art upper = carrying || tableDeposit ? Carry(role, facing, toTable) : Walk(role, facing, contact, moving);
            // Putting the sandwich down facing the table: one complete diagonal figure (no legs, no waist seam), as in Sync.
            if (tableDeposit) upper.Palm = TableDepositPalm(facing);
            else if (pickingUp)
                // A barrel reached from its side (La Renga) uses the side carry pose; otherwise the campaign's front reach.
                upper = barrelPickup ? Carry(role, facing == StreetFacing.Left || facing == StreetFacing.Right ? facing : StreetFacing.Down, false)
                    : Beverage(role) ? Carry(role, facing, false) : Original(role, 11, pickupFlip);
            if (upper.Texture == null) return false;
            bool passing = !moving || (frame & 1) == 1;
            StreetFacing legFacing = Diagonal(facing) ? (rear ? StreetFacing.Up : StreetFacing.Down) : facing;
            Art legs = passing ? Walk(role, legFacing, 0, false) : Walk(role, facing, contact, true);
            if (legs.Texture == null) return false;
            bool reaching = pickingUp || barrelPickup;
            if (!reaching && !tableDeposit) JoinCutouts(role, facing, contact, moving, passing, carrying, ref upper, ref legs);
            float upperScale = Scale(upper), legScale = Scale(legs);
            float splitRatio = tableDeposit ? 1f : TorsoShare(role, reaching);
            float split = upper.Bounds.height * splitRatio;
            float reach = pickingUp && !tableDeposit ? Mathf.Sin(Mathf.Clamp01(pickupProgress) * Mathf.PI) * Height * (barrelPickup ? -.08f : .20f) : 0f;
            float upperBottom = upper.Bounds.height * (1f - splitRatio) * upperScale - bob - reach;
            float legHeight = legs.Bounds.height * LegShare(role, reaching), half = legs.Bounds.width * .5f;
            float barrelTorsoSink = 0f;
            if (barrelPickup && frontBarrelHeight > 0f)
            {
                // Campaign front reach: the body goes down behind the barrel while both feet stay on the ground.
                barrelTorsoSink = BarrelDrinkTorsoSink(frontBarrelHeight, pickupProgress);
                upperBottom -= barrelTorsoSink;
            }
            else if (barrelPickup)
            {
                // Side pickup uses a different carry cutout; keep its apron joined to the legs.
                upperBottom = Mathf.Min(upperBottom, legHeight * legScale - WaistOverlap * upper.Bounds.height * upperScale);
            }
            torso = new BodyPart { Sprite = Slice(upper.Texture, new Rect(upper.Bounds.x, upper.Bounds.y, upper.Bounds.width, split)),
                Flip = upper.Flip, Offset = new Vector2(0f, upperBottom), Scale = upperScale };
            bool lifts = Beverage(role) && carrying && SideOn(facing); // only side on does the halfway split fall between the two feet
            float leftLift = lifts && moving && frame == 1 ? 2f : 0f;
            float rightLift = lifts && moving && frame == 3 ? 2f : 0f;
            float quarterWidth = legs.Bounds.width * legScale * .25f;
            if (legs.Flip) { float t = leftLift; leftLift = rightLift; rightLift = t; }
            leftLeg = new BodyPart { Sprite = Slice(legs.Texture, new Rect(legs.Bounds.x, legs.Bounds.yMax - legHeight, half, legHeight)),
                Flip = legs.Flip, Offset = new Vector2(legs.Flip ? quarterWidth : -quarterWidth, leftLift), Scale = legScale };
            rightLeg = new BodyPart { Sprite = Slice(legs.Texture, new Rect(legs.Bounds.x + half, legs.Bounds.yMax - legHeight, half, legHeight)),
                Flip = legs.Flip, Offset = new Vector2(legs.Flip ? -quarterWidth : quarterWidth, rightLift), Scale = legScale };
            if (tableDeposit) leftLeg = rightLeg = default(BodyPart); // no sprite: the renderers switch off
            float handX = (upper.Palm.x - .5f) * upper.Bounds.width * upperScale;
            if (upper.Flip) handX = -handX;
            palm = new Vector2(handX, (1f - upper.Palm.y) * upper.Bounds.height * upperScale - bob + reach - barrelTorsoSink);
            return true;
        }
        internal Sprite MozoStandingSprite(StreetFacing facing, out bool flip)
        {
            flip = false;
            if (!Ready) return null;
            Art pose = Walk(StreetWorkerRole.Mozo, facing, 0, false);
            flip = pose.Flip;
            return pose.Texture != null ? Slice(pose.Texture, pose.Bounds) : null;
        }

        private Sprite Slice(Texture2D texture, Rect bounds)
        {
            // Value-type keys: no key/texture/pixel allocation in steady-state gait.
            var key = new SpriteKey { Texture = texture, Bounds = bounds };
            Sprite sprite;
            if (sprites.TryGetValue(key, out sprite)) return sprite;
            Rect uv = new Rect(bounds.x, texture.height - bounds.yMax, bounds.width, bounds.height);
            sprite = Sprite.Create(texture, uv, new Vector2(.5f,0f), 100f, 0, SpriteMeshType.FullRect);
            sprite.name = texture.name + "_cutout"; sprite.hideFlags = HideFlags.DontSave;
            sprites.Add(key, sprite); return sprite;
        }
        private SpriteRenderer Part(Transform root, string name)
        {
            var go = new GameObject(name); go.hideFlags = HideFlags.DontSave; go.layer = 30;
            go.transform.SetParent(root, false);
            var sr = go.AddComponent<SpriteRenderer>(); sr.sharedMaterial = material; return sr;
        }
        private Visual Create(int id)
        {
            var go = new GameObject("Worker_" + id); go.hideFlags = HideFlags.DontSave; go.layer = 30;
            go.transform.SetParent(parent, false);
            var v = new Visual { Root = go.transform };
            v.Torso = Part(v.Root,"Torso"); v.LeftLeg = Part(v.Root,"LeftLeg"); v.RightLeg = Part(v.Root,"RightLeg"); v.Fingers = Part(v.Root,"GripFingers");
            v.CookingPose = Part(v.Root,"CookingPose"); v.CookingPose.enabled = false;
            v.AngryCue = Part(v.Root,"MozoEmptySandwichAngryCue"); v.AngryCue.enabled = false;
            workers.Add(id,v); return v;
        }
        private float Scale(Art art) => Mathf.Min(Width / art.Bounds.width, Height / art.Bounds.height);
        internal static float CookingPoseFootInset(int frame)
        {
            int index = Mathf.Clamp(frame, 0, CookingPoseBounds.Length - 1);
            Rect bounds = CookingPoseBounds[index];
            return CookingPoseFootInsetPixels[index] * Mathf.Min(Width / bounds.width, Height / bounds.height);
        }
        /// <summary>Transparent atlas pixels above the hair in the cooking crop of this frame.</summary>
        internal static float CookingPoseHairTopInset(int frame) =>
            CookingPoseHairTopInsetPixels[Mathf.Clamp(frame, 0, CookingPoseBounds.Length - 1)];
        internal static float CookingPoseVisibleHairHeight(int frame)
        {
            int index = Mathf.Clamp(frame, 0, CookingPoseBounds.Length - 1);
            Rect bounds = CookingPoseBounds[index];
            float spriteScale = Mathf.Min(Width / bounds.width, Height / bounds.height);
            return (bounds.height - CookingPoseHairTopInsetPixels[index]) * spriteScale;
        }
        internal bool CookingPoseAvailable => cookingPoses != null;
        internal Sprite EnsureMozoAngryCueSprite()
        {
            if (angryCueSprite != null) return angryCueSprite;
            const int size = 64;
            Color32[] pixels = new Color32[size * size];
            PaintCueCircle(pixels, size, 31.5f, 31.5f, 30.5f, new Color32(0x5A, 0x17, 0x18, 0xFF));
            PaintCueCircle(pixels, size, 31.5f, 31.5f, 27.5f, new Color32(0xEF, 0x4A, 0x3D, 0xFF));
            PaintCueCircle(pixels, size, 22f, 43f, 4.1f, new Color32(0xFF, 0x86, 0x71, 0x95));
            PaintCueSegment(pixels, size, new Vector2(13f, 50f), new Vector2(28f, 42f), 3.8f, new Color32(0x32, 0x10, 0x12, 0xFF));
            PaintCueSegment(pixels, size, new Vector2(51f, 50f), new Vector2(36f, 42f), 3.8f, new Color32(0x32, 0x10, 0x12, 0xFF));
            PaintCueCircle(pixels, size, 22.5f, 35f, 2.8f, new Color32(0x25, 0x0D, 0x0E, 0xFF));
            PaintCueCircle(pixels, size, 40.5f, 35f, 2.8f, new Color32(0x25, 0x0D, 0x0E, 0xFF));
            PaintCueSegment(pixels, size, new Vector2(20f, 19f), new Vector2(32f, 25f), 2.4f, new Color32(0x32, 0x10, 0x12, 0xFF));
            PaintCueSegment(pixels, size, new Vector2(32f, 25f), new Vector2(44f, 19f), 2.4f, new Color32(0x32, 0x10, 0x12, 0xFF));

            angryCueTexture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                name = "Worker_Mozo_EmptySandwich_AngryCue",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.DontSave
            };
            angryCueTexture.SetPixels32(pixels);
            angryCueTexture.Apply(false, true);
            angryCueSprite = Sprite.Create(angryCueTexture, new Rect(0f, 0f, size, size),
                new Vector2(.5f, .5f), 100f, 0, SpriteMeshType.FullRect);
            angryCueSprite.name = "Worker_Mozo_EmptySandwich_AngryCue_Sprite";
            angryCueSprite.hideFlags = HideFlags.DontSave;
            return angryCueSprite;
        }
        private static void PaintCueCircle(Color32[] pixels, int size, float cx, float cy, float radius, Color32 color)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(cx - radius - 1f));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(cx + radius + 1f));
            int minY = Mathf.Max(0, Mathf.FloorToInt(cy - radius - 1f));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(cy + radius + 1f));
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    float distance = Vector2.Distance(new Vector2(x + .5f, y + .5f), new Vector2(cx, cy));
                    BlendCuePixel(pixels, y * size + x, color, Mathf.Clamp01(radius + .5f - distance));
                }
        }
        private static void PaintCueSegment(Color32[] pixels, int size, Vector2 start, Vector2 end, float width, Color32 color)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(start.x, end.x) - width));
            int maxX = Mathf.Min(size - 1, Mathf.CeilToInt(Mathf.Max(start.x, end.x) + width));
            int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(start.y, end.y) - width));
            int maxY = Mathf.Min(size - 1, Mathf.CeilToInt(Mathf.Max(start.y, end.y) + width));
            Vector2 delta = end - start;
            float lengthSquared = Mathf.Max(.0001f, delta.sqrMagnitude);
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2 point = new Vector2(x + .5f, y + .5f);
                    float t = Mathf.Clamp01(Vector2.Dot(point - start, delta) / lengthSquared);
                    float distance = Vector2.Distance(point, start + delta * t);
                    BlendCuePixel(pixels, y * size + x, color, Mathf.Clamp01(width * .5f + .5f - distance));
                }
        }
        private static void BlendCuePixel(Color32[] pixels, int index, Color32 color, float coverage)
        {
            if (coverage <= 0f) return;
            Color destination = pixels[index];
            Color source = color;
            float sourceAlpha = source.a * coverage;
            float outAlpha = sourceAlpha + destination.a * (1f - sourceAlpha);
            if (outAlpha <= .0001f) return;
            Color result = (source * sourceAlpha + destination * (destination.a * (1f - sourceAlpha))) / outAlpha;
            result.a = outAlpha;
            pixels[index] = result;
        }
        private void DrawPart(SpriteRenderer renderer, Art art, Rect source, Vector2 local, int order, float scaleMultiplier = 1f)
        {
            renderer.sprite = Slice(art.Texture, source); renderer.flipX = art.Flip;
            renderer.transform.localPosition = new Vector3(local.x*.01f, local.y*.01f,0);
            renderer.transform.localScale = Vector3.one * (Scale(art) * scaleMultiplier);
            renderer.sortingOrder = order; renderer.enabled = true;
        }
        public void Sync(StreetSimulation sim, float verticalScale, float canvasHeight)
        {
            if (!Ready) return;
            liveIds.Clear();
            foreach (StreetWorker w in sim.Workers)
            {
                liveIds.Add(w.Id); Visual v;
                if (!workers.TryGetValue(w.Id,out v)) v = Create(w.Id);
                if (IsObscuredIdleWorker(sim.Workers, w, verticalScale, sim.UsesActiveCooks))
                {
                    if (v.Root.gameObject.activeSelf) v.Root.gameObject.SetActive(false);
                    continue;
                }
                if (!v.Root.gameObject.activeSelf) v.Root.gameObject.SetActive(true);
                Vector2 displayPosition = PresentationPosition(sim, w);
                float presentationScale = PresentationScale(sim, w);
                StreetWorkerPose pose = SamplePresentationPose(sim, w, out bool showAngryCue);
                int contact = pose.Frame >= 2 ? 1 : 0;
                bool hasCookingPose = pose.Cooking && cookingPoses != null &&
                    TryCookingPresentationTarget(sim, w, out _, out _, out _);
                // The shared position already anchors either renderer at the fitted grill rim.
                // Only the integrated cooking atlas needs its own transparent-foot crop correction.
                if (pose.WorkingAtGrill && hasCookingPose)
                    displayPosition.y += CookingPoseFootInset(pose.CookingFrame) / Mathf.Max(.01f, verticalScale);
                bool barrelDrinkPickup = pose.PickingUp && w.Role == StreetWorkerRole.Cocacolero &&
                    (w.Product == 4 || w.Product == 6);
                Art upper = pose.Carrying ? Carry(w,pose.Facing) : Walk(w,pose.Facing,contact,pose.Moving);
                if (pose.Cooking) upper = Original(w, 0, false);
                if (pose.PickingUp)
                    upper = barrelDrinkPickup
                        ? Carry(w, StreetFacing.Down)
                        : Beverage(w) ? Carry(w,pose.Facing)
                            : Original(w,11, w.Position.x < sim.KitchenLayout.BoundsForProduct(w.Product).center.x);
                bool passing = !pose.Moving || (pose.Frame & 1) == 1;
                StreetFacing legFacing = Diagonal(pose.Facing) ? (pose.Facing == StreetFacing.UpLeft || pose.Facing == StreetFacing.UpRight ? StreetFacing.Up : StreetFacing.Down) : pose.Facing;
                Art legs = passing ? Walk(w,legFacing,0,false) : Walk(w,pose.Facing,contact,true);
                bool tableDeposit = IsTableFacingDeposit(sim, w);
                if (!pose.PickingUp && !pose.Cooking && !tableDeposit)
                    JoinCutouts(w.Role, pose.Facing, contact, pose.Moving, passing, pose.Carrying, ref upper, ref legs);
                float upperScale = Scale(upper) * presentationScale, legScale = Scale(legs) * presentationScale;
                // Overlap the paired cutouts slightly; the upper layer hides the atlas seam
                // without leaving a gap when the cook transitions back to gait/carry poses.
                // The table-facing deposit pose is one complete diagonal figure: its own legs, no waist seam.
                if (tableDeposit) upper.Palm = TableDepositPalm(pose.Facing);
                float splitRatio = tableDeposit ? 1f : TorsoShare(w.Role, pose.PickingUp);
                float split = upper.Bounds.height * splitRatio;
                float reach = pose.PickingUp ? Mathf.Sin(pose.PickupProgress * Mathf.PI) * Height * (barrelDrinkPickup ? -.08f : .20f) : 0f;
                float barrelBodyLift = barrelDrinkPickup ? BarrelDrinkPickupBodyLift(sim, w) : 0f;
                float upperBottom = upper.Bounds.height * (1f-splitRatio) * upperScale - pose.Bob * presentationScale -
                    reach * presentationScale - barrelBodyLift * presentationScale;
                // A tiny x-based tie-break makes same-row workers deterministic without overriding y-depth.
                int depth = (sim.UsesActiveCooks ? SceneDepth(displayPosition.y * verticalScale)
                    : -5000 + Mathf.RoundToInt(displayPosition.y * verticalScale)) + RowSortBias(sim, w, displayPosition);
                int upperOrder = depth + 2;
                if (barrelDrinkPickup)
                {
                    Rect barrel = sim.KitchenLayout.BoundsForProduct(w.Product);
                    int barrelDepth = sim.UsesActiveCooks ? SceneDepth(barrel.yMax * verticalScale) : 0;
                    // The barrel must occlude the body below its rim; never paint a torso
                    // through the barrel just to keep the feet visible.
                    upperOrder = Mathf.Min(upperOrder, barrelDepth - 1);
                }
                v.Root.localPosition = new Vector3((displayPosition.x-270f)*.01f, (canvasHeight*.5f-displayPosition.y*verticalScale)*.01f,0);
                if (hasCookingPose)
                {
                    v.Torso.enabled = false;
                    v.LeftLeg.enabled = false;
                    v.RightLeg.enabled = false;
                }
                else
                {
                    DrawPart(v.Torso,upper,new Rect(upper.Bounds.x,upper.Bounds.y,upper.Bounds.width,split),new Vector2(0,upperBottom),upperOrder,presentationScale);
                    if (tableDeposit)
                    {
                        v.LeftLeg.enabled = false;
                        v.RightLeg.enabled = false;
                    }
                    else
                    {
                        float legHeight = legs.Bounds.height * LegShare(w.Role, pose.PickingUp), half = legs.Bounds.width*.5f;
                        // Passing keyframes articulate alternate legs; at least one foot stays planted.
                        bool lifts = Beverage(w.Role) && pose.Carrying && SideOn(pose.Facing); // as in TrySampleBody
                        float leftLift = lifts && pose.Moving && pose.Frame == 1 ? 2f : 0f;
                        float rightLift = lifts && pose.Moving && pose.Frame == 3 ? 2f : 0f;
                        float quarterWidth = legs.Bounds.width * legScale * .25f;
                        if (legs.Flip) { float t=leftLift; leftLift=rightLift; rightLift=t; }
                        DrawPart(v.LeftLeg,legs,new Rect(legs.Bounds.x,legs.Bounds.yMax-legHeight,half,legHeight),new Vector2(legs.Flip ? quarterWidth : -quarterWidth,leftLift),depth,presentationScale);
                        DrawPart(v.RightLeg,legs,new Rect(legs.Bounds.x+half,legs.Bounds.yMax-legHeight,half,legHeight),new Vector2(legs.Flip ? -quarterWidth : quarterWidth,rightLift),depth+1,presentationScale);
                    }
                }
                v.Fingers.enabled = pose.Carrying && !tableDeposit;
                v.CookingPose.enabled = false;
                if (hasCookingPose)
                {
                    Art cooked = CookPoseArt(w, pose.CookingFrame);
                    // One complete sprite prevents arm/leg seams. Sorting by the worker's foot
                    // depth keeps the grill in front where the two silhouettes naturally overlap.
                    DrawPart(v.CookingPose, cooked, cooked.Bounds, Vector2.zero, depth+2, presentationScale);
                }
                v.AngryCue.enabled = showAngryCue;
                if (showAngryCue)
                {
                    v.AngryCue.sprite = EnsureMozoAngryCueSprite();
                    v.AngryCue.transform.localPosition = new Vector3(0f, 1.15f, 0f);
                    v.AngryCue.transform.localScale = Vector3.one * .40f;
                    v.AngryCue.sortingOrder = depth + 14;
                }
                float handX = (upper.Palm.x-.5f)*upper.Bounds.width*upperScale;
                if (upper.Flip) handX = -handX;
                float handY = -(1f-upper.Palm.y)*upper.Bounds.height*upperScale + pose.Bob * presentationScale + (pose.PickingUp ? reach * presentationScale : 0f);
                v.Palm = new Vector2(displayPosition.x+handX,displayPosition.y*verticalScale+handY);
                bool rear = pose.Facing == StreetFacing.Up || pose.Facing == StreetFacing.UpLeft || pose.Facing == StreetFacing.UpRight;
                // Foreground carry belongs just above its owner, not above every worker.
                v.ProductOrder = rear ? depth-1 : depth + (sim.UsesActiveCooks ? 3 : 10000);
                // No thumb overlay in the table-facing deposit: the sandwich sits behind the fist, which already covers it.
                if (pose.Carrying && !tableDeposit)
                {
                    Rect thumb = new Rect(upper.Bounds.x + upper.Bounds.width*(upper.Palm.x-.065f),
                        upper.Bounds.y + upper.Bounds.height*(upper.Palm.y-.065f), upper.Bounds.width*.13f,upper.Bounds.height*.065f);
                    DrawPart(v.Fingers,upper,thumb,new Vector2(handX,-handY),v.ProductOrder+1,presentationScale);
                }
            }
            stale.Clear(); foreach (int id in workers.Keys) if (!liveIds.Contains(id)) stale.Add(id);
            foreach (int id in stale) { UnityEngine.Object.Destroy(workers[id].Root.gameObject); workers.Remove(id); }
        }
        public bool Grip(int workerId, out Vector2 palm, out int order)
        {
            Visual v; if (workers.TryGetValue(workerId,out v)) { palm=v.Palm; order=v.ProductOrder; return true; }
            palm=Vector2.zero;order=0;return false;
        }
        public void Dispose()
        {
            foreach (Visual v in workers.Values) if (v.Root != null) UnityEngine.Object.Destroy(v.Root.gameObject);
            foreach (Sprite sprite in sprites.Values) if (sprite != null) UnityEngine.Object.Destroy(sprite);
            if (premiumExtension != null) UnityEngine.Object.Destroy(premiumExtension);
            if (premiumCookingPoses != null) UnityEngine.Object.Destroy(premiumCookingPoses);
            if (angryCueSprite != null) UnityEngine.Object.Destroy(angryCueSprite);
            if (angryCueTexture != null) UnityEngine.Object.Destroy(angryCueTexture);
            if (fernetExtension != null) UnityEngine.Object.Destroy(fernetExtension);
            if (fernetExtensionPassing != null) UnityEngine.Object.Destroy(fernetExtensionPassing);
            if (premiumDiagonalPassing != null) UnityEngine.Object.Destroy(premiumDiagonalPassing);
            if (mozoDiagonalPassing != null) UnityEngine.Object.Destroy(mozoDiagonalPassing);
            if (fernetPassing != null) UnityEngine.Object.Destroy(fernetPassing);
            DestroyMozoVariants();
            workers.Clear();sprites.Clear();
        }
    }
}
