using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    // 2026-12-15 (a pedido, opción 2 «Chapa de madera»): the profile sheet fits from an unfolded foldable to 21:9 phones.
    public sealed class StreetProfileChapaLayoutTests
    {
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly Type View = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
        private static Rect Bounds(string method, params object[] args) => (Rect)View.GetMethod(method, Static).Invoke(null, args);

        [TestCase(670f)]
        [TestCase(720f)]
        [TestCase(960f)]
        [TestCase(1170f)]
        [TestCase(1260f)]
        public void ProfileSheetPiecesFitWithoutOverlapping(float height)
        {
            float width = (float)View.GetField("W", Static).GetValue(null);
            var pieces = new List<(string name, Rect rect)> { ("chapa", Bounds("ProfileChapaBounds", height)), ("note", Bounds("ProfileNoteBounds", height)) };
            for (int i = 0; i < 4; i++) pieces.Add(("tile" + i, Bounds("ProfileTileBounds", height, i)));
            for (int i = 0; i < 2; i++) pieces.Add(("bar" + i, Bounds("ProfileBarBounds", height, i)));
            Rect email = Bounds("ProfileEmailBounds", height);
            pieces.Add(("email label", new Rect(email.x, email.y - 28f, email.width, 24f)));
            pieces.Add(("email", email));
            pieces.Add(("sign out", Bounds("ProfileSignOutBounds", height)));
            pieces.Add(("back", Bounds("BadgeBackBounds", height)));
            foreach (var piece in pieces)
            {
                Assert.GreaterOrEqual(piece.rect.xMin, 0f, piece.name);
                Assert.LessOrEqual(piece.rect.xMax, width + .5f, piece.name);
                Assert.GreaterOrEqual(piece.rect.yMin, 66f, piece.name + " under the title");
                Assert.LessOrEqual(piece.rect.yMax, height, piece.name);
            }
            for (int a = 0; a < pieces.Count; a++)
            for (int b = a + 1; b < pieces.Count; b++)
                Assert.IsFalse(pieces[a].rect.Overlaps(pieces[b].rect), pieces[a].name + " overlaps " + pieces[b].name + " at " + height);
            Assert.GreaterOrEqual(Bounds("ProfileTileBounds", height, 0).height, 48f, "tiles stay readable");
        }

        [Test]
        public void NameAndAvatarSitInsideTheChapa()
        {
            Rect chapa = Bounds("ProfileChapaBounds", 960f);
            Rect plate = Bounds("ChapaPlate", chapa), porthole = Bounds("ChapaPorthole", chapa), upper = Bounds("ChapaUpper", chapa);
            foreach (Rect inner in new[] { plate, porthole, upper })
                Assert.IsTrue(chapa.Contains(inner.min) && chapa.Contains(inner.max));
            Assert.IsFalse(plate.Overlaps(porthole));
            Assert.IsFalse(plate.Overlaps(upper));
            Assert.AreEqual(Bounds("ProfileNameBounds", 960f), plate);
            // Editing buttons replace the first row of planks, inside the sheet.
            Rect save = Bounds("ProfileSaveBounds", 960f), cancel = Bounds("ProfileCancelEditBounds", 960f);
            Assert.IsFalse(save.Overlaps(cancel));
            Assert.Less(save.yMax, Bounds("ProfileBarBounds", 960f, 0).y);
        }
    }
}
