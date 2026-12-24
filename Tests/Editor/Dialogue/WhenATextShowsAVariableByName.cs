using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>
    /// A map holding Money, a value below nought, a Bool, three Items, two Roster records with a Level and two Stats, and
    /// what no text can show: a Float, a hash and something in Temp.
    /// </summary>
    internal sealed class WhenATextShowsAVariableByName
    {
        private Characters     m_Characters;
        private IDialogueWords m_Words;

        [SetUp]
        public void SetUp()
        {
            VariableRecordField[] person =
            {
                new VariableRecordField("Level", VariableWidth.Byte,  1, 0),
                new VariableRecordField("Stats", VariableWidth.Short, 2, 0)
            };

            TestVariableMap map = new TestVariableMap().Add("Money",      MemoryBank.Persistent, VariableWidth.UInt,  0,  0)
                                                       .Add("Depth",      MemoryBank.Persistent, VariableWidth.Int,   4,  0)
                                                       .Add("Speed",      MemoryBank.Persistent, VariableWidth.Float, 8,  0)
                                                       .Add("Song",       MemoryBank.Persistent, VariableWidth.ULong, 16, 0)
                                                       .Add("Items",      MemoryBank.Persistent, VariableWidth.Byte,  24, 0, 3)
                                                       .AddRecord("Roster", MemoryBank.Persistent, 32, 2, person)
                                                       .Add("InDanger",   MemoryBank.Session, VariableWidth.Bool,  0, 0)
                                                       .Add("Scratch",    MemoryBank.Temp,    VariableWidth.Int,   0, 0);

            IMemoryService memory = TestMemory.Make(64);

            memory.WriteUint(MemoryBank.Persistent, 0, 1500);
            memory.WriteInt(MemoryBank.Persistent, 4, -20);
            memory.WriteByte(MemoryBank.Persistent, 26, 7);
            memory.WriteBool(MemoryBank.Session, 0, true);

            // Each record is a Level of a byte and two Stats of two, whatever room is between them.
            VariableDefinition roster = map[5];

            memory.WriteByte(MemoryBank.Persistent, (ushort)roster.GetElementOffset(1), 42);
            memory.WriteUshort(MemoryBank.Persistent, (ushort)(roster.GetElementOffset(1) + roster.Fields[0].ByteCount + 2), unchecked((ushort)-3));

            m_Characters = new Characters();
            m_Words      = new DialogueWords(m_Characters.Database, null, null, new FakeLocalisation(), new FakeDialogueCommands("Weather"), map, memory);
        }

        [TearDown]
        public void TearDown()
        {
            m_Characters.Destroy();
        }

        [TestCase("{Var Money plain}",         "1500")]
        [TestCase("{Var Money hex}",           "5DC")]
        [TestCase("{Var Depth}",               "-20")]
        [TestCase("{Var Depth hex}",           "FFFFFFEC")]
        [TestCase("{Var Items[2]}",            "7")]
        [TestCase("{Var Roster[1].Level}",     "42")]
        [TestCase("{Var Roster[1].Stats[1]}",  "-3")]
        [TestCase("{Var InDanger}",            "1")]
        public void ThenAMessageShowsWhatItHolds(string line, string shown)
        {
            DialogueText text = Markup.Parse(line, m_Words, out List<string> problems);

            Assert.AreEqual(shown, text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenAMenuShowsWhatItHolds()
        {
            DialogueText text = Markup.ParseMenuText("{Var Money plain}", m_Words, null, out List<string> problems);

            Assert.AreEqual("1500", text.Text);
            CollectionAssert.IsEmpty(problems);
        }

        [TestCase("{Var Moeny}")]
        [TestCase("{Var Items}")]
        [TestCase("{Var Items[3]}")]
        [TestCase("{Var Items[two]}")]
        [TestCase("{Var Items[}")]
        [TestCase("{Var Money[0]}")]
        [TestCase("{Var Money.Level}")]
        [TestCase("{Var Roster[1]}")]
        [TestCase("{Var Roster.Level}")]
        [TestCase("{Var Roster[0].Luck}")]
        [TestCase("{Var Roster[0].Stats}")]
        [TestCase("{Var Speed}")]
        [TestCase("{Var Song}")]
        [TestCase("{Var Scratch}")]
        [TestCase("{Var}")]
        public void ThenWhatItCannotShowIsAProblem(string line)
        {
            DialogueText text = Markup.Parse(line, m_Words, out List<string> problems);

            Assert.AreEqual(string.Empty, text.Text);
            Assert.AreEqual(1, problems.Count, string.Join("; ", problems));
        }
    }
}
