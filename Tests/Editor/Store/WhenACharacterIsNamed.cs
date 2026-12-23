using NUnit.Framework;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>A name filling every byte a record has, three letters of three bytes each.</summary>
    internal sealed class WhenACharacterIsNamed
    {
        private ChosenNames m_Names;

        [SetUp]
        public void SetUp()
        {
            m_Names = new ChosenNames();
            m_Names.Store.SetName(ChosenNames.HERO, "さくら");
        }

        [Test]
        public void ThenThePreviewReadsIt()
        {
            Assert.AreEqual("さくら", m_Names.Read(ChosenNames.HERO));
        }

        [Test]
        public void ThenTheGameReadsIt()
        {
            Assert.IsTrue(m_Names.Store.TryGetName(ChosenNames.HERO, out string name));
            Assert.AreEqual("さくら", name);
        }

        [Test]
        public void ThenAnotherCharacterHasNone()
        {
            Assert.IsFalse(m_Names.Store.TryGetName(ChosenNames.PET, out string _));
            Assert.IsNull(m_Names.Read(ChosenNames.PET));
        }

        [Test]
        public void ThenTheLongestNameIsTheMaps()
        {
            Assert.AreEqual(ChosenNames.NAME_BYTES, m_Names.Store.MaximumBytes);
        }
    }
}
