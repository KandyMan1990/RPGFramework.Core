using NUnit.Framework;
using RPGFramework.Core.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex's entries listed as its inspector lists them, the Bestiary's next element 4.</summary>
    internal sealed class WhenAnEntryIsMade
    {
        private const int SLIME = 2;

        private CodexDatabaseAsset m_Asset;
        private SerializedObject   m_Codex;
        private CodexEntries       m_List;
        private IEntryList         m_Entries;

        [SetUp]
        public void SetUp()
        {
            m_Asset   = CodexAuthoring.Usual();
            m_Codex   = new SerializedObject(m_Asset);
            m_List    = new CodexEntries(m_Codex);
            m_Entries = m_List;

            m_Codex.FindProperty(CodexDatabaseAsset.CATEGORIES).GetArrayElementAtIndex(2).FindPropertyRelative(CodexCategoryEntry.NEXT_ELEMENT).intValue = 4;
            m_Codex.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsGivenItsCategorysNextElement()
        {
            int[] added = Add();

            Assert.That(new[] { CategoryAt(added[0]), ElementAt(added[0]).ToString() }, Is.EqualTo(new[] { CodexAuthoring.BESTIARY, "4" }));
        }

        [Test]
        public void ThenTheNextIsGivenAfterIt()
        {
            int[] first  = Add();
            int[] second = m_Entries.Add(0, first[0] + 1);

            m_Codex.ApplyModifiedPropertiesWithoutUndo();

            Assert.That(ElementAt(second[0]), Is.EqualTo(5));
        }

        [Test]
        public void ThenADeletedEntrysElementIsNotGivenAgain()
        {
            int[] added = Add();

            m_Entries.Remove(added);
            m_Codex.ApplyModifiedPropertiesWithoutUndo();

            Assert.That(ElementAt(Add()[0]), Is.EqualTo(5));
        }

        [Test]
        public void ThenACopyIsGivenAnElementOfItsOwn()
        {
            int[] copies = m_Entries.Duplicate(new[] { SLIME }, SLIME + 1);

            m_Codex.ApplyModifiedPropertiesWithoutUndo();

            Assert.That(new[] { ElementAt(SLIME), ElementAt(copies[0]) }, Is.EqualTo(new[] { CodexAuthoring.SLIME_ELEMENT, 4 }));
        }

        [Test]
        public void ThenAPastedEntryIsGivenAnElementOfItsOwn()
        {
            string copied = m_Entries.Copy(new[] { SLIME });
            int[]  pasted = m_Entries.Paste(copied, SLIME + 1);

            m_Codex.ApplyModifiedPropertiesWithoutUndo();

            Assert.That(ElementAt(pasted[0]), Is.EqualTo(4));
        }

        [Test]
        public void ThenMovingItGivesItTheNewCategorysNext()
        {
            Entry(0).FindPropertyRelative(CodexEntry.CATEGORY).stringValue = CodexAuthoring.BESTIARY;
            m_Codex.ApplyModifiedPropertiesWithoutUndo();

            m_List.Moved(0);

            Assert.That(ElementAt(0), Is.EqualTo(4));
        }

        // After the Slime, so in its category.
        private int[] Add()
        {
            int[] added = m_Entries.Add(0, SLIME + 1);

            m_Codex.ApplyModifiedPropertiesWithoutUndo();

            return added;
        }

        private string CategoryAt(int index) => Entry(index).FindPropertyRelative(CodexEntry.CATEGORY).stringValue;

        private int ElementAt(int index) => Entry(index).FindPropertyRelative(CodexEntry.ELEMENT).intValue;

        private SerializedProperty Entry(int index)
        {
            m_Codex.Update();

            return m_Codex.FindProperty(CodexDatabaseAsset.ENTRIES).GetArrayElementAtIndex(index);
        }
    }
}
