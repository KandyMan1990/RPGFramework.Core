using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>
    /// The player's message speed setting turned into characters a second, over a range of 22.5 to 52.5, whether a press
    /// finishes the typing, the game's policy, false by default, and the seconds a window takes to open, a quarter.
    /// </summary>
    internal sealed class WhenTheMessageSpeedIsSet
    {
        private const ushort PRESS_FINISHES_TYPING = 8;

        private IMessageSpeedStore m_Store;
        private MemoryService      m_Memory;

        [SetUp]
        public void SetUp()
        {
            TestVariableMap map = new TestVariableMap().Add(CoreVariables.MESSAGE_SPEED_SLOWEST, MemoryBank.Session, VariableWidth.Float, 0, VariableDefaults.FromFloat(22.5f))
                                                       .Add(CoreVariables.MESSAGE_SPEED_FASTEST, MemoryBank.Session, VariableWidth.Float, 4, VariableDefaults.FromFloat(52.5f))
                                                       .Add(CoreVariables.PRESS_FINISHES_TYPING, MemoryBank.Session, VariableWidth.Bool,  PRESS_FINISHES_TYPING, 0)
                                                       .Add(CoreVariables.MESSAGE_WINDOW_SECONDS, MemoryBank.Session, VariableWidth.Float, 12, VariableDefaults.FromFloat(0.25f));

            m_Memory = TestMemory.Make(16);

            VariableDefaults.Write(m_Memory, map, MemoryBank.Session);

            m_Store = new MessageSpeedStore(m_Memory, map);
        }

        [Test]
        public void ThenTheLeftIsTheSlowest()
        {
            Assert.AreEqual(22.5f, m_Store.GetCharactersPerSecond(0f));
        }

        [Test]
        public void ThenTheRightIsTheFastest()
        {
            Assert.AreEqual(52.5f, m_Store.GetCharactersPerSecond(1f));
        }

        [Test]
        public void ThenTheMiddleIsHalfway()
        {
            Assert.AreEqual(37.5f, m_Store.GetCharactersPerSecond(0.5f));
        }

        [Test]
        public void ThenAPressLeavesTheTypingByDefault()
        {
            Assert.IsFalse(m_Store.PressFinishesTyping);
        }

        [Test]
        public void ThenAPressFinishesItWhereTheGameSays()
        {
            ((IMemoryService)m_Memory).WriteBool(MemoryBank.Session, PRESS_FINISHES_TYPING, true);

            Assert.IsTrue(m_Store.PressFinishesTyping);
        }

        [Test]
        public void ThenAWindowTakesTheGamesSeconds()
        {
            Assert.AreEqual(0.25f, m_Store.WindowSeconds);
        }
    }
}
