using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using UnityEngine;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>The usual status database, one mistake made in it at a time, checked for what stops its export.</summary>
    internal sealed class WhenTheStatusDatabaseIsValidated
    {
        private const int POISON  = 0;
        private const int SILENCE = 1;

        private StatusDatabaseAsset m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Database = StatusAuthoring.Usual(null);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Database);
        }

        [Test]
        public void ThenTheUsualOneHasNoProblems()
        {
            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenAStatusWithNoNameIsRefused()
        {
            StatusAuthoring.SetText(m_Database, SILENCE, StatusEntry.NAME, string.Empty);

            Assert.That(Problems(), Has.Length.EqualTo(1));
        }

        [Test]
        public void ThenTwoOfOneNameAreRefused()
        {
            StatusAuthoring.SetText(m_Database, SILENCE, StatusEntry.NAME, StatusAuthoring.POISON);

            Assert.That(Problems(), Has.Length.EqualTo(1).And.Some.StartsWith("Statuses 0 and 1"));
        }

        [Test]
        public void ThenANameKeyNoSheetHoldsIsRefused()
        {
            string[] problems = StatusExport.Problems(m_Database, StatusAuthoring.SLOTS, new EveryKeyBut(StatusAuthoring.POISON_NAME));

            Assert.That(problems, Has.Length.EqualTo(1).And.Some.Contains(StatusAuthoring.POISON_NAME));
        }

        [Test]
        public void ThenALossBelowZeroIsRefused()
        {
            StatusAuthoring.SetWalking(m_Database, POISON, 1f, -1, 0, 0);

            Assert.That(Problems(), Has.Length.EqualTo(1));
        }

        [Test]
        public void ThenALossOfNothingIsRefused()
        {
            StatusAuthoring.SetWalking(m_Database, POISON, 1f, 0, 0, 0);

            Assert.That(Problems(), Has.Length.EqualTo(1));
        }

        [Test]
        public void ThenAnAmountNeverTakenIsAllowed()
        {
            StatusAuthoring.SetWalking(m_Database, POISON, 0f, 5, 0, 0);

            Assert.That(Problems(), Is.Empty);
        }

        [Test]
        public void ThenAStatusThatEndsWithTheBattleCannotCostWalking()
        {
            StatusAuthoring.SetBox(m_Database, POISON, StatusEntry.ENDS_WITH_THE_BATTLE, true);

            Assert.That(Problems(), Has.Length.EqualTo(1));
        }

        [Test]
        public void ThenMoreLastingStatusesThanSlotsAreRefused()
        {
            string[] problems = StatusExport.Problems(m_Database, 2, new EveryKey());

            Assert.That(problems, Has.Length.EqualTo(1).And.Some.Contains("Roster.Statuses"));
        }

        [Test]
        public void ThenOneThatEndsWithTheBattleNeedsNoSlot()
        {
            StatusAuthoring.SetBox(m_Database, SILENCE, StatusEntry.ENDS_WITH_THE_BATTLE, true);

            string[] problems = StatusExport.Problems(m_Database, 2, new EveryKey());

            Assert.That(problems, Is.Empty);
        }

        private string[] Problems() => StatusExport.Problems(m_Database, StatusAuthoring.SLOTS, new EveryKey());
    }
}
