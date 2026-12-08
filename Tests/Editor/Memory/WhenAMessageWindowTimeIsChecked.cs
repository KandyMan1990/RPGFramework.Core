using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Memory
{
    internal sealed class WhenAMessageWindowTimeIsChecked
    {
        [Test]
        public void ThenANegativeTimeIsRefused()
        {
            Assert.AreEqual(1, Problems(-0.25f).Length);
        }

        [Test]
        public void ThenNoTimeIsAccepted()
        {
            Assert.IsEmpty(Problems(0f));
        }

        [Test]
        public void ThenAQuarterOfASecondIsAccepted()
        {
            Assert.IsEmpty(Problems(0.25f));
        }

        private static string[] Problems(float seconds)
        {
            TestVariableMap map = new TestVariableMap().Add(CoreVariables.MESSAGE_WINDOW_SECONDS, MemoryBank.Session, VariableWidth.Float, 0, VariableDefaults.FromFloat(seconds));

            return Validation.Problems(map);
        }
    }
}
