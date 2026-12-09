using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A database list's Duplicate, on the first of two entries.</summary>
    internal sealed class WhenAnEntryIsDuplicated
    {
        private const string POTION = "Potion";
        private const string ETHER  = "Ether";

        private SerializedObject m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Database = TestItemEntries.Database(POTION, ETHER);

            EntryListView list = TestItemEntries.List(m_Database, new FakeClipboard(), new FakeConfirmDialog(true), null);

            list.Choose(0);
            list.Duplicate();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database.targetObject);
        }

        [Test]
        public void ThenItsCopyHasAFreeName()
        {
            Assert.AreEqual(POTION + "2", TestItemEntries.NameAt(m_Database, 1));
        }

        [Test]
        public void ThenItsCopyHoldsTheSameValues()
        {
            Assert.AreEqual(TestItemEntries.KindOf(POTION), TestItemEntries.KindAt(m_Database, 1));
        }
    }
}
