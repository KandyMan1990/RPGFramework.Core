using System.Text;
using NUnit.Framework;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>A save holding a name that fills its record, three letters of three bytes each, previewed by later builds.</summary>
    internal sealed class WhenASaveHoldsAChosenName
    {
        private ISaveStorage m_Storage;

        [SetUp]
        public void SetUp()
        {
            TestVariableMap    map   = ChosenNames.MapOf(ChosenNames.NAME_BYTES);
            VariableDefinition names = map[0];
            byte[]             bank  = new byte[names.EndOffset];

            bank[names.Offset]     = 0x11;
            bank[names.Offset + 1] = 0x11;
            Encoding.UTF8.GetBytes("さくら").CopyTo(bank, names.Offset + sizeof(ulong));

            m_Storage = new FakeSaveStorage();
            m_Storage.TryWrite(SaveFiles.FILE_NAME, SaveFiles.Holding(bank, SaveLayouts.Write(map)));
        }

        [Test]
        public void ThenThePreviewReadsIt()
        {
            Assert.AreEqual("さくら", PreviewedWith(ChosenNames.NAME_BYTES).ReadChosenName(ChosenNames.HERO));
        }

        [Test]
        public void ThenLongerNamesStillReadIt()
        {
            Assert.AreEqual("さくら", PreviewedWith(ChosenNames.NAME_BYTES + 3).ReadChosenName(ChosenNames.HERO));
        }

        [Test]
        public void ThenALetterShorterNamesCutShortIsLeftOut()
        {
            Assert.AreEqual("さく", PreviewedWith(ChosenNames.NAME_BYTES - 1).ReadChosenName(ChosenNames.HERO));
        }

        private SavePreview PreviewedWith(int nameBytes)
        {
            return SaveFiles.Service(ChosenNames.MapOf(nameBytes), m_Storage, out _).ReadPreview(SaveFiles.FILE_NAME);
        }
    }
}
