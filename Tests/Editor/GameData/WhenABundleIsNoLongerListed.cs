using NUnit.Framework;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A folder of two bundles, tidied when one has been taken off its list.</summary>
    internal sealed class WhenABundleIsNoLongerListed
    {
        private const string MANIFEST = "ManifestFileVersion: 0\nDependencies: []\n";

        private bool             m_Changed;
        private TestBundleFolder m_Folder;

        [SetUp]
        public void SetUp()
        {
            m_Folder = new TestBundleFolder();

            m_Folder.Add("field-1", MANIFEST);
            m_Folder.Add("field-2", MANIFEST);

            m_Changed = m_Folder.Tidy("field-1");
        }

        [TearDown]
        public void TearDown()
        {
            m_Folder.Delete();
        }

        [Test]
        public void ThenOnlyTheOtherIsLeft()
        {
            CollectionAssert.AreEqual(new[] { "field-1", "field-1.manifest", "field-1.manifest.meta", "field-1.meta" }, m_Folder.Files);
        }

        [Test]
        public void ThenTheFolderChanged()
        {
            Assert.IsTrue(m_Changed);
        }
    }
}
