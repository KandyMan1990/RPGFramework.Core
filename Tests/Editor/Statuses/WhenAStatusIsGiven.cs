using System.Text.RegularExpressions;
using NUnit.Framework;
using RPGFramework.Core.Store;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>The second of three members poisoned through the store.</summary>
    internal sealed class WhenAStatusIsGiven
    {
        private const int   MEMBER  = 1;
        private const ulong UNKNOWN = 0xBAD;

        private StatusRoster m_Roster;
        private IStatusStore m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Roster = new StatusRoster();
            m_Store  = m_Roster.Store(FakeStatusDatabase.Usual());

            m_Store.SetStatus(MEMBER, FakeStatusDatabase.POISON, true);
        }

        [Test]
        public void ThenTheyHaveIt()
        {
            Assert.That(m_Store.HasStatus(MEMBER, FakeStatusDatabase.POISON), Is.True);
        }

        [Test]
        public void ThenTheyHaveAStatus()
        {
            Assert.That(m_Store.HasAnyStatus(MEMBER), Is.True);
        }

        [Test]
        public void ThenTheyHaveNoOther()
        {
            Assert.That(m_Store.HasStatus(MEMBER, FakeStatusDatabase.BLIND), Is.False);
        }

        [Test]
        public void ThenNoOneElseHasOne()
        {
            Assert.That(m_Store.HasAnyStatus(0) || m_Store.HasAnyStatus(2), Is.False);
        }

        [Test]
        public void ThenItIsInTheirRecord()
        {
            Assert.That(m_Roster.Slots(MEMBER), Is.EqualTo(new[] { FakeStatusDatabase.POISON, 0UL, 0UL }));
        }

        [Test]
        public void ThenGivingItAgainTakesNoOtherSlot()
        {
            m_Store.SetStatus(MEMBER, FakeStatusDatabase.POISON, true);

            Assert.That(m_Roster.Slots(MEMBER), Is.EqualTo(new[] { FakeStatusDatabase.POISON, 0UL, 0UL }));
        }

        [Test]
        public void ThenASecondTakesTheNextSlot()
        {
            m_Store.SetStatus(MEMBER, FakeStatusDatabase.BLIND, true);

            Assert.That(m_Roster.Slots(MEMBER), Is.EqualTo(new[] { FakeStatusDatabase.POISON, FakeStatusDatabase.BLIND, 0UL }));
        }

        [Test]
        public void ThenOneTheGameDoesNotHaveIsNotGiven()
        {
            LogAssert.Expect(LogType.Warning, new Regex("No status"));

            m_Store.SetStatus(MEMBER, UNKNOWN, true);

            Assert.That(m_Roster.Slots(MEMBER), Is.EqualTo(new[] { FakeStatusDatabase.POISON, 0UL, 0UL }));
        }
    }
}
