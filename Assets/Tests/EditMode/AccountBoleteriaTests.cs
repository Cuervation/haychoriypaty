using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace HayChoriYPaty.Tests
{
    public sealed class AccountBoleteriaTests
    {
        private const BindingFlags PrivateStatic = BindingFlags.Static | BindingFlags.NonPublic;
        private static Type Session => Type.GetType("HayChoriYPaty.Cloud.FirebasePlayerSession, Assembly-CSharp", true);
        private static Type View => Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true);

        [TestCase("Play", "None", "ENTRÁ A LA CANCHA", true)]
        [TestCase("Profile", "None", "TU FICHA DE JUGADOR", true)]
        [TestCase("Play", "Offline", "SIN CONEXIÓN", false)]
        [TestCase("Profile", "Timeout", "GOOGLE ESTÁ TARDANDO", false)]
        [TestCase("Play", "Failed", "NO PUDIMOS INICIAR SESIÓN", false)]
        [TestCase("Play", "Expired", "VOLVÉ A INICIAR SESIÓN", true)]
        public void EntryAndRecoveryAlwaysOfferTheCorrectAction(string entry, string notice, string title, bool google)
        {
            MethodInfo factory = Session.GetMethod("LoginDialog", PrivateStatic);
            ParameterInfo[] parameters = factory.GetParameters();
            object dialog = factory.Invoke(null, new[] { Enum.Parse(parameters[0].ParameterType, entry), Enum.Parse(parameters[1].ParameterType, notice) });
            Assert.AreEqual(title, Field("Title"));
            Assert.AreEqual(google, Field("Google"));
            Assert.AreEqual(google ? "INICIAR SESIÓN CON GOOGLE" : "REINTENTAR", Field("PrimaryLabel"));
            Assert.AreEqual("VOLVER AL BARRIO", Field("BackLabel"));

            object Field(string name) => dialog.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(dialog);
        }

        [TestCase(false)]
        [TestCase(true)]
        public void GoogleCancellationIsNotAnErrorEvenWhenNetworkDrops(bool unreachable)
        {
            var classify = Session.GetMethod("ClassifyLoginFailure", PrivateStatic);
            Assert.AreEqual("None", classify.Invoke(null, new object[] { new OperationCanceledException(), unreachable }).ToString());
            Assert.AreEqual(unreachable ? "Offline" : "Timeout", classify.Invoke(null, new object[] { new TimeoutException(), unreachable }).ToString());
        }

        [TestCase(320, 568, 0, 0, 0, 352)]
        [TestCase(610, 1356, 14, 31, 58, 498)]
        [TestCase(1024, 768, 44, 23, 37, 498)]
        [TestCase(660, 540, 30, 20, 31, 498)]
        public void DialogAndHeaderFitInsideSafeArea(int width, int height, int left, int bottom, int top, int dialogHeight)
        {
            var safe = new Rect(left, bottom, width - 2 * left, height - bottom - top);
            Rect viewport = (Rect)View.GetMethod("BoleteriaViewport", PrivateStatic).Invoke(null, new object[] { safe, (float)height, (float)dialogHeight });
            Assert.AreEqual(safe.center.x, viewport.center.x, .01f);
            Assert.AreEqual(height - safe.center.y, viewport.center.y, .01f);
            Assert.Greater(viewport.width, 0f);
            Assert.GreaterOrEqual(viewport.xMin + .01f, safe.xMin);
            Assert.LessOrEqual(viewport.xMax - .01f, safe.xMax);
            Assert.GreaterOrEqual(viewport.yMin - 19f * viewport.width / 540f, top);
            Assert.LessOrEqual(viewport.yMax + 6f * viewport.width / 540f, height - bottom);
        }
    }
}
