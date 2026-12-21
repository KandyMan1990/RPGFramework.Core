using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Memory
{
    internal sealed class WhenAPauseBlinkIsChecked
    {
        [Test]
        public void ThenNoTimeIsRefused()
        {
            Assert.AreEqual(1, Problems(0f).Length);
        }

        [Test]
        public void ThenANegativeTimeIsRefused()
        {
            Assert.AreEqual(1, Problems(-0.3f).Length);
        }

        [Test]
        public void ThenAThirdOfASecondIsAccepted()
        {
            Assert.IsEmpty(Problems(0.3f));
        }

        private static string[] Problems(float seconds)
        {
            TestVariableMap map = new TestVariableMap().Add(CoreVariables.PAUSE_BLINK_SECONDS, MemoryBank.Session, VariableWidth.Float, 0, VariableDefaults.FromFloat(seconds));

            return Validation.Problems(map);
        }
    }
}
