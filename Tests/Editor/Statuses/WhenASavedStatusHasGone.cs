using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A member's first slot naming a status the database had when the save was made, and has no longer.</summary>
    internal sealed class WhenASavedStatusHasGone
    {
        private const ulong GONE  = 0x60E;
        private const int   FIRST = 0;

        private StatusRoster m_Roster;
        private IStatusStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Roster = new StatusRoster();
            m_Store  = m_Roster.Store(FakeStatusDatabase.Usual());

            m_Roster.Put(FIRST, 0, GONE);
        }

        [Test]
        public void ThenTheMemberDoesNotHaveIt()
        {
            Assert.That(m_Store.HasStatus(FIRST, GONE), Is.False);
        }

        [Test]
        public void ThenAMemberWithNoOtherIsWell()
        {
            Assert.That(m_Store.HasAnyStatus(FIRST), Is.False);
        }

        [Test]
        public void ThenItsSlotIsFreeForAnother()
        {
            m_Roster.Put(FIRST, 1, FakeStatusDatabase.POISON);
            m_Roster.Put(FIRST, 2, FakeStatusDatabase.BLIND);

            m_Store.SetStatus(FIRST, FakeStatusDatabase.SILENCE, true);

            Assert.That(m_Roster.Slots(FIRST), Is.EqualTo(new[] { FakeStatusDatabase.SILENCE, FakeStatusDatabase.POISON, FakeStatusDatabase.BLIND }));
        }
    }
}
