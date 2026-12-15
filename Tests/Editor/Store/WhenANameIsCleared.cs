using NUnit.Framework;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Two characters named, taking both records, and the first's name cleared.</summary>
    internal sealed class WhenANameIsCleared
    {
        private ChosenNames m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new ChosenNames();
            m_Names.Store.SetName(ChosenNames.HERO, "Bob");
            m_Names.Store.SetName(ChosenNames.PET,  "Rex");
            m_Names.Store.ClearName(ChosenNames.HERO);
        }

        [Test]
        public void ThenTheCharacterHasNone()
        {
            Assert.IsNull(m_Names.Read(ChosenNames.HERO));
        }

        [Test]
        public void ThenAnotherCharacterKeepsTheirs()
        {
            Assert.AreEqual("Rex", m_Names.Read(ChosenNames.PET));
        }

        [Test]
        public void ThenTheRecordIsFree()
        {
            m_Names.Store.SetName(ChosenNames.RIVAL, "Max");

            Assert.AreEqual("Max", m_Names.Read(ChosenNames.RIVAL));
        }

        [Test]
        public void ThenClearingItAgainChangesNothing()
        {
            m_Names.Store.ClearName(ChosenNames.HERO);

            Assert.AreEqual("Rex", m_Names.Read(ChosenNames.PET));
        }
    }
}
