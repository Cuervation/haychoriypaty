using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HayChoriYPaty.Tests
{
    // Runtime remains in Assembly-CSharp; the test asmdef intentionally binds by reflection.
    public sealed class StreetSimulationTests
    {
        private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.Public;
        private Type simType, balanceType;
        private static readonly Dictionary<object, int> PostStartStaffSetup = new Dictionary<object, int>();

        [SetUp]
        public void SetUp()
        {
            simType = Type.GetType("HayChoriYPaty.StreetSimulation, Assembly-CSharp", true);
            balanceType = Type.GetType("HayChoriYPaty.StreetBalance, Assembly-CSharp", true);
            PostStartStaffSetup.Clear();
        }

        private object Make(int coins = 0, int staff = 1, int level = 0, object balance = null)
        {
            if (balance == null) balance = Activator.CreateInstance(balanceType);
            object sim = Activator.CreateInstance(simType, new object[] { balance, level, 5f, coins, staff, 0 });
            if (staff > 1) PostStartStaffSetup[sim] = staff;
            if (coins > 0) Set(sim, "Coins", coins); // Synthetic fixture balance, not resumed save data.
            return sim;
        }
        [TestCase(0, false)]
        [TestCase(1, false)]
        [TestCase(2, false)]
        [TestCase(3, false)]
        [TestCase(4, false)]
        [TestCase(5, true)]
        [TestCase(6, true)]
        [TestCase(7, true)]
        [TestCase(8, true)]
        [TestCase(11, false)]
        [TestCase(12, false)] // 2026-12-09: Argentinos keeps the passive kitchen (Vélez plus beer)
        public void TraditionalLevelAdvertisesOnlyItsMenuThroughTheRightWorker(int level, bool activeCooks)
        {
            object sim = Make(level: level);
            Type role = Type.GetType("HayChoriYPaty.StreetWorkerRole, Assembly-CSharp", true);
            Type view = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
            MethodInfo select = view.GetMethod("CampaignCrewChantTextFor", BindingFlags.Static | BindingFlags.NonPublic);
            string Line(string namedRole, bool choosePremium = false) =>
                (string)select.Invoke(null, new[] { sim, Enum.Parse(role, namedRole), (object)choosePremium });
            bool Sells(int product) => (bool)Call(sim, "IsProductAvailable", product);

            Assert.AreEqual(activeCooks, Get(sim, "UsesActiveCooks"));
            if (activeCooks)
            {
                Assert.AreEqual("¡Hay\nchori y Paty!", Line("Mozo"));
                // Argentinos (2026-12-09) sells no Vacío, so its Mozo never chants the Bondiola-and-Vacío line.
                Assert.AreEqual(level == 12 ? "¡Hay\nchori y Paty!" : "¡Hay Bondio\ny Vacío!", Line("Mozo", true));
                // 2026-12-15 (a pedido): the drink workers call out too in an active kitchen; the cooks stay quiet.
                Assert.AreEqual(Sells(4), Line("Cocacolero")?.Contains("coca") == true);
                Assert.AreEqual(Sells(6), Line("Cocacolero")?.Contains("birra") == true);
                Assert.AreEqual(Sells(5), Line("Fernetero")?.Contains("Fernet") == true);
                foreach (string namedRole in Enum.GetNames(role))
                    if (namedRole != "Mozo" && namedRole != "Cocacolero" && namedRole != "Fernetero")
                    {
                        Assert.IsNull(Line(namedRole), namedRole);
                        Assert.IsNull(Line(namedRole, true), namedRole);
                    }
                return;
            }
            string sandwich = Line("Parrillero");
            StringAssert.Contains("chori", sandwich);
            Assert.AreEqual(Sells(1), sandwich.Contains("Paty"));
            Assert.IsNull(Line("Mozo"));
            Assert.AreEqual(Sells(2), Line("ParrilleroPremium")?.Contains("Bondio") == true);
            Assert.AreEqual(Sells(3), Line("ParrilleroPremium")?.Contains("Vacío") == true);
            Assert.AreEqual(Sells(4), Line("Cocacolero")?.Contains("coca") == true);
            Assert.AreEqual(Sells(6), Line("Cocacolero")?.Contains("birra") == true);
            Assert.AreEqual(Sells(5), Line("Fernetero")?.Contains("Fernet") == true);
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        [TestCase(11)]
        [TestCase(12)]
        public void OrdinaryWorkersTurnTowardTheCounterOnlyAtTheirWaitingPost(int level)
        {
            object sim = Make(level: level);
            Start(sim);
            Set(sim, "Coins", 10000);
            Type roleType = Type.GetType("HayChoriYPaty.StreetWorkerRole, Assembly-CSharp", true);
            foreach (string role in new[] { "ParrilleroPremium", "Cocacolero", "Fernetero" })
                Call(sim, "TryHire", Enum.Parse(roleType, role));

            Type projection = Type.GetType("HayChoriYPaty.StreetWorkerProjection, Assembly-CSharp", true);
            MethodInfo sample = projection.GetMethod("SamplePresentationPose", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.IsNotNull(sample);
            object Pose(object w) => sample.Invoke(null, new[] { sim, w, (object)false });
            bool active = (bool)Get(sim, "UsesActiveCooks");
            int checkedPosts = 0;
            foreach (object worker in (IEnumerable)Get(sim, "Workers"))
            {
                Vector2 post = (Vector2)Get(worker, "WaitPosition");
                string role = Get(worker, "Role").ToString();
                Set(worker, "FacingVector", Vector2.right);
                if (active && role.StartsWith("Parrillero", StringComparison.Ordinal))
                {
                    // Hiring can re-space grill posts before workers reach them. Model an actual cooking pose,
                    // not an assumption that every fresh hire is already on its latest station anchor.
                    Set(worker, "VisualCooking", true);
                    Assert.AreEqual("Down", Get(Pose(worker), "Facing").ToString(), role);
                    continue;
                }
                checkedPosts++;
                Vector2 offPost = post + new Vector2(0f, 24f);
                Set(worker, "Position", offPost);
                FieldInfo returning = worker.GetType().GetField("ReturningToWaitPosition", BindingFlags.Instance | BindingFlags.NonPublic);
                returning.SetValue(worker, true);
                Assert.AreEqual("Right", Get(Pose(worker), "Facing").ToString(), role + " on the way back");
                returning.SetValue(worker, false);
                Assert.AreEqual("Right", Get(Pose(worker), "Facing").ToString(), role + " away from its post");
                Set(worker, "Position", post);
                Assert.AreEqual("Up", Get(Pose(worker), "Facing").ToString(), role + " at its post");
                Assert.AreEqual(post, Get(worker, "Position"));
                Assert.AreEqual(post, Get(worker, "WaitPosition"));
                Assert.AreEqual(Vector2.right, Get(worker, "FacingVector"), "The renderer does not alter the simulation's route direction.");
            }
            Assert.Greater(checkedPosts, 0);
        }

        // 2026-12-03 (tried in Racing, then extended to every level): the cook sets the sandwich down facing the table in the
        // rear diagonal, on the side it walked in from. These are the normal levels whose cooks walk the sandwich to the table.
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        public void CooksPutTheSandwichDownFacingTheTable(int level)
        {
            object sim = Make(level: level);
            Start(sim);
            Set(sim, "Coins", 100000);
            Type roleType = Type.GetType("HayChoriYPaty.StreetWorkerRole, Assembly-CSharp", true);
            foreach (string role in new[] { "Parrillero", "Parrillero", "ParrilleroPremium", "ParrilleroPremium" })
                Call(sim, "TryHire", Enum.Parse(roleType, role));
            Type projection = Type.GetType("HayChoriYPaty.StreetWorkerProjection, Assembly-CSharp", true);
            MethodInfo sample = projection.GetMethod("SamplePresentationPose", BindingFlags.Static | BindingFlags.NonPublic);
            MethodInfo resolve = Type.GetType("HayChoriYPaty.StreetWorkerAnimation, Assembly-CSharp", true).GetMethod("ResolveFacing");
            object facingDown = Enum.Parse(resolve.ReturnType, "Down");
            MethodInfo depositFacing = projection.GetMethod("TableDepositFacing", BindingFlags.Static | BindingFlags.NonPublic);
            int deposits = 0;
            bool straightOrSideArrival = false;
            for (int tick = 0; tick < 6000 && deposits < 40; tick++)
            {
                Step(sim, .02f);
                foreach (object worker in (IEnumerable)Get(sim, "Workers"))
                {
                    if (!Get(worker, "Role").ToString().StartsWith("Parrillero", StringComparison.Ordinal) ||
                        Get(worker, "State").ToString() != "Deposit" || (int)Get(worker, "CarriedItemId") <= 0) continue;
                    Vector2 walked = (Vector2)Get(worker, "FacingVector");
                    string arrival = resolve.Invoke(null, new[] { (object)walked, facingDown }).ToString();
                    string facing = Get(sample.Invoke(null, new[] { sim, worker, (object)false }), "Facing").ToString();
                    straightOrSideArrival |= arrival == "Up" || arrival == "Left" || arrival == "Right";
                    string expected = walked.x > .0001f ? "UpRight" : "UpLeft";
                    Assert.AreEqual(expected, depositFacing.Invoke(null, new object[] { walked.x > .0001f }).ToString());
                    Assert.AreEqual(expected, facing, "Level " + level + ", arrival " + arrival);
                    deposits++;
                }
            }
            Assert.Greater(deposits, 0, "Cooks must reach the table during the sampled window.");
            // San Lorenzo's centered cooks always reach their table on a diagonal since 2026-12-07; the other kitchens still cover straight arrivals.
            if (level != 6) Assert.IsTrue(straightOrSideArrival, "The check must cover arrivals that are not already diagonal.");
        }

        // 2026-12-03 (user: "si es paty lo guarda donde están los patys"): with both of a table's sandwiches on sale, each cook puts
        // the sandwich down in front of that product's half of the table, one row 14 px from it, and never on another cook's spot.
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        public void CooksPutTheSandwichDownInFrontOfItsProduct(int level)
        {
            object sim = Make(level: level);
            Start(sim);
            Set(sim, "Coins", 100000);
            Type roleType = Type.GetType("HayChoriYPaty.StreetWorkerRole, Assembly-CSharp", true);
            foreach (string role in new[] { "Parrillero", "Parrillero", "ParrilleroPremium", "ParrilleroPremium" })
                Call(sim, "TryHire", Enum.Parse(roleType, role));
            object layout = Get(sim, "KitchenLayout");
            float Cluster(int product)
            {
                float sum = 0f;
                for (int slot = 0; slot < 3; slot++) sum += ((Vector2)Call(layout, "TableSlotPosition", product, slot, true, 3)).x;
                return sum / 3f;
            }
            // Where every carrying cook is heading (or standing) on the table, by worker Id.
            Dictionary<int, Vector2> Claims()
            {
                var claims = new Dictionary<int, Vector2>();
                foreach (object worker in (IEnumerable)Get(sim, "Workers"))
                {
                    string state = Get(worker, "State").ToString();
                    if ((int)Get(worker, "CarriedItemId") <= 0 || (state != "ToTable" && state != "Deposit")) continue;
                    var route = (Vector2[])Get(worker, "Route");
                    claims[(int)Get(worker, "Id")] = route != null && route.Length > 0 ? route[route.Length - 1] : (Vector2)Get(worker, "Target");
                }
                return claims;
            }
            var checkedProducts = new HashSet<int>();
            var crowded = new Dictionary<int, bool>();
            int deposits = 0;
            for (int tick = 0; tick < 15000 && deposits < 200; tick++)
            {
                Dictionary<int, Vector2> before = Claims();
                Step(sim, .02f);
                Dictionary<int, Vector2> after = Claims();
                var standing = new List<Vector2>();
                foreach (object worker in (IEnumerable)Get(sim, "Workers"))
                {
                    if (!Get(worker, "Role").ToString().StartsWith("Parrillero", StringComparison.Ordinal) ||
                        (int)Get(worker, "CarriedItemId") <= 0) continue;
                    int product = (int)Get(worker, "Product"), id = (int)Get(worker, "Id"), item = (int)Get(worker, "CarriedItemId");
                    Vector2 near = (Vector2)Call(layout, "ProductDepositPosition", product, 0, true);
                    Vector2 far = (Vector2)Call(layout, "ProductDepositPosition", product, 1, true);
                    string state = Get(worker, "State").ToString();
                    if (state == "ToTable" && !crowded.ContainsKey(item))
                    {
                        // Both of the product's slots already claimed by other cooks when this one set off: it takes the nearest free one.
                        bool Taken(Vector2 slot) => before.Concat(after).Any(claim => claim.Key != id && Vector2.Distance(claim.Value, slot) < 1f);
                        crowded[item] = Taken(near) && Taken(far);
                    }
                    if (state != "Deposit") continue;
                    Vector2 at = (Vector2)Get(worker, "Position");
                    foreach (Vector2 other in standing) Assert.Greater(Vector2.Distance(at, other), 28f, "Level " + level + ": two cooks on one spot");
                    standing.Add(at);
                    Rect table = (Rect)Call(layout, "BoundsForProduct", product);
                    Assert.AreEqual(table.yMax + 14f, at.y, .01f, "Level " + level + ": same distance from the table");
                    if (!(bool)Call(sim, "IsProductAvailable", product ^ 1)) continue;
                    // Two cooks carrying the same product use that product's two slots. The first is the one nearest its sandwiches;
                    // on the left table (at the screen edge) only that one fits in front of the choris.
                    Assert.Less(Mathf.Abs(near.x - Cluster(product)), Mathf.Abs(near.x - Cluster(product ^ 1)),
                        "Level " + level + ", product " + product + ": first slot must be in front of its own sandwiches");
                    if (crowded.TryGetValue(item, out bool full) && full) continue;
                    Assert.IsTrue(Mathf.Abs(at.x - near.x) < .01f || Mathf.Abs(at.x - far.x) < .01f,
                        "Level " + level + ", product " + product + " at x " + at.x + " must use its own slots " + near.x + "/" + far.x);
                    checkedProducts.Add(product);
                    deposits++;
                }
            }
            Assert.Greater(deposits, 0, "Cooks must reach the table during the sampled window.");
            TestContext.WriteLine("Level " + level + " products checked: " + string.Join(",", checkedProducts));
        }

        private static int StartingCoinsForLevel(object balance, int level)
        {
            MethodInfo getter = balance.GetType().GetMethod("GetStartingCoins", new[] { typeof(int) });
            Assert.NotNull(getter, "The configured per-level starting balance remains the source of truth.");
            return (int)getter.Invoke(balance, new object[] { level });
        }
        private static object Get(object instance, string property)
        {
            Type type = instance.GetType();
            PropertyInfo member = type.GetProperty(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (member != null) return member.GetValue(instance, null);
            FieldInfo field = type.GetField(property, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (field != null) return field.GetValue(instance);
            throw new ArgumentException("No readable property or field named " + property + " on " + type.FullName);
        }
        private static object Call(object instance, string method, params object[] args)
        {
            var matches = new List<MethodInfo>();
            foreach (MethodInfo candidate in instance.GetType().GetMethods(Instance))
            {
                if (candidate.Name != method) continue;
                ParameterInfo[] parameters = candidate.GetParameters();
                if (parameters.Length != args.Length) continue;
                bool compatible = true;
                for (int i = 0; i < parameters.Length; i++)
                {
                    Type parameterType = parameters[i].ParameterType;
                    if (args[i] == null)
                    {
                        if (parameterType.IsValueType && Nullable.GetUnderlyingType(parameterType) == null) { compatible = false; break; }
                    }
                    else if (!parameterType.IsInstanceOfType(args[i])) { compatible = false; break; }
                }
                if (compatible) matches.Add(candidate);
            }
            if (matches.Count == 0) throw new MissingMethodException(instance.GetType().FullName, method);
            if (matches.Count > 1) throw new AmbiguousMatchException(instance.GetType().FullName + "." + method + " for argument types " +
                string.Join(", ", Array.ConvertAll(args, arg => arg == null ? "null" : arg.GetType().Name)));
            return matches[0].Invoke(instance, args);
        }
        // StartRound is only legal from Ready (ticket-worker gate); a restart means the attempt returned to Ready first.
        private static void Restart(object sim)
        {
            Set(sim, "Phase", Enum.Parse(sim.GetType().GetProperty("Phase").PropertyType, "Ready"));
            Start(sim);
        }
        private static void Start(object sim)
        {
            Call(sim, "StartRound");
            if (!PostStartStaffSetup.TryGetValue(sim, out int count)) return;
            PostStartStaffSetup.Remove(sim);
            Set(sim, "Coins", 10000);
            while ((int)Get(sim, "StaffCount") < count && (bool)Call(sim, "TryHire", Get(sim, "NextHireRole"))) { }
            Set(sim, "Coins", 0);
        }
        private static void Step(object sim, float seconds) { Call(sim, "Step", seconds); }
        private static bool Spawn(object sim, int product, int quantity) { return (bool)Call(sim, "SpawnCustomer", product, quantity); }
        private object NewBalance() { return Activator.CreateInstance(balanceType); }
        private void Tune(object balance, string field, object value) { balanceType.GetField(field, Instance).SetValue(balance, value); }
        private void TuneProductGoal(object balance, int level, int product, int value)
        {
            Array rows = (Array)balanceType.GetField("levelBalances", Instance).GetValue(balance);
            object row = rows.GetValue(level);
            int[] goals = (int[])row.GetType().GetField("goalsByProductId", Instance).GetValue(row);
            goals[product] = value;
        }
        private void TuneAllProductGoals(object balance, int level, int value)
        {
            var probe = Make(level: level, balance: balance);
            foreach (int product in AvailableProducts(probe)) TuneProductGoal(balance, level, product, value);
        }
        private static void SetProductDelivered(object sim, int product, int value)
        {
            int[] delivered = (int[])sim.GetType().GetField("deliveredByProduct", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(sim);
            delivered[product] = value;
        }
        private IList Customers(object sim) { return (IList)Get(sim, "Customers"); }

        private object MakeWithFirstCocaOrder(int level, bool cocaOnly, out object customer)
        {
            MethodInfo spawn = simType.GetMethod("SpawnQuotaBalancedOrder", BindingFlags.Instance | BindingFlags.NonPublic);
            for (int seed = 0; seed < 128; seed++)
            {
                object balance = NewBalance();
                Tune(balance, "randomSeed", seed);


                Tune(balance, "customerArrivalSeconds", 10000f);
                object sim = Make(level: level, balance: balance);
                Start(sim);
                Assert.AreEqual(0, Get(sim, "CocacoleroCount"));
                spawn.Invoke(sim, null);
                IList customers = Customers(sim);
                if (customers.Count == 0) continue;
                object first = customers[0];
                int lineCount = (int)Get(first, "OrderLineCount");
                bool requestedCoca = false;
                for (int line = 0; line < lineCount; line++)
                    requestedCoca |= (int)Get(Call(first, "GetOrderLine", line), "Product") == 4;
                if (!requestedCoca || (cocaOnly && (lineCount != 1 ||
                    (int)Get(Call(first, "GetOrderLine", 0), "Remaining") != 1))) continue;
                SetField(sim, "arrival", 10000f);
                customer = first;
                return sim;
            }
            Assert.Fail("Could not find deterministic first-customer Coca seed for level " + level + ".");
            customer = null;
            return null;
        }


        private static Type Workstations => Type.GetType("HayChoriYPaty.StreetWorkstationLayout, Assembly-CSharp", true);
        private static Type KitchenLayout => Type.GetType("HayChoriYPaty.StreetKitchenLayout, Assembly-CSharp", true);
        private static float WorkerServiceY => (float)Type.GetType("HayChoriYPaty.StreetSceneLayout, Assembly-CSharp", true)
            .GetField("WorkerServiceY", BindingFlags.Public | BindingFlags.Static).GetValue(null);
        private static float FrontQueueY => (float)Type.GetType("HayChoriYPaty.StreetSimulation, Assembly-CSharp", true)
            .GetField("FrontQueueY", BindingFlags.Public | BindingFlags.Static).GetRawConstantValue();
        private static float ExpectedHandoffY(float customerY) => Mathf.Lerp(customerY, WorkerServiceY, .5f);
        private static Rect WorkBounds(string name) => (Rect)Workstations.GetProperty(name).GetValue(null, null);
        private static Rect ProductBounds(int product, bool premium = false) => (Rect)(premium
            ? Workstations.GetMethod("BoundsForProduct", new[] { typeof(int), typeof(bool) }).Invoke(null, new object[] { product, true })
            : Workstations.GetMethod("BoundsForProduct", new[] { typeof(int) }).Invoke(null, new object[] { product }));
        private static Vector2 PickupPosition(int product, bool premium = false) => (Vector2)(premium
            ? Workstations.GetMethod("PickupPosition", new[] { typeof(int), typeof(bool) }).Invoke(null, new object[] { product, true })
            : Workstations.GetMethod("PickupPosition", new[] { typeof(int) }).Invoke(null, new object[] { product }));
        private static Rect WorkerBounds(string method, Vector2 position) => (Rect)Workstations.GetMethod(method, new[] { typeof(Vector2) }).Invoke(null, new object[] { position });
        private static Rect KitchenFootprint(object layout, int product) => (Rect)KitchenLayout.GetMethod("FootprintForProduct").Invoke(layout, new object[] { product });
        private static Rect KitchenGrillBounds(object layout, int product) => (Rect)KitchenLayout.GetMethod("GrillBoundsForProduct").Invoke(layout, new object[] { product });
        private static Vector2 KitchenPickupPosition(object layout, int product) => (Vector2)KitchenLayout.GetMethod("PickupPosition", new[] { typeof(int) }).Invoke(layout, new object[] { product });
        private static Vector2 PickupPositionForWorker(object sim, object worker) => (Vector2)sim.GetType()
            .GetMethod("PickupPositionForWorker", Hidden).Invoke(sim, new[] { worker });
        private static Vector2[] KitchenShortestRoute(object layout, Vector2 start, Vector2 destination) =>
            (Vector2[])KitchenLayout.GetMethod("FindShortestSafeRoute").Invoke(layout, new object[] { start, destination });
        private static Rect KitchenWorkerFootBounds(Vector2 position) => new Rect(position.x - 18f, position.y - 12f, 36f, 12f);

        [TestCase(0)] [TestCase(4)] [TestCase(5)] [TestCase(6)]
        public void StandardWorkstationPickupPresentationKeepsLocalReachDepthOnTallPortrait(int product)
        {
            const float scale = 1.25f;
            Rect prop = ProductBounds(product);
            Vector2 feet = (Vector2)Workstations.GetMethod("PickupPosition", new[] { typeof(int) }).Invoke(null, new object[] { product });
            float offset = (float)Workstations.GetMethod("WorkerPresentationOffset").Invoke(null, new object[] { feet, product, scale, false });
            float drawnFeet = (feet.y - 98f) * scale + 98f + offset;
            Assert.AreEqual(feet.y - prop.y, drawnFeet - prop.y * scale, .001f, "Reach height relative to station top remains fixed");
            Assert.AreEqual(0f, Workstations.GetMethod("WorkerPresentationOffset").Invoke(null, new object[] { feet, product, 1f, false }));
            Rect body = new Rect(feet.x - 45, drawnFeet - 98, 90, 99.5f);
            foreach (string name in new[] { "GrillBounds", "FoodTableBounds", "CocaBounds", "BeerBounds", "FernetBounds" })
            {
                Rect other = WorkBounds(name); if (other == prop) continue; other.y *= scale;
                Assert.IsFalse(body.Overlaps(other));
            }
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
        public void StandardWorkstationsKeepFlorestaSizeAndSeparatedAccessibleProps(int level)
        {
            Assert.AreEqual(new Vector2(282, 94), WorkBounds("GrillBounds").size);
            Assert.AreEqual(new Vector2(196, 98), WorkBounds("FoodTableBounds").size);
            object sim = Make(level: level);
            var props = new System.Collections.Generic.List<Rect> { WorkBounds("GrillBounds"), WorkBounds("FoodTableBounds") };
            foreach (int p in new[] { 4, 5, 6 }) if ((bool)Call(sim, "IsProductAvailable", p)) props.Add(ProductBounds(p));
            foreach (Rect prop in props)
            {
                Assert.GreaterOrEqual(prop.xMin, 0); Assert.LessOrEqual(prop.xMax, 540);
                Assert.GreaterOrEqual(prop.yMin, 400); Assert.Less(prop.yMax, 710);
            }
            for (int i = 0; i < props.Count; i++)
            for (int j = i + 1; j < props.Count; j++)
                Assert.IsTrue((bool)Workstations.GetMethod("HasStationClearance").Invoke(null, new object[] { props[i], props[j] }));
            for (int i = 0; i < (int)Get(sim, "ProductCount"); i++)
            {
                int p = (int)Call(sim, "GetAvailableProduct", i);
                Vector2 pickup = (Vector2)Workstations.GetMethod("PickupPosition", new[] { typeof(int) }).Invoke(null, new object[] { p });
                foreach (Rect prop in props) Assert.IsFalse(WorkerBounds("WorkerFootBounds", pickup).Overlaps(prop));
            }
            Rect fitted = (Rect)Workstations.GetMethod("FitArtwork").Invoke(null, new object[] { WorkBounds("GrillBounds"), new Vector2(2170, 725) });
            Assert.AreEqual(2170f / 725f, fitted.width / fitted.height, .0001f, "Never stretch the artwork");
            Assert.That(fitted.width, Is.InRange(281f, 282f)); Assert.AreEqual(94f, fitted.height, .001f);
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
        [TestCase(5)] [TestCase(6)] [TestCase(7)] [TestCase(8)] [TestCase(9)] [TestCase(10)]
        public void FinalHandoffPointMatchesCustomerColumnAcrossEveryLevel(int level)
        {
            object sim = Make(level: level);
            Start(sim);
            Assert.IsTrue(Spawn(sim, 0, 1), "Chori is available throughout the campaign.");
            object customer = Customers(sim)[0];
            PropertyInfo targetProperty = customer.GetType().GetProperty("Target", BindingFlags.Instance | BindingFlags.Public);
            MethodInfo handoffPosition = simType.GetMethod("CounterHandoffPosition", BindingFlags.Static | BindingFlags.NonPublic);
            MethodInfo handoffYForLevel = simType.GetMethod("CounterHandoffYForLevel", BindingFlags.Public | BindingFlags.Static);
            Assert.IsNotNull(targetProperty);
            Assert.IsNotNull(handoffPosition);
            Assert.AreEqual(ExpectedHandoffY(FrontQueueY), (float)handoffYForLevel.Invoke(null, new object[] { level }),
                "Level " + (level + 1) + " halves the original front-row service gap.");

            for (int column = 0; column < 7; column++)
            {
                Vector2 target = (Vector2)Get(customer, "Target");
                target.x = 58 + column * 70;
                targetProperty.GetSetMethod(true).Invoke(customer, new object[] { target });
                Vector2 actual = (Vector2)handoffPosition.Invoke(null, new[] { customer });
                float expectedY = ExpectedHandoffY(target.y);
                Assert.AreEqual(new Vector2(target.x, expectedY), actual,
                    "Level " + (level + 1) + ", customer column " + column + " must keep exact X and halve the vertical gap.");
                Assert.AreEqual((WorkerServiceY - target.y) * .5f, actual.y - target.y, .001f,
                    "The handoff anchor is exactly halfway to the former service line.");
            }
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
        public void StandardWorkstationRoutesReachEveryProductFromEveryCounterWithoutCrossingProps(int level)
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1); Tune(balance, "customerArrivalSeconds", 1000f);

            object catalog = Make(level: level, balance: balance);
            foreach (int product in AvailableProducts(catalog))
            for (int column = 0; column < 7; column++)
            {
                object sim = Make(staff: level == 0 ? 1 : 2, level: level, balance: balance); Start(sim);
                object kitchenLayout = Get(sim, "KitchenLayout");
                object requiredRole = Type.GetType("HayChoriYPaty.StreetSpecialties, Assembly-CSharp", true)
                    .GetMethod("GetRequiredWorkerRole", BindingFlags.Public | BindingFlags.Static).Invoke(null, new object[] { product });
                if ((int)Call(sim, "WorkerCount", requiredRole) == 0)
                {
                    Set(sim, "Coins", 10000);
                    Assert.IsTrue((bool)Call(sim, "TryHire", requiredRole), "Hire the catalog-required worker for product " + product);
                    Set(sim, "Coins", 0);
                }
                Assert.IsTrue(Spawn(sim, product, 2)); object client = Customers(sim)[0];
                Vector2 target = (Vector2)Get(client, "Target"); target.x = 58 + column * 70;
                Set(client, "Target", target); SetWaiting(client);
                client.GetType().GetField("Slot", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(client, column);
                var props = new System.Collections.Generic.List<Rect>();
                foreach (int visibleProduct in AvailableProducts(sim))
                {
                    Rect footprint = KitchenFootprint(kitchenLayout, visibleProduct);
                    if (!props.Contains(footprint)) props.Add(footprint);
                    if (visibleProduct < 4)
                    {
                        Rect grill = KitchenGrillBounds(kitchenLayout, visibleProduct);
                        if (!props.Contains(grill)) props.Add(grill);
                    }
                }
                bool picked = false, pickupProgressObserved = false, carried = false, handed = false;
                bool firstDeliveryAtHandoff = false, secondTripStartedFromThatHandoff = false;
                Vector2 firstDeliveryPosition = Vector2.zero;
                int assignedWorkerId = 0;
                for (int frame = 0; frame < 3000 && (int)Get(sim, "Delivered") < 2; frame++)
                {
                    Step(sim, .01f);
                    foreach (object worker in (IList)Get(sim, "Workers"))
                    {
                        int p = (int)Get(worker, "Product");
                        Vector2 feet = (Vector2)Get(worker, "Position"); string state = Get(worker, "State").ToString();
                        int workerId = (int)Get(worker, "Id");
                        if (p == product && state != "Idle" && assignedWorkerId == 0) assignedWorkerId = workerId;
                        if (workerId == assignedWorkerId && assignedWorkerId > 0 && !secondTripStartedFromThatHandoff &&
                            (int)Get(sim, "Delivered") == 1 && state == "ToStation")
                        {
                            firstDeliveryPosition = feet;
                            firstDeliveryAtHandoff = true;
                            Assert.AreEqual(new Vector2(target.x, ExpectedHandoffY(target.y)), feet, "The next unit starts where the first was handed to this customer.");
                            Vector2 pickup = PickupPositionForWorker(sim, worker);
                            Vector2[] nextTrip = KitchenShortestRoute(kitchenLayout, firstDeliveryPosition, pickup);
                            Assert.Greater(nextTrip.Length, 0);
                            Assert.AreEqual(nextTrip[0], Get(worker, "Target"), "A successive unit starts from the prior handoff position.");
                            if (column == 0) Assert.Greater(Vector2.Distance(firstDeliveryPosition, new Vector2(433f, WorkerServiceY)), 1f,
                                "This customer is away from home, so the next route demonstrably starts at the prior handoff.");
                            secondTripStartedFromThatHandoff = true;
                        }
                        if (p < 0) continue;
                        foreach (Rect prop in props)
                        {
                            Assert.IsFalse(KitchenWorkerFootBounds(feet).Overlaps(prop),
                                "Worker product " + p + " feet at " + feet + " crossed prop " + prop + " in " + state);
                        }
                        if (state == "Pickup")
                        {
                            picked = true;
                            Assert.AreEqual(PickupPositionForWorker(sim, worker), feet);
                            Assert.AreEqual(0, Get(worker, "CarriedItemId"), "No drink/product is held before the station pickup completes.");
                            if ((float)Get(worker, "PickupProgress") > 0f) pickupProgressObserved = true;
                        }
                        if (state == "ToCounter")
                        {
                            carried = true;
                            int carriedId = (int)Get(worker, "CarriedItemId");
                            Assert.Greater(carriedId, 0, "The physical unit is assigned only after leaving the pickup dwell.");
                            object carriedUnit = Call(Get(sim, "Kitchen"), "Find", carriedId);
                            Assert.NotNull(carriedUnit);
                            Assert.AreEqual("Carried", Get(carriedUnit, "Location").ToString());
                            Assert.AreEqual(workerId, Get(carriedUnit, "WorkerId"));
                            Vector2 pickup = PickupPositionForWorker(sim, worker);
                            Vector2[] independentReturn = KitchenShortestRoute(kitchenLayout, pickup, new Vector2(target.x, ExpectedHandoffY(target.y)));
                            Assert.Greater(independentReturn.Length, 0);
                            Vector2[] activeReturn = (Vector2[])Get(worker, "Route");
                            CollectionAssert.AreEqual(independentReturn, activeReturn, "The return trip is recalculated from pickup to this customer's handoff.");
                            int activeReturnIndex = (int)Get(worker, "RouteIndex");
                            Assert.AreEqual(activeReturn[activeReturnIndex], Get(worker, "Target"));
                        }
                        if (state == "Handoff")
                        {
                            handed = true;
                            Assert.AreEqual(ExpectedHandoffY(target.y), feet.y, "Every real handoff is halfway across the former gap.");
                            Assert.AreEqual(target.x, feet.x, "Every handoff remains aligned to its front-row customer.");
                            Vector2 facing = (Vector2)Get(worker, "FacingVector");
                            Assert.That(Vector2.Dot(facing.normalized, (target - feet).normalized), Is.GreaterThan(.99f),
                                "The worker stops and faces the assigned customer before completing delivery.");
                        }
                    }
                }
                Assert.IsTrue(picked && pickupProgressObserved && carried && handed);
                Assert.IsTrue(firstDeliveryAtHandoff && secondTripStartedFromThatHandoff, "Two-unit orders reuse the worker from its real current position without a return-home leg.");
                Assert.AreEqual(2, Get(sim, "Delivered"));
                Assert.AreEqual(2 * Mathf.RoundToInt((float)Call(sim, "GetProductPrice", product)), Get(sim, "Coins"));
                Assert.AreEqual(0, Get(client, "Reserved"));
                foreach (object worker in (IList)Get(sim, "Workers")) Assert.AreEqual("Idle", Get(worker, "State").ToString());
            }
        }

        [TestCase(1, true)]
        [TestCase(2, true)]
        [TestCase(3, false)]
        public void CocaPickupLaneIsCenteredOnlyInLevelsTwoAndThree(int level, bool expectCentered)
        {
            object sim = Make(level: level);
            Call(sim, "RestoreWorkerCounts", 1, 2);
            IList workers = (IList)Get(sim, "Workers");
            object layout = Get(sim, "KitchenLayout");
            Vector2 center = KitchenPickupPosition(layout, 4);
            MethodInfo pickupForWorker = simType.GetMethod("PickupPositionForWorker", Hidden);
            Assert.NotNull(pickupForWorker);
            Type customerType = Type.GetType("HayChoriYPaty.StreetCustomer, Assembly-CSharp", true);
            object[] cocaWorkers = workers.Cast<object>().Where(worker => Get(worker, "Role").ToString() == "Cocacolero").ToArray();
            Assert.AreEqual(2, cocaWorkers.Length);
            for (int i = 0; i < cocaWorkers.Length; i++)
            {
                Set(cocaWorkers[i], "Product", 4);
                SetField(cocaWorkers[i], "Customer", Activator.CreateInstance(customerType));
                Set(cocaWorkers[i], "CustomerId", i + 1);
                Set(cocaWorkers[i], "State", Enum.Parse(Type.GetType("HayChoriYPaty.StreetWorkerState, Assembly-CSharp", true), "ToStation"));
            }

            Vector2[] points = cocaWorkers.Select(worker => (Vector2)pickupForWorker.Invoke(sim, new[] { worker })).ToArray();
            if (expectCentered)
            {
                Assert.AreEqual(center, points[0]);
                Assert.AreEqual(center, points[1], "Additional Coca staff must not create a sideways pickup lane in levels 2 and 3.");
            }
            else
            {
                MethodInfo spread = KitchenLayout.GetMethod("PickupPosition", new[] { typeof(int), typeof(int), typeof(int) });
                Assert.AreEqual(spread.Invoke(layout, new object[] { 4, 0, 2 }), points[0]);
                Assert.AreEqual(spread.Invoke(layout, new object[] { 4, 1, 2 }), points[1]);
                Assert.AreNotEqual(points[0], points[1], "Later levels keep separate lanes for simultaneous same-barrel workers.");
            }
        }

        [Test]
        public void CocaAndBeerWorkersReachTheirOwnBarrelsAndServeInParallel()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 2);


            Tune(balance, "customerArrivalSeconds", 10000f);
            object sim = Make(level: 4, balance: balance);
            Start(sim);
            Set(sim, "Coins", 100000);
            object cocaRole = Role("Cocacolero");
            Assert.IsTrue((bool)Call(sim, "TryHire", cocaRole));
            Assert.IsTrue((bool)Call(sim, "TryHire", cocaRole));
            Set(sim, "Coins", 0);

            Assert.IsTrue(Spawn(sim, 4, 1));
            object cocaCustomer = Customers(sim)[0];
            SetWaiting(cocaCustomer);
            Assert.IsTrue(Spawn(sim, 6, 1));
            object beerCustomer = Customers(sim)[1];
            SetWaiting(beerCustomer);

            object layout = Get(sim, "KitchenLayout");
            object kitchen = Get(sim, "Kitchen");
            MethodInfo barrelPickup = KitchenLayout.GetMethod("BarrelPickupPosition", new[] { typeof(int) });
            Assert.NotNull(barrelPickup);
            Assert.AreEqual(KitchenPickupPosition(layout, 4), barrelPickup.Invoke(layout, new object[] { 4 }));
            Assert.AreEqual(KitchenPickupPosition(layout, 6), barrelPickup.Invoke(layout, new object[] { 6 }));

            bool bothActive = false, cocaPickupProgress = false, beerPickupProgress = false;
            int coinsBefore = (int)Get(sim, "Coins");
            for (int frame = 0; frame < 4000 && (int)Get(sim, "Delivered") < 2; frame++)
            {
                Step(sim, .02f);
                bool activeCoca = false, activeBeer = false;
                foreach (object worker in (IList)Get(sim, "Workers"))
                {
                    int product = (int)Get(worker, "Product");
                    string state = Get(worker, "State").ToString();
                    if (product != 4 && product != 6) continue;
                    if (state != "Idle") { activeCoca |= product == 4; activeBeer |= product == 6; }
                    if (state == "Pickup")
                    {
                        Assert.AreEqual(KitchenPickupPosition(layout, product), Get(worker, "Position"));
                        Assert.AreEqual(0, Get(worker, "CarriedItemId"));
                        if ((float)Get(worker, "PickupProgress") > 0f)
                        {
                            if (product == 4) cocaPickupProgress = true;
                            else beerPickupProgress = true;
                        }
                    }
                    if (state == "ToCounter" || state == "Handoff")
                    {
                        int itemId = (int)Get(worker, "CarriedItemId");
                        Assert.Greater(itemId, 0);
                        object unit = Call(kitchen, "Find", itemId);
                        Assert.AreEqual(product, Get(unit, "Product"));
                        Assert.AreEqual("Carried", Get(unit, "Location").ToString());
                        Assert.AreEqual(Get(worker, "Id"), Get(unit, "WorkerId"));
                    }
                }
                bothActive |= activeCoca && activeBeer;
            }

            Assert.IsTrue(bothActive, "Both beverage staff members should work simultaneously rather than waiting on a shared barrel lock.");
            Assert.IsTrue(cocaPickupProgress && beerPickupProgress, "Each employee must visibly complete a short dwell/reach at the correct barrel.");
            Assert.AreEqual(2, Get(sim, "Delivered"));
            Assert.AreEqual(coinsBefore + 12, Get(sim, "Coins"), "Only the actual Coca and beer handoffs award their existing prices.");
            Assert.AreEqual(12, Get(sim, "CoinsEarned"));
            Assert.AreEqual(0, Get(cocaCustomer, "Reserved"));
            Assert.AreEqual(0, Get(beerCustomer, "Reserved"));
        }

        [Test]
        public void Level3IsLiniersVelezAndOffersOnlyChoriPatyAndCoca()
        {
object sim = Make(level: 2);
            Assert.AreEqual("Liniers - Velez Sarsfield", ((string[])simType.GetField("LevelNames", BindingFlags.Public | BindingFlags.Static).GetValue(null))[2]);
            Assert.AreEqual(3, Get(sim, "ProductCount"));
            CollectionAssert.AreEqual(new[] { 0, 1, 4 }, new[] { Call(sim, "GetAvailableProduct", 0), Call(sim, "GetAvailableProduct", 1), Call(sim, "GetAvailableProduct", 2) });
            foreach (int product in new[] { 0, 1, 4 }) Assert.Greater((int)Call(sim, "GetProductGoal", product), 0);
            foreach (int product in new[] { 2, 3, 5, 6 }) Assert.AreEqual(0, Call(sim, "GetProductGoal", product));
            Assert.AreEqual(450, Get(sim, "Goal"));
            Assert.AreEqual(170f, Get(sim, "TimeRemaining"));
        }

        [Test]
        public void VelezCustomersCanOrderEveryNonemptyOneTwoOrThreeProductCombination()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 7);
            object sim = Make(level: 2, balance: balance);
            var customers = new System.Collections.Generic.List<object>();
            int[] available = { 0, 1, 4 };
            for (int mask = 1; mask < 8; mask++)
            {
                var products = new System.Collections.Generic.List<int>();
                var quantities = new System.Collections.Generic.List<int>();
                for (int bit = 0; bit < available.Length; bit++)
                    if ((mask & (1 << bit)) != 0) { products.Add(available[bit]); quantities.Add(0); }
                Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", products.ToArray(), quantities.ToArray()));
                object customer = Customers(sim)[Customers(sim).Count - 1];
                Assert.AreEqual(products.Count, Get(customer, "OrderLineCount"));
                for (int lineIndex = 0; lineIndex < products.Count; lineIndex++)
                {
                    object line = Call(customer, "GetOrderLine", lineIndex);
                    Assert.AreEqual(products[lineIndex], Get(line, "Product"), "Original catalog order is preserved");
                    Assert.AreEqual(1, Get(line, "Remaining"), "Invalid zero quantities are clamped, never shown as real lines");
                    Assert.That((int)Get(line, "Remaining"), Is.InRange(1, 4));
                }
                customers.Add(customer);
            }
            Assert.AreEqual(7, customers.Count);
        }

        [Test]
        public void VelezAutomaticOrdersUseAllSevenSubsetsAndIndependentOneToFourQuantities()
        {
            var variants = new System.Collections.Generic.HashSet<int>();
            for (int seed = 0; seed < 160; seed++)
            {
                object balance = NewBalance(); Tune(balance, "maxCustomers", 1); Tune(balance, "randomSeed", seed);
                Tune(balance, "workerSpeed", 1f); Tune(balance, "customerSpeed", 1f);
                object sim = Make(level: 2, balance: balance); Start(sim); Step(sim, .05f);
                Assert.AreEqual(1, Customers(sim).Count);
                object customer = Customers(sim)[0];
                int count = (int)Get(customer, "OrderLineCount");
                Assert.That(count, Is.InRange(1, 3));
                int mask = 0;
                for (int i = 0; i < count; i++)
                {
                    object line = Call(customer, "GetOrderLine", i);
                    int product = (int)Get(line, "Product");
                    Assert.IsTrue(product == 0 || product == 1 || product == 4);
                    Assert.That((int)Get(line, "Remaining"), Is.InRange(1, 4));
                    mask |= product == 0 ? 1 : product == 1 ? 2 : 4;
                }
                variants.Add(mask);
            }
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4, 5, 6, 7 }, variants);
        }

        [Test]
        public void VelezParrilleroOwnsBothFoodLinesAndCocacoleroWorksInParallelOnCoca()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            Tune(balance, "workerSpeed", 100000f); Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(staff: 2, level: 2, balance: balance); Start(sim);
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", new[] { 0, 1, 4 }, new[] { 2, 1, 2 }));
            object customer = Customers(sim)[0]; SetWaiting(customer);
            IList workers = (IList)Get(sim, "Workers");
            object parrillero = workers[0], cocacolero = workers[1];
            Assert.AreEqual("Parrillero", Get(parrillero, "Role").ToString());
            Assert.AreEqual("Cocacolero", Get(cocacolero, "Role").ToString());
            HiddenCall(sim, "Assign", parrillero);
            HiddenCall(sim, "Assign", cocacolero);

            int parrilleroId = (int)Get(parrillero, "Id");
            Assert.AreEqual(Get(customer, "Id"), Get(parrillero, "CustomerId"));
            Assert.AreEqual(Get(customer, "Id"), Get(cocacolero, "CustomerId"));
            Assert.AreEqual(0, Get(parrillero, "Product"));
            Assert.AreEqual(4, Get(cocacolero, "Product"));
            Assert.AreEqual(parrilleroId, Get(Call(customer, "GetOrderLine", 0), "OwnerWorkerId"));
            Assert.AreEqual(parrilleroId, Get(Call(customer, "GetOrderLine", 1), "OwnerWorkerId"));
            Assert.AreEqual(Get(cocacolero, "Id"), Get(Call(customer, "GetOrderLine", 2), "OwnerWorkerId"));
            Assert.AreEqual(0, Get(Call(customer, "GetOrderLine", 1), "Reserved"), "Paty is owned by the Parrillero but waits while its Chori trip completes.");
            int completedOrderSignals = 0, deliveredItemSignals = 0;
            Action completedOrderHandler = () => completedOrderSignals++;
            Action deliveredItemHandler = () => deliveredItemSignals++;
            EventInfo orderCompleted = simType.GetEvent("OrderCompleted");
            EventInfo productUnitDelivered = simType.GetEvent("ProductUnitDelivered");
            Assert.IsNotNull(productUnitDelivered, "The simulation exposes one event per successfully delivered unit.");
            orderCompleted.AddEventHandler(sim, completedOrderHandler);
            productUnitDelivered.AddEventHandler(sim, deliveredItemHandler);

            for (int i = 0; i < 800 && (int)Get(sim, "Delivered") < 5; i++)
            {
                Step(sim, .02f);
                Assert.AreEqual((int)Get(sim, "Delivered"), deliveredItemSignals,
                    "Every successful unit handoff emits exactly one delivery signal.");
                if ((int)Get(sim, "Delivered") < 5)
                {
                    Assert.AreEqual(0, completedOrderSignals, "Ticket completion is not signaled while any requested unit remains undelivered.");
                    Assert.IsTrue(Customers(sim).Contains(customer), "The mixed customer must wait for both specialties.");
                    Assert.AreNotEqual("Leaving", Get(customer, "State").ToString());
                }
            }
            Assert.AreEqual(5, Get(sim, "Delivered"));
            Assert.AreEqual(5, deliveredItemSignals, "A five-unit mixed ticket emits a cue signal for every delivered unit.");
            Assert.AreEqual(1, completedOrderSignals, "A mixed ticket emits one completion event only after its final successful unit.");
            Assert.AreEqual(2, Get(sim, "ChoriDelivered"));
            Assert.AreEqual(2, Get(sim, "CocaDelivered"));
            for (int i = 0; i < 3; i++) Assert.AreEqual(0, Get(Call(customer, "GetOrderLine", i), "Remaining"));
            Assert.AreEqual(25, Get(sim, "Coins"));
            Step(sim, .35f); // Receiving finishes only after the final unit; then the customer begins leaving.
            Assert.AreEqual("Leaving", Get(customer, "State").ToString());
            Assert.AreEqual(5, deliveredItemSignals, "A completed ticket emits no extra unit signals on later simulation steps.");
            Assert.AreEqual(1, completedOrderSignals, "The completed ticket emits no duplicate completion event on later simulation steps.");
            productUnitDelivered.RemoveEventHandler(sim, deliveredItemHandler);
            orderCompleted.RemoveEventHandler(sim, completedOrderHandler);
        }

        [TestCase(0)]  // All Boys
        [TestCase(6)]  // San Lorenzo
        [TestCase(11)] // Huracán
        public void CampaignDeliveryAudioLoadsDistinctClipsForUnitOrderAndProductGoal(int level)
        {
            object sim = Make(level: level);
            var host = new GameObject("Campaign delivery audio");
            try
            {
                Type soundType = Type.GetType("HayChoriYPaty.OrderDeliverySound, Assembly-CSharp", true);
                Component sound = host.AddComponent(soundType);
                const BindingFlags fields = BindingFlags.Instance | BindingFlags.NonPublic;
                // Observe the exact clips selected by the event handlers without playing audio in EditMode.
                soundType.GetField("audioSource", fields).SetValue(sound, null);
                FieldInfo deliveryClip = soundType.GetField("deliveryClip", fields);
                FieldInfo completeClip = soundType.GetField("completeClip", fields);
                FieldInfo productGoalClip = soundType.GetField("productGoalClip", fields);
                deliveryClip.SetValue(sound, null);
                Call(sound, "Initialize", sim);

                ((Action)simType.GetField("ProductUnitDelivered", fields).GetValue(sim))();
                Assert.AreEqual("order-delivery-soft-pop", ((AudioClip)deliveryClip.GetValue(sound)).name);
                Assert.IsNull(completeClip.GetValue(sound), "A partial handoff does not request the completion cue.");

                ((Action)simType.GetField("OrderCompleted", fields).GetValue(sim))();
                Assert.AreEqual("order-complete-bubble", ((AudioClip)completeClip.GetValue(sound)).name);
                Assert.IsNull(productGoalClip.GetValue(sound), "An ordinary delivery or completed ticket does not request the coin.");

                FieldInfo goalSignal = simType.GetField("ProductGoalCompleted", fields);
                ((Action<int>)goalSignal.GetValue(sim))(0);
                Assert.AreEqual("coin-appear-classic", ((AudioClip)productGoalClip.GetValue(sound)).name);
                Call(sound, "Initialize", Make(level: level));
                Assert.IsNull(goalSignal.GetValue(sim), "The previous round no longer owns an audio listener.");
            }
            finally { UnityEngine.Object.DestroyImmediate(host); }
        }

        [Test]
        public void AProductQuotaSignalsOnceEvenIfTheOrderIsStillOpenAndMoreUnitsSell()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 1);
            Tune(balance, "workerSpeed", 100000f); Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            TuneProductGoal(balance, 2, 0, 2); // 3 choris in the order: only the second one completes the quota.
            TuneProductGoal(balance, 2, 4, 1); // 2 Cocas in the same order: only the first one completes the quota.
            TuneProductGoal(balance, 2, 1, 3); // The only Paty delivered does not reach its quota.
            object sim = Make(staff: 2, level: 2, balance: balance);
            var goals = new List<int>();
            bool quotaHeardWhileTicketWasOpen = false;
            simType.GetEvent("ProductGoalCompleted").AddEventHandler(sim, (Action<int>)(product =>
            {
                Assert.AreEqual(Call(sim, "GetProductGoal", product), Call(sim, "GetProductDelivered", product));
                Assert.IsTrue((bool)Call(sim, "IsProductGoalComplete", product));
                quotaHeardWhileTicketWasOpen |= (int)Get(sim, "OrdersCompleted") == 0;
                goals.Add(product);
            }));
            Start(sim);
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", new[] { 0, 1, 4 }, new[] { 3, 1, 2 }));
            SetWaiting(Customers(sim)[0]);
            Assert.IsEmpty(goals, "Starting and taking the order are not deliveries.");
            for (int i = 0; i < 800 && (int)Get(sim, "Delivered") < 6; i++) Step(sim, .02f);
            Assert.AreEqual(6, Get(sim, "Delivered"));
            Assert.AreEqual(1, Get(sim, "OrdersCompleted"));
            Assert.IsTrue(quotaHeardWhileTicketWasOpen);
            CollectionAssert.AreEquivalent(new[] { 0, 4 }, goals, "Play one coin for each reached quota; no extras for overselling.");
            Assert.IsFalse((bool)Get(sim, "GoalReached"), "An individual product target does not win the level.");
        }

        [Test]
        public void FinalProductQuotaSignalsBeforeVictoryAndAgainOnANewAttempt()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 1);
            Tune(balance, "workerSpeed", 100000f); Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            TuneProductGoal(balance, 0, 0, 1);
            object sim = Make(level: 0, balance: balance);
            var goals = new List<int>();
            simType.GetEvent("ProductGoalCompleted").AddEventHandler(sim, (Action<int>)(product =>
            {
                Assert.AreEqual("Playing", Get(sim, "Phase").ToString());
                goals.Add(product);
            }));
            for (int attempt = 1; attempt <= 2; attempt++)
            {
                if (attempt == 1) Start(sim); else Restart(sim);
                Assert.AreEqual(attempt - 1, goals.Count, "No coin at match start.");
                Assert.IsTrue(Spawn(sim, 0, 1));
                SetWaiting(Customers(sim)[0]);
                for (int i = 0; i < 800 && Get(sim, "Phase").ToString() == "Playing"; i++) Step(sim, .02f);
                Assert.AreEqual("Won", Get(sim, "Phase").ToString());
                Assert.AreEqual(attempt, goals.Count);
            }
            CollectionAssert.AreEqual(new[] { 0, 0 }, goals);
        }

        [Test]
        public void VelezThreeProductBubbleRevealsTheHiddenThirdLineWithoutZeroQuantities()
        {
            object customer = SpawnOrder(Make(level: 2), new[] { 0, 1, 4 }, new[] { 3, 2, 1 });
            CollectionAssert.AreEqual(new[] { 0, 1 }, VisibleProducts(customer));
            Assert.AreEqual(1, Get(customer, "HiddenOrderLineCount"));

            Set(Call(customer, "GetOrderLine", 0), "Remaining", 0);
            CollectionAssert.AreEqual(new[] { 1, 4 }, VisibleProducts(customer));
            Assert.AreEqual(0, Get(customer, "HiddenOrderLineCount"));
            for (int i = 0; i < 2; i++)
                Assert.Greater((int)Get(Call(customer, "GetVisibleOrderLine", i), "Remaining"), 0);
        }

        [Test]
        public void VelezTwoWorkersOfSameRoleNeverOwnTheSameCustomer()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 2);
            object sim = Make(staff: 4, level: 2, balance: balance); Start(sim);
            IList workers = (IList)Get(sim, "Workers");
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", new[] { 0, 1, 4 }, new[] { 2, 1, 2 }));
            object first = Customers(sim)[0];
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", new[] { 0, 1, 4 }, new[] { 1, 2, 1 }));
            object second = Customers(sim)[1];
            SetWaiting(first); SetWaiting(second);
            object parrilleroA = workers[0], parrilleroB = workers[2];
            HiddenCall(sim, "Assign", parrilleroA); HiddenCall(sim, "Assign", parrilleroB);
            Assert.AreEqual(Get(first, "Id"), Get(parrilleroA, "CustomerId"), "The older eligible first-row customer has priority.");
            Assert.AreEqual(Get(second, "Id"), Get(parrilleroB, "CustomerId"), "A second Parrillero must skip the owned customer and take the next eligible one.");
            HiddenCall(sim, "CancelAssignment", parrilleroA); HiddenCall(sim, "CancelAssignment", parrilleroB);
            object cocaA = workers[1], cocaB = workers[3];
            HiddenCall(sim, "Assign", cocaA); HiddenCall(sim, "Assign", cocaB);
            Assert.AreNotEqual(Get(cocaA, "CustomerId"), Get(cocaB, "CustomerId"));
        }

        [Test]
        public void VelezParrilleroDoesNotServeTheRearRowWhenOnlyFoodTicketIsBehind()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 8);
            object sim = Make(staff: 2, level: 2, balance: balance); Start(sim);
            for (int i = 0; i < 7; i++)
            {
                Assert.IsTrue(Spawn(sim, 4, 1), "The older front-row tickets need Coca only.");
                SetWaiting(Customers(sim)[Customers(sim).Count - 1]);
            }
            Assert.IsTrue(Spawn(sim, 0, 1));
            object rearChori = Customers(sim)[Customers(sim).Count - 1];
            Assert.AreEqual(7, Get(rearChori, "Slot"));
            SetWaiting(rearChori);

            object parrillero = ((IList)Get(sim, "Workers"))[0];
            HiddenCall(sim, "Assign", parrillero);
            Assert.AreEqual("Idle", Get(parrillero, "State").ToString());
            Assert.AreEqual(0, Get(Call(rearChori, "GetOrderLine", 0), "Reserved"));
            Assert.AreEqual(0, Get(Call(rearChori, "GetOrderLine", 0), "OwnerWorkerId"));
        }

        [Test]
        public void VelezSpecialistsNeverClaimProductsFromTheOtherRole()
        {
            object sim = Make(staff: 2, level: 2); Start(sim);
            IList workers = (IList)Get(sim, "Workers");
            object parrillero = workers[0], cocacolero = workers[1];
            object cocaOnly = SpawnOrder(sim, new[] { 4 }, new[] { 1 }); SetWaiting(cocaOnly);
            HiddenCall(sim, "Assign", parrillero);
            Assert.AreEqual("Idle", Get(parrillero, "State").ToString());
            Assert.AreEqual(0, Get(cocaOnly, "Reserved"));

            object patySim = Make(staff: 2, level: 2); Start(patySim);
            object patyOnly = SpawnOrder(patySim, new[] { 1 }, new[] { 1 }); SetWaiting(patyOnly);
            object patyCocacolero = ((IList)Get(patySim, "Workers"))[1];
            HiddenCall(patySim, "Assign", patyCocacolero);
            Assert.AreEqual("Idle", Get(patyCocacolero, "State").ToString());
            Assert.AreEqual(0, Get(patyOnly, "Reserved"));
        }

        [Test]
        public void VelezCustomersKeepParrilleroReservationsWithoutWaitTimeout()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            object sim = Make(level: 2, balance: balance); Start(sim);
            object customer = SpawnOrder(sim, new[] { 0, 1, 4 }, new[] { 2, 2, 1 }); SetWaiting(customer);
            object worker = ((IList)Get(sim, "Workers"))[0]; HiddenCall(sim, "Assign", worker);
            for (int i = 0; i < 2; i++) Assert.AreEqual(Get(worker, "Id"), Get(Call(customer, "GetOrderLine", i), "OwnerWorkerId"));
            int firstLineReserved = (int)Get(Call(customer, "GetOrderLine", 0), "Reserved");
            int secondLineReserved = (int)Get(Call(customer, "GetOrderLine", 1), "Reserved");
            Assert.AreEqual(1, firstLineReserved);
            HiddenCall(sim, "AdvanceCustomers", 100f);
            Assert.AreEqual("Waiting", Get(customer, "State").ToString());
            Assert.AreEqual(1, Customers(sim).Count);
            Assert.AreEqual(Get(worker, "Id"), Get(Call(customer, "GetOrderLine", 0), "OwnerWorkerId"));
            Assert.AreEqual(Get(worker, "Id"), Get(Call(customer, "GetOrderLine", 1), "OwnerWorkerId"));
            Assert.AreEqual(firstLineReserved, Get(Call(customer, "GetOrderLine", 0), "Reserved"));
            Assert.AreEqual(secondLineReserved, Get(Call(customer, "GetOrderLine", 1), "Reserved"));
            Assert.AreEqual(0, Get(sim, "Delivered")); Assert.AreEqual(0, Get(sim, "Coins"));
            Assert.AreEqual(0, Get(sim, "CoinsEarned")); Assert.AreEqual(0, Get(sim, "CustomersLost"));
        }

        [Test]
        public void StartsPausedAndWorkerOnlyDeliversAfterTravel()
        {
            object sim = Make();
            Spawn(sim, 0, 2); Start(sim); Step(sim, 0.2f);
            Assert.AreEqual(0, Get(sim, "Delivered"));
            Spawn(sim, 0, 2); Step(sim, 5f);
            Assert.Greater((int)Get(sim, "Delivered"), 0);
        }

        [Test]
        public void LargeOrdersAreServedOneUnitAtATimeWithoutOverserving()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            object sim = Make(level: 4, balance: balance); Start(sim); Assert.IsTrue(Spawn(sim, 0, 999));
            for (int i = 0; i < 200; i++) Step(sim, 0.1f);
            Assert.LessOrEqual((int)Get(sim, "Delivered"), 999);
            IList customers = Customers(sim);
            Assert.AreEqual(999 - (int)Get(sim, "Delivered"), customers.Count == 0 ? 0 : (int)Get(customers[0], "Remaining"));
        }

        [Test]
        public void MultipleWorkersNeverReserveMoreUnitsThanRemain()
        {
            object balance = NewBalance(); Tune(balance,"levelGoals",new[]{1,1,1,1,1}); Tune(balance, "maxCustomers", 1);
            object sim = Make(staff: 5, level: 1, balance: balance); Start(sim); Spawn(sim, 0, 1);
            object customer = Customers(sim)[0]; Step(sim, 8f);
            // The full turn may serve later arrivals; verify this original one-unit order.
            Assert.AreEqual(0, Get(customer, "Remaining"));
            Assert.AreEqual(0, Get(customer, "Reserved"));
        }

        [Test]
        public void ChicagoParrillerosStayOnThePlayerSideOfTheCounterForBothProducts()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 1); Tune(balance, "workerSpeed", 100000f);
            Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(level: 1, balance: balance);
            Start(sim);
            Set(sim, "Coins", 1000);
            Assert.IsTrue((bool)Call(sim, "TryHire", Role("Cocacolero")));
            IList workers = (IList)Get(sim, "Workers");
            float homeY = WorkerServiceY;
            float handoffY = ExpectedHandoffY(FrontQueueY);
            float chicagoHomeY = (float)simType.GetField("ChicagoCounterServiceY", BindingFlags.Public | BindingFlags.Static).GetValue(null);
            Assert.AreEqual(homeY, chicagoHomeY, "The existing worker home row stays unchanged.");
            foreach (object worker in workers)
                Assert.AreEqual(homeY, ((Vector2)Get(worker, "Position")).y, "Chicago staff start in front of, not inside, the counter");

            Assert.IsTrue((bool)Call(sim, "SpawnCustomer", 0, 1, 4, 1));
            bool sawHandoff = false;
            for (int frame = 0; frame < 1000 && (int)Get(sim, "Delivered") < 2; frame++)
            {
                Step(sim, .02f);
                foreach (object worker in workers)
                {
                    Vector2 position = (Vector2)Get(worker, "Position");
                    Assert.That(position.y, Is.GreaterThanOrEqualTo(handoffY - .001f), "A worker must not walk past the handoff point toward the customer.");
                    if (Get(worker, "State").ToString() == "Handoff")
                    {
                        Assert.AreEqual(handoffY, position.y);
                        Vector2 facing = (Vector2)Get(worker, "FacingVector");
                        Assert.That(facing.y, Is.LessThan(0f), "The worker faces up toward the customer during handoff.");
                        Assert.That(Mathf.Abs(facing.x), Is.LessThan(.001f), "The worker faces squarely toward the customer in the same column.");
                        sawHandoff = true;
                    }
                }
            }
            Assert.IsTrue(sawHandoff);
            Assert.AreEqual(2, Get(sim, "Delivered"));
            Assert.AreEqual(1, Get(sim, "ChoriDelivered"));
            Assert.AreEqual(1, Get(sim, "CocaDelivered"));
        }

        [TestCase(0)] [TestCase(1)] [TestCase(2)] [TestCase(3)] [TestCase(4)]
        public void EveryLevelConstructionSelectionAndStartUseFreshAttemptBaseline(int level)
        {
            object balance = NewBalance();
            object sim = Activator.CreateInstance(simType, new object[] { balance, level, 5f, 123, 4, 7 });
            AssertFreshAttempt(sim);
            Start(sim);
            AssertFreshAttempt(sim);
            object ready = Make(level: 0, balance: balance);
            Assert.IsTrue((bool)Call(ready, "SelectLevel", level));
            AssertFreshAttempt(ready);
        }

        private void AssertFreshAttempt(object sim)
        {
            Assert.AreEqual(1, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(0, Get(sim, "CocacoleroCount"));
            Assert.AreEqual(0, Get(sim, "SpeedLevel"));
            Assert.AreEqual(1f, Get(sim, "WorkRate"));
        }

        [Test]
        public void LongWaitingCustomerKeepsItsReservationUntilRealHandoff()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            object sim = Make(balance: balance); Start(sim); Spawn(sim, 0, 3);
            object customer = Customers(sim)[0]; SetWaiting(customer);
            object worker = ((IList)Get(sim, "Workers"))[0]; HiddenCall(sim, "Assign", worker);
            object line = Call(customer, "GetOrderLine", 0);
            int ownerId = (int)Get(line, "OwnerWorkerId");
            Assert.Greater(ownerId, 0); Assert.AreEqual(1, Get(line, "Reserved"));
            HiddenCall(sim, "AdvanceCustomers", 120f);
            Assert.AreEqual("Waiting", Get(customer, "State").ToString());
            Assert.AreEqual(1, Customers(sim).Count);
            Assert.AreEqual(ownerId, Get(line, "OwnerWorkerId")); Assert.AreEqual(1, Get(line, "Reserved"));
            Assert.AreEqual(0, Get(sim, "Delivered")); Assert.AreEqual(0, Get(sim, "CustomersLost"));
        }

        [Test]
        public void ZeroPriceOverrideIsIgnoredAndEveryDeliveryEarnsFixedFiveCoins()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1); Tune(balance, "levelProductCounts", new[] { 1, 1, 5, 6, 7 });
            object sim = Make(level: 1, balance: balance); Call(sim, "SetPrice", 0f);
            Assert.AreEqual(5f, Get(sim, "Price"));
            Start(sim); int openingCoins = (int)Get(sim, "Coins"); Spawn(sim, 0, 1); Step(sim, 8f);
            Assert.Greater((int)Get(sim, "Delivered"), 0);
            Assert.AreEqual(openingCoins + (int)Get(sim, "Delivered") * 5, Get(sim, "Coins"));
            Assert.AreEqual((int)Get(sim, "Delivered") * 5, Get(sim, "CoinsEarned"));
        }

        [Test]
        public void WorkerKeepsOneCustomerUntilItsWholeProductPartIsComplete()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 2);
            Tune(balance, "workerSpeed", 100000f); Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(level: 4, balance: balance); Start(sim);
            Spawn(sim, 0, 999); Spawn(sim, 1, 1);
            IList customers = Customers(sim); object firstCustomer = customers[0], secondCustomer = customers[1];
            SetWaiting(firstCustomer); SetWaiting(secondCustomer);
            object worker = ((IList)Get(sim, "Workers"))[0];
            for (int i = 0; i < 60; i++)
            {
                Step(sim, .05f);
                if ((int)Get(firstCustomer, "Remaining") > 0 && Get(worker, "State").ToString() != "Idle")
                    Assert.AreEqual(Get(firstCustomer, "Id"), Get(worker, "CustomerId"), "The assigned worker cannot switch after a single unit.");
            }
            Assert.Less((int)Get(firstCustomer, "Remaining"), 999);
            Assert.Greater((int)Get(firstCustomer, "Remaining"), 0);
            Assert.AreEqual(1, Get(secondCustomer, "Remaining"), "FIFO keeps the second client waiting until the first ticket is done.");
        }

        [Test]
        public void ChicagoBothSpecialistsReachNewSidePickupsAndReturnWithoutCrossingProps()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            Tune(balance, "customerArrivalSeconds", 1000f);
            object sim = Make(staff: 2, level: 1, balance: balance); Start(sim);
            Assert.IsTrue((bool)Call(sim, "SpawnCustomer", 0, 2, 4, 2));
            object kitchenLayout = Get(sim, "KitchenLayout");
            var props = new System.Collections.Generic.List<Rect>();
            foreach (int product in AvailableProducts(sim))
            {
                Rect footprint = KitchenFootprint(kitchenLayout, product);
                if (!props.Contains(footprint)) props.Add(footprint);
                if (product < 4)
                {
                    Rect grill = KitchenGrillBounds(kitchenLayout, product);
                    if (!props.Contains(grill)) props.Add(grill);
                }
            }
            bool[] picked = new bool[2], carried = new bool[2], handed = new bool[2];
            for (int frame = 0; frame < 3000 && (int)Get(sim, "Delivered") < 4; frame++)
            {
                Step(sim, .01f);
                foreach (object worker in (IList)Get(sim, "Workers"))
                {
                    int role = Get(worker, "Role").ToString() == "Cocacolero" ? 1 : 0;
                    Vector2 position = (Vector2)Get(worker, "Position");
                    foreach (Rect prop in props)
                    {
                        Assert.IsFalse(KitchenWorkerFootBounds(position).Overlaps(prop), "Worker feet crossed a kitchen prop: " + Get(worker, "State"));
                    }
                    string state = Get(worker, "State").ToString();
                    if (state == "Pickup")
                    {
                        picked[role] = true;
                        Assert.AreEqual(PickupPositionForWorker(sim, worker), position);
                        Assert.AreEqual(role == 0 ? 0 : 4, Get(worker, "Product"));
                    }
                    if (state == "ToCounter") carried[role] = true;
                    if (state == "Handoff")
                    {
                        handed[role] = true;
                        Assert.AreEqual(ExpectedHandoffY(FrontQueueY), position.y);
                        Vector2 facing = (Vector2)Get(worker, "FacingVector");
                        Assert.That(facing.y, Is.LessThan(0f), "A handoff turns toward the customer.");
                    }
                }
            }
            Assert.AreEqual(4, Get(sim, "Delivered")); Assert.AreEqual(20, Get(sim, "Coins"));
            CollectionAssert.AreEqual(new[] { true, true }, picked);
            CollectionAssert.AreEqual(new[] { true, true }, carried);
            CollectionAssert.AreEqual(new[] { true, true }, handed);
        }

        private object Role(string name) { return Enum.Parse(Type.GetType("HayChoriYPaty.StreetWorkerRole, Assembly-CSharp", true), name); }

public void HireParrilleroIncreasesOnlyParrilleroCount()
        {
            var sim = Make(level: 1); Start(sim); Set(sim,"Coins",10000);
            Assert.IsTrue((bool)Call(sim,"TryHire",Role("Parrillero")));
            Assert.AreEqual(2,Get(sim,"ParrilleroCount")); Assert.AreEqual(0,Get(sim,"CocacoleroCount"));
            Assert.AreEqual(9980,Get(sim,"Coins"));
        }
public void HireCocacoleroIncreasesOnlyCocacoleroCount()
        {
            var sim = Make(level: 1); Start(sim); Set(sim,"Coins",10000);
            Assert.IsTrue((bool)Call(sim,"TryHire",Role("Cocacolero")));
            Assert.AreEqual(1,Get(sim,"ParrilleroCount")); Assert.AreEqual(1,Get(sim,"CocacoleroCount"));
            Assert.AreEqual(9980,Get(sim,"Coins"));
            Assert.AreEqual(50,Get(sim,"CocacoleroHireCost"));
        }
public void ParrilleroAndCocacoleroUseTheSameCurveWithRoleLocalTiers()
        {
var sim = Make(level: 1); Start(sim); Set(sim, "Coins", 10000);
            Call(sim, "TryHire", Role("Parrillero"));
            Assert.AreEqual(50, Get(sim, "ParrilleroHireCost")); Assert.AreEqual(20, Get(sim, "CocacoleroHireCost"));
            Call(sim, "TryHire", Role("Cocacolero"));
            Assert.AreEqual(50, Get(sim, "CocacoleroHireCost"));
            Call(sim, "TryHire", Role("Cocacolero"));
            Assert.AreEqual(100, Get(sim, "CocacoleroHireCost")); Assert.AreEqual(50, Get(sim, "ParrilleroHireCost"));
            Set(sim, "Coins", 99); Assert.IsFalse((bool)Call(sim, "TryHire", Role("Cocacolero")));
            Assert.AreEqual(99, Get(sim, "Coins")); Assert.AreEqual(2, Get(sim, "CocacoleroCount"));
        }
[Test]
        public void ParrilleroAndCocacoleroEachExceedTheLegacyHireLimits()
        {
            var sim = Make(level: 1); Start(sim); Set(sim, "Coins", 50000);
            int[] sixthHireCurve = { 20, 50, 100, 180, 280, 400 };
            for (int i = 0; i < sixthHireCurve.Length; i++)
            {
                Assert.AreEqual(sixthHireCurve[i], Get(sim, "ParrilleroHireCost"));
                Assert.IsTrue((bool)Call(sim, "TryHire", Role("Parrillero")));
            }
            Assert.AreEqual(7, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(20, Get(sim, "CocacoleroHireCost"), "Hire progress is role-local; the first Cocacolero keeps the level base price.");
            Assert.IsTrue((bool)Get(sim, "CanHireParrillero"));

            for (int i = 0; i < 5; i++) Assert.IsTrue((bool)Call(sim, "TryHire", Role("Cocacolero")));
            Assert.AreEqual(5, Get(sim, "CocacoleroCount"));
            Assert.AreEqual(400, Get(sim, "CocacoleroHireCost"));
            Assert.AreEqual(int.MaxValue, Call(sim, "MaxWorkersForRole", Role("Cocacolero")));
            Assert.IsTrue((bool)Get(sim, "CanHireCocacolero"));
        }
        [Test]
        public void LegacyRoleCapsDoNotLimitEnabledHiresButDisabledRolesStayUnavailable()
        {
            var balance = NewBalance(); Tune(balance, "maxParrilleros", 2); Tune(balance, "maxCocacoleros", 3);
            Tune(balance, "maxPremiumParrilleros", 1); Tune(balance, "maxFerneteros", 1);
            var sim = Make(level: 4, balance: balance); Start(sim); Set(sim, "Coins", 100000);
            foreach (string role in new[] { "Parrillero", "Cocacolero", "ParrilleroPremium", "Fernetero" })
                for (int i = 0; i < 5; i++) Assert.IsTrue((bool)Call(sim, "TryHire", Role(role)), role + " beyond legacy cap");
            Assert.AreEqual(6, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(5, Get(sim, "CocacoleroCount"));
            Assert.AreEqual(5, Get(sim, "ParrilleroPremiumCount"));
            Assert.AreEqual(5, Get(sim, "FerneteroCount"));
            var floresta = Make(coins: 10000);
            Assert.IsFalse((bool)Call(floresta, "TryHire", Role("Cocacolero")), "The catalog still controls which roles can be hired.");
        }

        [Test]
        public void BocaAllowsAtMostThreeParrilleroPremiumWhileOtherRolesAndLevelsStayUnlimited()
        {
            var boca = Make(level: 8); Start(boca); Set(boca, "Coins", 1000000);
            for (int i = 0; i < 3; i++) Assert.IsTrue((bool)Call(boca, "TryHire", Role("ParrilleroPremium")), "Premium hire " + (i + 1));
            Assert.AreEqual(3, Get(boca, "ParrilleroPremiumCount"));
            Assert.AreEqual(0, Get(boca, "ParrilleroPremiumHireCost"), "At the cap the card shows MAX.");
            long coins = (long)Convert.ToInt64(Get(boca, "Coins"));
            Assert.IsFalse((bool)Call(boca, "TryHire", Role("ParrilleroPremium")));
            Assert.IsFalse((bool)Get(boca, "CanHireParrilleroPremium"));
            Assert.AreEqual(3, Get(boca, "ParrilleroPremiumCount"));
            Assert.AreEqual(coins, Convert.ToInt64(Get(boca, "Coins")), "A refused hire never charges.");
            for (int i = 0; i < 4; i++) Assert.IsTrue((bool)Call(boca, "TryHire", Role("Parrillero")), "Boca keeps unlimited Parrilleros");
            var independiente = Make(level: 4); Start(independiente); Set(independiente, "Coins", 1000000);
            for (int i = 0; i < 5; i++) Assert.IsTrue((bool)Call(independiente, "TryHire", Role("ParrilleroPremium")));
        }

        [Test]
        public void FifteenWorkersServeRealOrdersInParallelWithoutDuplicateHandoffsOrCoins()
        {
            var balance = NewBalance(); Tune(balance, "maxCustomers", 21); Tune(balance, "workerSpeed", 100000f);
            Tune(balance, "customerSpeed", 100000f); Tune(balance, "customerArrivalSeconds", 100000f); Tune(balance, "pickupSeconds", .01f);
            var sim = Make(level: 0, balance: balance); Start(sim); Set(sim, "Coins", 10000);
            SetField(sim, "arrival", 100000f);
            for (int i = 0; i < 15; i++) Assert.IsTrue((bool)Call(sim, "TryHire", Role("Parrillero")));
            Assert.AreEqual(16, Get(sim, "StaffCount"));
            Assert.AreEqual(0, Get(sim, "Coins"), "Hiring the fifteenth paid worker must debit the exact growing cost without underflow.");
            var workers = (IList)Get(sim, "Workers");
            var uniqueIds = new HashSet<int>();
            foreach (object worker in workers) uniqueIds.Add((int)Get(worker, "Id"));
            Assert.AreEqual(16, uniqueIds.Count, "Every hire gets an independent worker identity.");

            for (int i = 0; i < 15; i++)
            {
                Assert.IsTrue(Spawn(sim, 0, 1));
                SetWaiting(((IList)Get(sim, "Customers"))[i]);
            }
            Assert.AreEqual(15, Customers(sim).Count, "Only the 15 explicit tickets exist; automatic arrivals are disabled for this accounting check.");
            int maxActive = 0;
            for (int tick = 0; tick < 3000 && (int)Get(sim, "Delivered") < 15; tick++)
            {
                Step(sim, .02f);
                int active = 0;
                foreach (object worker in workers)
                    if (Get(worker, "State").ToString() != "Idle") active++;
                maxActive = Math.Max(maxActive, active);
            }
            Assert.GreaterOrEqual(maxActive, 2, "Independent Parrilleros should service different customers in parallel.");
            Assert.AreEqual(15, Get(sim, "Delivered"));
            Assert.AreEqual(75, Get(sim, "CoinsEarned"));
            Assert.AreEqual(75, Get(sim, "Coins"));
        }


        [Test]
        public void ChicagoParrilleroCompletesFourChorisBeforeMovingToSecondAndThirdCustomer()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 3); Tune(balance, "workerSpeed", 100000f);
            Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(level: 1, balance: balance); Start(sim);
            Assert.IsTrue(Spawn(sim, 0, 4)); Assert.IsTrue(Spawn(sim, 0, 2)); Assert.IsTrue(Spawn(sim, 0, 1));
            IList customers = Customers(sim); object first = customers[0], second = customers[1], third = customers[2];
            foreach (object customer in customers) SetWaiting(customer);
            object worker = ((IList)Get(sim, "Workers"))[0];
            for (int i = 0; i < 1200 && (int)Get(sim, "Delivered") < 7; i++)
            {
                Step(sim, .02f);
                if ((int)Get(first, "Remaining") > 0 && Get(worker, "State").ToString() != "Idle")
                    Assert.AreEqual(Get(first, "Id"), Get(worker, "CustomerId"), "Parrillero must carry all four units for the first customer.");
                if ((int)Get(second, "Remaining") > 0 && (int)Get(first, "Remaining") > 0)
                    Assert.AreEqual(0, Get(second, "Reserved"), "A later client cannot receive a service reservation while the oldest one's part is incomplete.");
            }
            Assert.AreEqual(0, Get(first, "Remaining")); Assert.AreEqual(0, Get(second, "Remaining")); Assert.AreEqual(0, Get(third, "Remaining"));
            Assert.AreEqual(7, Get(sim, "ChoriDelivered")); Assert.AreEqual(7, Get(sim, "Delivered"));
        }

        [Test]
        public void ChicagoCocacoleroCompletesFourCocasBeforeMovingToNextCustomer()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 2); Tune(balance, "workerSpeed", 100000f);
            Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(staff: 2, level: 1, balance: balance); Start(sim);
            Assert.IsTrue(Spawn(sim, 4, 4)); Assert.IsTrue(Spawn(sim, 4, 2));
            IList customers = Customers(sim); object first = customers[0], second = customers[1];
            SetWaiting(first); SetWaiting(second);
            object cocaWorker = null;
            foreach (object worker in (IList)Get(sim, "Workers"))
                if (Get(worker, "Role").ToString() == "Cocacolero") cocaWorker = worker;
            Assert.NotNull(cocaWorker);
            for (int i = 0; i < 1200 && (int)Get(first, "Remaining") > 0; i++)
            {
                Step(sim, .02f);
                if ((int)Get(first, "Remaining") > 0 && Get(cocaWorker, "State").ToString() != "Idle")
                    Assert.AreEqual(Get(first, "Id"), Get(cocaWorker, "CustomerId"), "Cocacolero must complete the first Coca order before taking the next client.");
                Assert.AreEqual(2, Get(second, "Remaining"), "Second Coca order waits for the first customer's four Coca deliveries.");
            }
            Assert.AreEqual(0, Get(first, "Remaining")); Assert.AreEqual(4, Get(sim, "CocaDelivered"));
            for (int i = 0; i < 1200 && (int)Get(second, "Remaining") > 0; i++) Step(sim, .02f);
            Assert.AreEqual(0, Get(second, "Remaining")); Assert.AreEqual(6, Get(sim, "CocaDelivered"));
        }

        [Test]
        public void TwentyOneCrowdUsesThreeRowsOfSevenDistinctSlots()
        {
            object balance = NewBalance(); object sim = Make(balance: balance);
            Assert.AreEqual(21, Get(balance, "maxCustomers"), "Default capacity must match the three visible rows.");
            for (int i = 0; i < 21; i++) Assert.IsTrue(Spawn(sim, 0, 999), "Admission failed at queue slot " + i);
            Assert.IsFalse(Spawn(sim, 0, 1), "The 22nd supporter must not create an invisible fourth row.");
            IList customers = Customers(sim);
            Assert.AreEqual(21, customers.Count);
            for (int i = 0; i < customers.Count; i++)
            {
                Assert.AreEqual(i, Get(customers[i], "Slot"), "Initial admission remains front-row-first and FIFO.");
                Assert.AreEqual(new Vector2(58 + 70 * (i % 7), 324 - 56 * (i / 7)), Get(customers[i], "Target"),
                    "Customer should be assigned to its matching queue column and row.");
            }
            Assert.AreEqual(212f, ((Vector2)Get(customers[14], "Target")).y, "The third row must be reachable and distinct.");
            for (int i = 0; i < customers.Count; i++)
                for (int j = i + 1; j < customers.Count; j++)
                    Assert.AreNotEqual(Get(customers[i], "Target"), Get(customers[j], "Target"));
        }

        [Test]
        public void LongWaitingCustomerKeepsItsCrowdSlotReserved()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            object sim = Make(balance: balance); Start(sim);
            object original = SpawnOrder(sim, new[] { 0 }, new[] { 999 }); SetWaiting(original);
            HiddenCall(sim, "AdvanceCustomers", 120f);
            Assert.AreEqual("Waiting", Get(original, "State").ToString());
            Assert.AreEqual(1, Customers(sim).Count);
            Assert.IsFalse(Spawn(sim, 0, 1), "A replacement cannot enter while the original customer still occupies the lane.");
            Assert.AreEqual(Get(original, "Id"), Get(Customers(sim)[0], "Id"));
        }

        [Test]
        public void PurchasesCostCoinsAndAreAvailableDuringPlay()
        {
            object sim = Make(); Start(sim); Set(sim, "Coins", 500); // Simulated mid-round income.
            Assert.IsTrue((bool)Call(sim, "TryHire")); Assert.AreEqual(2, Get(sim, "StaffCount"));
            Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed")); Assert.AreEqual(1, Get(sim, "SpeedLevel"));
            Assert.AreEqual(480, Get(sim, "Coins"));
        }

        [Test]
        public void EarnedCoinsCountActualIncomeNotRemainingBalanceAndResetOnNewAttempt()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            Tune(balance, "workerSpeed", 100000f); Tune(balance, "customerSpeed", 100000f);
            Tune(balance, "pickupSeconds", .01f);
            object sim = Make(balance: balance); Start(sim); Assert.IsTrue(Spawn(sim, 0, 4));
            for (int i = 0; i < 300 && (int)Get(sim, "Delivered") < 4; i++) Step(sim, .05f);
            Assert.AreEqual(4, Get(sim, "Delivered"));
            Assert.AreEqual(20, Get(sim, "CoinsEarned")); Assert.AreEqual(20, Get(sim, "Coins"));
            Assert.IsTrue((bool)Call(sim, "TryHire")); Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
            Assert.AreEqual(0, Get(sim, "Coins")); Assert.AreEqual(20, Get(sim, "CoinsEarned"));
            Restart(sim);
            Assert.AreEqual(0, Get(sim, "CoinsEarned")); Assert.AreEqual(0, Get(sim, "Coins"));
        }

        [Test]
        public void WinUnlocksNextLevelAndCreatesReadyNextRound()
        {
            object balance = NewBalance(); TuneProductGoal(balance, 1, 0, 1); TuneProductGoal(balance, 1, 4, 1);
            object sim = Make(level: 1, balance: balance); Start(sim);
            Set(sim, "Coins", 500);
            Assert.IsTrue((bool)Call(sim, "TryHire", Role("Cocacolero"))); Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
            Assert.AreEqual(2, Get(sim, "StaffCount")); Assert.AreEqual(1, Get(sim, "SpeedLevel"));
            Spawn(sim, 0, 1); Spawn(sim, 4, 1);
            for (int i = 0; i < 100 && Get(sim, "Phase").ToString() == "Playing"; i++) Step(sim, 0.1f);
            Assert.AreEqual("Won", Get(sim, "Phase").ToString());
            Assert.Greater((int)Get(sim, "Coins"), 0);
            Assert.IsTrue((bool)Call(sim, "NextLevel"));
            // Campaign order is 0,1,9,...: the successor of Chicago is the Tower Defense Camioneros level.
            Assert.AreEqual("Ready", Get(sim, "Phase").ToString()); Assert.AreEqual(9, Get(sim, "LevelIndex"));
            Assert.IsTrue((bool)Call(sim, "SelectLevel", 2));
            Assert.AreEqual(0, Get(sim, "Coins"));
            Assert.AreEqual(1, Get(sim, "StaffCount")); Assert.AreEqual(0, Get(sim, "SpeedLevel"));
            Assert.AreEqual(1f, Get(sim, "WorkRate"));
            Assert.AreEqual(25, Get(sim, "HireCost")); Assert.AreEqual(15, Get(sim, "SpeedCost"));
            IList workers = (IList)Get(sim, "Workers");
            Assert.AreEqual("Parrillero", Get(workers[0], "Role").ToString());
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void EveryLevelStartAndRestartDiscardCoinsButStillEarnIncome(int level)
        {
            object sim = Make(coins: 123, level: level); Start(sim);
            int configuredOpening = StartingCoinsForLevel(Get(sim, "balance"), level);
            Assert.AreEqual(configuredOpening, Get(sim, "Coins"));
            Spawn(sim, 0, 1); Step(sim, 8f);
            Assert.Greater((int)Get(sim, "Coins"), configuredOpening, "Real handoffs still earn coins within the attempt");
            Restart(sim);
            Assert.AreEqual(configuredOpening, Get(sim, "Coins"));
        }

        [Test]
        public void SavePayloadJsonRoundTripsWithoutAccessingPlayerPrefs()
        {
            Type gameType = Type.GetType("HayChoriYPaty.StreetGame, Assembly-CSharp", true);
            Type saveType = gameType.GetNestedType("SaveData", BindingFlags.Public);
            object payload = Activator.CreateInstance(saveType);
            saveType.GetField("unlockedLevel").SetValue(payload, 2);
            saveType.GetField("coins").SetValue(payload, 17);
            saveType.GetField("price").SetValue(payload, 4f);
            saveType.GetField("prices").SetValue(payload, new[]{4f,7f,9f,11f,3f,6f,5f});
            string json = JsonUtility.ToJson(payload);
            object restored = JsonUtility.FromJson(json, saveType);
            Assert.AreEqual(2, saveType.GetField("unlockedLevel").GetValue(restored));
            Assert.AreEqual(17, saveType.GetField("coins").GetValue(restored));
            Assert.AreEqual(4f, saveType.GetField("price").GetValue(restored));
            Assert.AreEqual(7f,((float[])saveType.GetField("prices").GetValue(restored))[1]);
        }

        [Test]
        public void LegacyInflatedSaveResetsStartingTeamAndSpeedButPreservesProgress()
        {
            Type gameType = Type.GetType("HayChoriYPaty.StreetGame, Assembly-CSharp", true);
            Type saveType = gameType.GetNestedType("SaveData", BindingFlags.Public);
            object legacy = Activator.CreateInstance(saveType);
            saveType.GetField("version").SetValue(legacy, 1);
            saveType.GetField("staff").SetValue(legacy, 8);
            saveType.GetField("speed").SetValue(legacy, 65);
            saveType.GetField("unlockedLevel").SetValue(legacy, 2);
            saveType.GetField("coins").SetValue(legacy, 42);
            saveType.GetField("price").SetValue(legacy, 17f);
            saveType.GetField("prices").SetValue(legacy, new[] { 5f, 17f, 18f, 19f, 5f, 8f, 9f });

            object migrated = gameType.GetMethod("MigrateSaveData", BindingFlags.NonPublic | BindingFlags.Static)
                .Invoke(null, new[] { legacy });
            Assert.AreEqual(9, saveType.GetField("version").GetValue(migrated));
            Assert.AreEqual(1, saveType.GetField("staff").GetValue(migrated));
            Assert.AreEqual(0, saveType.GetField("speed").GetValue(migrated));
            Assert.AreEqual(2, saveType.GetField("unlockedLevel").GetValue(migrated));
            Assert.AreEqual(42, saveType.GetField("coins").GetValue(migrated));
            Assert.AreEqual(17f, saveType.GetField("price").GetValue(migrated));
            Assert.AreEqual(17f, ((float[])saveType.GetField("prices").GetValue(migrated))[1]);
        }


        [Test]
        public void OfficialProductPricesCoverEveryLevelAndRejectEdits()
        {
            object balance = NewBalance(); Tune(balance, "levelProductCounts", new[] { 1, 2, 3, 5, 7, 7, 7, 7, 7, 7, 7 });
            float[] expectedPrices = { 5f, 5f, 10f, 12f, 5f, 12f, 7f };
            for (int level = 0; level < 11; level++)
            {
                object sim = Make(level: level, balance: balance);
                Assert.IsFalse((bool)Get(sim, "CanEditPrices"));
                Assert.AreEqual(5f, Get(sim, "Price"));
                for (int product = 0; product < 7; product++)
                {
                    Call(sim, "SetProductPrice", product, 0f);
                    Call(sim, "SetProductPrice", product, 60f);
                    Assert.AreEqual(expectedPrices[product], Call(sim, "GetProductPrice", product), "Level " + level + ", product " + product);
                }
                Call(sim, "SetPrice", -1f);
                Assert.AreEqual(5f, Get(sim, "Price"));
            }
            Assert.AreEqual(7, ((string[])simType.GetField("ProductNames", BindingFlags.Public | BindingFlags.Static).GetValue(null)).Length);
        }

        [Test]
        public void LegacyPerProductPriceEditCannotChangeOfficialRevenue()
        {
            object balance=NewBalance();Tune(balance,"maxCustomers",1);Tune(balance,"customerArrivalSeconds",1000f);Tune(balance,"levelGoals",new[]{1,1,1,1,1});
            object sim=Make(level:2,balance:balance);Call(sim,"SetProductPrice",1,17f);
            Start(sim);
            SetField(sim, "arrival", 100000f);
            Assert.IsTrue(Spawn(sim, 1, 1), "The explicit Paty ticket must enter the test queue.");
            object patyCustomer = Customers(sim)[0]; SetWaiting(patyCustomer);
            for (int tick = 0; tick < 1000 && (int)Get(sim, "Delivered") == 0; tick++) Step(sim, .02f);
            Assert.AreEqual(1, Get(sim, "Delivered")); Assert.AreEqual(5, Get(sim, "Coins"));
            Assert.AreEqual(5, Get(sim, "CoinsEarned")); Assert.AreEqual(5f, Call(sim, "GetProductPrice", 1));
        }
        [Test]
        public void OwnedRandomIgnoresUnityGlobalRandomAndCatalogConfigIsClamped()
        {
            object b=NewBalance();Tune(b,"levelProductCounts",new[]{99,99,99,99,99});
            object a=Make(level:4,balance:b), c=Make(level:4,balance:b);Start(a);Start(c);
            UnityEngine.Random.InitState(111);Step(a,.3f);UnityEngine.Random.InitState(222);Step(c,.3f);
            Assert.AreEqual(7,Get(a,"ProductCount"));Assert.AreEqual(Get(Customers(a)[0],"Product"),Get(Customers(c)[0],"Product"));
        }

        [Test]
        public void LegacyPriceEditsDoNotChangeDemandOrGeneratedOrders()
        {
            object fixedPrices=Make(level:3), legacyEdited=Make(level:3);
            for(int product=0;product<7;product++)Call(legacyEdited,"SetProductPrice",product,60f);
            Assert.AreEqual(Get(fixedPrices,"DemandFraction"),Get(legacyEdited,"DemandFraction"));
            Start(fixedPrices);Start(legacyEdited);Step(fixedPrices,3f);Step(legacyEdited,3f);
            Assert.AreEqual(Customers(fixedPrices).Count,Customers(legacyEdited).Count);
            for(int i=0;i<Customers(fixedPrices).Count;i++)
            {
                Assert.AreEqual(Get(Customers(fixedPrices)[i],"Product"),Get(Customers(legacyEdited)[i],"Product"));
                Assert.AreEqual(Get(Customers(fixedPrices)[i],"Remaining"),Get(Customers(legacyEdited)[i],"Remaining"));
            }
        }

        [Test]
        public void ChicagoKeepsSevenStableProductIdsButOffersOnlyChoriAndBottleCoca()
        {
            object sim = Make(level: 1);
            Assert.AreEqual(2, Get(sim, "ProductCount"));
            Assert.IsTrue((bool)Call(sim, "IsProductAvailable", 0));
            Assert.IsFalse((bool)Call(sim, "IsProductAvailable", 1));
            Assert.IsTrue((bool)Call(sim, "IsProductAvailable", 4));
            Assert.AreEqual(0, Call(sim, "GetAvailableProduct", 0));
            Assert.AreEqual(4, Call(sim, "GetAvailableProduct", 1));
            Assert.IsFalse(Spawn(sim, 1, 1));
            Assert.IsTrue(Spawn(sim, 4, 4));
            Assert.AreEqual("Coca 600 ml", ((string[])simType.GetField("ProductNames", BindingFlags.Public | BindingFlags.Static).GetValue(null))[4]);
        }

        [Test]
        public void ChicagoAutomaticOrdersIncludeThreeVariantsWithIndependentOneToFourQuantities()
        {
object balance = NewBalance(); Tune(balance, "customerArrivalSeconds", .1f);
            Tune(balance, "customerSpeed", 100000f); Tune(balance, "workerSpeed", 1f);
            object sim = Make(staff: 2, level: 1, balance: balance); Start(sim); Step(sim, 4f);
            bool choriOnly = false, cocaOnly = false, combined = false;
            foreach (object customer in Customers(sim))
            {
                int product = (int)Get(customer, "Product"), quantity = (int)Get(customer, "Remaining");
                int secondProduct = (int)Get(customer, "SecondaryProduct"), secondQuantity = (int)Get(customer, "SecondaryRemaining");
                Assert.That(quantity, Is.InRange(1, 4)); Assert.IsTrue(product == 0 || product == 4);
                if (secondProduct < 0) { choriOnly |= product == 0; cocaOnly |= product == 4; }
                else { combined = true; Assert.IsTrue((product == 0 && secondProduct == 4) || (product == 4 && secondProduct == 0)); Assert.That(secondQuantity, Is.InRange(1, 4)); }
            }
            Assert.IsTrue(choriOnly); Assert.IsTrue(cocaOnly); Assert.IsTrue(combined);
        }

        [Test]
        public void ChicagoSpecialistsServeTheirOwnMixedOrderPartsInParallelAndCustomerWaitsForBoth()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 1); Tune(balance, "levelGoals", new[] { 200, 100, 65, 85, 110 });
            Tune(balance, "workerSpeed", 100000f); Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(staff: 2, level: 1, balance: balance);
            Call(sim, "SetProductPrice", 0, 5f); Call(sim, "SetProductPrice", 4, 7f);
            Start(sim); Assert.IsTrue((bool)Call(sim, "SpawnCustomer", 0, 2, 4, 3));
            object order = Customers(sim)[0]; SetWaiting(order);
            IList workers = (IList)Get(sim, "Workers");
            foreach (object worker in workers) HiddenCall(sim, "Assign", worker);
            Assert.AreEqual(Get(order, "Id"), Get(workers[0], "CustomerId"));
            Assert.AreEqual(Get(order, "Id"), Get(workers[1], "CustomerId"));
            Assert.AreNotEqual(Get(workers[0], "Product"), Get(workers[1], "Product"));
            Assert.AreEqual(Get(workers[0], "Id"), Get(Call(order, "GetOrderLine", 0), "OwnerWorkerId"));
            Assert.AreEqual(Get(workers[1], "Id"), Get(Call(order, "GetOrderLine", 1), "OwnerWorkerId"));
            bool cocaBeforeChoriDone = false;
            for (int i = 0; i < 1000 && (int)Get(sim, "Delivered") < 5; i++)
            {
                Step(sim, .02f);
                if ((int)Get(order, "Remaining") > 0 && (int)Get(order, "SecondaryRemaining") < 3) cocaBeforeChoriDone = true;
                Assert.AreNotEqual("Leaving", Get(order, "State").ToString(), "Mixed customer cannot leave with either half pending.");
            }
            Assert.IsTrue(cocaBeforeChoriDone, "The Coca specialist starts the same mixed customer before chori is complete.");
            Assert.AreEqual(5, Get(sim, "Delivered"));
            Assert.AreEqual(2, Get(sim, "ChoriDelivered")); Assert.AreEqual(3, Get(sim, "CocaDelivered"));
            Assert.AreEqual(0, Get(order, "Remaining")); Assert.AreEqual(0, Get(order, "SecondaryRemaining"));
            Assert.AreEqual(25, Get(sim, "Coins")); Assert.AreEqual(25, Get(sim, "CoinsEarned")); Assert.AreEqual(0, Get(order, "Reserved"));
            Step(sim, .5f);
            Assert.AreEqual("Leaving", Get(order, "State").ToString());
        }

        [Test]
        public void ChicagoVictoryRequiresBothProductTargetsAndRoundRestartClearsThem()
        {
object defaults = Make(level: 1);
            Assert.AreEqual(400, Get(defaults, "Goal"), "Chicago's aggregate is informational: 200 choris plus 200 Coca");
            Assert.AreEqual(200, Call(defaults, "GetProductGoal", 0));
            Assert.AreEqual(200, Call(defaults, "GetProductGoal", 4));
            Assert.AreEqual(135f, Get(defaults, "TimeRemaining"));
            Assert.AreEqual(5f, Call(defaults, "GetProductPrice", 0));
            Assert.AreEqual(5f, Call(defaults, "GetProductPrice", 4));
            Assert.IsFalse((bool)Get(defaults, "CanEditPrices"));

            object balance = NewBalance(); TuneProductGoal(balance, 1, 0, 2); TuneProductGoal(balance, 1, 4, 2);
            object sim = Make(level: 1, balance: balance); Start(sim);
            Set(sim, "Delivered", 4); SetProductDelivered(sim, 0, 4);
            Assert.IsFalse((bool)Get(sim, "GoalReached"), "Aggregate sales cannot substitute for the outstanding Coca quota");
            SetProductDelivered(sim, 0, 2); SetProductDelivered(sim, 4, 1);
            Assert.IsFalse((bool)Get(sim, "GoalReached"), "One incomplete product prevents victory");
            SetProductDelivered(sim, 4, 2);
            Assert.IsTrue((bool)Get(sim, "GoalReached"), "All individual product targets are required");

            Restart(sim);
            Assert.AreEqual(0, Get(sim, "ChoriDelivered")); Assert.AreEqual(0, Get(sim, "CocaDelivered"));
            Assert.IsFalse((bool)Get(sim, "GoalReached"));
        }

        [Test]
        public void FlorestaWinsAtExactlyTwoHundredRealSalesBeforeDeadlineAndFreezes()
        {
            object b = NewBalance();
            // Accelerate travel only to exercise the real handoff path, not production pacing.
            Tune(b, "workerSpeed", 100000f); Tune(b, "customerSpeed", 100000f); Tune(b, "pickupSeconds", .01f);
            object sim = Make(balance: b); Start(sim); Set(sim, "Coins", 10000);
            Assert.AreEqual(200, Get(sim, "Goal")); Assert.AreEqual(110f, Get(sim, "TimeRemaining"));
            for (int i = 0; i < 4; i++) Assert.IsTrue((bool)Call(sim, "TryHire"));
            for (int i = 0; i < 9; i++) Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
            int opening = (int)Get(sim, "Coins");
            for (int i = 0; i < 3600 && Get(sim, "Phase").ToString() == "Playing"; i++) Step(sim, .05f);
            Assert.AreEqual("Won", Get(sim, "Phase").ToString()); Assert.AreEqual(200, Get(sim, "Delivered"));
            Assert.Greater((float)Get(sim, "TimeRemaining"), 0f); Assert.AreEqual(opening + 1000, Get(sim, "Coins"));
            float elapsed = (float)Get(sim, "Elapsed"); Step(sim, 10f);
            Assert.AreEqual(elapsed, Get(sim, "Elapsed")); Assert.AreEqual(200, Get(sim, "Delivered"));
            Assert.AreEqual(opening + 1000, Get(sim, "Coins"));
        }

        [Test]
        public void FlorestaLosesAtDeadlineWhenGoalWasNotMet()
        {
            object b = NewBalance(); Tune(b, "levelDurations", new[] { .5f, 210f, 240f, 270f, 300f });
            object sim = Make(balance: b); Start(sim); Step(sim, 2f);
            Assert.AreEqual("Lost", Get(sim, "Phase").ToString());
            Assert.AreEqual(.5f, Get(sim, "Elapsed"));
            Assert.AreEqual(0f, Get(sim, "TimeRemaining"));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void LaterLevelsStillWinEarly(int level)
        {
object b = NewBalance(); TuneAllProductGoals(b, level, 1);
            Tune(b, "maxCustomers", 21); Tune(b, "workerSpeed", 100000f); Tune(b, "customerSpeed", 100000f); Tune(b, "pickupSeconds", .01f);
            object sim = Make(level: level, balance: b); Start(sim); Set(sim, "Coins", 100000);
            foreach (string roleName in new[] { "Parrillero", "Cocacolero", "ParrilleroPremium", "Fernetero" })
            {
                object role = Role(roleName);
                if ((bool)Call(sim, "HasRole", role) && (int)Call(sim, "WorkerCount", role) == 0) Assert.IsTrue((bool)Call(sim, "TryHire", role));
            }
            Set(sim, "Coins", 0);
            foreach (int product in AvailableProducts(sim)) Assert.IsTrue(Spawn(sim, product, 1));
            Step(sim, 20f);
            Assert.AreEqual("Won", Get(sim, "Phase").ToString());
            Assert.Greater((float)Get(sim, "TimeRemaining"), 0f);
        }


        [Test]
        public void AllLevelsNormalizeLegacyPricesAndKeepFlorestaResetRules()
        {
            object balance = NewBalance();
            object sim = Activator.CreateInstance(simType, new object[] { balance, 0, 60f, 123, 3, 4 });
            Assert.AreEqual(5f, Get(sim, "Price"));
            Assert.IsFalse((bool)Get(sim, "CanEditPrices"));
            Call(sim, "SetPrice", 0f); Call(sim, "SetProductPrice", 0, 60f);
            Assert.AreEqual(5f, Call(sim, "GetProductPrice", 0));
            Assert.AreEqual(123, Get(sim, "Coins")); Assert.AreEqual(1, Get(sim, "StaffCount"));
            Assert.AreEqual(0, Get(sim, "SpeedLevel"));
            Assert.That((float)Get(sim, "WorkRate"), Is.EqualTo(1f).Within(.0001f));
            Call(sim, "SelectLevel", 1); Call(sim, "SetPrice", 17f);
            Assert.AreEqual(StartingCoinsForLevel(balance, 1), Get(sim, "Coins"));
            Assert.IsFalse((bool)Get(sim, "CanEditPrices")); Assert.AreEqual(5f, Get(sim, "Price"));
            Call(sim, "SelectLevel", 0); Assert.AreEqual(5f, Get(sim, "Price"));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        [TestCase(5)]
        [TestCase(6)]
        [TestCase(7)]
        [TestCase(8)]
        [TestCase(9)]
        [TestCase(10)]
        [TestCase(12)]
        public void EveryLevelUsesExactSpeedPricesAndStopsAtOnePointNine(int level)
        {
            object sim = Make(level: level); Start(sim); Set(sim, "Coins", 1000000);
            int[] speedBase = { 5, 10, 15, 20, 30, 45, 65, 90, 125 };
            int[] argentinosSpeedPrices = { 15, 40, 75, 135, 210, 300, 405, 525, 660 };
            double[] multipliers = { 1d, 1.5d, 2.25d, 3.25d, 4.5d, 6d, 8d, 10.5d, 13.5d, 17d, 21d };
            for (int tier = 0; tier < speedBase.Length; tier++)
            {
                int expected = level == 12 ? argentinosSpeedPrices[tier] : CeilToFive(speedBase[tier] * multipliers[level]);
                Assert.AreEqual(expected, Get(sim, "SpeedCost"), "Level " + (level + 1) + " speed buy " + (tier + 1));
                int coinsBefore = (int)Get(sim, "Coins");
                Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
                Assert.AreEqual(coinsBefore - expected, Get(sim, "Coins"));
            }
            Assert.AreEqual(9, Get(sim, "SpeedLevel"));
            Assert.That((float)Get(sim, "WorkRate"), Is.EqualTo(1.9f).Within(.0001f));
            Assert.AreEqual(0, Get(sim, "SpeedCost"));
            Assert.IsFalse((bool)Get(sim, "CanUpgradeSpeed"));
            int coinsAtMax = (int)Get(sim, "Coins");
            Assert.IsFalse((bool)Call(sim, "TryUpgradeSpeed"));
            Assert.AreEqual(coinsAtMax, Get(sim, "Coins"), "The ×1.90 maximum must not charge a tenth purchase.");
        }

        private static int CeilToFive(double amount) => (int)(Math.Ceiling(amount / 5d) * 5d);
        private static int ExpectedHireCost(int baseCost, int paidNumber)
        {
            double multiplier = paidNumber == 1 ? 1d : paidNumber == 2 ? 2.5d : paidNumber == 3 ? 5d
                : paidNumber * (paidNumber + 1) / 2d - 1d;
            return CeilToFive(baseCost * multiplier);
        }

        [Test]
        public void RequiredSpeedPriceSamplesMatchTheOfficialElevenLevelTable()
        {
            int[][] samples =
            {
                new[] { 5, 125 }, new[] { 10, 190 }, new[] { 25, 565 },
                new[] { 55, 1315 }, new[] { 105, 2625 }
            };
            int[] levels = { 0, 1, 4, 7, 10 };
            for (int i = 0; i < levels.Length; i++)
            {
                object sim = Make(level: levels[i]); Start(sim); Set(sim, "Coins", 1000000);
                Assert.AreEqual(samples[i][0], Get(sim, "SpeedCost"));
                for (int tier = 0; tier < 8; tier++) Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
                Assert.AreEqual(samples[i][1], Get(sim, "SpeedCost"));
            }
        }

        [TestCase(1)]
        [TestCase(4)]
        public void CocacoleroUsesItsOwnUnboundedFifteenHireCurve(int level)
        {
            object sim = Make(level: level); Start(sim); Set(sim, "Coins", 1000000);
            int[] bases = { 20, 35, 70 };
            int baseCost = level == 1 ? bases[0] : level == 4 ? bases[1] : bases[2];
            for (int paidNumber = 1; paidNumber <= 15; paidNumber++)
            {
                Assert.AreEqual(ExpectedHireCost(baseCost, paidNumber), Get(sim, "CocacoleroHireCost"));
                Assert.IsTrue((bool)Call(sim, "TryHire", Role("Cocacolero")));
            }
            Assert.AreEqual(15, Get(sim, "CocacoleroCount"));
            Assert.AreEqual(ExpectedHireCost(baseCost, 16), Get(sim, "CocacoleroHireCost"));
            Assert.AreEqual(int.MaxValue, Call(sim, "MaxWorkersForRole", Role("Cocacolero")));
        }

        [Test]
        public void RacingFerneteroStartsAtTwoHundredAndRetainsTheRoleLocalHireCurve()
        {
            object sim = Make(level: 5); Start(sim);
            Assert.AreEqual(250, Get(sim, "Coins"), "Racing's opening balance makes the first hire immediately affordable.");
            int[] expected = { 200, 500, 1000, 1800, 2800 };
            for (int hire = 0; hire < expected.Length; hire++)
            {
                Assert.AreEqual(expected[hire], Get(sim, "FerneteroHireCost"), "Racing Fernetero hire " + (hire + 1));
                Assert.IsTrue((bool)Call(sim, "TryHire", Role("Fernetero")));
                if (hire == 0)
                {
                    Assert.AreEqual(50, Get(sim, "Coins"), "The first $200 Fernetero leaves $50 from the opening balance.");
                    Set(sim, "Coins", 1000000);
                }
            }
            Assert.AreEqual(expected.Length, Get(sim, "FerneteroCount"));
            Assert.AreEqual(ExpectedHireCost(40, 1), Get(Make(level: 4), "FerneteroHireCost"),
                "Independiente's base remains unchanged.");
            Assert.AreEqual(ExpectedHireCost(50, 1), Get(Make(level: 6), "FerneteroHireCost"),
                "San Lorenzo's base remains unchanged.");
        }

        [Test]
        public void StartingANewAttemptResetsUnlimitedTeamAndSpeedToTheOneFreeWorker()
        {
            object sim = Make(level: 4); Start(sim); Set(sim, "Coins", 1000000);
            foreach (string role in new[] { "Parrillero", "Cocacolero", "ParrilleroPremium", "Fernetero" })
                for (int i = 0; i < 5; i++) Assert.IsTrue((bool)Call(sim, "TryHire", Role(role)));
            for (int i = 0; i < 9; i++) Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
            Assert.AreEqual(21, Get(sim, "StaffCount"));
            Assert.That((float)Get(sim, "WorkRate"), Is.EqualTo(1.9f).Within(.0001f));
            Restart(sim);
            Assert.AreEqual(1, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(0, Get(sim, "CocacoleroCount"));
            Assert.AreEqual(0, Get(sim, "ParrilleroPremiumCount"));
            Assert.AreEqual(0, Get(sim, "FerneteroCount"));
            Assert.AreEqual(1, Get(sim, "StaffCount"));
            Assert.AreEqual(0, Get(sim, "SpeedLevel"));
            Assert.AreEqual(1f, Get(sim, "WorkRate"));
        }

[Test]
        public void LevelsSelectUpgradeProfilesWithoutReadingLegacyTables()
        {
object balance = NewBalance();
            // Old serialized profiles must not override the per-level official balance.
            Type profileType = Type.GetType("HayChoriYPaty.StreetUpgradeCostProfile, Assembly-CSharp", true);
            object custom = Activator.CreateInstance(profileType);
            profileType.GetField("hireCosts", Instance).SetValue(custom, new[] { 11, 22, 33, 44 });
            profileType.GetField("speedUpgradeCosts", Instance).SetValue(custom, new[] { 7, 14, 21 });
            Array profiles = Array.CreateInstance(profileType, 1); profiles.SetValue(custom, 0);
            Tune(balance, "upgradeCostProfiles", profiles); Tune(balance, "levelUpgradeCostProfileIds", new[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 });
            object allBoys = Make(level: 0, balance: balance), chicago = Make(level: 1, balance: balance), velez = Make(level: 2, balance: balance);
            Assert.AreEqual(15, Get(allBoys, "HireCost")); Assert.AreEqual(5, Get(allBoys, "SpeedCost"));
            Assert.AreEqual(20, Get(chicago, "HireCost")); Assert.AreEqual(20, Get(chicago, "CocacoleroHireCost"));
            Assert.AreEqual(25, Get(velez, "HireCost")); Assert.AreEqual(15, Get(velez, "SpeedCost"));
        }



        [Test]
        public void MissingTablesUseDefaultsAndOlderPurchasesClampToLastTier()
        {
            object b = NewBalance();
            Tune(b, "hireCosts", new int[0]); Tune(b, "speedUpgradeCosts", null);
            Tune(b, "florestaHireCosts", new int[0]); Tune(b, "florestaSpeedUpgradeCosts", null);
            Tune(b, "levelGoals", null);
            object fresh = Make(balance: b);
            Assert.AreEqual(200, Get(fresh, "Goal")); Assert.AreEqual(15, Get(fresh, "HireCost"));
            Assert.AreEqual(5, Get(fresh, "SpeedCost"));
            object laterDefaults = Make(level: 1, balance: b);
            Assert.AreEqual(400, Get(laterDefaults, "Goal")); Assert.AreEqual(20, Get(laterDefaults, "HireCost"));
            Assert.AreEqual(10, Get(laterDefaults, "SpeedCost"), "Level 2 applies its 1.50 multiplier to the first $5 speed tier.");
            object restored = Activator.CreateInstance(simType, new object[] { b, 1, 5f, 10000, 8, 65 });
            Assert.AreEqual(1, Get(restored, "StaffCount")); Assert.AreEqual(0, Get(restored, "SpeedLevel"));
            Assert.AreEqual(1f, Get(restored, "WorkRate"));
            Assert.AreEqual(1, Get(restored, "ParrilleroCount")); Assert.AreEqual(0, Get(restored, "CocacoleroCount"));
            Assert.AreEqual(10000, Get(restored, "Coins"), "The explicit test-balance API is unchanged");
            Start(restored); Assert.AreEqual(StartingCoinsForLevel(b, 1), Get(restored, "Coins"));
        }

        [Test]
        public void FlorestaInsufficientFundsDoNotChangePurchases()
        {
            object speed = Make(coins: 4); Assert.IsFalse((bool)Call(speed, "TryUpgradeSpeed"));
            Assert.AreEqual(4, Get(speed, "Coins")); Assert.AreEqual(0, Get(speed, "SpeedLevel"));
            object hire = Make(coins: 14); Assert.IsFalse((bool)Call(hire, "TryHire"));
            Assert.AreEqual(14, Get(hire, "Coins")); Assert.AreEqual(1, Get(hire, "StaffCount"));
        }

public void LaterLevelPurchasesResumeAtTheNextTableTier()
        {
            object sim = Make(level: 1);
            Start(sim); Set(sim, "Coins", 100);
            Assert.IsTrue((bool)Call(sim, "TryHire", Role("Cocacolero")));
            Call(sim, "TryUpgradeSpeed"); Call(sim, "TryUpgradeSpeed");
            Assert.AreEqual(20, Get(sim, "HireCost")); Assert.AreEqual(50, Get(sim, "CocacoleroHireCost")); Assert.AreEqual(25, Get(sim, "SpeedCost"));
            Assert.AreEqual(55, Get(sim, "Coins")); Assert.That((float)Get(sim, "WorkRate"), Is.EqualTo(1.2f).Within(.0001f));
        }

        [Test]
        public void FlorestaAutomaticOrdersCoverOneThroughFourIncludingFirstArrival()
        {
            object sim = Make(); Start(sim);
            var ids = new System.Collections.Generic.HashSet<int>();
            var quantities = new System.Collections.Generic.HashSet<int>();
            for (int i = 0; i < 100; i++)
            {
                Step(sim, .05f);
                foreach (object customer in Customers(sim))
                    if (ids.Add((int)Get(customer, "Id")))
                    {
                        int count = (int)Get(customer, "Remaining");
                        Assert.That(count, Is.InRange(1, 4)); Assert.AreEqual(0, Get(customer, "Product"));
                        quantities.Add(count);
                    }
            }
            Assert.GreaterOrEqual(ids.Count, 21);
            CollectionAssert.AreEquivalent(new[] { 1, 2, 3, 4 }, quantities);
        }

        [Test]
        public void FlorestaExplicitSpawnCannotCreateZeroOrMassOrders()
        {
            object sim = Make(); Start(sim);
            Spawn(sim, 0, 0); Spawn(sim, 0, 999);
            Assert.AreEqual(1, Get(Customers(sim)[0], "Remaining"));
            Assert.AreEqual(4, Get(Customers(sim)[1], "Remaining"));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        [TestCase(4)]
        public void CompletedFlorestaOrderEarnsExactAmountLeavesAndIsReplaced(int quantity)
        {
            object b = NewBalance(); Tune(b, "maxCustomers", 1);
            object sim = Make(balance: b); Start(sim); Spawn(sim, 0, quantity);
            object original = Customers(sim)[0]; object target = Get(original, "Target");
            for (int i = 0; i < 1000 && (int)Get(original, "Remaining") > 0; i++) Step(sim, .05f);
            Assert.AreEqual(0, Get(original, "Remaining")); Assert.AreEqual(0, Get(original, "Reserved"));
            Assert.AreEqual(quantity, Get(sim, "Delivered")); Assert.AreEqual(quantity * 5, Get(sim, "Coins"));
            for (int i = 0; i < 100 && Customers(sim).Contains(original); i++) Step(sim, .05f);
            Assert.AreEqual("Leaving", Get(original, "State").ToString()); Assert.IsFalse(Customers(sim).Contains(original));
            Step(sim, .05f); Assert.AreEqual(1, Customers(sim).Count);
            object replacement = Customers(sim)[0];
            Assert.Greater((int)Get(replacement, "Id"), (int)Get(original, "Id"));
            Assert.AreEqual(target, Get(replacement, "Target"));
            Assert.That((int)Get(replacement, "Remaining"), Is.InRange(1, 4));
            Assert.AreEqual("Playing", Get(sim, "Phase").ToString());
        }


        [Test]
        public void OneProductShowsOneRow()
        {
            object sim = Make(level: 0);
            object customer = SpawnOrder(sim, new[] { 0 }, new[] { 4 });
            Assert.AreEqual(1, Get(customer, "PendingOrderLineCount"));
            Assert.AreEqual(0, Get(Call(customer, "GetVisibleOrderLine", 0), "Product"));
            Assert.IsNull(Call(customer, "GetVisibleOrderLine", 1));
            Assert.AreEqual(0, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void TwoProductsShowTwoRows()
        {
            object sim = Make(level: 1);
            object customer = SpawnOrder(sim, new[] { 0, 4 }, new[] { 4, 2 });
            CollectionAssert.AreEqual(new[] { 0, 4 }, VisibleProducts(customer));
            Assert.AreEqual(0, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void ThreeProductsShowTwoRowsAndPlusOne()
        {
            object customer = SpawnOrder(Make(level: 4), new[] { 0, 1, 2 }, new[] { 4, 2, 1 });
            CollectionAssert.AreEqual(new[] { 0, 1 }, VisibleProducts(customer));
            Assert.AreEqual(1, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void FourProductOrdersKeepTwoRowsAndHideTwo()
        {
            object customer = SpawnOrder(Make(level: 4), new[] { 0, 1, 2, 3 }, new[] { 4, 2, 1, 3 });
            CollectionAssert.AreEqual(new[] { 0, 1 }, VisibleProducts(customer));
            Assert.AreEqual(2, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void FiveProductsShowTwoRowsAndPlusThree()
        {
            object customer = SpawnOrder(Make(level: 4), new[] { 0, 1, 2, 3, 4 }, new[] { 4, 2, 1, 3, 2 });
            CollectionAssert.AreEqual(new[] { 0, 1 }, VisibleProducts(customer));
            Assert.AreEqual(3, Get(customer, "HiddenOrderLineCount"));
            Assert.AreEqual(5, Get(customer, "OrderLineCount"), "The display window must not truncate the complete order.");
        }

        [Test]
        public void ZeroQuantityProductIsHidden()
        {
            object customer = SpawnOrder(Make(level: 4), new[] { 0, 1, 2 }, new[] { 4, 2, 1 });
            Set(Call(customer, "GetOrderLine", 0), "Remaining", 0);
            Assert.AreEqual(2, Get(customer, "PendingOrderLineCount"));
            CollectionAssert.AreEqual(new[] { 1, 2 }, VisibleProducts(customer));
            Assert.AreEqual(0, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void CompletedVisibleProductRevealsNextHiddenProduct()
        {
            object customer = SpawnOrder(Make(level: 4), new[] { 0, 1, 2, 3 }, new[] { 4, 2, 1, 3 });
            Set(Call(customer, "GetOrderLine", 0), "Remaining", 0);
            CollectionAssert.AreEqual(new[] { 1, 2 }, VisibleProducts(customer));
            Assert.AreEqual(1, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void PlusMoreCountUpdatesCorrectly()
        {
            object customer = SpawnOrder(Make(level: 4), new[] { 0, 1, 2, 3, 4 }, new[] { 4, 2, 1, 3, 2 });
            Assert.AreEqual(3, Get(customer, "HiddenOrderLineCount"));
            Set(Call(customer, "GetOrderLine", 0), "Remaining", 0);
            Assert.AreEqual(2, Get(customer, "HiddenOrderLineCount"));
            Set(Call(customer, "GetOrderLine", 1), "Remaining", 0);
            Assert.AreEqual(1, Get(customer, "HiddenOrderLineCount"));
            Set(Call(customer, "GetOrderLine", 2), "Remaining", 0);
            Assert.AreEqual(0, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void ProductOrderIsPreserved()
        {
            object customer = SpawnOrder(Make(level: 4), new[] { 0, 1, 2, 3, 4 }, new[] { 4, 2, 1, 3, 2 });
            Set(Call(customer, "GetOrderLine", 1), "Remaining", 0);
            CollectionAssert.AreEqual(new[] { 0, 2, 3, 4 }, PendingProducts(customer));
            CollectionAssert.AreEqual(new[] { 0, 2 }, VisibleProducts(customer));
            Assert.AreEqual(2, Get(customer, "HiddenOrderLineCount"));
        }

        [Test]
        public void SameLogicWorksAcrossDifferentLevels()
        {
            object floresta = SpawnOrder(Make(level: 0), new[] { 0 }, new[] { 2 });
            object chicago = SpawnOrder(Make(level: 1), new[] { 4, 0 }, new[] { 1, 3 });
            object laterClub = SpawnOrder(Make(level: 4), new[] { 0, 1, 2, 3, 4 }, new[] { 1, 2, 3, 4, 5 });
            Assert.AreEqual(1, Get(floresta, "PendingOrderLineCount"));
            CollectionAssert.AreEqual(new[] { 4, 0 }, VisibleProducts(chicago));
            CollectionAssert.AreEqual(new[] { 0, 1 }, VisibleProducts(laterClub));
            Assert.AreEqual(3, Get(laterClub, "HiddenOrderLineCount"));
        }

        [Test]
        public void FiveProductOrderKeepsFoodPriorityWhileSpecialistsWorkConcurrentlyAndLeavesNormally()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 1); Tune(balance, "workerSpeed", 100000f);
            Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(staff: 3, level: 4, balance: balance); Start(sim);
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", new[] { 0, 1, 2, 3, 4 }, new[] { 1, 1, 1, 1, 1 }));
            object customer = Customers(sim)[0];
            for (int i = 0; i < 1500 && (int)Get(sim, "Delivered") < 5; i++)
            {
                Step(sim, .05f);
                // Each griller retains catalog order within its own part; Coca progresses independently.
                foreach (int[] orderedLines in new[] { new[] { 0, 1 }, new[] { 2, 3 } })
                    if ((int)Get(Call(customer, "GetOrderLine", orderedLines[0]), "Remaining") > 0)
                        Assert.AreEqual(1, Get(Call(customer, "GetOrderLine", orderedLines[1]), "Remaining"),
                            "A worker must complete its first assigned food line before the next one; other roles run in parallel.");
            }
            Assert.AreEqual(5, Get(sim, "Delivered"));
            Assert.AreEqual(37, Get(sim, "Coins"), "Actual handoffs for product IDs 0–4 earn $5+$5+$10+$12+$5.");
            Assert.AreEqual(37, Get(sim, "CoinsEarned"));
            for (int line = 0; line < 5; line++) Assert.AreEqual(0, Get(Call(customer, "GetOrderLine", line), "Remaining"));
            Assert.AreEqual(0, Get(customer, "Reserved"));
            for (int i = 0; i < 200 && Customers(sim).Contains(customer); i++) Step(sim, .05f);
            Assert.AreEqual("Leaving", Get(customer, "State").ToString());
            Assert.IsFalse(Customers(sim).Contains(customer), "A completed five-line order still exits through the normal queue flow.");
        }

        [Test]
        public void ExistingOneProductOrdersStillWork()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 1); Tune(balance, "workerSpeed", 100000f);
            Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(level: 0, balance: balance); Start(sim);
            Assert.IsTrue(Spawn(sim, 0, 1)); object customer = Customers(sim)[0];
            for (int i = 0; i < 100 && (int)Get(customer, "Remaining") > 0; i++) Step(sim, .05f);
            Assert.AreEqual(0, Get(customer, "Remaining"));
            Assert.AreEqual(1, Get(sim, "Delivered")); Assert.AreEqual(5, Get(sim, "Coins"));
            Assert.AreEqual(0, Get(customer, "Reserved"));
        }

        [Test]
        public void ChicagoWorkersStayAssignedUntilTheirSpecialtyPartIsComplete()
        {
            object balance = NewBalance();
            Tune(balance, "maxCustomers", 2); Tune(balance, "levelGoals", new[] { 200, 100, 65, 85, 110 });
            Tune(balance, "workerSpeed", 100000f); Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
            object sim = Make(staff: 2, level: 1, balance: balance); Start(sim);
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", new[] { 0, 4 }, new[] { 2, 1 }));
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", new[] { 0 }, new[] { 1 }));
            object first = Customers(sim)[0], second = Customers(sim)[1]; SetWaiting(first); SetWaiting(second);
            IList workers = (IList)Get(sim, "Workers");
            foreach (object worker in workers) HiddenCall(sim, "Assign", worker);
            Assert.AreEqual(Get(first, "Id"), Get(workers[0], "CustomerId"));
            Assert.AreEqual(Get(first, "Id"), Get(workers[1], "CustomerId"));
            Assert.AreEqual(0, Get(workers[0], "Product")); Assert.AreEqual(4, Get(workers[1], "Product"));
            for (int i = 0; i < 500 && (int)Get(sim, "Delivered") < 3; i++) Step(sim, .02f);
            Assert.AreEqual(3, Get(sim, "Delivered"));
            Assert.AreEqual(0, Get(Call(first, "GetOrderLine", 0), "Remaining"));
            Assert.AreEqual(0, Get(Call(first, "GetOrderLine", 1), "Remaining"));
            Assert.AreEqual(1, Get(second, "Remaining"), "Neither specialty worker may take the next customer before completing its current part.");
            Assert.AreEqual(15, Get(sim, "Coins")); Assert.AreEqual(0, Get(first, "Reserved"));
        }

        [Test]
        public void TwoParrillerosOrTwoCocacolerosNeverOwnTheSameCustomerPart()
        {
            object balance = NewBalance();
            object sim = Make(staff: 4, level: 1, balance: balance); Start(sim);
            IList workers = (IList)Get(sim, "Workers");
            StreetWorkerRoleForTest(workers[0], "Parrillero"); StreetWorkerRoleForTest(workers[1], "Parrillero");
            StreetWorkerRoleForTest(workers[2], "Cocacolero"); StreetWorkerRoleForTest(workers[3], "Cocacolero");
            object first = SpawnOrder(sim, new[] { 0, 4 }, new[] { 2, 2 });
            Assert.NotNull(SpawnOrder(sim, new[] { 0, 4 }, new[] { 2, 2 }));
            IList customers = Customers(sim); object second = customers[1];
            SetWaiting(first); SetWaiting(second);
            HiddenCall(sim, "Assign", workers[0]); HiddenCall(sim, "Assign", workers[1]);
            Assert.AreNotEqual(Get(workers[0], "CustomerId"), Get(workers[1], "CustomerId"));
            Assert.AreNotEqual(Get(workers[0], "Id"), Get(workers[1], "Id"));
            HiddenCall(sim, "CancelAssignment", workers[0]); HiddenCall(sim, "CancelAssignment", workers[1]);
            StreetWorkerRoleForTest(workers[0], "Cocacolero"); StreetWorkerRoleForTest(workers[1], "Cocacolero");
            HiddenCall(sim, "Assign", workers[0]); HiddenCall(sim, "Assign", workers[1]);
            Assert.AreNotEqual(Get(workers[0], "CustomerId"), Get(workers[1], "CustomerId"));
            Assert.AreEqual(Get(first, "Id"), Get(workers[0], "CustomerId"));
            Assert.AreEqual(Get(second, "Id"), Get(workers[1], "CustomerId"));
        }

        [Test]
        public void WorkerStaysIdleWithoutAnEligibleSpecialtyAndNeverServesRearRow()
        {
            object sim = Make(staff: 2, level: 1); Start(sim);
            IList workers = (IList)Get(sim, "Workers");
            object cocaOnly = SpawnOrder(sim, new[] { 4 }, new[] { 1 }); SetWaiting(cocaOnly);
            StreetWorkerRoleForTest(workers[0], "Parrillero"); HiddenCall(sim, "Assign", workers[0]);
            Assert.AreEqual("Idle", Get(workers[0], "State").ToString());
            Assert.AreEqual(0, Get(cocaOnly, "Reserved"));

            object crowded = Make(staff: 2, level: 1); Start(crowded);
            IList crowd = Customers(crowded);
            for (int i = 0; i < 7; i++)
            {
                Assert.IsTrue(Spawn(crowded, 4, 1)); SetWaiting(crowd[crowd.Count - 1]);
            }
            Assert.IsTrue(Spawn(crowded, 0, 1)); object rearChori = crowd[crowd.Count - 1]; SetWaiting(rearChori);
            IList crowdWorkers = (IList)Get(crowded, "Workers");
            HiddenCall(crowded, "Assign", crowdWorkers[0]);
            HiddenCall(crowded, "Assign", crowdWorkers[1]);
            Assert.AreNotEqual("Idle", Get(crowdWorkers[1], "State").ToString(), "Cocacolero serves the oldest eligible front-row client.");
            Assert.IsNull(Field(crowdWorkers[0], "Customer"), "Parrillero must not skip seven Coca fans to reach the chori fan in the back row.");
            Assert.AreEqual(0, Get(rearChori, "Reserved"));
        }

        [Test]
        public void SpecialtyAssignmentPersistsDuringLongWait()
        {
            object balance = NewBalance(); Tune(balance, "maxCustomers", 1);
            object sim = Make(level: 1, balance: balance); Start(sim);
            int openingCoins = (int)Get(sim, "Coins");
            object customer = SpawnOrder(sim, new[] { 0, 4 }, new[] { 2, 1 }); SetWaiting(customer);
            object worker = ((IList)Get(sim, "Workers"))[0]; HiddenCall(sim, "Assign", worker);
            object chori = Call(customer, "GetOrderLine", 0);
            int ownerId = (int)Get(chori, "OwnerWorkerId");
            Assert.Greater(ownerId, 0); Assert.AreEqual(1, Get(chori, "Reserved"));
            HiddenCall(sim, "AdvanceCustomers", 120f);
            Assert.AreEqual("Waiting", Get(customer, "State").ToString());
            Assert.AreEqual(ownerId, Get(chori, "OwnerWorkerId")); Assert.AreEqual(1, Get(chori, "Reserved"));
            Assert.AreEqual(0, Get(sim, "Delivered")); Assert.AreEqual(openingCoins, Get(sim, "Coins"));
            Assert.AreEqual(0, Get(sim, "CustomersLost"));
        }

        [Test]
        public void FerroAndIndependienteExposeCumulativeProductsInRequestedDisplayOrder()
        {
string[] names = (string[])simType.GetField("LevelNames", BindingFlags.Public | BindingFlags.Static).GetValue(null);
            Assert.AreEqual("Ferro Carril Oeste", names[3]);
            Assert.AreEqual("Independiente de Avellaneda", names[4]);
            object ferro = Make(level: 3), independiente = Make(level: 4);
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 4, 6 }, AvailableProducts(ferro));
            CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4, 6, 5 }, AvailableProducts(independiente));
            Assert.AreEqual(700, Get(ferro, "Goal")); Assert.AreEqual(195f, Get(ferro, "TimeRemaining"));
            Assert.AreEqual(880, Get(independiente, "Goal")); Assert.AreEqual(240f, Get(independiente, "TimeRemaining"));
        }

        [Test]
        public void FerroAcceptsBondiolaBeerAndMixedTicketsButKeepsVacioAndFernetLocked()
        {
            object ferro = Make(level: 3);
            Assert.IsTrue((bool)Call(ferro, "SpawnCustomerWithProducts", new[] { 0, 1, 2, 4, 6 }, new[] { 1, 2, 3, 1, 2 }));
            Assert.IsFalse((bool)Call(ferro, "SpawnCustomerWithProducts", new[] { 3 }, new[] { 1 }), "Vacío unlocks only in Independiente.");
            Assert.IsFalse((bool)Call(ferro, "SpawnCustomerWithProducts", new[] { 5 }, new[] { 1 }), "Fernet unlocks only in Independiente.");
        }

        [Test]
        public void IndependienteUnlocksVacioAndFernetAndStillLimitsEachOrderToFiveTypes()
        {
            object independiente = Make(level: 4);
            Assert.IsTrue((bool)Call(independiente, "SpawnCustomerWithProducts", new[] { 0, 2, 3, 6, 5 }, new[] { 2, 1, 3, 2, 1 }));
            Assert.IsFalse((bool)Call(independiente, "SpawnCustomerWithProducts", new[] { 0, 1, 2, 3, 4, 6 }, new[] { 1, 1, 1, 1, 1, 1 }));
            Assert.AreEqual(5, Get(Customers(independiente)[0], "OrderLineCount"));
        }

        [Test]
        public void IndependientePremiumTableStartsAndRefillsLikeNormalTable() => AssertPassiveTablesRestock(4);

        [Test]
        public void HuracanPremiumTableStartsAndRefillsLikeNormalTable() => AssertPassiveTablesRestock(11);

        private void AssertPassiveTablesRestock(int level)
        {
            object balance = NewBalance();
            object kitchenBalance = Get(balance, "kitchen");
            kitchenBalance.GetType().GetField("cookSeconds", BindingFlags.Instance | BindingFlags.Public).SetValue(kitchenBalance, .1f);
            object sim = Make(level: level, balance: balance);
            Start(sim);

            Assert.AreEqual(1, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(0, Get(sim, "ParrilleroPremiumCount"), "The fix must not add or hire a worker.");
            object kitchen = Get(sim, "Kitchen");
            Assert.IsFalse((bool)Get(sim, "UsesActiveCooks"));
            foreach (int product in new[] { 0, 1, 2, 3 })
                Assert.AreEqual(48, Call(kitchen, "TableCount", product), "Normal and Premium tables open full.");
            Type role = Type.GetType("HayChoriYPaty.StreetWorkerRole, Assembly-CSharp", true);
            Assert.IsNull(Call(kitchen, "TryTake", 3, Enum.Parse(role, "Parrillero"), 1),
                "The worker who stocks the Premium table does not take over Premium delivery.");

            simType.GetField("arrival", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(sim, 10000f);
            for (int frame = 0; frame < 40; frame++) Step(sim, .05f);

            foreach (int product in new[] { 0, 1, 2, 3 })
                Assert.AreEqual(48, Call(kitchen, "TableCount", product), "Each real table stays at its 48-serving capacity.");
        }

        [Test]
        public void FerroAndIndependienteMixedTicketsUseEveryRequiredSpecialtyAndComplete()
        {
            foreach (int level in new[] { 3, 4 })
            {
                object balance = NewBalance();
                Tune(balance, "maxCustomers", 1); Tune(balance, "workerSpeed", 100000f);
                Tune(balance, "customerSpeed", 100000f); Tune(balance, "pickupSeconds", .01f);
                int[] products = level == 3 ? new[] { 0, 1, 2, 4, 6 } : new[] { 0, 2, 3, 6, 5 };
                int[] quantities = { 1, 2, 1, 2, 1 };
                int expectedTotal = 7;
                int[] officialPrices = { 5, 5, 10, 12, 5, 12, 7 };
                int expectedRevenue = 0;
                for (int i = 0; i < products.Length; i++) expectedRevenue += officialPrices[products[i]] * quantities[i];
                int staff = level == 3 ? 3 : 4;
                object sim = Make(staff: staff, level: level, balance: balance); Start(sim);
                object customer = SpawnOrder(sim, products, quantities); SetWaiting(customer);
                IList workers = (IList)Get(sim, "Workers");
                var byRole = new Dictionary<string, object>();
                foreach (object worker in workers) byRole[Get(worker, "Role").ToString()] = worker;
                string[] neededRoles = level == 3
                    ? new[] { "Parrillero", "ParrilleroPremium", "Cocacolero" }
                    : new[] { "Parrillero", "ParrilleroPremium", "Cocacolero", "Fernetero" };
                foreach (string role in neededRoles)
                {
                    Assert.IsTrue(byRole.ContainsKey(role), role + " is available from this level's product catalog.");
                    HiddenCall(sim, "Assign", byRole[role]);
                    Assert.AreEqual(Get(customer, "Id"), Get(byRole[role], "CustomerId"), role + " claims its portion of the mixed ticket.");
                }
                for (int lineIndex = 0; lineIndex < products.Length; lineIndex++)
                {
                    string role = products[lineIndex] <= 1 ? "Parrillero" :
                        products[lineIndex] <= 3 ? "ParrilleroPremium" :
                        products[lineIndex] == 5 ? "Fernetero" : "Cocacolero";
                    Assert.AreEqual(Get(byRole[role], "Id"), Get(Call(customer, "GetOrderLine", lineIndex), "OwnerWorkerId"),
                        "Product " + products[lineIndex] + " must be owned by its only responsible role.");
                }
                for (int frame = 0; frame < 1800 && (int)Get(sim, "Delivered") < expectedTotal; frame++) Step(sim, .02f);
                Assert.AreEqual(expectedTotal, Get(sim, "Delivered"));
                Assert.AreEqual(expectedRevenue, Get(sim, "Coins"), "Each delivered unit earns its official product-ID price.");
                Assert.AreEqual(0, Get(customer, "PendingOrderLineCount")); Assert.AreEqual(0, Get(customer, "Reserved"));
                for (int i = 0; i < products.Length; i++)
                {
                    object line = Call(customer, "GetOrderLine", i);
                    Assert.AreEqual(products[i], Get(line, "Product")); Assert.AreEqual(0, Get(line, "Remaining"));
                    Assert.AreEqual(0, Get(line, "Reserved")); Assert.AreEqual(0, Get(line, "OwnerWorkerId"));
                }
                Step(sim, .35f);
                Assert.AreEqual("Leaving", Get(customer, "State").ToString(), "The customer leaves after every role's order lines finish.");
            }
        }

        [Test]
        public void FerroAndIndependienteSpecialistsKeepFIFOAndNeverShareTheirOwnRolePart()
        {
            foreach (int level in new[] { 3, 4 })
            {
                object balance = NewBalance(); Tune(balance, "maxCustomers", 2);
                object sim = Make(staff: 5, level: level, balance: balance); Start(sim);
                object first = SpawnOrder(sim, new[] { 0, 4 }, new[] { 2, 1 });
                int[] secondProducts = level == 3 ? new[] { 2, 6 } : new[] { 2, 5, 6 };
                var secondQuantities = new int[secondProducts.Length];
                for (int quantityIndex = 0; quantityIndex < secondQuantities.Length; quantityIndex++) secondQuantities[quantityIndex] = 1;
                Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", secondProducts, secondQuantities));
                object second = Customers(sim)[1]; SetWaiting(first); SetWaiting(second);
                IList workers = (IList)Get(sim, "Workers");
                StreetWorkerRoleForTest(workers[0], "Parrillero");
                StreetWorkerRoleForTest(workers[1], "Cocacolero");
                StreetWorkerRoleForTest(workers[2], "Cocacolero");
                StreetWorkerRoleForTest(workers[3], "ParrilleroPremium");
                StreetWorkerRoleForTest(workers[4], level == 3 ? "Parrillero" : "Fernetero");
                for (int i = 0; i < workers.Count; i++) HiddenCall(sim, "Assign", workers[i]);
                Assert.AreEqual(Get(first, "Id"), Get(workers[0], "CustomerId"));
                Assert.AreEqual(Get(first, "Id"), Get(workers[1], "CustomerId"), "The first Cocacolero owns the oldest Coca line.");
                Assert.AreEqual(Get(second, "Id"), Get(workers[2], "CustomerId"), "A second Cocacolero skips the owned first ticket and handles the next Coca line.");
                Assert.AreEqual(Get(second, "Id"), Get(workers[3], "CustomerId"));
                if (level == 3) Assert.AreEqual("Idle", Get(workers[4], "State").ToString());
                else Assert.AreEqual(Get(second, "Id"), Get(workers[4], "CustomerId"));
                Assert.AreNotEqual(Get(workers[1], "CustomerId"), Get(workers[2], "CustomerId"));
            }
        }

        [Test]
        public void FerroAndIndependienteRandomOrdersUseOnlyUnlockedProductsAndOneToFiveTypes()
        {
            foreach (int level in new[] { 3, 4 })
            {
                int[] expected = level == 3 ? new[] { 0, 1, 2, 4, 6 } : new[] { 0, 1, 2, 3, 4, 6, 5 };
                for (int seed = 0; seed < 50; seed++)
                {
                    object balance = NewBalance(); Tune(balance, "maxCustomers", 1); Tune(balance, "randomSeed", seed);
                    object sim = Make(level: level, balance: balance); Start(sim); Step(sim, .05f);
                    object customer = Customers(sim)[0];
                    int count = (int)Get(customer, "OrderLineCount"); Assert.That(count, Is.InRange(1, 5));
                    var seen = new System.Collections.Generic.HashSet<int>();
                    for (int lineIndex = 0; lineIndex < count; lineIndex++)
                    {
                        object line = Call(customer, "GetOrderLine", lineIndex);
                        int product = (int)Get(line, "Product");
                        CollectionAssert.Contains(expected, product); Assert.IsTrue(seen.Add(product), "No automatic order repeats a product type.");
                        Assert.That((int)Get(line, "Remaining"), Is.InRange(1, 4));
                    }
                }
            }
        }

        [Test]
        public void FourZoneKitchenStationsAreAlignedAndPickupsStayBesideTheirVisibleAssets()
        {
            MethodInfo station = simType.GetMethod("StationPositionForLevel", BindingFlags.Static | BindingFlags.Public);
            for (int level = 0; level < 5; level++)
            for (int product = 0; product < 4; product++)
                Assert.AreEqual(new Vector2(235, 575), station.Invoke(null, new object[] { product, level, 7 }));
            Assert.AreEqual(new Vector2(435, 565), station.Invoke(null, new object[] { 4, 3, 5 }));
            Assert.AreEqual(new Vector2(395, 565), station.Invoke(null, new object[] { 6, 3, 5 }));
            Assert.AreEqual(new Vector2(155, 500), station.Invoke(null, new object[] { 5, 4, 7 }));
        }

        private int[] AvailableProducts(object sim)
        {
            int count = (int)Get(sim, "ProductCount"); var ids = new int[count];
            for (int i = 0; i < count; i++) ids[i] = (int)Call(sim, "GetAvailableProduct", i);
            return ids;
        }

        private void SetWaiting(object customer) { Set(customer, "Position", Get(customer, "Target")); State(customer, "Waiting"); }
        private void StreetWorkerRoleForTest(object worker, string role) { Set(worker, "Role", System.Enum.Parse(Get(worker, "Role").GetType(), role)); }

        private object SpawnOrder(object sim, int[] products, int[] quantities)
        {
            Assert.IsTrue((bool)Call(sim, "SpawnCustomerWithProducts", products, quantities));
            return Customers(sim)[0];
        }
        private static int[] VisibleProducts(object customer)
        {
            var products = new System.Collections.Generic.List<int>();
            for (int i = 0; i < 2; i++)
            {
                object line = Call(customer, "GetVisibleOrderLine", i);
                if (line != null) products.Add((int)Get(line, "Product"));
            }
            return products.ToArray();
        }
        private static int[] PendingProducts(object customer)
        {
            var products = new System.Collections.Generic.List<int>();
            int count = (int)Get(customer, "PendingOrderLineCount");
            for (int i = 0; i < count; i++) products.Add((int)Get(Call(customer, "GetPendingOrderLine", i), "Product"));
            return products.ToArray();
        }

        private static readonly BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        private static void Set(object obj, string property, object value) { obj.GetType().GetProperty(property, Instance).SetValue(obj, value, null); }
        private static object Field(object obj, string name) { return obj.GetType().GetField(name, Hidden).GetValue(obj); }
        private static void SetField(object obj, string name, object value) { obj.GetType().GetField(name, Hidden).SetValue(obj, value); }
        private static object HiddenCall(object obj, string method, params object[] args) { return obj.GetType().GetMethod(method, Hidden).Invoke(obj, args); }
        private static void State(object obj, string state) { Set(obj, "State", Enum.Parse(obj.GetType().GetProperty("State").PropertyType, state)); }
        private object FullSettledQueue(int coins = 0)
        {
            object sim = Make(); Start(sim); Set(sim, "Coins", coins);
            for (int i = 0; i < 21; i++) Assert.IsTrue(Spawn(sim, 0, 4));
            Assert.IsFalse(Spawn(sim, 0, 4), "A settled three-row queue cannot admit a hidden fourth row.");
            foreach (object c in Customers(sim)) { Set(c, "Position", Get(c, "Target")); State(c, "Waiting"); }
            return sim;
        }

        [Test]
        public void RestartResetsFirstLevelTeamSpeedAndCoins()
        {
            object sim = Make(); Start(sim); Set(sim, "Coins", 1000);
            for (int i = 0; i < 2; i++) { Call(sim, "TryHire"); Call(sim, "TryUpgradeSpeed"); }
            Assert.AreEqual(3, Get(sim, "StaffCount")); Assert.AreEqual(2, Get(sim, "SpeedLevel"));
            Restart(sim);
            Assert.AreEqual(1, Get(sim, "StaffCount")); Assert.AreEqual(0, Get(sim, "SpeedLevel"));
            Assert.AreEqual(1f, Get(sim, "WorkRate")); Assert.AreEqual(0, Get(sim, "Coins"));
        }

        [Test]
        public void ServedFrontAdvancesExistingLaneAndAdmitsNewcomerOnlyAtTail()
        {
            object sim = FullSettledQueue(); IList queue = Customers(sim);
            object front = queue[0], second = queue[7], third = queue[14];
            Vector2 secondFrom = (Vector2)Get(second, "Position"), thirdFrom = (Vector2)Get(third, "Position");
            int secondId = (int)Get(second, "Id"), thirdId = (int)Get(third, "Id");
            Set(front, "Remaining", 0); State(front, "Receiving"); SetField(front, "ReceiveRemaining", 0f);
            HiddenCall(sim, "AdvanceCustomers", .01f);
            Assert.AreEqual("Leaving", Get(front, "State").ToString()); Assert.AreEqual(-1, Field(front, "Slot"));
            Assert.AreEqual(0, Field(second, "Slot")); Assert.AreEqual(7, Field(third, "Slot"));
            Assert.AreEqual("Advancing", Get(second, "State").ToString()); Assert.AreEqual("Advancing", Get(third, "State").ToString());
            Assert.AreEqual(secondFrom, Get(second, "Position")); Assert.AreEqual(thirdFrom, Get(third, "Position"));
            Assert.AreEqual(secondId, Get(second, "Id")); Assert.AreEqual(thirdId, Get(third, "Id"));
            Assert.AreEqual(4, Get(second, "Remaining")); Assert.AreEqual(4, Get(third, "Remaining"));
            Assert.IsFalse(Spawn(sim, 0, 1), "Leaver counts toward capacity until offscreen");
            HiddenCall(sim, "RemoveCustomer", front); Assert.IsTrue(Spawn(sim, 0, 1));
            object newcomer = queue[queue.Count - 1]; Assert.AreEqual(14, Field(newcomer, "Slot"));
            Assert.Greater((int)Get(newcomer, "Id"), thirdId);
            HiddenCall(sim, "AdvanceCustomers", .05f);
            Assert.Greater(((Vector2)Get(second, "Position")).y, secondFrom.y);
            Assert.Less(((Vector2)Get(second, "Position")).y, ((Vector2)Get(second, "Target")).y);
            Assert.AreEqual(0, Get(sim, "Delivered")); Assert.AreEqual(0, Get(sim, "Coins"));
        }

        [Test]
        public void WorkersReserveOnlySettledFrontCustomersNeverMovingOrRearFans()
        {
            object sim = FullSettledQueue(10000);
            for (int i = 0; i < 4; i++) Assert.IsTrue((bool)Call(sim, "TryHire"));
            object moving = Customers(sim)[0]; State(moving, "Advancing"); Set(moving, "Position", new Vector2(58, 280));
            foreach (object worker in (IList)Get(sim, "Workers"))
            {
                HiddenCall(sim, "Assign", worker); object c = Field(worker, "Customer");
                Assert.NotNull(c); Assert.That((int)Field(c, "Slot"), Is.InRange(1, 6));
                Assert.AreEqual(Get(c, "Target"), Get(c, "Position")); Assert.AreEqual("Waiting", Get(c, "State").ToString());
            }
            Assert.AreEqual(0, Get(moving, "Reserved"));
            foreach (object c in Customers(sim)) if ((int)Field(c, "Slot") >= 7) Assert.AreEqual(0, Get(c, "Reserved"));
        }

        [Test]
        public void ConcurrentHandoffsStopAtExactTwoHundredthSaleInSameSlice()
        {
            object sim = FullSettledQueue(10000);
            for (int i = 0; i < 4; i++) Assert.IsTrue((bool)Call(sim, "TryHire"));
            object kitchen = Get(sim, "Kitchen");
            foreach (object worker in (IList)Get(sim, "Workers"))
            {
                HiddenCall(sim, "Assign", worker);
                int product = (int)Get(worker, "Product"), workerId = (int)Get(worker, "Id");
                object physicalItem = Call(kitchen, "TryTake", product, Get(worker, "Role"), workerId);
                Assert.NotNull(physicalItem, "Every synthetic handoff must own a distinct real cooked unit.");
                PropertyInfo carried = worker.GetType().GetProperty("CarriedItemId", BindingFlags.Instance | BindingFlags.Public);
                carried.GetSetMethod(true).Invoke(worker, new[] { Get(physicalItem, "Id") });
                State(worker, "Handoff"); SetField(worker, "Delay", 0f);
            }
            Set(sim, "Delivered", 199); SetProductDelivered(sim, 0, 199); int coins = (int)Get(sim, "Coins");
            int remainingBefore = 0; foreach (object c in Customers(sim)) remainingBefore += (int)Get(c, "Remaining");
            Step(sim, .05f);
            Assert.AreEqual(200, Get(sim, "Delivered")); Assert.AreEqual(coins + 5, Get(sim, "Coins"));
            Assert.AreEqual("Won", Get(sim, "Phase").ToString());
            int remaining = 0; foreach (object c in Customers(sim)) remaining += (int)Get(c, "Remaining");
            Assert.AreEqual(remainingBefore - 1, remaining, "Exactly one of five queued handoffs should commit");
        }

        [Test]
        public void ConcurrentQueueMaintainsUniqueSlotsAndExactReservationsAndIncome()
        {
            object sim = Make(); Start(sim); Set(sim, "Coins", 10000);
            for (int i = 0; i < 4; i++) Assert.IsTrue((bool)Call(sim, "TryHire"));
            int opening = (int)Get(sim, "Coins");
            for (int i = 0; i < 1800; i++)
            {
                Step(sim, .05f); var slots = new System.Collections.Generic.HashSet<int>();
                foreach (object c in Customers(sim))
                {
                    int slot = (int)Field(c, "Slot"); if (slot >= 0) Assert.IsTrue(slots.Add(slot));
                    Assert.That((int)Get(c, "Reserved"), Is.InRange(0, (int)Get(c, "Remaining")));
                    if (slot >= 7 || Get(c, "State").ToString() == "Advancing") Assert.AreEqual(0, Get(c, "Reserved"));
                }
                Assert.AreEqual(opening + (int)Get(sim, "Delivered") * 5, Get(sim, "Coins"));
            }
            Assert.Greater((int)Get(sim, "Delivered"), 0);
        }

        [Test]
        public void RecommendedLevelDurationsMatchCampaignByStableId()
        {
            object balance = NewBalance();
            float[] durations = (float[])balanceType.GetField("levelDurations", Instance).GetValue(balance);
            CollectionAssert.AreEqual(new[] {110f,135f,170f,195f,240f,260f,295f,340f,315f,380f,315f,210f,180f,0f,0f}, durations);
            Assert.AreEqual(110f, Get(Make(level: 0, balance: balance), "TimeRemaining"));
            Assert.AreEqual(135f, Get(Make(level: 1, balance: balance), "TimeRemaining"));
            Assert.AreEqual(170f, Get(Make(level: 2, balance: balance), "TimeRemaining"));
            Assert.AreEqual(195f, Get(Make(level: 3, balance: balance), "TimeRemaining"));
            Assert.AreEqual(210f, Get(Make(level: 11, balance: balance), "TimeRemaining"));
            Assert.AreEqual(180f, Get(Make(level: 12, balance: balance), "TimeRemaining"));
        }

        [TestCase("OnBeforeSerialize")]
        [TestCase("OnAfterDeserialize")]
        public void ArgentinosLegacySceneBalanceIsRepairedWithoutChangingOtherRows(string callback)
        {
            object balance = NewBalance();
            Array rows = (Array)balanceType.GetField("levelBalances", Instance).GetValue(balance);
            object argentino = rows.GetValue(12), redondos = rows.GetValue(10);
            int[] costs = (int[])argentino.GetType().GetField("hireBaseCostsByRole", Instance).GetValue(argentino);
            int[] neighbor = (int[])redondos.GetType().GetField("hireBaseCostsByRole", Instance).GetValue(redondos);
            int[] neighborBefore = (int[])neighbor.Clone();
            costs[0] = costs[1] = 70; // legacy data read from Android level0, not the modern constructor defaults
            int[] goals = (int[])argentino.GetType().GetField("goalsByProductId", Instance).GetValue(argentino);
            goals[1] = 130; goals[4] = 150; goals[6] = 150;
            float[] durations = (float[])balanceType.GetField("levelDurations", Instance).GetValue(balance);
            durations[12] = 195f;
            float neighborDuration = durations[10];

            Call(balance, callback);
            Call(balance, callback); // reimport/build can serialize the scene more than once
            CollectionAssert.AreEqual(new[] {50, 50, 90, 80, 80}, costs);
            CollectionAssert.AreEqual(neighborBefore, neighbor);
            Assert.AreEqual(neighborDuration, durations[10]);
            CollectionAssert.AreEqual(new[] {190, 140, 0, 0, 160, 0, 155}, goals);
            Assert.AreEqual(180f, durations[12]);
            object sim = Make(level: 12, balance: balance);
            Start(sim);
            Assert.AreEqual(50, Get(sim, "ParrilleroHireCost"));
            Assert.AreEqual(50, Get(sim, "CocacoleroHireCost"));
            Assert.AreEqual(15, Get(sim, "SpeedCost"));
            Assert.AreEqual(10, Get(sim, "Coins"));

            costs[0] = 65;
            goals[1] = 151;
            durations[12] = 250f;
            Call(balance, callback);
            CollectionAssert.AreEqual(new[] {65, 50, 90, 80, 80}, costs, "Non-legacy balance fixtures remain intact.");
            Assert.AreEqual(151, goals[1]);
            Assert.AreEqual(250f, durations[12]);
        }

        // 2026-12-15 (a pedido): in every level, Argentinos included, cooking gets +6 % per upgrade; walking, grabbing and
        // handing over get +10 % for every role, cooks included.
        [TestCase(12, 1.54f)]
        [TestCase(2, 1.54f)]
        public void SpeedUpgradesGiveCookingSixPercentAndEveryMovementTenInEveryLevel(int level, float expectedParrilleroMax)
        {
            object sim = Make(level: level);
            Start(sim);
            Set(sim, "Coins", 1000000);
            const BindingFlags privateInstance = BindingFlags.NonPublic | BindingFlags.Instance;
            MethodInfo workRate = simType.GetMethod("WorkRateFor", privateInstance);
            MethodInfo movementRate = simType.GetMethod("MovementRateFor", privateInstance);
            object parrillero = Role("Parrillero"), cocacolero = Role("Cocacolero");
            for (int i = 0; i <= 9; i++)
            {
                float parrilleroRate = 1f + i * (expectedParrilleroMax - 1f) / 9f;
                float cocacoleroRate = 1f + i * .10f;
                Assert.That((float)Get(sim, "CookWorkRate"), Is.EqualTo(parrilleroRate).Within(.0001));
                Assert.That((float)Get(sim, "WorkRate"), Is.EqualTo(cocacoleroRate).Within(.0001));
                foreach (MethodInfo rate in new[] { workRate, movementRate })
                {
                    Assert.That((float)rate.Invoke(sim, new[] { parrillero }), Is.EqualTo(cocacoleroRate).Within(.0001));
                    Assert.That((float)rate.Invoke(sim, new[] { cocacolero }), Is.EqualTo(cocacoleroRate).Within(.0001));
                }
                if (i < 9) Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
            }
            Assert.IsFalse((bool)Call(sim, "TryUpgradeSpeed"));
        }

        [Test]
        public void NewLevelsHaveStableNamesCatalogGoalsDurationAndDemand()
        {
            string[] expectedNames = { "Racing Club / Avellaneda", "San Lorenzo / Boedo", "River Plate / Núñez", "Boca Juniors / La Boca", "Argentinos Juniors / La Paternal" };
            // Camioneros (9) and Los Redondos (10) are Tower Defense levels and have no traditional goal/duration.
            int[] expectedGoals = { 850, 1145, 1050, 1150, 645 };
            float[] expectedDurations = { 260f, 295f, 340f, 315f, 180f };
            float[] expectedDemand = { 1.65f, 1.815f, 1.9965f, 2.19615f, 2.6573415f };
            int[] levelIds = { 5, 6, 7, 8, 12 };
            string[] names = (string[])simType.GetField("LevelNames", BindingFlags.Public | BindingFlags.Static).GetValue(null);
            object balance = NewBalance();
            float[] demand = (float[])balanceType.GetField("levelDemandMultipliers", Instance).GetValue(balance);
            for (int i = 0; i < expectedNames.Length; i++)
            {
                int level = levelIds[i]; object sim = Make(level: level, balance: balance);
                Assert.AreEqual(expectedNames[i], names[level]); Assert.AreEqual(expectedGoals[i], Get(sim, "Goal"));
                Assert.AreEqual(expectedDurations[i], Get(sim, "TimeRemaining"));
                // Argentinos (2026-12-09, a pedido) sells Chori, Paty, Coca and Cerveza (no Bondiola, Vacío or Fernet).
                Assert.AreEqual(level == 12 ? 4 : 7, Get(sim, "ProductCount"));
                CollectionAssert.AreEqual(level == 12 ? new[] { 0, 1, 4, 6 } : new[] { 0, 1, 2, 3, 4, 6, 5 }, AvailableProducts(sim));
                Assert.AreEqual(expectedDemand[i], demand[level], 0.00001f);
                if (level == 12)
                {
                    var quotas = new int[7];
                    for (int product = 0; product < quotas.Length; product++)
                        quotas[product] = (int)Call(sim, "GetProductGoal", product);
                    CollectionAssert.AreEqual(new[] { 190, 140, 0, 0, 160, 0, 155 }, quotas);
                    Assert.AreEqual(15, Get(sim, "SpeedCost"), "Argentinos uses speed factor x3.00 (2026-12-09): first upgrade 5 x 3 = 15.");
                    Start(sim);
                    Assert.AreEqual(10, Get(sim, "Coins"), "Argentinos opens with $10 (2026-12-10, a pedido).");
                    Assert.AreEqual(1, Get(sim, "ParrilleroCount")); Assert.AreEqual(1, Get(sim, "CocacoleroCount"),
                        "Argentinos opens with one free Cocacolero (2026-12-10, a pedido).");
                    Set(sim, "Coins", 1000000);
                    for (int paid = 1; paid <= 3; paid++)
                    {
                        Assert.AreEqual(ExpectedHireCost(50, paid), Get(sim, "ParrilleroHireCost"), "Parrillero paid hire " + paid + " (first $50).");
                        Assert.AreEqual(ExpectedHireCost(50, paid), Get(sim, "CocacoleroHireCost"), "Cocacolero paid hire " + paid + " (first $50).");
                        Assert.IsTrue((bool)Call(sim, "TryHire", Role("Parrillero"))); Assert.IsTrue((bool)Call(sim, "TryHire", Role("Cocacolero")));
                    }
                }
            }
        }

        [TestCase(5, 850)] [TestCase(6, 1145)] [TestCase(7, 1050)]
        [TestCase(8, 1150)]
        public void LegacyFiveEntryBalanceFallsBackSafelyForNewLevels(int level, int goal)
        {
            object balance = NewBalance();
            Tune(balance, "levelGoals", new[] { 200, 200, 65, 85, 110 });
            Tune(balance, "levelDurations", new[] { 120f, 180f, 240f, 270f, 300f });
            Tune(balance, "levelDemandMultipliers", new[] { 1f, 1.1f, 1.2f, 1.35f, 1.5f });
            Tune(balance, "levelProductIds", new[] { "0", "0,4", "0,1,4", "0,1,2,4,6", "0,1,2,3,4,6,5" });
            object sim = Make(level: level, balance: balance);
            Assert.AreEqual(goal, Get(sim, "Goal"));
            Assert.AreEqual(level == 5 ? 260f : level == 6 ? 295f : level == 7 ? 340f : level == 8 ? 315f : level == 9 ? 380f : level == 10 ? 315f : 300f, Get(sim, "TimeRemaining"));
            Assert.AreEqual(7, Get(sim, "ProductCount"));
            Start(sim); Assert.DoesNotThrow(() => Step(sim, 1f));
        }

        [TestCase(5)] [TestCase(6)] [TestCase(7)] [TestCase(8)]
        public void NewLevelCanWinWithActualGoalAndEarnedUpgradeIncome(int level)
        {
object sim = Make(level: level);
            int totalGoal = 0; foreach (int product in AvailableProducts(sim)) totalGoal += (int)Call(sim, "GetProductGoal", product);
            Assert.AreEqual(Get(sim, "Goal"), totalGoal);
            foreach (int product in AvailableProducts(sim))
            {
                Assert.Greater((int)Call(sim, "GetProductGoal", product), 0);
                Assert.AreEqual(0, Call(sim, "GetProductDelivered", product));
            }
            Assert.IsFalse((bool)Get(sim, "GoalReached"), "No fresh level can begin with quotas already complete.");
        }


        [Test]
        public void OfficialPerProductGoalsAndDurationsMatchAllElevenLevels()
        {
            int[][] goals = {
                new[] {200,0,0,0,0,0,0}, new[] {200,0,0,0,200,0,0}, new[] {180,120,0,0,150,0,0},
                new[] {185,150,90,0,155,0,120}, new[] {190,150,105,100,160,75,100},
                new[] {210,145,80,75,175,75,90}, new[] {230,210,120,130,205,110,140},
                new[] {250,180,110,95,210,90,115}, new[] {275,195,120,110,225,100,125},
                new[] {310,220,135,125,255,110,145}, new[] {345,245,150,140,285,120,165} };
            float[] durations = {110f,135f,170f,195f,240f,260f,295f,340f,315f,380f,315f};
            int[] openingCoins = {0,10,0,0,20,250,250,800,800,500,500};
            for (int level = 0; level < 11; level++)
            {
                object balance = NewBalance(); object sim = Make(level: level, balance: balance); int total = 0;
                if (level == 9 || level == 10)
                {
                    // Tower Defense levels: no traditional duration/goals; only the serialized opening balance remains.
                    Assert.AreEqual(openingCoins[level], Call(balance, "GetStartingCoins", level), "Opening balance for level " + (level + 1));
                    continue;
                }
                Assert.AreEqual(durations[level], Get(sim, "TimeRemaining"), "Level " + (level + 1));
                Assert.AreEqual(openingCoins[level], Call(balance, "GetStartingCoins", level), "Opening balance for level " + (level + 1));
                for (int product = 0; product < 7; product++)
                {
                    Assert.AreEqual(goals[level][product], Call(sim, "GetProductGoal", product), "Level " + (level + 1) + ", ID " + product);
                    total += goals[level][product];
                }
                Assert.AreEqual(total, Get(sim, "Goal"), "Aggregate remains informational only");
            }
        }

        [TestCase(7, 0, 60)]
        [TestCase(8, 1, 65)]
        public void RiverAndBocaStartAndRestartWithUConfigurationAndBocaMozo(int level, int expectedMozoCount, int firstPaidMozoCost)
        {
            object balance = NewBalance();
            object sim = Make(level: level, balance: balance);
            Start(sim);

            Assert.AreEqual(800, Get(sim, "Coins"));
            Assert.AreEqual(level == 8 ? 315f : 340f, Get(sim, "TimeRemaining"));
            Assert.AreEqual(1, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(0, Get(sim, "CocacoleroCount"));
            Assert.AreEqual(0, Get(sim, "ParrilleroPremiumCount"));
            Assert.AreEqual(0, Get(sim, "FerneteroCount"));
            Assert.AreEqual(expectedMozoCount, Get(sim, "MozoCount"));
            Assert.AreEqual(firstPaidMozoCost, Get(sim, "MozoHireCost"), "Free Boca staffing must not consume the first paid Mozo tier.");
            if (level == 8)
            {
                object mozo = Enum.Parse(Type.GetType("HayChoriYPaty.StreetWorkerRole, Assembly-CSharp", true), "Mozo");
                Assert.IsTrue((bool)Call(sim, "TryHire", mozo));
                Assert.AreEqual(2, Get(sim, "MozoCount"));
                Assert.AreEqual(165, Get(sim, "MozoHireCost"), "The next Boca Mozo keeps the role-local ×2.5 tier.");
            }
            Assert.AreEqual(0, Get(sim, "SpeedLevel"));
            Assert.AreEqual(1f, Get(sim, "WorkRate"));
            Assert.AreEqual(0, Get(sim, "CoinsEarned"));

            Set(sim, "Coins", 2000);
            Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed"));
            Assert.AreEqual(1, Get(sim, "SpeedLevel"));
            Restart(sim);

            Assert.AreEqual(800, Get(sim, "Coins"));
            Assert.AreEqual(level == 8 ? 315f : 340f, Get(sim, "TimeRemaining"));
            Assert.AreEqual(1 + expectedMozoCount, Get(sim, "StaffCount"));
            Assert.AreEqual(1, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(expectedMozoCount, Get(sim, "MozoCount"), "Retry restores only Boca's free Mozo and discards paid hires.");
            Assert.AreEqual(firstPaidMozoCost, Get(sim, "MozoHireCost"));
            Assert.AreEqual(0, Get(sim, "SpeedLevel"));
            Assert.AreEqual(1f, Get(sim, "WorkRate"));

            object levelSelection = Make(level: 7, balance: balance);
            Assert.IsTrue((bool)Call(levelSelection, "SelectLevel", 8));
            Assert.AreEqual(2, Get(levelSelection, "StaffCount"));
            Assert.AreEqual(1, Get(levelSelection, "MozoCount"), "Selecting Boca installs its free starter exactly once.");
            Assert.AreEqual(65, Get(levelSelection, "MozoHireCost"));
            Assert.IsTrue((bool)Call(levelSelection, "SelectLevel", 7));
            Assert.AreEqual(1, Get(levelSelection, "StaffCount"));
            Assert.AreEqual(0, Get(levelSelection, "MozoCount"), "River remains unchanged after changing back from Boca.");
        }

        [Test]
        public void MainSceneUsesSanLorenzoConfigurationJAndMatchingMarketMinimumStock()
        {
            var previous = SceneManager.GetActiveScene();
            var scene = SceneManager.GetSceneByPath("Assets/Scenes/Main.unity");
            bool opened = !scene.IsValid() || !scene.isLoaded;
            try
            {
                if (opened) scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Additive);
                Type gameType = Type.GetType("HayChoriYPaty.StreetGame, Assembly-CSharp", true);
                Component game = null;
                foreach (var root in scene.GetRootGameObjects())
                    foreach (Component candidate in root.GetComponentsInChildren(gameType, true))
                    {
                        Assert.IsNull(game, "Main must contain only one StreetGame.");
                        game = candidate;
                    }
                Assert.IsNotNull(game);
                object balance = gameType.GetProperty("Balance", BindingFlags.Instance | BindingFlags.Public).GetValue(game, null);
                Assert.AreEqual(21, balanceType.GetField("maxCustomers", Instance).GetValue(balance),
                    "Serialized Main must use the shared three-row capacity.");
                int[][] expectedGoals = {
                    new[] {200,0,0,0,0,0,0}, new[] {200,0,0,0,200,0,0}, new[] {180,120,0,0,150,0,0},
                    new[] {185,150,90,0,155,0,120}, new[] {190,150,105,100,160,75,100},
                    new[] {210,145,80,75,175,75,90}, new[] {230,210,120,130,205,110,140},
                    new[] {250,180,110,95,210,90,115}, new[] {275,195,120,110,225,100,125},
                    new[] {310,220,135,125,255,110,145}, new[] {345,245,150,140,285,120,165} };
                float[] expectedDurations = {110f,135f,170f,195f,240f,260f,295f,340f,315f,380f,315f};
                int[] expectedOpeningCoins = {0,10,0,0,20,250,250,800,800,500,500};
                object sanLorenzo = null;
                for (int level = 0; level < 11; level++)
                {
                    object sim = Make(level: level, balance: balance);
                    int total = 0;
                    if (level == 9 || level == 10)
                    {
                        // Tower Defense levels have no traditional roster, duration or goals.
                        Assert.AreEqual(expectedOpeningCoins[level], Call(balance, "GetStartingCoins", level), "Main opening coins at level " + (level + 1));
                        continue;
                    }
                    Assert.AreEqual(level == 6 ? 2 : 1, Get(sim, "ParrilleroCount"), "Main normal roster at level " + (level + 1));
                    Assert.AreEqual(level == 5 || level == 6 || level == 8 || level == 9 || level == 10 ? 1 : 0, Get(sim, "MozoCount"), "Main Mozo roster at level " + (level + 1));
                    Assert.AreEqual(level == 9 || level == 10 ? 1 : 0, Get(sim, "CocacoleroCount"), "Main Cocacolero roster at level " + (level + 1));
                    Assert.AreEqual(level == 5 ? 1 : 0, Get(sim, "ParrilleroPremiumCount"), "Main Premium roster at level " + (level + 1));
                    Assert.AreEqual(expectedDurations[level], Get(sim, "TimeRemaining"), "Main duration at level " + (level + 1));
                    Assert.AreEqual(expectedOpeningCoins[level], Call(balance, "GetStartingCoins", level), "Main opening coins at level " + (level + 1));
                    for (int product = 0; product < 7; product++)
                    {
                        Assert.AreEqual(expectedGoals[level][product], Call(sim, "GetProductGoal", product),
                            "Effective Main goal at level " + (level + 1) + ", product ID " + product);
                        total += expectedGoals[level][product];
                    }
                    if (level == 6)
                    {
                        sanLorenzo = sim;
                        Assert.AreEqual(1145, total, "The San Lorenzo aggregate is informational and must equal the requested ID sum.");
                    }
                }
                Assert.IsNotNull(sanLorenzo);
                Start(sanLorenzo);
                Assert.AreEqual(250, Get(sanLorenzo, "Coins"));
                Assert.AreEqual(295f, Get(sanLorenzo, "TimeRemaining"));
                Assert.AreEqual(2, Get(sanLorenzo, "ParrilleroCount"));
                Assert.AreEqual(1, Get(sanLorenzo, "MozoCount"));
                Assert.AreEqual(0, Get(sanLorenzo, "ParrilleroPremiumCount"));
                Assert.AreEqual(0, Get(sanLorenzo, "SpeedLevel"));

                Type marketType = Type.GetType("HayChoriYPaty.StreetMarket, Assembly-CSharp", true);
                Type dataType = Type.GetType("HayChoriYPaty.StreetMarketData, Assembly-CSharp", true);
                object market = Activator.CreateInstance(marketType, new[] { Activator.CreateInstance(dataType), balance });
                CollectionAssert.AreEqual(new[] {230,480,210,210,120,130,205,140,110,110}, // indices 8,9: Fernet 8+9 required since 2026-12-09
                    (int[])Call(market, "RequiredUnits", sanLorenzo),
                    "Mercado's existing quota-derived requirements must update without changing recipes or consumption. ACTUAL=" + string.Join(",", (int[])Call(market, "RequiredUnits", sanLorenzo)));
            }
            finally
            {
                if (opened && scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            }
        }

        [Test]
        public void MainSceneUsesRecommendedLevelDurations()
        {
            var previous = SceneManager.GetActiveScene();
            var scene = SceneManager.GetSceneByPath("Assets/Scenes/Main.unity");
            bool opened = !scene.IsValid() || !scene.isLoaded;
            try
            {
                if (opened) scene = EditorSceneManager.OpenScene("Assets/Scenes/Main.unity", OpenSceneMode.Additive);
                Type gameType = Type.GetType("HayChoriYPaty.StreetGame, Assembly-CSharp", true);
                Component game = null;
                foreach (var root in scene.GetRootGameObjects())
                {
                    foreach (Component candidate in root.GetComponentsInChildren(gameType, true))
                    {
                        Assert.IsNull(game, "Main must contain only one StreetGame.");
                        game = candidate;
                    }
                }
                Assert.IsNotNull(game);
                object balance = gameType.GetProperty("Balance", BindingFlags.Instance | BindingFlags.Public).GetValue(game, null);
                float[] durations = (float[])balanceType.GetField("levelDurations", Instance).GetValue(balance);
                CollectionAssert.AreEqual(new[] {110f,135f,170f,195f,240f,260f,295f,340f,315f,380f,315f,210f,180f,0f,0f}, durations);
            }
            finally
            {
                if (opened && scene.IsValid()) EditorSceneManager.CloseScene(scene, true);
                if (previous.IsValid() && previous.isLoaded) SceneManager.SetActiveScene(previous);
            }
        }

        [TestCase(1, 10)] [TestCase(4, 20)] [TestCase(8, 800)] [TestCase(9, 20)] [TestCase(10, 40)]
        public void AdjustedOpeningBalanceAppliesOnSelectionAdvanceStartAndRetry(int level, int expectedCoins)
        {
            object balance = NewBalance();
            object selected = Make(balance: balance);
            Assert.IsTrue((bool)Call(selected, "SelectLevel", level));
            Assert.AreEqual(expectedCoins, Get(selected, "Coins"));
            Start(selected);
            Assert.AreEqual(expectedCoins, Get(selected, "Coins"));
            Assert.AreEqual(0, Get(selected, "CoinsEarned"), "Opening funds are not earned sales.");
            selected = Make(level: level, balance: balance);
            Start(selected);
            Assert.AreEqual(expectedCoins, Get(selected, "Coins"), "A fresh retry receives only its configured opening balance.");

            // Advance from the campaign predecessor of this level (campaign order is not sequential by id).
            int[] order = (int[])Type.GetType("HayChoriYPaty.StreetSimulation, Assembly-CSharp", true).GetField("CampaignOrder").GetValue(null);
            object advancing = Make(level: order[Array.IndexOf(order, level) - 1], balance: balance);
            Set(advancing, "Phase", Enum.Parse(Get(advancing, "Phase").GetType(), "Won"));
            Assert.IsTrue((bool)Call(advancing, "NextLevel"));
            Assert.AreEqual(level, Get(advancing, "LevelIndex"));
            Assert.AreEqual(expectedCoins, Get(advancing, "Coins"));
        }

        [TestCase(1)]
        [TestCase(2)]
        public void FirstCustomerCanRequestCocaWithoutHiringCocacolero(int level)
        {
            object customer;
            object sim = MakeWithFirstCocaOrder(level, false, out customer);
            Assert.AreEqual(1, Get(sim, "ParrilleroCount"));
            Assert.AreEqual(0, Get(sim, "CocacoleroCount"));
            bool hasCoca = false;
            for (int line = 0; line < (int)Get(customer, "OrderLineCount"); line++)
                hasCoca |= (int)Get(Call(customer, "GetOrderLine", line), "Product") == 4;
            Assert.IsTrue(hasCoca);
        }

        [Test]
        public void QuotaBalancedOrdersUseLevelCatalogWithoutSpecialistsAndKeepRealQuantityRange()
        {
            MethodInfo spawn = simType.GetMethod("SpawnQuotaBalancedOrder", BindingFlags.Instance | BindingFlags.NonPublic);
            for (int level = 0; level < 11; level++)
            {
                if (level == 9 || level == 10) continue; // tower defense levels have no quota orders
                object sim = Make(level: level); Start(sim);
                int expectedStartingStaff = 1 + (level == 5 || level == 6 ? 2 : 0) + (level == 8 ? 1 : 0);
                Assert.AreEqual(expectedStartingStaff, Get(sim, "StaffCount"),
                    "Only the officially configured free starters should be present in level " + level);
                var expected = new HashSet<int>();
                for (int slot = 0; slot < (int)Get(sim, "ProductCount"); slot++)
                    expected.Add((int)Call(sim, "GetAvailableProduct", slot));
                var observed = new HashSet<int>();
                bool sawMixedOrder = expected.Count <= 1;
                for (int i = 0; i < 1200 && observed.Count < expected.Count; i++)
                {
                    IList customers = Customers(sim);
                    if (customers.Count >= 21) customers.Clear();
                    spawn.Invoke(sim, null);
                    customers = Customers(sim);
                    object customer = customers[customers.Count - 1];
                    int lineCount = (int)Get(customer, "OrderLineCount");
                    Assert.That(lineCount, Is.InRange(1, Math.Min(5, expected.Count)));
                    sawMixedOrder |= lineCount > 1;
                    var distinct = new HashSet<int>();
                    for (int line = 0; line < lineCount; line++)
                    {
                        object item = Call(customer, "GetOrderLine", line);
                        int product = (int)Get(item, "Product");
                        Assert.IsTrue(expected.Contains(product), "Locked product generated in level " + level);
                        Assert.IsTrue((bool)Call(sim, "IsProductAvailable", product), "Unavailable product generated in level " + level);
                        Assert.IsTrue(distinct.Add(product));
                        Assert.That((int)Get(item, "Remaining"), Is.InRange(1, 4));
                        observed.Add(product);
                    }
                }
                CollectionAssert.AreEquivalent(expected, observed, "Level " + level);
                Assert.IsTrue(sawMixedOrder, "Combined orders should remain possible in level " + level);
            }
        }

        [Test]
        public void GeneratedCocaOrderWaitsWithoutFakeDeliveryAndIsServedAfterHire()
        {
            object customer;
            object sim = MakeWithFirstCocaOrder(1, true, out customer);
            object cocaLine = Call(customer, "GetOrderLine", 0);
            SetWaiting(customer);
            Step(sim, 1f);
            Assert.AreEqual("Waiting", Get(customer, "State").ToString());
            Assert.AreEqual(1, Get(cocaLine, "Remaining"));
            Assert.AreEqual(0, Get(cocaLine, "Reserved"));
            Assert.AreEqual(0, Get(sim, "CocaDelivered"));
            Assert.AreEqual(0, Call(sim, "GetProductDelivered", 4));
            Assert.AreEqual(0, Get(sim, "CoinsEarned"));

            Set(sim, "Coins", 10000);
            Assert.IsTrue((bool)Call(sim, "TryHire", Role("Cocacolero")));
            for (int i = 0; i < 18 && (int)Get(sim, "CocaDelivered") == 0; i++) Step(sim, 5f);
            Assert.AreEqual(1, Get(sim, "CocaDelivered"));
            Assert.AreEqual(0, Get(cocaLine, "Remaining"));
            Assert.AreEqual(5, Get(sim, "CoinsEarned"));
        }

        [Test]
        public void OnlyPlayingRoundAdvancesClock()
        {
            object sim = Make(); Step(sim, 1f); Assert.AreEqual(0f, Get(sim, "Elapsed"));
            Start(sim); Step(sim, 1f); Assert.Greater((float)Get(sim, "Elapsed"), 0f);
        }

        [Test]
        public void FlorestaCanPassByBuyingUpgradesWithEarnedIncomeBeforeDeadline()
        {
            object sim = Make(); Start(sim);
            Assert.AreEqual(15, Get(sim, "HireCost")); Assert.AreEqual(5, Get(sim, "SpeedCost"));
            for (int i = 0; i < 3600 && Get(sim, "Phase").ToString() == "Playing"; i++)
            {
                Step(sim, .05f);
                bool changed = true; int safety = 0;
                while (changed && safety++ < 20)
                {
                    changed = false;
                    if ((bool)Get(sim, "CanHire")) { Assert.IsTrue((bool)Call(sim, "TryHire")); changed = true; }
                    if ((bool)Get(sim, "CanUpgradeSpeed")) { Assert.IsTrue((bool)Call(sim, "TryUpgradeSpeed")); changed = true; }
                }
            }
            TestContext.WriteLine("Floresta purchase playthrough: phase=" + Get(sim, "Phase") +
                ", sold=" + Get(sim, "Delivered") + ", time=" + ((float)Get(sim, "Elapsed")).ToString("F1") +
                "s, helpers=" + Get(sim, "StaffCount") + ", speed=" + Get(sim, "WorkRate") +
                ", balance=$" + Get(sim, "Coins"));
            Assert.AreEqual("Won", Get(sim, "Phase").ToString());
            Assert.AreEqual(200, Get(sim, "Delivered"));
            Assert.Less((float)Get(sim, "Elapsed"), 120f);
            Assert.AreEqual(6, Get(sim, "StaffCount"), "The free opener plus five affordable Parrilleros reflects the unbounded role curve."); Assert.AreEqual(9, Get(sim, "SpeedLevel"));
            Assert.AreEqual(200, Call(sim, "GetProductDelivered", 0));
            Assert.AreEqual(1000, Get(sim, "CoinsEarned"));
            Assert.Less((int)Get(sim, "Coins"), (int)Get(sim, "CoinsEarned"));
        }


        private sealed class StrategyRun
        {
            public string Phase; public float Elapsed, Remaining; public int CoinsEarned, CoinsSpent, Speed;
            public int[] Delivered = new int[7], Hires = new int[5], Products;
            public int LimitingProduct = -1, LimitingGap;
        }

        private StrategyRun SimulateStrategy(int level, int seed, string strategy)
        {
            object balance = NewBalance(); Tune(balance, "randomSeed", seed);
            object sim = Make(level: level, balance: balance); Start(sim);
            int openingCoins = (int)Get(sim, "Coins");
            string[] roles = { "Parrillero", "Cocacolero", "ParrilleroPremium", "Fernetero", "Mozo" };
            int[] initialStaff = Array.ConvertAll(roles, role => (int)Call(sim, "WorkerCount", Role(role)));
            int[] products = AvailableProducts(sim);
            for (int tick = 0; tick < 2400 && Get(sim, "Phase").ToString() == "Playing"; tick++)
            {
                Step(sim, .25f);
                if (strategy != "A") ApplyStrategyPurchases(sim, strategy);
            }
            var result = new StrategyRun { Phase = Get(sim, "Phase").ToString(), Elapsed = (float)Get(sim, "Elapsed"),
                Remaining = (float)Get(sim, "TimeRemaining"), CoinsEarned = (int)Get(sim, "CoinsEarned"),
                CoinsSpent = openingCoins + (int)Get(sim, "CoinsEarned") - (int)Get(sim, "Coins"),
                Speed = (int)Get(sim, "SpeedLevel"), Products = products };
            for (int r = 0; r < roles.Length; r++) result.Hires[r] = (int)Call(sim, "WorkerCount", Role(roles[r])) - initialStaff[r];
            for (int p = 0; p < 7; p++)
            {
                result.Delivered[p] = (int)Call(sim, "GetProductDelivered", p);
                int gap = (int)Call(sim, "GetProductRemaining", p);
                if (gap > result.LimitingGap) { result.LimitingGap = gap; result.LimitingProduct = p; }
            }
            return result;
        }

        private void ApplyStrategyPurchases(object sim, string strategy)
        {
            string[] roleNames = { "Parrillero", "Cocacolero", "ParrilleroPremium", "Fernetero", "Mozo" };
            for (int purchase = 0; purchase < 8; purchase++)
            {
                object missing = null; float missingDemand = -1f;
                object affordableMissing = null; float affordableMissingDemand = -1f;
                object bottleneck = null; float bottleneckDemand = -1f;
                object hireableBottleneck = null; float hireableDemand = -1f;
                foreach (string roleName in roleNames)
                {
                    object role = Role(roleName);
                    if (!(bool)Call(sim, "HasRole", role)) continue;
                    int count = (int)Call(sim, "WorkerCount", role);
                    float demand = RoleQuotaRemaining(sim, role);
                    if (count == 0 && demand > missingDemand) { missing = role; missingDemand = demand; }
                    if (count == 0 && demand > affordableMissingDemand && (bool)Call(sim, "CanHireRole", role))
                    { affordableMissing = role; affordableMissingDemand = demand; }
                    float perWorker = demand / Mathf.Max(1, count);
                    if (perWorker > bottleneckDemand) { bottleneck = role; bottleneckDemand = perWorker; }
                    if ((bool)Call(sim, "CanHireRole", role) && perWorker > hireableDemand)
                    { hireableBottleneck = role; hireableDemand = perWorker; }
                }
                bool needSpecialty = missing != null;
                if (needSpecialty)
                {
                    if (strategy == "D" && affordableMissing != null)
                    { Call(sim, "TryHire", affordableMissing); continue; }
                    if (strategy != "D")
                    {
                        if ((bool)Call(sim, "CanHireRole", missing)) { Call(sim, "TryHire", missing); continue; }
                        return; // Basic plans save for their highest-demand missing role.
                    }
                    // Adaptive play invests in affordable productive roles or speed while saving for other specialties.
                }
                bool canSpeed = (bool)Get(sim, "CanUpgradeSpeed");
                if (strategy == "B")
                {
                    if (canSpeed) { Call(sim, "TryUpgradeSpeed"); continue; }
                    if (bottleneck != null && (bool)Call(sim, "CanHireRole", bottleneck)) { Call(sim, "TryHire", bottleneck); continue; }
                }
                else if (strategy == "C")
                {
                    int speedLevel = (int)Get(sim, "SpeedLevel");
                    bool speedTurn = speedLevel < 3 || speedLevel % 2 == 0;
                    if (speedTurn && canSpeed) { Call(sim, "TryUpgradeSpeed"); continue; }
                    if (bottleneck != null && (bool)Call(sim, "CanHireRole", bottleneck)) { Call(sim, "TryHire", bottleneck); continue; }
                    if (canSpeed) { Call(sim, "TryUpgradeSpeed"); continue; }
                }
                else // D: keep staffing affordable quota bottlenecks before investing in global throughput.
                {
                    if (hireableBottleneck != null)
                    { Call(sim, "TryHire", hireableBottleneck); continue; }
                    if (canSpeed) { Call(sim, "TryUpgradeSpeed"); continue; }
                    if (hireableBottleneck != null) { Call(sim, "TryHire", hireableBottleneck); continue; }
                }
                return;
            }
        }

        [Test]
        public void StrategyDemandIncludesMozoOnlyForActiveSandwichDelivery()
        {
            object legacy = Make(level: 0);
            object active = Make(level: 7);
            object mozo = Role("Mozo");
            Assert.AreEqual(0f, RoleQuotaRemaining(legacy, mozo));
            int expected = 0;
            for (int product = 0; product < 4; product++)
                if ((bool)Call(active, "IsProductAvailable", product))
                    expected += (int)Call(active, "GetProductRemaining", product);
            Assert.Greater(expected, 0);
            Assert.AreEqual((float)expected, RoleQuotaRemaining(active, mozo));
            int beverageDemand = (int)Call(active, "GetProductRemaining", 4) +
                (int)Call(active, "GetProductRemaining", 6);
            Assert.AreEqual((float)beverageDemand, RoleQuotaRemaining(active, Role("Cocacolero")),
                "A product served by its producer must be counted once, not twice.");
            Start(active);
            Assert.AreEqual(0, Call(active, "WorkerCount", mozo));
            ApplyStrategyPurchases(active, "D");
            Assert.Greater((int)Call(active, "WorkerCount", mozo), 0,
                "An affordable missing Mozo must be hired for active sandwich handoffs.");
        }

        private float RoleQuotaRemaining(object sim, object role)
        {
            float total = 0f; int count = (int)Get(sim, "ProductCount");
            Type specialtyType = Type.GetType("HayChoriYPaty.StreetSpecialties, Assembly-CSharp", true);
            MethodInfo production = specialtyType.GetMethod("GetProductionRole", BindingFlags.Public | BindingFlags.Static);
            MethodInfo delivery = specialtyType.GetMethod("GetDeliveryRole", BindingFlags.Public | BindingFlags.Static);
            bool activeCooks = (bool)Get(sim, "UsesActiveCooks");
            for (int slot = 0; slot < count; slot++)
            {
                int product = (int)Call(sim, "GetAvailableProduct", slot);
                object producer = production.Invoke(null, new object[] { product });
                object deliverer = delivery.Invoke(null, new object[] { product, activeCooks });
                if (producer.Equals(role) || deliverer.Equals(role))
                    total += (int)Call(sim, "GetProductRemaining", product);
            }
            return total;
        }
    }
}
