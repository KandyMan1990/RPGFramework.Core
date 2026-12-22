using NUnit.Framework;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>The menu, opened by a key alone, named to a player on a pad.</summary>
    internal sealed class WhenAnActionHasNoButton
    {
        private Prompting m_Prompting;

        [SetUp]
        public void SetUp()
        {
            m_Prompting = new Prompting();

            m_Prompting.Press(InputSystem.AddDevice<Gamepad>().buttonSouth);
        }

        [TearDown]
        public void TearDown()
        {
            m_Prompting.Destroy();
        }

        [Test]
        public void ThenItIsADash()
        {
            Assert.AreEqual("-", m_Prompting.NameOf("Menu"));
        }
    }
}
