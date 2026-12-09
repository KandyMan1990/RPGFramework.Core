using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Two entries copied from one database and pasted into another, which holds one of their names already.</summary>
    internal sealed class WhenEntriesAreCopiedAndPasted
    {
        private const string POTION = "Potion";
        private const string ETHER  = "Ether";

        private SerializedObject m_From;
        private SerializedObject m_To;

        [SetUp]
        public void SetUp()
        {
            FakeClipboard     clipboard = new FakeClipboard();
            FakeConfirmDialog dialog    = new FakeConfirmDialog(true);

            m_From = TestItemEntries.Database(POTION, ETHER);
            m_To   = TestItemEntries.Database(POTION);

            EntryListView from = TestItemEntries.List(m_From, clipboard, dialog, null);
            EntryListView to   = TestItemEntries.List(m_To, clipboard, dialog, null);

            from.Choose(0, 1);
            from.Copy();
            to.Paste();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_From.targetObject);
            Object.DestroyImmediate(m_To.targetObject);
        }

        [Test]
        public void ThenEachHoldsTheSameValues()
        {
            Assert.AreEqual(TestItemEntries.KindOf(POTION), TestItemEntries.KindAt(m_To, 1));
            Assert.AreEqual(TestItemEntries.KindOf(ETHER), TestItemEntries.KindAt(m_To, 2));
        }

        [Test]
        public void ThenATakenNameIsMadeFree()
        {
            Assert.AreEqual(POTION + "2", TestItemEntries.NameAt(m_To, 1));
        }
    }
}
