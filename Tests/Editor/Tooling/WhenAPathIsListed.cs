using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Tests.Memory;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// Paths as the map lists them, to a single record, <c>Hero</c>, and to an array of three, <c>Characters</c>, each with
    /// a level and four stats.
    /// </summary>
    internal sealed class WhenAPathIsListed
    {
        private IListedVariablePaths m_Listed;
        private VariableDefinition   m_Hero;
        private VariableDefinition   m_Characters;
        private VariableRecordField  m_Level;
        private VariableRecordField  m_Stats;

        [SetUp]
        public void SetUp()
        {
            VariableRecordField[] fields = Records.CharacterFields();

            m_Listed     = new ListedVariablePaths();
            m_Level      = fields[1];
            m_Stats      = fields[2];
            m_Hero       = new VariableDefinition(1, "Hero", MemoryBank.Persistent, fields, 1, 0, string.Empty);
            m_Characters = new VariableDefinition(2, "Characters", MemoryBank.Persistent, fields, 3, 8, string.Empty);
        }

        [Test]
        public void ThenOneElementIsListedByItsNameAlone()
        {
            Assert.AreEqual("Money", m_Listed.Of("Money", 1, 0));
        }

        [Test]
        public void ThenASingleRecordsFieldIsListedWithoutIndices()
        {
            Assert.AreEqual("Hero.level", m_Listed.Of(m_Hero, 0, m_Level, 0));
        }

        [Test]
        public void ThenAnArraysRecordsFieldElementIsListedWithBothIndices()
        {
            Assert.AreEqual("Characters[2].stats[1]", m_Listed.Of(m_Characters, 2, m_Stats, 1));
        }
    }
}
