using System;
using NUnit.Framework;

namespace RPGFramework.Core.Tests.Saves
{
    internal sealed class WhenAPlaythroughIsPutAsideForADamagedSave
    {
        private PlaythroughWithClocks m_Playthrough;

        [SetUp]
        public void SetUp()
        {
            m_Playthrough = new PlaythroughWithClocks();

            byte[] save = m_Playthrough.MadeUpSave();

            Array.Resize(ref save, save.Length / 2);

            m_Playthrough.Aside.PutAside(save);
        }

        [TearDown]
        public void TearDown()
        {
            m_Playthrough.Close();
        }

        [Test]
        public void ThenEveryVariableIsAtItsDefault()
        {
            Assert.AreEqual(PlaythroughWithClocks.DEFAULT_GOLD, m_Playthrough.Gold);
        }

        [Test]
        public void ThenThePlaythroughIsStillPutBack()
        {
            m_Playthrough.Aside.PutBack();

            Assert.AreEqual(PlaythroughWithClocks.GOLD, m_Playthrough.Gold);
        }
    }
}
