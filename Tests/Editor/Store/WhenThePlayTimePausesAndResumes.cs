using NUnit.Framework;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>
    /// A countdown of three seconds, and the clocks paused six tenths into a second and resumed, five seconds passing
    /// while they are held.
    /// </summary>
    internal sealed class WhenThePlayTimePausesAndResumes
    {
        private FakeFrameClock  m_Clock;
        private IPlayTimeStore  m_PlayTime;
        private ICountdownStore m_Countdown;

        [SetUp]
        public void SetUp()
        {
            UpdateManager.ClearListeners();

            TestVariableMap map    = Clocks.Map();
            MemoryService   memory = TestMemory.Make(32);

            m_Clock     = new FakeFrameClock();
            m_Countdown = new CountdownStore(memory, map);
            m_PlayTime  = new PlayTimeCounter(memory, map, m_Clock, m_Countdown);

            m_Countdown.SetSeconds(3);

            m_PlayTime.StartCounting();
            Frame(0.6f);
            m_PlayTime.PauseCounting();
            Frame(5f);
            m_PlayTime.ResumeCounting();
            Frame(0.6f);
        }

        [TearDown]
        public void TearDown()
        {
            m_PlayTime.StopCounting();

            UpdateManager.ClearListeners();
        }

        [Test]
        public void ThenNoFractionIsLost()
        {
            Assert.AreEqual(1u, m_PlayTime.PlayTime);
        }

        [Test]
        public void ThenTheCountdownLosesNoneEither()
        {
            Assert.AreEqual(2u, m_Countdown.Seconds);
        }

        private void Frame(float seconds)
        {
            m_Clock.Seconds = seconds;

            UpdateManager.UpdateListeners();
        }
    }
}
