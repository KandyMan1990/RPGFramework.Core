using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A party of two places, Knight in the first and no one in the second, the player having chosen Knight's name and not
    /// Mage's.
    /// </summary>
    internal sealed class WhenTheGameGivesAMessageItsWords
    {
        private const string CHOSEN = "Percy";

        private Characters     m_Characters;
        private IDialogueWords m_Words;

        [SetUp]
        public void SetUp()
        {
            VariableRecordField[] person =
            {
                new VariableRecordField(CoreVariables.ROSTER_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.ROSTER_JOINED,    VariableWidth.Bool,  1, 0),
                new VariableRecordField(CoreVariables.ROSTER_LOCKED,    VariableWidth.Bool,  1, 0)
            };

            VariableRecordField[] chosen =
            {
                new VariableRecordField(CoreVariables.CHOSEN_NAME_CHARACTER, VariableWidth.ULong, 1, 0),
                new VariableRecordField(CoreVariables.CHOSEN_NAME,           VariableWidth.Byte,  9, 0)
            };

            TestVariableMap map = new TestVariableMap().Add(CoreVariables.PARTY, MemoryBank.Persistent, VariableWidth.Byte, 0, 255, 2)
                                                       .AddRecord(CoreVariables.ROSTER,       MemoryBank.Persistent, 8,  1, person)
                                                       .AddRecord(CoreVariables.CHOSEN_NAMES, MemoryBank.Persistent, 20, 1, chosen)
                                                       .AddParties(40, 1, 2);

            IMemoryService   memory = TestMemory.Make(64);
            IPartyStore      party  = new PartyStore(memory, map);
            IChosenNameStore names  = new ChosenNameStore(memory, map);

            memory.WriteByte(MemoryBank.Persistent, 0, 0);
            memory.WriteByte(MemoryBank.Persistent, 1, CoreVariables.EMPTY_PARTY_SLOT);
            memory.WriteUlong(MemoryBank.Persistent, 8, Fnv1a64.Hash(Characters.KNIGHT));
            memory.WriteBool(MemoryBank.Persistent, 16, true);
            names.SetName(Fnv1a64.Hash(Characters.KNIGHT), CHOSEN);

            m_Characters = new Characters();
            m_Words      = new DialogueWords(m_Characters.Database, party, names, new FakeLocalisation(Characters.KNIGHTS_KEY, Characters.MAGES_KEY), new FakeDialogueCommands("Weather"), map, memory);
        }

        [TearDown]
        public void TearDown()
        {
            m_Characters.Destroy();
        }

        [TestCase(Characters.KNIGHT, CHOSEN)]
        [TestCase(Characters.MAGE,   "<" + Characters.MAGES_KEY + ">")]
        [TestCase(Characters.SHADOW, "")]
        public void ThenACharacterIsCalledWhatThePlayerChoseOrTheirOwnName(string character, string shown)
        {
            Assert.IsTrue(m_Words.TryGetCharacter(character, out string name));
            Assert.AreEqual(shown, name);
        }

        [Test]
        public void ThenAStrangerIsNotFound()
        {
            Assert.IsFalse(m_Words.TryGetCharacter("Nobody", out string _));
        }

        [TestCase(0, CHOSEN)]
        [TestCase(1, "")]
        public void ThenAPlaceInThePartyIsWhoeverIsThere(int slot, string shown)
        {
            Assert.IsTrue(m_Words.TryGetMember(slot, out string name));
            Assert.AreEqual(shown, name);
        }

        [TestCase(-1)]
        [TestCase(2)]
        public void ThenAPlacePastThePartysIsNotFound(int slot)
        {
            Assert.IsFalse(m_Words.TryGetMember(slot, out string _));
        }

        [Test]
        public void ThenAWordIsItsKeysText()
        {
            m_Words.TryGetText("Items/Potion", out string text);

            Assert.AreEqual("<Items/Potion>", text);
        }

        [Test]
        public void ThenTheGamesOwnCommandIsGivenItsArgument()
        {
            m_Words.TryGetCommand("Weather", "tomorrow", out string text);

            Assert.AreEqual("asked tomorrow", text);
        }

        [Test]
        public void ThenTheLanguageIsThePlayers()
        {
            Assert.AreEqual("fr-FR", m_Words.Language);
        }
    }
}
