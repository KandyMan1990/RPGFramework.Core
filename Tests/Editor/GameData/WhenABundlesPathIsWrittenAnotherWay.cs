using NUnit.Framework;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A bundle another uses, its path in the quotes some folders' names need, or with the other slash.</summary>
    internal sealed class WhenABundlesPathIsWrittenAnotherWay
    {
        private TestBundleFolder m_Folder;

        [SetUp]
        public void SetUp()
        {
            m_Folder = new TestBundleFolder();
        }

        [TearDown]
        public void TearDown()
        {
            m_Folder.Delete();
        }

        [TestCase("'/Users/someone/Game: it''s one/Field/shared-2'", "'shared-2'")]
        [TestCase("\"/Users/someone/\\xC9lan/Field/shared-2\"", "\"shared-2\"")]
        [TestCase("D:/Games/Mine/Field/shared-2", "shared-2")]
        [TestCase("D:\\Games\\Mine\\Field\\shared-2", "shared-2")]
        public void ThenItIsStillNamedWithoutItsFolder(string path, string named)
        {
            m_Folder.Add("field-1", $"ManifestFileVersion: 0\nDependencies:\n- {path}\n");

            m_Folder.Tidy("field-1");

            StringAssert.EndsWith($"Dependencies:\n- {named}\n", m_Folder.Manifest("field-1"));
        }
    }
}
