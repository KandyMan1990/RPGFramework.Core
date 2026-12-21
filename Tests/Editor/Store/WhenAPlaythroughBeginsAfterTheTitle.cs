using NUnit.Framework;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>
    /// The clock stopped six tenths into a second, as the game goes back to the title, and started again for the next
    /// playthrough, which plays six tenths of a second.
    /// </summary>
    internal sealed class WhenAPlaythroughBeginsAfterTheTitle
    {
        private FakeFrameClock m_Clock;
        private IPlayTimeStore m_PlayTime;

        [SetUp]
        public void SetUp()
        {
            UpdateManager.ClearListeners();

            TestVariableMap map    = Clocks.Map();
            MemoryService   memory = TestMemory.Make(32);

            m_Clock    = new FakeFrameClock();
            m_PlayTime = new PlayTimeCounter(memory, map, m_Clock, new CountdownStore(memory, map));

            m_PlayTime.StartCounting();
            Frame(0.6f);
            m_PlayTime.StopCounting();
            m_PlayTime.StartCounting();
            Frame(0.6f);
        }

        [TearDown]
        public void TearDown()
        {
            m_PlayTime.StopCounting();

            UpdateManager.ClearListeners();
        }

        [Test]
        public void ThenTheLastPlaythroughsFractionIsLeftBehind()
        {
            Assert.AreEqual(0u, m_PlayTime.PlayTime);
        }

        private void Frame(float seconds)
        {
            m_Clock.Seconds = seconds;

            UpdateManager.UpdateListeners();
        }
    }
}
