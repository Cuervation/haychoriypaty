using UnityEngine;
using UnityEngine.Rendering;

namespace HayChoriYPaty
{
    /// <summary>
    /// Campaign-kitchen Defense levels draw their crew with the campaign kitchen bodies (torso over legs, eight gait directions,
    /// carry, pickup reach) sampled from <see cref="StreetWorkerProjection"/>, so walking towards
    /// the fence shows the worker's back instead of a front pose sliding upwards. Presentation only.
    /// </summary>
    public sealed partial class TowerDefenseWorldPresentation
    {
        private StreetWorkerProjection campaignCrewProjection;

        private bool UsesLujanCampaignCrew => mode.FreeConstruction &&
            visualLevelId == TowerDefenseLevelConfig.PeregrinacionLujanCampaignLevelId;
        private bool UsesCampaignCrewBodies => UsesKitchenGroundDepth || UsesLujanCampaignCrew;

        private StreetWorkerProjection CampaignCrewProjection()
        {
            if (campaignCrewProjection == null && view != null)
                campaignCrewProjection = view.CreateTowerDefenseCrewProjection(visualLevelId);
            return campaignCrewProjection;
        }

        private void DisposeCampaignCrewProjection()
        {
            if (campaignCrewProjection == null) return;
            campaignCrewProjection.Dispose();
            campaignCrewProjection = null;
        }

        private WorkerView CreateCampaignCrewView(TowerDefenseWorkerState worker)
        {
            if (CampaignCrewProjection() == null) return null;
            var obj = new GameObject("TD worker " + worker.Role + " " + worker.Id);
            obj.layer = presentationLayer;
            obj.transform.SetParent(presentationRoot.transform, true);
            var group = obj.AddComponent<SortingGroup>();
            group.sortingLayerName = "Default";
            var view = new WorkerView
            {
                GameObject = obj,
                Group = group,
                LeftLeg = CreateCampaignCrewPart(obj.transform, "LeftLeg", 0),
                RightLeg = CreateCampaignCrewPart(obj.transform, "RightLeg", 1),
                Torso = CreateCampaignCrewPart(obj.transform, "Torso", 2),
                Facing = StreetFacing.Down,
                LastPosition = worker.Position
            };
            view.Renderer = view.Torso;
            Sprite[] handoffFrames = this.view != null && (worker.Role == StreetWorkerRole.Parrillero || worker.Role == StreetWorkerRole.ParrilleroPremium)
                ? this.view.CreateTowerDefenseHandoffFrames(worker.Role) : null; // the Premium keeps its own outfit while cooking (2026-11-26)
            if (handoffFrames != null) generatedWorkerSprites.AddRange(handoffFrames);
            view.HandoffFrames = handoffFrames;
            view.Frames = System.Array.Empty<Sprite>();
            SetLayerRecursively(obj, presentationLayer);
            return view;
        }

        private static SpriteRenderer CreateCampaignCrewPart(Transform root, string name, int order)
        {
            var part = new GameObject(name);
            part.transform.SetParent(root, false);
            var renderer = part.AddComponent<SpriteRenderer>();
            renderer.sortingLayerName = "Default";
            renderer.sortingOrder = order;
            return renderer;
        }

        private void SyncCampaignCrewBody(TowerDefenseGameMode gameMode, TowerDefenseWorkerState worker, WorkerView workerView, StreetFacing? waitingFacing)
        {
            StreetWorkerProjection projection = CampaignCrewProjection();
            float pixel = gameMode.WorldUnitsPerLogicalPixel;
            bool serving = worker.ServeAnimationSeconds > 0f;
            bool carrying = worker.ServiceStage == 2 && worker.ServiceUnitId > 0;
            // A cook with its cooked sandwich holds it, as in the campaign kitchen; without this the unit floated beside a walking body.
            bool carryingCooked = !worker.IsCooking && gameMode.IsCarryingCookedFood(worker);
            bool dwelling = worker.ServiceDwelling && !worker.IsMoving;
            bool pickingUp = dwelling && (worker.ServiceStage == 1 || worker.ServiceStage == 3);
            TowerDefensePlacedStation source = worker.PendingProduct >= 0
                ? FindCampaignCrewStation(gameMode, TowerDefenseGameMode.StationForProduct(worker.PendingProduct)) : null;
            bool lujanBarrel = source != null && gameMode.UsesLujanFrontBarrelPickup(worker.Role, worker.PendingProduct);
            bool finalBarrelApproach = lujanBarrel && worker.IsMoving &&
                (worker.ServiceStage == 1 || worker.ServiceStage == 3) &&
                gameMode.RemainingWorkerPathDistance(worker) <= StreetWorkerProjection.BarrelDrinkApproachFacingDistance * pixel;
            Vector2 pickupFood = Vector2.zero;
            bool slotPickup = pickingUp && gameMode.TryGetCampaignMozoPickupFoodPosition(worker, out pickupFood);

            // Face like the campaign crew: the walking direction, the fan while carrying or
            // handing over, the station while picking up; otherwise keep the last facing.
            Vector2 look = Vector2.zero;
            if (worker.IsMoving)
            {
                if (worker.TransferRoute != null && worker.TransferIndex < worker.TransferRoute.Length)
                    look = worker.TransferRoute[worker.TransferIndex] - worker.Position;
                if (look.sqrMagnitude < 1e-10f) look = worker.Position - workerView.LastPosition;
            }
            // Handing over: face the fan once on arrival and hold it, as the campaign faces its customer at the counter.
            else if ((serving || carrying) && !workerView.WasMoving) { }
            else if (serving) look = worker.LastServiceTarget - worker.Position;
            else if (carrying)
            {
                TowerDefenseFanState fan = FindCampaignCrewFan(gameMode, worker.PendingFanId);
                if (fan != null) look = fan.RouteFollower.Position - worker.Position;
            }
            else if (slotPickup) look = pickupFood - worker.Position;
            else if (pickingUp && source != null) look = source.Bounds.center - worker.Position;
            // All idle roles look at the first (upper) fence, including a Cocacolero by its barrel.
            else if (gameMode.UsesCampaignIdleCrew && worker.IsIdle) look = Vector2.up;
            // World Y is up; the campaign facing uses canvas coordinates (Y down).
            if (look.sqrMagnitude > 1e-10f)
                workerView.Facing = StreetWorkerAnimation.ResolveFacing(new Vector2(look.x, -look.y), workerView.Facing);
            if (waitingFacing.HasValue) workerView.Facing = waitingFacing.Value;
            // Los Redondos: a cook waiting in the queue above its grill (2026-12-06) looks down at it, as the normal levels' queued cooks do.
            if (!worker.IsMoving && gameMode.IsQueuedCook(worker)) workerView.Facing = StreetFacing.Down;
            // Barrel drinks: the campaign reaches into the barrel from the front; La Renga's barrels are taken from their
            // side, so there the Cocacolero faces the barrel in profile while grabbing.
            if (pickingUp && source != null && worker.Role == StreetWorkerRole.Cocacolero &&
                (worker.PendingProduct == 4 || worker.PendingProduct == 6))
                workerView.Facing = !gameMode.BarrelsFromTheSide ? StreetFacing.Down
                    : source.Bounds.center.x < worker.Position.x ? StreetFacing.Left : StreetFacing.Right;
            if (finalBarrelApproach) workerView.Facing = StreetFacing.Down;
            // Putting the sandwich down, as in the campaign kitchen (StreetWorkerProjection.IsTableFacingDeposit), but only where it is
            // needed (user, 2026-12-03): a cook that arrived side-on (the far second row of Los Redondos' table slots) turns to its table
            // in the rear diagonal, towards the table's centre. One that arrived from below already faces the table and keeps its pose.
            // Held for the whole stop.
            bool tableDeposit = IsCookPuttingSandwichDown(worker) &&
                (workerView.TableDeposit || workerView.Facing == StreetFacing.Left || workerView.Facing == StreetFacing.Right);
            if (tableDeposit && !workerView.TableDeposit)
            {
                TowerDefensePlacedStation table = FindCampaignCrewStation(gameMode, worker.Role == StreetWorkerRole.Parrillero
                    ? TowerDefenseStationKind.NormalTable : TowerDefenseStationKind.PremiumTable);
                float toTable = table != null ? table.Bounds.center.x - worker.Position.x : 0f;
                bool right = Mathf.Abs(toTable) > pixel ? toTable > 0f : workerView.Facing == StreetFacing.Right;
                workerView.Facing = StreetWorkerProjection.TableDepositFacing(right);
            }
            workerView.TableDeposit = tableDeposit;
            workerView.LastPosition = worker.Position;
            workerView.WasMoving = worker.IsMoving;

            int frame = worker.IsMoving ? StreetWorkerAnimation.WalkFrame(worker.TravelDistance / Mathf.Max(1e-6f, pixel)) : 0;
            float bob = worker.IsMoving && (frame & 1) == 1 ? -.8f : 0f;
            // An idle cook breathes, as in the campaign kitchen (StreetWorkerAnimation.Sample).
            if (!worker.IsMoving && !serving && !carrying && !carryingCooked && !pickingUp &&
                (worker.Role == StreetWorkerRole.Parrillero || worker.Role == StreetWorkerRole.ParrilleroPremium))
                bob = Mathf.Sin(worker.AnimationTime * 1.6f + worker.Id * .83f) * .55f;
            bool barrelPickup = pickingUp && worker.Role == StreetWorkerRole.Cocacolero &&
                (worker.PendingProduct == 4 || worker.PendingProduct == 6);
            bool pickupFlip = slotPickup ? worker.Position.x < pickupFood.x : source != null && worker.Position.x < source.Bounds.center.x;
            float dwellTotal = gameMode.ChicagoDwellSeconds(worker.Role);
            float pickupProgress = pickingUp && dwellTotal > 0f ? 1f - worker.ServiceDwellSeconds / dwellTotal : 0f;
            // A sale keeps the arm out with the product until the hand-over cue leaves it.
            bool carryPose = carrying || serving || carryingCooked;
            workerView.CarryPose = carryPose;

            // Same visual height as the rest of the Tower Defense crew.
            float unit = pixel * TowerDefenseGameMode.WorkerVisualHeightLogical / StreetWorkerProjection.Height;
            float frontBarrelHeight = lujanBarrel && barrelPickup ? source.Bounds.height / Mathf.Max(1e-6f, unit) : 0f;
            // A cook at its grill is drawn sunk into the grill art like in the kitchen levels (render only; sorting keeps its real ground line,
            // so the grill covers its legs).
            Vector3 root = new Vector3(worker.Position.x, worker.Position.y - gameMode.CookGrillContactDepth(worker), 0f);
            workerView.GameObject.transform.position = root;
            workerView.GameObject.transform.localRotation = Quaternion.identity;
            workerView.GameObject.transform.localScale = Vector3.one;
            workerView.Group.sortingOrder = KitchenGroundSortingOrder(worker.Position.y) + 1;
            if (frontBarrelHeight > 0f)
                workerView.Group.sortingOrder = Mathf.Min(workerView.Group.sortingOrder, KitchenGroundSortingOrder(source.Bounds.yMin) - 1);

            bool cooking = gameMode.FreeConstruction && worker.IsCooking && workerView.HandoffFrames != null && workerView.HandoffFrames.Length > 0;
            StreetWorkerProjection.BodyPart torso, leftLeg, rightLeg;
            Vector2 palm;
            bool rear;
            if (cooking || projection == null || !projection.TrySampleBody(worker.Role, workerView.Facing, worker.IsMoving, frame,
                    carryPose, pickingUp && !carryPose, pickupFlip, barrelPickup, frontBarrelHeight, pickupProgress, bob, tableDeposit,
                    out torso, out leftLeg, out rightLeg, out palm, out rear, carryingCooked))
            {
                // The campaign's integrated grill pose (same cooking atlas as the kitchen levels).
                Sprite cook = cooking ? workerView.HandoffFrames[Mathf.FloorToInt(worker.AnimationTime * 4f) % workerView.HandoffFrames.Length] : null;
                workerView.Torso.sprite = cook;
                workerView.Torso.flipX = false;
                workerView.Torso.transform.localPosition = Vector3.zero;
                float height = TowerDefenseGameMode.WorkerVisualHeightLogical * pixel;
                workerView.Torso.transform.localScale = Vector3.one * (cook != null ? height / Mathf.Max(.001f, cook.bounds.size.y) : 1f);
                workerView.Torso.enabled = cook != null;
                workerView.LeftLeg.enabled = workerView.RightLeg.enabled = false;
                workerView.PalmWorld = (Vector2)root + new Vector2(18f, 40f) * pixel;
                workerView.Rear = false;
                return;
            }
            ApplyCampaignCrewPart(workerView.Torso, torso, unit);
            ApplyCampaignCrewPart(workerView.LeftLeg, leftLeg, unit);
            ApplyCampaignCrewPart(workerView.RightLeg, rightLeg, unit);
            workerView.PalmWorld = (Vector2)root + palm * unit;
            workerView.Rear = rear;
        }

        /// <summary>World height of the top of the hair of a cook drawn in the grill pose (the cooking clock sits above it).</summary>
        internal bool TryGetCookHairTop(int workerId, out float top)
        {
            top = 0f;
            if (!workerViews.TryGetValue(workerId, out WorkerView view) || view.HandoffFrames == null) return false;
            SpriteRenderer body = view.Group != null ? view.Torso : view.Renderer;
            Sprite sprite = body != null ? body.sprite : null;
            int frame = sprite != null ? System.Array.IndexOf(view.HandoffFrames, sprite) : -1;
            if (frame < 0) return false;
            // From the sprite's own crop and scale: the tight mesh is scaled to the worker height, taller than the crop suggests.
            float fromPivot = sprite.rect.height - sprite.pivot.y - StreetWorkerProjection.CookingPoseHairTopInset(frame);
            top = body.transform.position.y + fromPivot / sprite.pixelsPerUnit * body.transform.lossyScale.y;
            return true;
        }

        /// <summary>A cook standing at its table handoff with the cooked sandwich, waiting to put it down (Los Redondos / La Renga dwell;
        /// Luján puts it down on arrival, so there the pose never shows).</summary>
        private static bool IsCookPuttingSandwichDown(TowerDefenseWorkerState worker) =>
            (worker.Role == StreetWorkerRole.Parrillero || worker.Role == StreetWorkerRole.ParrilleroPremium) &&
            !worker.IsMoving && !worker.IsCooking && worker.CookUnitId > 0 && worker.CookHandoffSeconds > 0f;

        private static void ApplyCampaignCrewPart(SpriteRenderer renderer, StreetWorkerProjection.BodyPart part, float unit)
        {
            renderer.sprite = part.Sprite;
            renderer.flipX = part.Flip;
            renderer.transform.localPosition = new Vector3(part.Offset.x * unit, part.Offset.y * unit, 0f);
            // Campaign cutouts are sliced at 100 pixels per unit.
            renderer.transform.localScale = Vector3.one * (part.Scale * unit * 100f);
            renderer.enabled = part.Sprite != null;
        }

        private static TowerDefensePlacedStation FindCampaignCrewStation(TowerDefenseGameMode gameMode, TowerDefenseStationKind kind)
        {
            var stations = gameMode.PlacedStations;
            for (int i = 0; i < stations.Count; i++) if (stations[i].Kind == kind) return stations[i];
            return null;
        }

        private static TowerDefenseFanState FindCampaignCrewFan(TowerDefenseGameMode gameMode, int fanId)
        {
            if (fanId <= 0) return null;
            var fans = gameMode.Fans;
            for (int i = 0; i < fans.Count; i++) if (fans[i].Id == fanId) return fans[i];
            return null;
        }
    }
}
