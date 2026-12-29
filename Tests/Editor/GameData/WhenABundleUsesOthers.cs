using NUnit.Framework;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A field's bundle that uses two shared ones, in a folder tidied after it was built.</summary>
    internal sealed class WhenABundleUsesOthers
    {
        private const string BEFORE = "ManifestFileVersion: 0\nAssets:\n- Assets/Fields/Town.prefab\nDependencies:\n";

        private bool             m_Changed;
        private TestBundleFolder m_Folder;

        [SetUp]
        public void SetUp()
        {
            m_Folder = new TestBundleFolder();

            m_Folder.Add("field-1", BEFORE + "- /Users/someone/My Game/Assets/StreamingAssets/Field/shared-2\n- /Users/someone/My Game/Assets/StreamingAssets/Field/shared-3\n");

            m_Changed = m_Folder.Tidy("field-1");
        }

        [TearDown]
        public void TearDown()
        {
            m_Folder.Delete();
        }

        [Test]
        public void ThenItsManifestNamesThemWithoutTheirFolder()
        {
            StringAssert.EndsWith("Dependencies:\n- shared-2\n- shared-3\n", m_Folder.Manifest("field-1"));
        }

        [Test]
        public void ThenTheRestOfItsManifestIsAsItWas()
        {
            StringAssert.StartsWith(BEFORE, m_Folder.Manifest("field-1"));
        }

        [Test]
        public void ThenTheFolderChanged()
        {
            Assert.IsTrue(m_Changed);
        }

        [Test]
        public void ThenTidyingItAgainChangesNothing()
        {
            Assert.IsFalse(m_Folder.Tidy("field-1"));
        }
    }
}
