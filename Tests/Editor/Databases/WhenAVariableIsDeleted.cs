using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Delete on a variable a field's script reads.</summary>
    internal sealed class WhenAVariableIsDeleted
    {
        private const string READER = "the field TestField1's script Shopkeeper.Talk";

        private VariableMapAsset  m_Map;
        private FakeConfirmDialog m_Dialog;

        [SetUp]
        public void SetUp()
        {
            m_Map    = TestVariables.Map("Gold", "Potions");
            m_Dialog = new FakeConfirmDialog(true);

            EntryListView list = TestVariables.List(m_Map, m_Dialog, new FakeVariableReaders("Gold", READER));

            list.Choose(0);
            list.Remove();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Map);
        }

        [Test]
        public void ThenTheQuestionSaysWhatReadsIt()
        {
            StringAssert.Contains("Gold is read by " + READER, m_Dialog.Message);
        }
    }
}
