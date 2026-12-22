using NUnit.Framework;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>A button named before the player has pressed anything, as on a title.</summary>
    internal sealed class WhenNoButtonHasBeenPressed
    {
        private Prompting m_Prompting;

        [SetUp]
        public void SetUp()
        {
            m_Prompting = new Prompting();
        }

        [TearDown]
        public void TearDown()
        {
            m_Prompting.Destroy();
        }

        [Test]
        public void ThenItIsTheKeyboards()
        {
            Assert.AreEqual("E", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenItIsAPadsWhereOneIsConnected()
        {
            InputSystem.AddDevice<Gamepad>();

            Assert.AreEqual("A", m_Prompting.NameOf("Confirm"));
        }
    }
}
