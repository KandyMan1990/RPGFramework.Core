using NUnit.Framework;
using RPGFramework.Core.SaveData;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>Record 2 poisoned, in its last slot, read as a menu reads a save or the playthrough.</summary>
    internal sealed class WhenAPoisonedMemberIsPreviewed
    {
        private SavePreview m_Preview;

        [SetUp]
        public void SetUp()
        {
            StatusRoster roster = new StatusRoster();

            roster.Put(2, StatusRoster.SLOTS - 1, FakeStatusDatabase.POISON);

            m_Preview = roster.Preview();
        }

        [Test]
        public void ThenTheyHavePoison()
        {
            Assert.IsTrue(m_Preview.HasStatus(2, FakeStatusDatabase.POISON));
        }

        [Test]
        public void ThenTheyHaveNothingElse()
        {
            Assert.IsFalse(m_Preview.HasStatus(2, FakeStatusDatabase.SILENCE));
        }

        [Test]
        public void ThenNobodyBesideThemHasIt()
        {
            Assert.IsFalse(m_Preview.HasStatus(1, FakeStatusDatabase.POISON));
            Assert.IsFalse(m_Preview.HasStatus(3, FakeStatusDatabase.POISON));
        }
    }
}
