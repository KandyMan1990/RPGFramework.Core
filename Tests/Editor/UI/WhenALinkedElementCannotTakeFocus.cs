using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>The second of three linked labels made unable to take focus, as a menu's party member outside a choice.</summary>
    internal sealed class WhenALinkedElementCannotTakeFocus
    {
        private ScopePanel m_Panel;
        private int        m_SecondChosen;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            m_Panel        = new ScopePanel();
            m_SecondChosen = 0;

            yield return m_Panel.LayOut();

            m_Panel.Scope.RegisterChosen(m_Panel.Elements[1], () => m_SecondChosen++);
            m_Panel.Scope.SetInputEnabled(true);
            m_Panel.Elements[1].focusable = false;
        }

        [TearDown]
        public void TearDown()
        {
            m_Panel.Close();
        }

        [Test]
        public void ThenChoosingItDoesNothing()
        {
            m_Panel.Submit(m_Panel.Elements[1]);

            Assert.AreEqual(0, m_SecondChosen);
        }
    }
}
