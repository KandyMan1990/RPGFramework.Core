using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Delete on the first of two entries, which nothing names, answered Yes.</summary>
    internal sealed class WhenAnEntryIsDeleted
    {
        private SerializedObject  m_Database;
        private FakeConfirmDialog m_Dialog;

        [SetUp]
        public void SetUp()
        {
            m_Database = TestItemEntries.Database("Potion", "Ether");
            m_Dialog   = new FakeConfirmDialog(true);

            EntryListView list = TestItemEntries.List(m_Database, new FakeClipboard(), m_Dialog, null);

            list.Choose(0);
            list.Delete();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database.targetObject);
        }

        [Test]
        public void ThenItAsksFirst()
        {
            Assert.IsTrue(m_Dialog.Asked);
        }

        [Test]
        public void ThenItIsGone()
        {
            Assert.AreEqual("Ether", TestItemEntries.NameAt(m_Database, 0));
        }
    }
}
