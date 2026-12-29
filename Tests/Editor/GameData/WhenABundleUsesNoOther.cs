using NUnit.Framework;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>An arena's bundle, which uses no other, in a folder tidied after it was built.</summary>
    internal sealed class WhenABundleUsesNoOther
    {
        private const string MANIFEST = "ManifestFileVersion: 0\nAssets:\n- Assets/Arenas/Plains.prefab\nDependencies: []\n";

        private bool             m_Changed;
        private TestBundleFolder m_Folder;

        [SetUp]
        public void SetUp()
        {
            m_Folder = new TestBundleFolder();

            m_Folder.Add("arena-1", MANIFEST);

            m_Changed = m_Folder.Tidy("arena-1");
        }

        [TearDown]
        public void TearDown()
        {
            m_Folder.Delete();
        }

        [Test]
        public void ThenItsManifestIsAsItWas()
        {
            Assert.AreEqual(MANIFEST, m_Folder.Manifest("arena-1"));
        }

        [Test]
        public void ThenNothingChanged()
        {
            Assert.IsFalse(m_Changed);
        }
    }
}
