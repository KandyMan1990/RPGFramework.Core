using NUnit.Framework;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A character named, then given a shorter name.</summary>
    internal sealed class WhenACharacterIsNamedAgain
    {
        private ChosenNames m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new ChosenNames();
            m_Names.Store.SetName(ChosenNames.HERO, "Robinson");
            m_Names.Store.SetName(ChosenNames.HERO, "Bob");
        }

        [Test]
        public void ThenTheLastNameIsRead()
        {
            Assert.AreEqual("Bob", m_Names.Read(ChosenNames.HERO));
        }

        [Test]
        public void ThenNoOtherRecordIsTaken()
        {
            m_Names.Store.SetName(ChosenNames.PET, "Rex");

            Assert.AreEqual("Rex", m_Names.Read(ChosenNames.PET));
        }
    }
}
