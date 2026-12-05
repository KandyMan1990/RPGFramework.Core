using System.IO;
using NUnit.Framework;
using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The spell loader asked for a file StreamingAssets does not hold, in the editor.</summary>
    internal sealed class WhenThereIsNoSpellFile
    {
        private ISpellDatabaseLoader m_Loader;

        [SetUp]
        public void SetUp()
        {
            m_Loader = new SpellDatabaseLoader(new FakeStreamingAssetLoader(null), "StreamingAssets/Spells.bin");
        }

        [Test]
        public void ThenLoadingSaysToExportTheSpells()
        {
            FileNotFoundException thrown = Assert.Throws<FileNotFoundException>(() => m_Loader.LoadAsync().GetAwaiter().GetResult());

            Assert.That(thrown.Message, Does.Contain("Export the spells"));
        }
    }
}
