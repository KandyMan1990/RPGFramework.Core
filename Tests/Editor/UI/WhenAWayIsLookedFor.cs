using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>
    /// Three named labels, the second down from the first and the third to the right of the second, as a row on a list's next
    /// page is, the cursor on the first.
    /// </summary>
    internal sealed class WhenAWayIsLookedFor
    {
        private const ulong FIRST   = 1;
        private const ulong SECOND  = 2;
        private const ulong THIRD   = 3;
        private const ulong NOWHERE = 4;

        private ScopePanel m_Panel;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Panel = new ScopePanel();

            yield return m_Panel.LayOut();

            m_Panel.Scope.SetNeighbour(m_Panel.Elements[0], NavigationMoveEvent.Direction.Up,    null);
            m_Panel.Scope.SetNeighbour(m_Panel.Elements[1], NavigationMoveEvent.Direction.Down,  null);
            m_Panel.Scope.SetNeighbour(m_Panel.Elements[1], NavigationMoveEvent.Direction.Right, m_Panel.Elements[2]);

            m_Panel.Scope.SetName(m_Panel.Elements[0], FIRST);
            m_Panel.Scope.SetName(m_Panel.Elements[1], SECOND);
            m_Panel.Scope.SetName(m_Panel.Elements[2], THIRD);

            m_Panel.Scope.SetInputEnabled(true);
            m_Panel.Elements[0].Focus();
        }

        [TearDown]
        public void TearDown()
        {
            m_Panel.Close();
        }

        [Test]
        public void ThenTheNextIsAPressAway()
        {
            Assert.AreEqual(NavigationMoveEvent.Direction.Down, StepTowards(SECOND));
        }

        [Test]
        public void ThenOneFartherOffStartsWithTheFirstPressOnTheWay()
        {
            Assert.AreEqual(NavigationMoveEvent.Direction.Down, StepTowards(THIRD));
        }

        [Test]
        public void ThenOneOnTheNextPageIsReachedPressByPress()
        {
            m_Panel.Move(m_Panel.Focused, StepTowards(THIRD));
            m_Panel.Move(m_Panel.Focused, StepTowards(THIRD));

            Assert.AreSame(m_Panel.Elements[2], m_Panel.Focused);
        }

        [Test]
        public void ThenWhereTheCursorIsNeedsNoPress()
        {
            Assert.AreEqual(NavigationMoveEvent.Direction.None, StepTowards(FIRST));
        }

        [Test]
        public void ThenThereIsNoWayToANameNothingHas()
        {
            Assert.IsFalse(m_Panel.Scope.TryFindStep(NOWHERE, out _));
        }

        [Test]
        public void ThenNoWayLeadsThroughWhatCannotTakeTheCursor()
        {
            m_Panel.Elements[1].focusable = false;

            Assert.IsFalse(m_Panel.Scope.TryFindStep(THIRD, out _));
        }

        [Test]
        public void ThenTheNearerOfTwoOfOneNameIsWhereItLeads()
        {
            m_Panel.Scope.SetName(m_Panel.Elements[2], SECOND);
            m_Panel.Move(m_Panel.Focused, StepTowards(SECOND));

            Assert.AreEqual(NavigationMoveEvent.Direction.None, StepTowards(SECOND));
        }

        [Test]
        public void ThenOneNamedAgainIsFoundByItsNewNameAlone()
        {
            m_Panel.Scope.SetName(m_Panel.Elements[1], NOWHERE);

            Assert.AreEqual(NavigationMoveEvent.Direction.Down, StepTowards(NOWHERE));
            Assert.IsFalse(m_Panel.Scope.TryFindStep(SECOND, out _));
        }

        [Test]
        public void ThenThereIsNoWayWhileNothingHasTheCursor()
        {
            m_Panel.Elements[0].Blur();

            Assert.IsFalse(m_Panel.Scope.TryFindStep(FIRST, out _));
        }

        private NavigationMoveEvent.Direction StepTowards(ulong name)
        {
            Assert.IsTrue(m_Panel.Scope.TryFindStep(name, out NavigationMoveEvent.Direction direction));

            return direction;
        }
    }
}
