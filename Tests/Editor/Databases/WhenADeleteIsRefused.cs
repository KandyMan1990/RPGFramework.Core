using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Delete on an entry, answered No.</summary>
    internal sealed class WhenADeleteIsRefused
    {
        private const string POTION = "Potion";

        private SerializedObject m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Database = TestItemEntries.Database(POTION, "Ether");

            EntryListView list = TestItemEntries.List(m_Database, new FakeClipboard(), new FakeConfirmDialog(false), null);

            list.Choose(0);
            list.Delete();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database.targetObject);
        }

        [Test]
        public void ThenTheEntryStays()
        {
            Assert.AreEqual(POTION, TestItemEntries.NameAt(m_Database, 0));
        }
    }
}
