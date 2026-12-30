using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>A save made before the map had chosen names, previewed by a build that has them.</summary>
    internal sealed class WhenASaveIsFromBeforeChosenNames
    {
        [Test]
        public void ThenNobodyHasOne()
        {
            TestVariableMap before  = new TestVariableMap().Add("Money", MemoryBank.Persistent, VariableWidth.UInt, 0, 0, id: 2);
            TestVariableMap after   = ChosenNames.MapOf(ChosenNames.NAME_BYTES).Add("Money", MemoryBank.Persistent, VariableWidth.UInt, 0, 0, id: 2);
            ISaveStorage    storage = new FakeSaveStorage();

            storage.TryWrite(SaveFiles.FILE_NAME, SaveFiles.Holding(new byte[4], SaveLayouts.Write(before)));

            SavePreview preview = SaveFiles.Service(after, storage, out _).ReadPreview(SaveFiles.FILE_NAME);

            Assert.IsTrue(preview.CanLoad);
            Assert.IsNull(preview.ReadChosenName(ChosenNames.HERO));
        }
    }
}
