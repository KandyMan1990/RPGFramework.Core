using NUnit.Framework;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A poisoned, blinded and silenced member cured of the poison through the store.</summary>
    internal sealed class WhenAStatusIsTakenAway
    {
        private const int MEMBER = 2;

        private StatusRoster m_Roster;
        private IStatusStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Roster = new StatusRoster();
            m_Store  = m_Roster.Store(FakeStatusDatabase.Usual());

            m_Store.SetStatus(MEMBER, FakeStatusDatabase.POISON, true);
            m_Store.SetStatus(MEMBER, FakeStatusDatabase.BLIND, true);
            m_Store.SetStatus(MEMBER, FakeStatusDatabase.SILENCE, true);
            m_Store.SetStatus(MEMBER, FakeStatusDatabase.POISON, false);
        }

        [Test]
        public void ThenTheyHaveItNoLonger()
        {
            Assert.That(m_Store.HasStatus(MEMBER, FakeStatusDatabase.POISON), Is.False);
        }

        [Test]
        public void ThenTheyKeepTheOthers()
        {
            Assert.That(m_Store.HasStatus(MEMBER, FakeStatusDatabase.BLIND), Is.True);
            Assert.That(m_Store.HasStatus(MEMBER, FakeStatusDatabase.SILENCE), Is.True);
        }

        [Test]
        public void ThenAnotherTakesItsSlot()
        {
            m_Store.SetStatus(MEMBER, FakeStatusDatabase.ZOMBIE, true);

            Assert.That(m_Roster.Slots(MEMBER), Is.EqualTo(new[] { FakeStatusDatabase.ZOMBIE, FakeStatusDatabase.BLIND, FakeStatusDatabase.SILENCE }));
        }

        [Test]
        public void ThenTakingItAgainChangesNothing()
        {
            m_Store.SetStatus(MEMBER, FakeStatusDatabase.POISON, false);

            Assert.That(m_Roster.Slots(MEMBER), Is.EqualTo(new[] { 0UL, FakeStatusDatabase.BLIND, FakeStatusDatabase.SILENCE }));
        }

        [Test]
        public void ThenClearingThemLeavesNone()
        {
            m_Store.ClearStatuses(MEMBER);

            Assert.That(m_Store.HasAnyStatus(MEMBER), Is.False);
        }
    }
}
