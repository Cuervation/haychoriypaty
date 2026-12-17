using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    // 2026-12-15 (a pedido, opción 6 «Persiana metálica»): the profile sheet fits inside the shutter panel from an unfolded
    // foldable to 21:9 phones.
    public sealed class StreetProfilePersianaLayoutTests
    {
        private const BindingFlags Static = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
        private static readonly Type View = Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);
        private static Rect Bounds(string method, params object[] args) => (Rect)View.GetMethod(method, Static).Invoke(null, args);

        [TestCase(670f)]
        [TestCase(720f)]
        [TestCase(960f)]
        [TestCase(1170f)]
        [TestCase(1260f)]
        public void ProfileSheetPiecesFitInsideThePanelWithoutOverlapping(float height)
        {
            Rect panel = Bounds("PersianaPanelBounds", height), title = Bounds("ProfileTitleBounds", height);
            var pieces = new List<(string name, Rect rect)> { ("card", Bounds("ProfileCardBounds", height)), ("note", Bounds("ProfileNoteBounds", height)) };
            for (int i = 0; i < 4; i++) pieces.Add(("tile" + i, Bounds("ProfileTileBounds", height, i)));
            for (int i = 0; i < 2; i++) pieces.Add(("bar" + i, Bounds("ProfileBarBounds", height, i)));
            pieces.Add(("email", Bounds("ProfileEmailBounds", height)));
            pieces.Add(("sign out", Bounds("ProfileSignOutBounds", height)));
            foreach (var piece in pieces)
            {
                Assert.IsTrue(panel.Contains(piece.rect.min) && panel.Contains(piece.rect.max), piece.name + " inside the panel at " + height);
                Assert.GreaterOrEqual(piece.rect.yMin, title.yMax, piece.name + " under the title");
            }
            pieces.Add(("title", title));
            pieces.Add(("back", Bounds("BadgeBackBounds", height)));
            for (int a = 0; a < pieces.Count; a++)
            for (int b = a + 1; b < pieces.Count; b++)
                Assert.IsFalse(pieces[a].rect.Overlaps(pieces[b].rect), pieces[a].name + " overlaps " + pieces[b].name + " at " + height);
            Assert.GreaterOrEqual(Bounds("ProfileTileBounds", height, 0).height, 48f, "tiles stay readable");
            Assert.LessOrEqual(panel.yMax, Bounds("BadgeBackBounds", height).y, "the panel ends above VOLVER AL BARRIO");
        }

        [TestCase(670f)]
        [TestCase(960f)]
        [TestCase(1260f)]
        public void NameEditAndAvatarSitInsideThePlayerCard(float height)
        {
            Rect card = Bounds("ProfileCardBounds", height);
            Rect name = Bounds("ProfileNameBounds", height), edit = Bounds("ProfileEditBounds", height), field = Bounds("ProfileNameFieldBounds", height);
            Rect avatar = Bounds("PersianaAvatarBounds", card);
            foreach (Rect inner in new[] { name, edit, field, avatar })
                Assert.IsTrue(card.Contains(inner.min) && card.Contains(inner.max), "inside the card at " + height);
            Assert.IsFalse(name.Overlaps(edit));
            // The laurels reach about one medallion width to each side: the name starts after them.
            Assert.GreaterOrEqual(name.x, avatar.center.x + avatar.width);
            // Editing buttons replace the canchas card, inside the sheet and above the first tiles.
            Rect save = Bounds("ProfileSaveBounds", height), cancel = Bounds("ProfileCancelEditBounds", height);
            Assert.IsFalse(save.Overlaps(cancel));
            Assert.Less(save.yMax, Bounds("ProfileTileBounds", height, 0).yMax);
            Assert.Greater(save.y, card.yMax);
        }
    }
}
