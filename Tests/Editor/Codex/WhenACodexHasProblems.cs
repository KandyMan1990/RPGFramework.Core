using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEngine;

namespace RPGFramework.Core.Tests.Codex
{
    /// <summary>The usual codex, each test breaking it one way before its export's problems are read.</summary>
    internal sealed class WhenACodexHasProblems
    {
        private CodexDatabaseAsset m_Asset;
        private TestVariableMap    m_Map;

        [SetUp]
        public void SetUp()
        {
            m_Asset = CodexAuthoring.Usual();
            m_Map   = CodexAuthoring.Map();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheUsualCodexHasNone()
        {
            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenACategoryWithNoArrayIsRefused()
        {
            CodexAuthoring.SetCategoryArray(m_Asset, CodexAuthoring.JOURNAL, string.Empty);

            Assert.That(Problems(), Is.EqualTo(new[] { "Journal names no array to keep its entries' states in" }));
        }

        [Test]
        public void ThenAnArrayNotInTheMapIsRefused()
        {
            CodexAuthoring.SetCategoryArray(m_Asset, CodexAuthoring.JOURNAL, "Missing");

            Assert.That(Problems(), Is.EqualTo(new[] { "Journal's array 'Missing' is not in the variable map" }));
        }

        [Test]
        public void ThenAnArrayOfAnotherKindIsRefused()
        {
            m_Map.Add("SessionBytes", MemoryBank.Session, VariableWidth.Byte, 0, 0, 4)
                 .Add("PersistentInts", MemoryBank.Persistent, VariableWidth.Int, 32, 0, 4)
                 .Add("OneByte", MemoryBank.Persistent, VariableWidth.Byte, 48, 0);

            CodexAuthoring.SetCategoryArray(m_Asset, CodexAuthoring.JOURNAL, "SessionBytes");
            CodexAuthoring.SetCategoryArray(m_Asset, CodexAuthoring.QUESTS, "PersistentInts");
            CodexAuthoring.SetCategoryArray(m_Asset, CodexAuthoring.BESTIARY, "OneByte");

            string[] problems =
            {
                "Journal's array 'SessionBytes' is not a Persistent Byte array",
                "Quests's array 'PersistentInts' is not a Persistent Byte array",
                "Bestiary's array 'OneByte' is not a Persistent Byte array"
            };

            Assert.That(Problems(), Is.EqualTo(problems));
        }

        [Test]
        public void ThenAReadInOfItsOwnIsAllowed()
        {
            SetReadIn(CodexAuthoring.QUESTS, CodexAuthoring.QUESTS_READ);

            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenAReadInTheMapCannotGiveIsRefused()
        {
            m_Map.Add("SessionBytes", MemoryBank.Session, VariableWidth.Byte, 0, 0, 8)
                 .Add("FourBytes", MemoryBank.Persistent, VariableWidth.Byte, 48, 0, 4);

            SetReadIn(CodexAuthoring.JOURNAL, "Missing");
            SetReadIn(CodexAuthoring.QUESTS, "SessionBytes");
            SetReadIn(CodexAuthoring.BESTIARY, "FourBytes");

            string[] problems =
            {
                "Journal's Read In 'Missing' is not in the variable map",
                "Quests's Read In 'SessionBytes' is not a Persistent Byte array",
                "Bestiary's Read In 'FourBytes' has 4 elements, where CodexBestiary has 8: give it as many"
            };

            Assert.That(Problems(), Is.EqualTo(problems));
        }

        [Test]
        public void ThenAReadInHoldingSomethingElseIsRefused()
        {
            SetReadIn(CodexAuthoring.JOURNAL, CodexAuthoring.QUESTS_READ);
            SetReadIn(CodexAuthoring.QUESTS, CodexAuthoring.QUESTS_READ);
            SetReadIn(CodexAuthoring.BESTIARY, CodexAuthoring.BESTIARY_ARRAY);

            string[] problems =
            {
                "Journal and Quests both keep what has been read in CodexQuestsRead",
                "Bestiary's Read In 'CodexBestiary' is where Bestiary keeps its entries' states"
            };

            Assert.That(Problems(), Is.EqualTo(problems));
        }

        [Test]
        public void ThenAStateNamedAfterAGapIsRefused()
        {
            CodexAuthoring.AddCategory(m_Asset, "Tasks", CodexAuthoring.QUESTS_ARRAY, "Tasks/Open", string.Empty, "Tasks/Shut");

            Assert.Contains("Tasks's state 2 has no name, where a later state has one", Problems());
        }

        [Test]
        public void ThenTwoCategoriesOfOneNameAreRefused()
        {
            CodexAuthoring.AddCategory(m_Asset, CodexAuthoring.JOURNAL, CodexAuthoring.JOURNAL_ARRAY);

            Assert.Contains("Categories 0 and 3 are both named Journal", Problems());
        }

        [Test]
        public void ThenTwoCategoriesSharingAnArrayAreRefused()
        {
            CodexAuthoring.SetCategoryArray(m_Asset, CodexAuthoring.BESTIARY, CodexAuthoring.JOURNAL_ARRAY);

            Assert.That(Problems(), Is.EqualTo(new[] { "Journal and Bestiary both keep their entries' states in CodexJournal" }));
        }

        [Test]
        public void ThenAnEntryWithNoCategoryIsRefused()
        {
            CodexAuthoring.SetEntryString(m_Asset, CodexAuthoring.ARRIVAL, CodexEntry.CATEGORY, string.Empty);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival has no category" }));
        }

        [Test]
        public void ThenACategoryTheCodexLacksIsRefused()
        {
            CodexAuthoring.SetEntryString(m_Asset, CodexAuthoring.ARRIVAL, CodexEntry.CATEGORY, "Diary");

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's category 'Diary' is not one the codex declares" }));
        }

        [Test]
        public void ThenAnEntryWithNoElementIsRefused()
        {
            CodexAuthoring.SetEntryInt(m_Asset, CodexAuthoring.ARRIVAL, CodexEntry.ELEMENT, CodexEntry.NO_ELEMENT);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival keeps its state in no element of Journal's array: choose its category again" }));
        }

        [Test]
        public void ThenAnElementPastTheArrayIsRefused()
        {
            CodexAuthoring.SetEntryInt(m_Asset, CodexAuthoring.SLIME, CodexEntry.ELEMENT, CodexAuthoring.ARRAY_COUNT);

            Assert.That(Problems(), Is.EqualTo(new[] { "Slime keeps its state in element 8 of CodexBestiary, which has 8: give the array more" }));
        }

        [Test]
        public void ThenTwoEntriesSharingAnElementAreRefused()
        {
            CodexAuthoring.AddEntry(m_Asset, "Wolf", CodexAuthoring.BESTIARY, CodexAuthoring.SLIME_ELEMENT, 1);

            Assert.That(Problems(), Is.EqualTo(new[] { "Slime and Wolf both keep their states in element 3 of CodexBestiary" }));
        }

        [Test]
        public void ThenTwoEntriesOfOneNameAreRefused()
        {
            CodexAuthoring.AddEntry(m_Asset, CodexAuthoring.SLIME, CodexAuthoring.BESTIARY, 4, 1);

            Assert.That(Problems(), Is.EqualTo(new[] { "Entries 2 and 3 are both named Slime" }));
        }

        [Test]
        public void ThenAnEntryListedFromNoStateIsRefused()
        {
            CodexAuthoring.SetEntryInt(m_Asset, CodexAuthoring.ARRIVAL, CodexEntry.LISTED_FROM, 0);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival is listed from state 0, where a state is 1 to 255" }));
        }

        [Test]
        public void ThenAnEntryWithNoTitleIsRefused()
        {
            CodexAuthoring.SetEntryString(m_Asset, CodexAuthoring.ARRIVAL, CodexEntry.TITLE_KEY, string.Empty);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival has no title" }));
        }

        [Test]
        public void ThenAParagraphWithNothingInItIsRefused()
        {
            CodexAuthoring.AddParagraph(m_Asset, CodexAuthoring.ARRIVAL, string.Empty, 0, 0);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's paragraph 2 has nothing to show: no text, no picture and no entry it leads to" }));
        }

        [Test]
        public void ThenAParagraphShowingAtNoStateIsRefused()
        {
            CodexAuthoring.AddParagraph(m_Asset, CodexAuthoring.ARRIVAL, "Journal/ArrivalMore", 3, 2);

            Assert.That(Problems(), Is.EqualTo(new[] { "Arrival's paragraph 2 shows from state 3 to 2, which is none" }));
        }

        private void SetReadIn(string category, string array)
        {
            CodexAuthoring.SetCategoryString(m_Asset, category, CodexCategoryEntry.READ_IN, array);
        }

        private string[] Problems() => CodexExport.Problems(m_Asset, m_Map, new Tooling.EveryKey());
    }
}
