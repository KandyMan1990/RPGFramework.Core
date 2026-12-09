using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Transitions;
using UnityEditor;

namespace RPGFramework.Core.Tests.Databases
{
    internal sealed class WhenATransitionIsAdded
    {
        private const string FADE        = "Fade";
        private const string SUBTRACTIVE = "Subtractive Transition";
        private const string TAKEN       = nameof(SubtractiveTransition);

        private SerializedObject m_Database;

        // A file of the new transition's name is already beside the one chosen, though not on the list.
        [SetUp]
        public void SetUp()
        {
            TestTransitions.MakeFolder();
            TestTransitions.Saved<SubtractiveTransition>(TAKEN);

            m_Database = TestTransitions.Database(TestTransitions.Saved<ColourTransition>(FADE));

            EntryListView list = TestTransitions.List(m_Database, new FakeConfirmDialog(true));

            list.Choose(0);
            list.Add(TestTransitions.KindOf(SUBTRACTIVE));
        }

        [TearDown]
        public void TearDown()
        {
            TestTransitions.DeleteFolder();
        }

        [Test]
        public void ThenItIsOfTheTypeChosen()
        {
            Assert.IsNotNull(TestTransitions.At(m_Database, 1) as SubtractiveTransition);
        }

        [Test]
        public void ThenItHasAFreeName()
        {
            Assert.AreEqual(TAKEN + "2", TestTransitions.At(m_Database, 1).name);
        }

        [Test]
        public void ThenItIsBesideTheOneChosen()
        {
            Assert.AreEqual(TestTransitions.PathOf(TAKEN + "2"), AssetDatabase.GetAssetPath(TestTransitions.At(m_Database, 1)));
        }
    }
}
