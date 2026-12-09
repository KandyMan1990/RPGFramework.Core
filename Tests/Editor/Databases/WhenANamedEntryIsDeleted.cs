using System;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Delete on an entry something else names.</summary>
    internal sealed class WhenANamedEntryIsDeleted
    {
        private const string SLIME  = "Slime";
        private const string NAMING = "the enemy group Slimes";

        private SerializedObject  m_Database;
        private FakeConfirmDialog m_Dialog;

        [SetUp]
        public void SetUp()
        {
            m_Database = TestItemEntries.Database(SLIME, "Bat");
            m_Dialog   = new FakeConfirmDialog(true);

            EntryListView list = TestItemEntries.List(m_Database, new FakeClipboard(), m_Dialog, NamedBy);

            list.Choose(0);
            list.Remove();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database.targetObject);
        }

        [Test]
        public void ThenTheQuestionSaysWhatNamesIt()
        {
            StringAssert.Contains(NAMING, m_Dialog.Message);
        }

        private static string[] NamedBy(string name) => name == SLIME ? new[] { NAMING } : Array.Empty<string>();
    }
}
