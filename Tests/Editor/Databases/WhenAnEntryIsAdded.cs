using NUnit.Framework;
using UnityEditor;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A database list's Add, where the new name is taken already.</summary>
    internal sealed class WhenAnEntryIsAdded
    {
        private SerializedObject m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Database = TestItemEntries.Database(TestItemEntries.NEW_NAME);

            TestItemEntries.List(m_Database, new FakeClipboard(), new FakeConfirmDialog(true), null).Add();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database.targetObject);
        }

        [Test]
        public void ThenItHasAFreeName()
        {
            Assert.AreEqual(TestItemEntries.NEW_NAME + "2", TestItemEntries.NameAt(m_Database, 1));
        }
    }
}
