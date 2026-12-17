using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    /// <summary>
    /// Los Redondos ID10: one continuous five-run serpentine on the left (3%..62% of the
    /// width) and four worker sectors on the right (34.5% = 1.15 x the previous 30% strip).
    /// </summary>
    public sealed class LosRedondosRightLayoutTests
    {
        private const BindingFlags PublicInstance = BindingFlags.Public | BindingFlags.Instance;
        private const BindingFlags PrivateInstance = BindingFlags.NonPublic | BindingFlags.Instance;
        private const BindingFlags PublicStatic = BindingFlags.Public | BindingFlags.Static;

        private GameObject cameraObject;
        private RenderTexture target;
        private UnityEngine.Object runtimeConfig;
        private readonly HashSet<int> fernetDeliverers = new HashSet<int>();

        [TearDown]
        public void TearDown()
        {
            if (runtimeConfig != null) UnityEngine.Object.DestroyImmediate(runtimeConfig);
            if (cameraObject != null)
            {
                cameraObject.GetComponent<Camera>().targetTexture = null;
                UnityEngine.Object.DestroyImmediate(cameraObject);
            }
            if (target != null)
            {
                target.Release();
                UnityEngine.Object.DestroyImmediate(target);
            }
            runtimeConfig = null;
            cameraObject = null;
            target = null;
        }

        [TestCase(960f)]
        [TestCase(1170f)]
        [TestCase(1200f)]
        [Ignore("Los Redondos (ID10) is now a horizontal Ferro kitchen level; this test covered its former five-run serpentine route and right-hand bays.")]
        public void FiveRunRouteAndFourRightSectorsPassTheSharedValidatorWithFullCrews(float logicalHeight)
        {
            object mode = CreateLosRedondosMode(logicalHeight, out object route, out float px);
            Assert.AreEqual(5, Read<int>(route, "RowCount"));
            object geometry = Read<object>(mode, "RouteGeometry");
            object report = RuntimeType("TowerDefenseResponsiveLayout").GetMethod("ValidateLosRedondos", PublicStatic)
                .Invoke(null, new[] { route, geometry, (object)px });
            Assert.IsTrue(Read<bool>(report, "IsValid"), report.ToString());

            // Horizontal proportions derive from one layout: route 3%..62%, workers 65.5%..100%.
            Rect envelope = Read<Rect>(route, "PlayableBounds");
            Rect work = Read<Rect>(route, "WorkBounds");
            float left = -270f * px; // camera centered on x = 0 for a 540 px wide canvas
            Assert.That((envelope.xMin - left) / px, Is.EqualTo(540f * .03f).Within(.05f));
            Assert.That((envelope.xMax - left) / px, Is.EqualTo(540f * (1f - .30f * 1.15f) - 20f).Within(.05f),
                "Route ends at ~62% (61.8%): the 20 px fence sprite of the right connectors stops at the worker strip.");
            Assert.That((work.xMin - left) / px, Is.EqualTo(540f * (1f - .30f * 1.15f)).Within(.05f));
            Assert.That((work.width + 2f * px) / px, Is.EqualTo(162f * 1.15f).Within(.05f),
                "The worker strip is 15% wider than the previous 30% (162 px) strip.");
            Assert.That(Read<float>(route, "HorizontalCorridorWidth") / px, Is.EqualTo(76.8f).Within(.01f),
                "Runs keep the Camioneros corridor so full-size fans fit.");
            Assert.That(Read<float>(route, "CorridorWidth") / px, Is.EqualTo(96f).Within(.01f));

            // Fill every sector with its maximum crew and audit stations/workers.
            SetPrivate(mode, "coins", 1000000);
            Invoke(mode, "Begin");
            Type roleType = RuntimeType("StreetWorkerRole");
            foreach (string roleName in new[] { "Parrillero", "Cocacolero" })
                for (int zone = 0; zone < 2; zone++)
                    for (int i = 0; i < 3; i++)
                        Assert.IsTrue((bool)Invoke(mode, "TryHire", Enum.Parse(roleType, roleName), zone),
                            roleName + " zone " + zone + " hire " + (i + 1));
            Assert.IsFalse((bool)Invoke(mode, "TryHire", Enum.Parse(roleType, "Parrillero"), 0),
                "Existing capacity rule: three per role and area.");
            Assert.AreEqual(12, ((ICollection)Read<object>(mode, "Workers")).Count);
            string[] issues = (string[])Invoke(mode, "AuditLosRedondosLayout");
            Assert.IsEmpty(issues, string.Join("\n", issues));

            // Every worker is to the right of the fenced route; none at old Camioneros anchors.
            foreach (object worker in (IEnumerable)Read<object>(mode, "Workers"))
            {
                Rect bounds = (Rect)Invoke(mode, "LosRedondosWorkerBounds", worker);
                Assert.Greater(bounds.xMin, envelope.xMax, "Worker must stand in the right-side work strip.");
            }
        }

        [TestCase(960f)]
        [TestCase(1200f)]
        [Ignore("Los Redondos (ID10) is now a horizontal Ferro kitchen level; this test covered its former five-run serpentine route and right-hand bays.")]
        public void EachRowSeparationIsDrawnAsOneFenceWhileCollidersKeepBothRails(float logicalHeight)
        {
            CreateLosRedondosMode(logicalHeight, out object _, out float px);
            Type generatorType = RuntimeType("TowerDefenseModularFenceGenerator");
            Type pieceType = RuntimeType("TowerDefenseFencePiece");
            var owner = new GameObject("Los Redondos single row fence test");
            // Same 3:1 proportion as fence-panel-v1: a 120 px panel is drawn 40 px thick.
            var texture = new Texture2D(300, 100, TextureFormat.RGBA32, false);
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, 300f, 100f), new Vector2(.5f, .5f), 100f);
            try
            {
                Component generator = owner.AddComponent(generatorType);
                SetPrivate(generator, "levelConfig", runtimeConfig);
                SetPrivate(generator, "fencePanelSprite", sprite);
                Invoke(generator, "SetLogicalPanelSize", px);
                Assert.IsTrue((bool)Invoke(generator, "Generate"), Read<string>(generator, "LatestError"));
                object geometry = Read<object>(generator, "LatestGeometry");
                Vector2[] left = Read<Vector2[]>(geometry, "LeftBoundary");
                Vector2[] right = Read<Vector2[]>(geometry, "RightBoundary");

                // Horizontal rail runs grouped by height, top to bottom: row 1 top, row 1 bottom,
                // row 2 top, ... row 5 bottom. Pairs (1,2), (3,4), (5,6), (7,8) face each other.
                var runs = new List<Vector3>(); // (y, xMin, xMax)
                foreach (Vector2[] rail in new[] { left, right })
                    for (int i = 1; i < rail.Length; i++)
                    {
                        if (Mathf.Abs(rail[i].y - rail[i - 1].y) > 1e-5f || Mathf.Abs(rail[i].x - rail[i - 1].x) < 1e-5f) continue;
                        float y = rail[i].y, x0 = Mathf.Min(rail[i].x, rail[i - 1].x), x1 = Mathf.Max(rail[i].x, rail[i - 1].x);
                        int index = runs.FindIndex(run => Mathf.Abs(run.x - y) < 1e-4f);
                        if (index < 0) runs.Add(new Vector3(y, x0, x1));
                        else runs[index] = new Vector3(y, Mathf.Min(runs[index].y, x0), Mathf.Max(runs[index].z, x1));
                    }
                runs.Sort((a, b) => b.x.CompareTo(a.x));
                Assert.AreEqual(10, runs.Count, "Five runs, each with a top and a bottom rail.");

                var horizontalPanels = new List<SpriteRenderer>();
                foreach (SpriteRenderer panel in owner.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    Component metadata = panel.GetComponent(pieceType);
                    if (metadata == null) continue;
                    string kind = metadata.GetType().GetProperty("Kind", PublicInstance).GetValue(metadata, null).ToString();
                    if ((kind == "Straight" || kind == "ShortStraight") && Mathf.Abs(panel.transform.eulerAngles.z) < .5f)
                        horizontalPanels.Add(panel);
                }

                float artThickness = 40f * px;
                for (int gap = 0; gap < 4; gap++)
                {
                    Vector3 upper = runs[gap * 2 + 1], lower = runs[gap * 2 + 2];
                    Assert.That(upper.x - lower.x, Is.LessThanOrEqualTo(artThickness + 1e-4f),
                        "Rows " + (gap + 1) + "-" + (gap + 2) + ": rail gap must fit inside one fence's art.");
                    float mid = (upper.x + lower.x) * .5f;
                    float xMin = float.PositiveInfinity, xMax = float.NegativeInfinity;
                    int onRails = 0, onMidline = 0;
                    foreach (SpriteRenderer panel in horizontalPanels)
                    {
                        float y = panel.transform.position.y;
                        if (Mathf.Abs(y - upper.x) < 1e-4f || Mathf.Abs(y - lower.x) < 1e-4f) onRails++;
                        if (Mathf.Abs(y - mid) >= 1e-4f) continue;
                        onMidline++;
                        xMin = Mathf.Min(xMin, panel.bounds.min.x);
                        xMax = Mathf.Max(xMax, panel.bounds.max.x);
                    }
                    Assert.AreEqual(0, onRails, "Rows " + (gap + 1) + "-" + (gap + 2) + " must not draw a doubled fence.");
                    Assert.Greater(onMidline, 0, "Rows " + (gap + 1) + "-" + (gap + 2) + " keep one separating fence.");
                    Assert.That(xMin, Is.EqualTo(Mathf.Min(upper.y, lower.y)).Within(1e-3f), "Single fence starts at the wall.");
                    Assert.That(xMax, Is.EqualTo(Mathf.Max(upper.z, lower.z)).Within(1e-3f), "Single fence reaches the U-turn tip.");
                }

                int outerTop = 0, outerBottom = 0, terminals = 0;
                foreach (SpriteRenderer panel in horizontalPanels)
                {
                    if (Mathf.Abs(panel.transform.position.y - runs[0].x) < 1e-4f) outerTop++;
                    if (Mathf.Abs(panel.transform.position.y - runs[9].x) < 1e-4f) outerBottom++;
                }
                foreach (Transform child in owner.GetComponentsInChildren<Transform>(true))
                    if (child.name.Contains("terminal")) terminals++;
                Assert.Greater(outerTop, 0, "Row 1 keeps its outer fence.");
                Assert.Greater(outerBottom, 0, "Row 5 keeps its outer fence.");
                Assert.AreEqual(4, terminals, "Both rails keep their entry and exit terminals.");

                // Navigation and collisions are unchanged: both colliders follow the full rails.
                EdgeCollider2D[] colliders = owner.GetComponentsInChildren<EdgeCollider2D>(true);
                Assert.AreEqual(2, colliders.Length);
                foreach (EdgeCollider2D collider in colliders)
                    Assert.AreEqual(collider.name.Contains("rail 0") ? left.Length : right.Length, collider.pointCount);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(owner);
                UnityEngine.Object.DestroyImmediate(sprite);
                UnityEngine.Object.DestroyImmediate(texture);
            }
        }

        [Test]
        [Ignore("Los Redondos (ID10) is now a horizontal Ferro kitchen level; this test covered its former five-run serpentine route and right-hand bays.")]
        public void SectorsServeTheirAdjacentRunsInTopToBottomOrder()
        {
            object mode = CreateLosRedondosMode(960f, out object route, out float px);
            Type roleType = RuntimeType("StreetWorkerRole");
            object parrillero = Enum.Parse(roleType, "Parrillero");
            object cocacolero = Enum.Parse(roleType, "Cocacolero");
            Rect[] sectors =
            {
                (Rect)Invoke(mode, "RightBayBounds", parrillero, 0),
                (Rect)Invoke(mode, "RightBayBounds", cocacolero, 0),
                (Rect)Invoke(mode, "RightBayBounds", parrillero, 1),
                (Rect)Invoke(mode, "RightBayBounds", cocacolero, 1)
            };
            for (int i = 1; i < sectors.Length; i++)
                Assert.Less(sectors[i].center.y, sectors[i - 1].center.y, "Sectors stack P0, C0, P1, C1 from the top.");

            Vector2[] waypoints = (Vector2[])mode.GetType().GetField("fanRouteWaypoints", PrivateInstance).GetValue(mode);
            object geometry = Read<object>(mode, "RouteGeometry");
            Vector2[] centerline = Read<Vector2[]>(geometry, "Centerline");
            int stride = Read<int>(route, "TurnSegments") + 1;
            object[] roles = { parrillero, cocacolero, parrillero, cocacolero };
            int[] zones = { 0, 0, 1, 1 };
            for (int sector = 0; sector < 4; sector++)
            {
                // Middle of the sector's connector (run k -> run k+1) is served; the far end of the route is not.
                Vector2 connectorMiddle = centerline[sector * stride + 1 + stride / 2];
                Assert.IsTrue(IsServed(mode, waypoints, connectorMiddle, roles[sector], zones[sector]),
                    "Sector " + sector + " serves its own connector.");
                Vector2 unrelated = sector < 2 ? centerline[centerline.Length - 1] : centerline[0];
                Assert.IsFalse(IsServed(mode, waypoints, unrelated, roles[sector], zones[sector]),
                    "Sector " + sector + " does not serve unrelated runs.");
            }
        }

        [Test]
        [Ignore("Los Redondos (ID10) is now a horizontal Ferro kitchen level; this test covered its former five-run serpentine route and right-hand bays.")]
        public void ValidatorReportsTheSegmentAndCoordinatesOfConcreteDefects()
        {
            object mode = CreateLosRedondosMode(960f, out object route, out float px);
            Type geometryType = RuntimeType("TowerDefenseRouteGeometry");
            MethodInfo validate = RuntimeType("TowerDefenseResponsiveLayout").GetMethod("ValidateLosRedondos", PublicStatic);

            // Too narrow runs for the fans' bodies.
            object narrow = Clone(route);
            SetField(narrow, "HorizontalCorridorWidth", 60f * px);
            object narrowGeometry = geometryType.GetMethod("Generate", PublicStatic).Invoke(null, new[] { narrow });
            string narrowReport = validate.Invoke(null, new[] { narrow, narrowGeometry, (object)px }).ToString();
            StringAssert.Contains("ancho útil", narrowReport);
            StringAssert.Contains("tramo 1", narrowReport);

            // Work column dragged over the route.
            object invading = Clone(route);
            Rect work = Read<Rect>(invading, "WorkBounds");
            work.x -= 120f * px;
            SetField(invading, "WorkBounds", work);
            object invadingGeometry = geometryType.GetMethod("Generate", PublicStatic).Invoke(null, new[] { invading });
            StringAssert.Contains("zona de trabajo",
                validate.Invoke(null, new[] { invading, invadingGeometry, (object)px }).ToString());

            // Rows too close: rails cross, path runs into fences.
            object crowded = Clone(route);
            SetField(crowded, "RowSpacing", 70f * px);
            SetField(crowded, "CorridorWidth", 96f * px);
            object crowdedGeometry = geometryType.GetMethod("Generate", PublicStatic).Invoke(null, new[] { crowded });
            string crowdedReport = validate.Invoke(null, new[] { crowded, crowdedGeometry, (object)px }).ToString();
            Assert.That(crowdedReport, Does.Contain("intersección").Or.Contain("bloqueo").Or.Contain("generador"));
            StringAssert.Contains("@ (", crowdedReport, "Issues carry concrete coordinates.");
        }

        [Test]
        [Ignore("Los Redondos (ID10) is now a horizontal Ferro kitchen level; this test covered its former five-run serpentine route and right-hand bays.")]
        public void SeveralFansWalkTheWholeRouteThroughAllFourTurnsInsideTheRails()
        {
            object mode = CreateLosRedondosMode(960f, out object route, out float px);
            object geometry = Read<object>(mode, "RouteGeometry");
            Vector2[] centerline = Read<Vector2[]>(geometry, "Centerline");
            Vector2[] leftRail = Read<Vector2[]>(geometry, "LeftBoundary");
            Vector2[] rightRail = Read<Vector2[]>(geometry, "RightBoundary");
            float halfRun = Read<float>(route, "HorizontalCorridorWidth") * .5f;
            int stride = Read<int>(route, "TurnSegments") + 1;
            var turnMiddles = new float[4];
            for (int turn = 0; turn < 4; turn++) turnMiddles[turn] = centerline[turn * stride + 1 + stride / 2].y;
            float lastRunY = centerline[centerline.Length - 1].y;
            float lastRunMiddleX = (centerline[centerline.Length - 1].x + centerline[centerline.Length - 2].x) * .5f;

            Invoke(mode, "Begin");
            var visited = new Dictionary<int, bool[]>();
            int maximumSimultaneous = 0, completedRoutes = 0;
            IList fans = (IList)Read<object>(mode, "Fans");
            for (int step = 0; step < 40000 && completedRoutes == 0; step++)
            {
                Invoke(mode, "Step", .05f);
                fans = (IList)Read<object>(mode, "Fans");
                maximumSimultaneous = Math.Max(maximumSimultaneous, fans.Count);
                foreach (object fan in fans)
                {
                    int id = Read<int>(fan, "Id");
                    object follower = Read<object>(fan, "RouteFollower");
                    Vector2 position = Read<Vector2>(follower, "Position");
                    float clearance = Mathf.Min(Distance(position, leftRail), Distance(position, rightRail));
                    Assert.GreaterOrEqual(clearance, halfRun - .01f * px,
                        "Fan " + id + " touched a fence at " + position + " (step " + step + ").");
                    if (!visited.TryGetValue(id, out bool[] turns)) visited[id] = turns = new bool[4];
                    for (int turn = 0; turn < 4; turn++)
                        if (Mathf.Abs(position.y - turnMiddles[turn]) < 2f * px &&
                            Mathf.Abs(Mathf.Abs(position.x - centerline[turn * stride + 1].x)) < .5f * px)
                            turns[turn] = true;
                    if (Mathf.Abs(position.y - lastRunY) < .5f * px && position.x > lastRunMiddleX &&
                        Array.TrueForAll(turns, value => value)) completedRoutes++;
                }
            }
            Assert.GreaterOrEqual(maximumSimultaneous, 5, "Several fans must share the route simultaneously.");
            Assert.Greater(completedRoutes, 0, "At least one fan crossed all four turns and reached the exit.");
        }

        [Test]
        [Ignore("Camioneros (ID9) is now a horizontal Nueva Chicago kitchen level: it no longer has two shared-role zones.")]
        public void IdNineKeepsTheExistingTwoZoneSharedRoleAnchors()
        {
            object config = Resources.Load("TowerDefense/Camioneros-PlazaDeMayo");
            Assert.IsNotNull(config);
            Assert.AreEqual(9, Read<int>(config, "SourceCampaignLevelId"));
            object route = Read<object>(config, "Route");
            object geometry = RuntimeType("TowerDefenseRouteGeometry").GetMethod("Generate", PublicStatic)
                .Invoke(null, new[] { route });
            Vector2 zone0 = (Vector2)RuntimeType("TowerDefenseLevelConfig")
                .GetMethod("WorkZonePosition", PublicInstance).Invoke(config, new[] { geometry, (object)0 });
            Vector2 zone1 = (Vector2)RuntimeType("TowerDefenseLevelConfig")
                .GetMethod("WorkZonePosition", PublicInstance).Invoke(config, new[] { geometry, (object)1 });
            object balance = Activator.CreateInstance(RuntimeType("StreetBalance"));
            object mode = Activator.CreateInstance(RuntimeType("TowerDefenseGameMode"),
                new[] { config, balance, route, (object)1f, zone0, zone1 });
            Type roleType = RuntimeType("StreetWorkerRole");
            object parrillero = Enum.Parse(roleType, "Parrillero");
            object cocacolero = Enum.Parse(roleType, "Cocacolero");
            Vector2 p0 = (Vector2)Invoke(mode, "StationPosition", parrillero, 0);
            Vector2 c0 = (Vector2)Invoke(mode, "StationPosition", cocacolero, 0);
            Vector2 p1 = (Vector2)Invoke(mode, "StationPosition", parrillero, 1);
            Assert.AreNotEqual(p0.x, c0.x, "ID9 keeps its pre-existing role-specific service anchors.");
            Assert.AreNotEqual(p0, p1, "ID9 keeps its two existing service zones, not ID10's four sectors.");
            Assert.AreEqual(Rect.zero, (Rect)Invoke(mode, "RightBayBounds", parrillero, 0), "ID9 has no right-side sectors.");
            Assert.IsEmpty((string[])Invoke(mode, "AuditLosRedondosLayout"), "The ID10 audit does not apply to ID9.");
        }

        // The third-product percentage is measured over all orders, not only double orders.
        [TestCase(199, 44, 2, 3)]
        [TestCase(199, 45, 1, 3)]
        [TestCase(199, 55, 1, 2)]
        [TestCase(199, 95, 1, 1)]
        [TestCase(200, 4, 3, 3)]
        [TestCase(200, 5, 2, 3)]
        [TestCase(200, 49, 2, 3)]
        [TestCase(200, 50, 1, 3)]
        [TestCase(240, 9, 3, 3)]
        [TestCase(240, 10, 2, 3)]
        [TestCase(439, 99, 1, 1)]
        [TestCase(539, 99, 2, 3)]
        [TestCase(559, 99, 3, 3)]
        public void LosRedondosRollsTheCumulativeProductChances(int spawnIndex, int roll, int expectedProducts, int expectedUnits)
        {
            object mode = CreateLosRedondosMode(1200f, out _, out _);
            SetPrivate(mode, "spawnedFans", spawnIndex);
            SetPrivate(mode, "random", new OrderRollRandom(roll));
            Invoke(mode, "SpawnNextFan");
            IList fans = (IList)mode.GetType().GetProperty("Fans").GetValue(mode);
            Assert.AreEqual(1, fans.Count);
            object fan = fans[0];
            IList order = (IList)fan.GetType().GetProperty("Order").GetValue(fan);
            Assert.AreEqual(expectedProducts, order.Count);
            float speedMultiplier = spawnIndex >= 540 ? 3.25f
                : spawnIndex >= 520 ? 3.15f
                : 1f + .08f * (spawnIndex / 20);
            Assert.AreEqual(speedMultiplier, Read<float>(fan, "SpeedMultiplier"), .0001f);
            var seen = new HashSet<int>();
            foreach (object line in order)
            {
                int product = (int)line.GetType().GetProperty("Product").GetValue(line);
                int remaining = (int)line.GetType().GetProperty("Remaining").GetValue(line);
                Assert.IsTrue(seen.Add(product), "products are different");
                Assert.AreEqual(expectedUnits, remaining);
            }
            if (spawnIndex == 559)
            {
                Invoke(mode, "SpawnNextFan");
                Assert.AreEqual(1, fans.Count, "no fan can spawn after number 560");
            }
        }

        [TestCase(960f)]
        [TestCase(1356f * 540f / 610f)]
        public void PaidSpeedUpgradesIncreaseActualWalkingByCampaignRole(float logicalHeight)
        {
            object mode = CreateLosRedondosMode(logicalHeight, out _, out float pixel);
            Invoke(mode, "Begin");
            try
            {
                SetPrivate(mode, "coins", 100000);
                Type roleType = RuntimeType("StreetWorkerRole");
                Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", Enum.Parse(roleType, "Cocacolero")));
                Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", Enum.Parse(roleType, "Fernetero")));
                var workers = (IList)Read<object>(mode, "Workers");
                Assert.AreEqual(5, workers.Count);
                Rect area = Read<Rect>(mode, "WorkBounds");
                const float delta = .05f;
                float baseSpeed = Read<float>(Read<object>(mode, "sourceBalance"), "workerSpeed");
                for (int level = 0; level <= 9; level++)
                {
                    if (level > 0)
                    {
                        int coins = Read<int>(mode, "Coins"), cost = Read<int>(mode, "SpeedUpgradeCost");
                        Assert.IsTrue((bool)Invoke(mode, "TryUpgradeSpeed"));
                        Assert.AreEqual(coins - cost, Read<int>(mode, "Coins"));
                        Assert.AreEqual(level, Read<int>(mode, "SpeedLevel"));
                    }
                    if (level > 2 && level != 9) continue;
                    foreach (object worker in workers)
                    {
                        object role = Read<object>(worker, "Role");
                        Vector2 start = default, finish = default;
                        bool clear = false;
                        for (float offset = 95f; offset < 245f && !clear; offset += 10f)
                        {
                            start = new Vector2(area.center.x - 35f * pixel, area.yMax - offset * pixel);
                            finish = start + Vector2.right * 70f * pixel;
                            clear = (bool)Invoke(mode, "FreeSegmentClear", start, finish, role, worker, Rect.zero, false);
                        }
                        Assert.IsTrue(clear, "Needs a straight walk on the service side.");
                        worker.GetType().GetProperty("Position", PublicInstance).SetValue(worker, start);
                        Assert.IsTrue((bool)Invoke(mode, "QueueFreeWorkerPath", worker, finish));
                        Invoke(mode, "AdvanceWorkers", delta);
                        // 2026-12-15 (a pedido): walking is +10 % per upgrade for every role, cooks included (only their cooking is +6 %).
                        float expected = baseSpeed * (1f + level * .1f);
                        float actual = Vector2.Distance(start, Read<Vector2>(worker, "Position")) / (pixel * delta);
                        Assert.That(actual, Is.EqualTo(expected).Within(.01f), "Walking at speed level " + level + " for " + role);
                    }
                }
                Assert.AreEqual(0, Read<int>(mode, "SpeedUpgradeCost"));
                Assert.IsFalse((bool)Invoke(mode, "TryUpgradeSpeed"), "No purchase beyond the cap.");
            }
            finally { Invoke(mode, "Stop"); }
        }

        [TestCase(960f)]
        [TestCase(1356f * 540f / 610f)]
        public void ServingCrewWaitsAtMidBandWithQuarterSpanJitterAndReachableDrinkPickups(float logicalHeight)
        {
            object mode = CreateLosRedondosMode(logicalHeight, out _, out float px);
            Invoke(mode, "Begin");
            try
            {
                SetPrivate(mode, "coins", 10000);
                foreach (string role in new[] { "Cocacolero", "Fernetero" })
                    Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", Enum.Parse(RuntimeType("StreetWorkerRole"), role)));

                var stations = new Dictionary<string, object>();
                foreach (object station in (IList)Read<object>(mode, "PlacedStations"))
                    stations.Add(Read<object>(station, "Kind").ToString(), station);
                float tablesTop = Mathf.Max(Read<Rect>(stations["NormalTable"], "Bounds").yMax,
                    Read<Rect>(stations["PremiumTable"], "Bounds").yMax);
                Vector2 firstFencePoint = Read<Vector2[]>(Read<object>(mode, "RouteGeometry"), "Centerline")[0];
                MethodInfo serviceAnchor = mode.GetType().GetMethod("GetFanServiceAnchor", PrivateInstance,
                    null, new[] { typeof(Vector2) }, null);
                float fenceY = ((Vector2)serviceAnchor.Invoke(mode, new object[] { firstFencePoint })).y;
                Assert.Greater(fenceY, tablesTop);
                float middle = (fenceY + tablesTop) * .5f;
                float quarterSpan = (fenceY - tablesTop) * .25f;

                var columns = new HashSet<float>();
                foreach (object worker in (IList)Read<object>(mode, "Workers"))
                {
                    object role = Read<object>(worker, "Role");
                    string name = role.ToString();
                    if (name.StartsWith("Parrillero", StringComparison.Ordinal))
                    {
                        Assert.AreEqual(Read<Vector2>(worker, "PostPosition"), Invoke(mode, "WaitSpot", worker));
                        continue;
                    }
                    foreach (float jitter in new[] { -1f, 0f, 1f })
                    {
                        SetPrivate(worker, "WaitJitter", jitter);
                        Vector2 home = (Vector2)Invoke(mode, "WaitSpot", worker);
                        Assert.That(home.y, Is.EqualTo(middle + jitter * quarterSpan).Within(px * .2f), name);
                        if (jitter == 0f) Assert.IsTrue(columns.Add(home.x), "The serving crew gets separate columns.");

                        string[] drinkPickups = name == "Cocacolero" ? new[] { "CocaBarrel", "BeerBarrel" }
                            : name == "Fernetero" ? new[] { "FernetTable" } : Array.Empty<string>();
                        foreach (string station in drinkPickups)
                            Assert.IsTrue((bool)Invoke(mode, "TryBuildWorkerPath", worker, home,
                                Read<Vector2>(stations[station], "WorkPosition"), Rect.zero, null, role), name + " reaches " + station);
                    }
                }
                Assert.AreEqual(3, columns.Count);
            }
            finally { Invoke(mode, "Stop"); }
        }

        [TestCase(960f)]
        [TestCase(1356f * 540f / 610f)]
        public void LosRedondosIdleServingCrewKeepsTheSharedBandWhenPostsAreReassigned(float logicalHeight)
        {
            object mode = CreateLosRedondosMode(logicalHeight, out _, out float px);
            Invoke(mode, "Begin");
            try
            {
                SetPrivate(mode, "coins", 10000);
                foreach (string name in new[] { "Cocacolero", "Fernetero", "Cocacolero", "Cocacolero" })
                    Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", Enum.Parse(RuntimeType("StreetWorkerRole"), name)));

                // This is the same all-role pass the runtime uses to rebuild the posts after a reflow.
                Invoke(mode, "AssignAllRolePosts");
                int coca = 0, serving = 0;
                foreach (object worker in (IList)Read<object>(mode, "Workers"))
                {
                    string role = Read<object>(worker, "Role").ToString();
                    Vector2 actual = Read<Vector2>(worker, "Position");
                    if (role.StartsWith("Parrillero", StringComparison.Ordinal))
                    {
                        Assert.AreEqual(Read<Vector2>(worker, "PostPosition"), actual);
                        continue;
                    }
                    Assert.IsTrue((bool)worker.GetType().GetProperty("IsIdle", PrivateInstance).GetValue(worker), role);
                    Vector2 home = (Vector2)Invoke(mode, "WaitSpot", worker);
                    Assert.That(Vector2.Distance(actual, home), Is.LessThan(px * .2f), role + " must already be in the shared band.");
                    if (role == "Cocacolero")
                    {
                        coca++;
                        Assert.That(Vector2.Distance(actual, Read<Vector2>(worker, "PostPosition")),
                            Is.GreaterThan(px * .2f), "An idle drink worker must not stand at the barrel post.");
                    }
                    serving++;
                }
                Assert.AreEqual(3, coca);
                Assert.AreEqual(5, serving);
            }
            finally { Invoke(mode, "Stop"); }
        }

        [TestCase(960f)]
        [TestCase(1356f * 540f / 610f)]
        public void TwoFerneterosCanReachTheirTableAndDeliverWithAFullCrew(float logicalHeight)
        {
            object mode = CreateLosRedondosMode(logicalHeight, out _, out _);
            Invoke(mode, "Begin");
            try
            {
                SetPrivate(mode, "coins", 10000);
                Type roleType = RuntimeType("StreetWorkerRole");
                object fernet = Enum.Parse(roleType, "Fernetero");
                Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", fernet));
                var workers = (IList)Read<object>(mode, "Workers");
                foreach (var item in new[] { ("Parrillero", 2), ("Cocacolero", 3), ("ParrilleroPremium", 2), ("Mozo", 5) })
                {
                    object role = Enum.Parse(roleType, item.Item1);
                    int count = 0;
                    foreach (object worker in workers) if (Equals(Read<object>(worker, "Role"), role)) count++;
                    for (; count < item.Item2; count++) Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", role), item.Item1);
                }
                Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", fernet));
                object table = null;
                foreach (object station in (IList)Read<object>(mode, "PlacedStations"))
                    if (Read<object>(station, "Kind").ToString() == "FernetTable") table = station;
                Assert.IsNotNull(table);

                var fernetIds = new List<int>();
                foreach (object worker in workers)
                {
                    if (!Equals(Read<object>(worker, "Role"), fernet)) continue;
                    fernetIds.Add(Read<int>(worker, "Id"));
                    Vector2 home = (Vector2)Invoke(mode, "WaitSpot", worker);
                    Assert.IsTrue((bool)Invoke(mode, "TryBuildWorkerPath", worker, home,
                        Read<Vector2>(table, "WorkPosition"), Rect.zero, null, fernet),
                        "The assigned waiting spot must be connected to the real Fernet pickup.");
                }
                Assert.AreEqual(2, fernetIds.Count);

                // Put a burst of reachable Fernet-only orders on the entrance run so the second hire
                // cannot spend the whole test waiting merely because the first has no competition.
                SetPrivate(mode, "nextFanSpawnAt", float.PositiveInfinity);
                Vector2[] path = Read<Vector2[]>(mode, "fanRouteWaypoints");
                Type follower = RuntimeType("TowerDefenseFanRouteFollower");
                ConstructorInfo fanConstructor = RuntimeType("TowerDefenseFanState").GetConstructor(PrivateInstance,
                    null, new[] { typeof(int), follower, typeof(int[]), typeof(int[]) }, null);
                IList fans = (IList)Read<object>(mode, "Fans");
                for (int i = 0; i < 4; i++)
                {
                    object mover = Activator.CreateInstance(follower, new object[] { 100 + i, path, .12f });
                    Invoke(mover, "Advance", (4 + i * 2) * 1f);
                    fans.Add(fanConstructor.Invoke(new object[] { 100 + i, mover, new[] { 5 }, new[] { 1 } }));
                }
                EventInfo delivery = mode.GetType().GetEvent("DeliveryCompleted");
                Type receipt = delivery.EventHandlerType.GetGenericArguments()[0];
                var handler = GetType().GetMethod(nameof(RecordFernetDelivery), PrivateInstance).MakeGenericMethod(receipt)
                    .CreateDelegate(delivery.EventHandlerType, this);
                fernetDeliverers.Clear();
                delivery.AddEventHandler(mode, handler);
                for (int i = 0; i < 480 && fernetDeliverers.Count < 2; i++) Invoke(mode, "Step", .05f);
                delivery.RemoveEventHandler(mode, handler);
                CollectionAssert.AreEquivalent(fernetIds, fernetDeliverers, "Both hires must finish a real delivery.");
            }
            finally { Invoke(mode, "Stop"); }
        }

        private void RecordFernetDelivery<T>(T delivery)
        {
            if (Read<int>(delivery, "Product") == 5) fernetDeliverers.Add(Read<int>(delivery, "WorkerId"));
        }

        [TestCase("Camioneros-PlazaDeMayo", 3, false, new int[] { 0, 4 })]
        [TestCase("LaRenga-AutodromoBuenosAires", 7, false, new int[] { 0, 2, 4, 6 })]
        [TestCase("LosRedondos-Tandil", 11, true, new int[] { 0, 1, 2, 4, 5, 6 })]
        [TestCase("Peregrinacion-LujanMoreno", 14, true, new int[] { 0, 4 })]
        public void TowerDefenseSpecialtiesShareOneFanAndKeepExclusiveOwnershipAcrossTrips(
            string resource, int campaignPosition, bool active, int[] products)
        {
            object mode = CreateLiveTowerDefenseMode(resource, 960f, out _, out _);
            Type simulation = RuntimeType("StreetSimulation");
            int[] campaign = (int[])simulation.GetField("CampaignOrder", PublicStatic).GetValue(null);
            Assert.AreEqual(campaign[campaignPosition - 1], Read<int>(runtimeConfig, "SourceCampaignLevelId"));
            Invoke(mode, "Begin");
            try
            {
                object kitchen = Read<object>(mode, "Kitchen");
                int[] quantities = Array.ConvertAll(products, p => p == 0 || p == 4 || p == 5 ? 2 : 1);
                var roleByProduct = new Dictionary<int, object>();
                for (int i = 0; i < products.Length; i++)
                {
                    int product = products[i];
                    roleByProduct.Add(product, Invoke(mode, "GetDeliveryRole", product));
                    if (active && product < 4) SeedCookedSandwiches(kitchen, product, quantities[i]);
                }
                var roles = new HashSet<object>(roleByProduct.Values);
                PrepareCrews(mode, roles);
                object fan = InjectSpecialtyFan(mode, products, quantities);
                Invoke(mode, "DeliverWithinServiceRanges");
                var owners = new Dictionary<object, int>();
                foreach (object role in roles)
                {
                    int owner = (int)Invoke(fan, "GetReservation", role);
                    Assert.Greater(owner, 0, role + " must join the same fan in the first dispatch pass.");
                    owners.Add(role, owner);
                }
                Assert.AreEqual(roles.Count, new HashSet<int>(owners.Values).Count);
                int total = 0, sales = 0;
                foreach (int quantity in quantities) total += quantity;
                MethodInfo price = simulation.GetMethod("OfficialProductPrice", PublicStatic);
                for (int i = 0; i < products.Length; i++)
                    sales += quantities[i] * Mathf.RoundToInt((float)price.Invoke(null, new object[] { products[i] }));
                int openingCoins = Read<int>(mode, "Coins");
                var deliveries = new List<object>();
                WatchSpecialtyDeliveries(mode, deliveries);
                for (int i = 0; i < 1200 && !Read<bool>(fan, "OrderComplete"); i++)
                {
                    Invoke(mode, "Step", .05f);
                    AssertSingleOwnerPerRole(mode, fan, roles);
                }
                Assert.IsTrue(Read<bool>(fan, "OrderComplete"), resource);
                Assert.AreEqual(0, Read<int>(fan, "PendingUnits"));
                Assert.AreEqual(total, deliveries.Count);
                Assert.AreEqual(total, Read<int>(mode, "TotalDelivered"));
                Assert.AreEqual(1, Read<int>(mode, "CustomersAttended"));
                Assert.AreEqual(1, Read<int>(mode, "OrdersCompleted"));
                Assert.AreEqual(sales, Read<int>(mode, "CoinsEarned"));
                Assert.AreEqual(openingCoins + sales, Read<int>(mode, "Coins"));
                var units = new HashSet<int>();
                var soldByProduct = new int[7];
                int completeReceipts = 0;
                foreach (object delivery in deliveries)
                {
                    int product = Read<int>(delivery, "Product"), unit = Read<int>(delivery, "UnitId");
                    Assert.AreEqual(owners[roleByProduct[product]], Read<int>(delivery, "WorkerId"),
                        "The same specialist must make subsequent trips, including across products in the role.");
                    Assert.IsTrue(units.Add(unit), "A physical unit must not be delivered twice.");
                    Assert.IsNull(Invoke(kitchen, "Find", unit), "A sold unit must leave stock.");
                    soldByProduct[product]++;
                    if (Read<bool>(delivery, "CompletesOrder")) completeReceipts++;
                }
                for (int i = 0; i < products.Length; i++) Assert.AreEqual(quantities[i], soldByProduct[products[i]]);
                Assert.AreEqual(1, completeReceipts);
                foreach (object role in roles) Assert.AreEqual(0, Invoke(fan, "GetReservation", role));
            }
            finally { Invoke(mode, "Stop"); }
        }

        [Test]
        public void TowerDefenseMissingSandwichAndCancelledDrinkDoNotBlockOtherSpecialties()
        {
            object mode = CreateLosRedondosMode(960f, out _, out _);
            Invoke(mode, "Begin");
            try
            {
                object kitchen = Read<object>(mode, "Kitchen");
                object mozo = Invoke(mode, "GetDeliveryRole", 0), coca = Invoke(mode, "GetDeliveryRole", 4),
                    fernet = Invoke(mode, "GetDeliveryRole", 5);
                PrepareCrews(mode, new HashSet<object> { mozo, coca, fernet });
                Assert.AreEqual(0, Invoke(kitchen, "AvailableTableCount", 0, 0));
                object fan = InjectSpecialtyFan(mode, new[] { 0, 4, 5 }, new[] { 1, 1, 1 });
                Invoke(mode, "DeliverWithinServiceRanges");
                Assert.AreEqual(0, Invoke(fan, "GetReservation", mozo));
                int cocaId = (int)Invoke(fan, "GetReservation", coca), fernetId = (int)Invoke(fan, "GetReservation", fernet);
                Assert.Greater(cocaId, 0);
                Assert.Greater(fernetId, 0);
                foreach (object worker in (IList)Read<object>(mode, "Workers"))
                {
                    if (Read<int>(worker, "Id") != cocaId) continue;
                    Invoke(mode, "ReleaseFreeService", worker, fan);
                    Assert.AreEqual(0, Read<int>(worker, "PendingFanId"));
                    break;
                }
                Assert.AreEqual(0, Invoke(fan, "GetReservation", coca));
                Assert.AreEqual(fernetId, Invoke(fan, "GetReservation", fernet));
                Assert.AreEqual(3, Read<int>(fan, "PendingUnits"));
                var deliveries = new List<object>();
                WatchSpecialtyDeliveries(mode, deliveries);
                for (int i = 0; i < 800 && !deliveries.Exists(d => Read<int>(d, "Product") == 5); i++)
                    Invoke(mode, "Step", .05f);
                Assert.IsTrue(deliveries.Exists(d => Read<int>(d, "Product") == 5 && Read<int>(d, "WorkerId") == fernetId),
                    "The original Fernetero must finish its own assignment after the separate cancellation.");
            }
            finally { Invoke(mode, "Stop"); }
        }

        [Test]
        public void TowerDefenseFanExitClearsReservationsAndCarriedUnitsWithoutNewSales()
        {
            object mode = CreateLosRedondosMode(960f, out _, out _);
            Invoke(mode, "Begin");
            try
            {
                object kitchen = Read<object>(mode, "Kitchen");
                object coca = Invoke(mode, "GetDeliveryRole", 4), fernet = Invoke(mode, "GetDeliveryRole", 5);
                var roles = new HashSet<object> { coca, fernet };
                PrepareCrews(mode, roles);
                object fan = InjectSpecialtyFan(mode, new[] { 4, 5 }, new[] { 2, 2 });
                Invoke(mode, "DeliverWithinServiceRanges");
                var serving = new List<object>();
                foreach (object worker in (IList)Read<object>(mode, "Workers"))
                    if (Read<int>(worker, "PendingFanId") == Read<int>(fan, "Id")) serving.Add(worker);
                Assert.AreEqual(2, serving.Count);
                int heldId = 0;
                for (int i = 0; i < 160 && heldId == 0; i++)
                {
                    Invoke(mode, "Step", .05f);
                    foreach (object worker in serving) heldId = Math.Max(heldId, Read<int>(worker, "ServiceUnitId"));
                }
                Assert.Greater(heldId, 0, "Exercise loss after a physical unit is already held.");
                Assert.AreEqual("Carried", Read<object>(Invoke(kitchen, "Find", heldId), "Location").ToString());
                int sales = Read<int>(mode, "CoinsEarned"), delivered = Read<int>(mode, "TotalDelivered");
                object follower = Read<object>(fan, "RouteFollower");
                Invoke(follower, "Advance", 100000f);
                Invoke(mode, "Step", .05f);

                Assert.IsTrue(Read<bool>(mode, "HasLost"));
                Assert.AreEqual(sales, Read<int>(mode, "CoinsEarned"));
                Assert.AreEqual(delivered, Read<int>(mode, "TotalDelivered"));
                foreach (object role in roles) Assert.AreEqual(0, Invoke(fan, "GetReservation", role));
                foreach (object worker in serving)
                {
                    Assert.AreEqual(0, Read<int>(worker, "PendingFanId"));
                    Assert.AreEqual(0, Read<int>(worker, "ServiceUnitId"));
                }
                object returned = Invoke(kitchen, "Find", heldId);
                if (returned != null)
                {
                    Assert.AreEqual(0, Read<int>(returned, "WorkerId"));
                    Assert.AreEqual("Table", Read<object>(returned, "Location").ToString());
                }
            }
            finally { Invoke(mode, "Stop"); }
        }

        private static void SeedCookedSandwiches(object kitchen, int product, int count)
        {
            for (int i = 0; i < count; i++)
            {
                const int fixtureCookId = 10000;
                object unit = Invoke(kitchen, "ReserveCook", product, fixtureCookId);
                Assert.IsNotNull(unit);
                int id = Read<int>(unit, "Id");
                Assert.IsTrue((bool)Invoke(kitchen, "AdvanceCook", id, fixtureCookId, 100f, 1f));
                Assert.IsTrue((bool)Invoke(kitchen, "TakeCooked", id, fixtureCookId));
                Assert.IsTrue((bool)Invoke(kitchen, "DepositCooked", id, fixtureCookId));
            }
        }

        private static void PrepareCrews(object mode, HashSet<object> roles)
        {
            SetPrivate(mode, "coins", 10000);
            SetPrivate(mode, "stopSpawning", true);
            var workers = (IList)Read<object>(mode, "Workers");
            foreach (object role in roles)
            {
                int count = 0;
                foreach (object worker in workers) if (Equals(Read<object>(worker, "Role"), role)) count++;
                for (; count < 2; count++) Assert.IsTrue((bool)Invoke(mode, "TryHireAtPost", role), role.ToString());
            }
            // Let hires reach their authored posts without producing any stock before dispatch.
            for (int i = 0; i < 80; i++) Invoke(mode, "AdvanceWorkers", .05f);
        }

        private static object InjectSpecialtyFan(object mode, int[] products, int[] quantities)
        {
            const int id = 101;
            const float speed = .025f;
            Vector2[] waypoints = Read<Vector2[]>(mode, "fanRouteWaypoints");
            var geometry = Read<object>(mode, "RouteGeometry");
            float wantedX = Read<Rect>(mode, "WorkBounds").center.x;
            float wantedY = Read<Vector2[]>(geometry, "Centerline")[0].y;
            float distance = 0f, bestDistance = 0f, bestError = float.PositiveInfinity;
            for (int i = 1; i < waypoints.Length; i++)
            {
                Vector2 a = waypoints[i - 1], span = waypoints[i] - a;
                float length = span.magnitude;
                if (length <= 0f) continue;
                float t = Mathf.Clamp01(Vector2.Dot(new Vector2(wantedX, wantedY) - a, span) / span.sqrMagnitude);
                float error = (a + span * t - new Vector2(wantedX, wantedY)).sqrMagnitude;
                if (error < bestError) { bestError = error; bestDistance = distance + length * t; }
                distance += length;
            }
            Type followerType = RuntimeType("TowerDefenseFanRouteFollower");
            object follower = Activator.CreateInstance(followerType, new object[] { id, waypoints, speed });
            Invoke(follower, "Advance", bestDistance / speed);
            object fan = RuntimeType("TowerDefenseFanState").GetConstructor(PrivateInstance, null,
                new[] { typeof(int), followerType, typeof(int[]), typeof(int[]) }, null)
                .Invoke(new object[] { id, follower, products, quantities });
            ((IList)Read<object>(mode, "Fans")).Add(fan);
            return fan;
        }

        private static void AssertSingleOwnerPerRole(object mode, object fan, HashSet<object> roles)
        {
            foreach (object role in roles)
            {
                int assigned = 0;
                foreach (object worker in (IList)Read<object>(mode, "Workers"))
                    if (Equals(role, Read<object>(worker, "Role")) && Read<int>(worker, "PendingFanId") == Read<int>(fan, "Id"))
                        assigned++;
                Assert.LessOrEqual(assigned, 1, role.ToString());
            }
        }

        private static void WatchSpecialtyDeliveries(object mode, List<object> deliveries)
        {
            EventInfo signal = mode.GetType().GetEvent("DeliveryCompleted");
            Type receipt = signal.EventHandlerType.GetGenericArguments()[0];
            MethodInfo collect = typeof(LosRedondosRightLayoutTests).GetMethod(nameof(CollectSpecialtyDelivery),
                BindingFlags.NonPublic | BindingFlags.Static).MakeGenericMethod(receipt);
            signal.AddEventHandler(mode, collect.CreateDelegate(signal.EventHandlerType, deliveries));
        }

        private static void CollectSpecialtyDelivery<T>(List<object> deliveries, T delivery) => deliveries.Add(delivery);

        private sealed class OrderRollRandom : System.Random
        {
            private readonly int roll;
            private int product;
            public OrderRollRandom(int roll) => this.roll = roll;
            public override int Next(int maxValue) => maxValue == 100 ? roll : product++ % maxValue;
        }

        private object CreateLosRedondosMode(float logicalHeight, out object route, out float px)
            => CreateLiveTowerDefenseMode("LosRedondos-Tandil", logicalHeight, out route, out px);

        internal object CreateLiveTowerDefenseMode(string resource, float logicalHeight, out object route, out float px)
        {
            object config = Resources.Load("TowerDefense/" + resource);
            Assert.IsNotNull(config);
            cameraObject = new GameObject("Tower Defense layout test camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5f;
            camera.transform.position = new Vector3(0f, 0f, -10f);
            target = new RenderTexture(540, Mathf.RoundToInt(logicalHeight), 16);
            camera.targetTexture = target;
            object[] args = { config, camera, new Rect(0f, 0f, 540f, logicalHeight), 540f, logicalHeight,
                null, null, 0f, Vector2.zero, Vector2.zero, null };
            MethodInfo tryCreate = RuntimeType("TowerDefenseResponsiveLayout").GetMethod("TryCreate", PublicStatic);
            Assert.IsTrue((bool)tryCreate.Invoke(null, args), (string)args[10]);
            runtimeConfig = (UnityEngine.Object)args[5];
            route = args[6];
            px = (float)args[7];
            object balance = Activator.CreateInstance(RuntimeType("StreetBalance"));
            return Activator.CreateInstance(RuntimeType("TowerDefenseGameMode"),
                new[] { runtimeConfig, balance, route, (object)px, args[8], args[9] });
        }

        private static bool IsServed(object mode, Vector2[] waypoints, Vector2 point, object role, int zone)
        {
            Type followerType = RuntimeType("TowerDefenseFanRouteFollower");
            ConstructorInfo followerConstructor = followerType.GetConstructor(new[] { typeof(int), typeof(IReadOnlyList<Vector2>), typeof(float) });
            ConstructorInfo fanConstructor = RuntimeType("TowerDefenseFanState").GetConstructor(PrivateInstance, null,
                new[] { typeof(int), followerType, typeof(int[]), typeof(int[]) }, null);
            float progress = 0f;
            for (int i = 1; i < waypoints.Length; i++)
            {
                Vector2 a = waypoints[i - 1], b = waypoints[i];
                float length = Vector2.Distance(a, b);
                Vector2 ab = b - a;
                float t = length <= 0f ? 0f : Mathf.Clamp01(Vector2.Dot(point - a, ab) / (length * length));
                if (Vector2.Distance(a + ab * t, point) < 1e-4f) { progress += length * t; break; }
                progress += length;
            }
            object follower = followerConstructor.Invoke(new object[] { 1, waypoints, 1f });
            followerType.GetMethod("Advance", PublicInstance).Invoke(follower, new object[] { progress });
            object fan = fanConstructor.Invoke(new object[] { 1, follower, new[] { 0 }, new[] { 1 } });
            return (bool)mode.GetType().GetMethod("IsAdjacentToRoleArea", PrivateInstance).Invoke(mode, new[] { fan, role, (object)zone });
        }

        private static float Distance(Vector2 p, Vector2[] polyline)
        {
            float best = float.PositiveInfinity;
            for (int i = 1; i < polyline.Length; i++)
            {
                Vector2 a = polyline[i - 1], ab = polyline[i] - a;
                float t = ab.sqrMagnitude < 1e-12f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
            }
            return best;
        }

        private static object Clone(object route)
        {
            object copy = Activator.CreateInstance(route.GetType());
            foreach (FieldInfo field in route.GetType().GetFields(PublicInstance))
            {
                object value = field.GetValue(route);
                field.SetValue(copy, value is float[] array ? array.Clone() : value);
            }
            return copy;
        }

        private static Type RuntimeType(string name) => Type.GetType("HayChoriYPaty." + name + ", Assembly-CSharp", true);

        private static object Invoke(object target, string name, params object[] args)
        {
            foreach (MethodInfo method in target.GetType().GetMethods(PublicInstance | PrivateInstance))
                if (method.Name == name && method.GetParameters().Length == args.Length) return method.Invoke(target, args);
            Assert.Fail("Missing method " + name + " on " + target.GetType().Name);
            return null;
        }

        private static void SetField(object target, string name, object value) =>
            target.GetType().GetField(name, PublicInstance).SetValue(target, value);

        private static void SetPrivate(object target, string name, object value) =>
            target.GetType().GetField(name, PrivateInstance).SetValue(target, value);

        private static T Read<T>(object target, string name)
        {
            PropertyInfo property = target.GetType().GetProperty(name, PublicInstance);
            if (property != null) return (T)property.GetValue(target, null);
            FieldInfo field = target.GetType().GetField(name, PublicInstance | PrivateInstance);
            Assert.IsNotNull(field, "Expected " + name + " on " + target.GetType().Name + ".");
            return (T)field.GetValue(target);
        }
    }
}
