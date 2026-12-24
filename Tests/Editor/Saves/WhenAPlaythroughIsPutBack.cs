using NUnit.Framework;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// A playthrough put aside for a made-up save, whose gold is spent and a setting changed while five seconds pass, then
    /// put back and six tenths of a second more played.
    /// </summary>
    internal sealed class WhenAPlaythroughIsPutBack
    {
        private const byte CHANGED_SETTING = 9;

        private PlaythroughWithClocks m_Playthrough;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithClocks();

            m_Playthrough.Aside.PutAside(m_Playthrough.MadeUpSave());
            m_Playthrough.Gold = 0;
            m_Playthrough.Memory.WriteByte(MemoryBank.Settings, 0, CHANGED_SETTING);
            m_Playthrough.Pass(5f);

            m_Playthrough.Aside.PutBack();
            m_Playthrough.Pass(0.6f);
        }

        [TearDown]
        public void TearDown()
        {
            m_Playthrough.Close();
        }

        [Test]
        public void ThenItsValuesAreAsTheyWere()
        {
            Assert.AreEqual(PlaythroughWithClocks.GOLD, m_Playthrough.Gold);
        }

        [Test]
        public void ThenWhatHappenedThisSessionIsRemembered()
        {
            Assert.IsTrue(m_Playthrough.Heard);
        }

        [Test]
        public void ThenASettingChangedMeanwhileStaysChanged()
        {
            Assert.AreEqual(CHANGED_SETTING, m_Playthrough.Setting);
        }

        [Test]
        public void ThenThePlayTimeGoesOnFromWhereItWasHeld()
        {
            Assert.AreEqual(1u, m_Playthrough.PlayTime.PlayTime);
        }

        [Test]
        public void ThenSoDoesTheCountdown()
        {
            Assert.AreEqual(PlaythroughWithClocks.COUNTDOWN - 1, m_Playthrough.Countdown.Seconds);
        }
    }
}
