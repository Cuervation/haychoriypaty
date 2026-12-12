#if UNITY_EDITOR
using NUnit.Framework;
namespace HayChoriYPaty.Tests
{
    [SetUpFixture]
    public sealed class CloudPlayModeTestSetup
    {
        private bool previous, previousRepeat;
        private static System.Reflection.FieldInfo Repeat => System.Type.GetType("HayChoriYPaty.StreetView, Assembly-CSharp", true)
            .GetField("RepeatTutorialsForTesting", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic);
        private static System.Reflection.FieldInfo Gate => System.Type.GetType("HayChoriYPaty.StreetGame, Assembly-CSharp", true).GetField("AllowEditorTestInitialization");
        [OneTimeSetUp] public void EnableLocalTestPersistence()
        {
            previous = (bool)Gate.GetValue(null);
            previousRepeat = (bool)Repeat.GetValue(null);
            Gate.SetValue(null, true);
            // Keep automated tests deterministic; only explicit QA tests opt in to repeat.
            Repeat.SetValue(null, false);
        }

        [OneTimeTearDown] public void RestoreProductionGate()
        {
            Gate.SetValue(null, previous);
            Repeat.SetValue(null, previousRepeat);
        }
    }
}
#endif
