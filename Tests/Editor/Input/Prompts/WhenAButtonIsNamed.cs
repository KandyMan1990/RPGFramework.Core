using NUnit.Framework;

namespace RPGFramework.Core.Tests.Input.Prompts
{
    /// <summary>A message naming a button to a player on the keyboard.</summary>
    internal sealed class WhenAButtonIsNamed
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
        public void ThenItIsTheKeyItsActionIsOn()
        {
            Assert.AreEqual("E", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenAnActionTwoMapsHaveIsTheOneTakingInput()
        {
            m_Prompting.StopInput("Field");

            Assert.AreEqual("F", m_Prompting.NameOf("Confirm"));
        }

        [Test]
        public void ThenOneNamedWithItsMapIsThatMaps()
        {
            Assert.AreEqual("F", m_Prompting.NameOf("Battle/Confirm"));
        }

        [Test]
        public void ThenADirectionIsItsOwnKey()
        {
            Assert.AreEqual("W", m_Prompting.NameOf("Movement up"));
        }

        [Test]
        public void ThenAMovementIsAllFourKeys()
        {
            Assert.AreEqual("W/A/S/D", m_Prompting.NameOf("Movement"));
        }
    }
}
