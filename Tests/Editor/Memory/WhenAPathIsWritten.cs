using NUnit.Framework;
using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Tests.Memory
{
    /// <summary>Paths with every index given written, as a save's preview reads them.</summary>
    internal sealed class WhenAPathIsWritten
    {
        [Test]
        public void ThenAnElementIsIndexed()
        {
            Assert.AreEqual("Party[2]", VariablePath.Element("Party", 2));
        }

        [Test]
        public void ThenASingleRecordsFieldFollowsAFullStop()
        {
            Assert.AreEqual("Hero.Level", VariablePath.Field("Hero", "Level"));
        }

        [Test]
        public void ThenARecordsFieldFollowsItsIndex()
        {
            Assert.AreEqual("Roster[3].Level", VariablePath.Field("Roster", 3, "Level"));
        }

        [Test]
        public void ThenAFieldsElementIsAnElementOfTheField()
        {
            string stats = VariablePath.Field("Roster", 3, "Stats");

            Assert.AreEqual("Roster[3].Stats[1]", VariablePath.Element(stats, 1));
        }
    }
}
