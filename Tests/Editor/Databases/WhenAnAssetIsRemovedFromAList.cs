using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Transitions;
using UnityEditor;

namespace RPGFramework.Core.Tests.Databases
{
    internal sealed class WhenAnAssetIsRemovedFromAList
    {
        private const string FADE = "Fade";

        private SerializedObject  m_Database;
        private FakeConfirmDialog m_Dialog;

        [SetUp]
        public void SetUp()
        {
            TestTransitions.MakeFolder();

            m_Database = TestTransitions.Database(TestTransitions.Saved<ColourTransition>(FADE));
            m_Dialog   = new FakeConfirmDialog(true);

            EntryListView list = TestTransitions.List(m_Database, m_Dialog);

            list.Choose(0);
            list.Remove();
        }

        [TearDown]
        public void TearDown()
        {
            TestTransitions.DeleteFolder();
        }

        [Test]
        public void ThenItIsOffTheList()
        {
            Assert.AreEqual(0, TestTransitions.Count(m_Database));
        }

        [Test]
        public void ThenTheAssetIsKept()
        {
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<ColourTransition>(TestTransitions.PathOf(FADE)));
        }

        [Test]
        public void ThenTheQuestionSaysSo()
        {
            StringAssert.Contains("kept", m_Dialog.Message);
        }
    }
}
