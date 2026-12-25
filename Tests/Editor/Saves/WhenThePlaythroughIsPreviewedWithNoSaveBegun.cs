using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// As the menus of a tutorial played from the Game Data window read it, the game still at the title: there is no current
    /// save yet.
    /// </summary>
    internal sealed class WhenThePlaythroughIsPreviewedWithNoSaveBegun
    {
        [Test]
        public void ThenItNamesNoFileAndIsNoAutosave()
        {
            TestVariableMap  map     = new TestVariableMap().Add("Gold", MemoryBank.Persistent, VariableWidth.UInt, 0, 300);
            ISaveDataService saves   = SaveFiles.Service(map, new FakeSaveStorage(), out _);
            SavePreview      preview = saves.PreviewPlaythrough();

            Assert.IsNull(preview.FileName);
            Assert.IsFalse(preview.IsAutosave);
        }
    }
}
