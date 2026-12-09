using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A database list searched for part of a name, in another case.</summary>
    internal sealed class WhenTheListIsSearched
    {
        private SerializedObject m_Database;
        private EntryListView    m_List;

        [SetUp]
        public void SetUp()
        {
            m_Database = TestItemEntries.Database("Potion", "HiPotion", "Ether");
            m_List     = TestItemEntries.List(m_Database, new FakeClipboard(), new FakeConfirmDialog(true), null);

            m_List.Search("potion");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database.targetObject);
        }

        [Test]
        public void ThenOnlyMatchingNamesShow()
        {
            CollectionAssert.AreEqual(new[] { 0, 1 }, m_List.Q<ListView>().itemsSource);
        }
    }
}
