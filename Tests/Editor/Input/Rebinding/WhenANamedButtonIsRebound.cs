using NUnit.Framework;

namespace RPGFramework.Core.Tests.Input.Rebinding
{
    /// <summary>Confirm, which a message names, rebound to J by a player on the keyboard.</summary>
    internal sealed class WhenANamedButtonIsRebound
    {
        private Rebinding m_Rebinding;
        private int       m_Changes;

        [SetUp]
        public void SetUp()
        {
            m_Rebinding = new Rebinding("<Keyboard>/r");
            m_Rebinding.Press(m_Rebinding.Keyboard.eKey);

            m_Changes                       =  0;
            m_Rebinding.Prompts.OnChanged += () => m_Changes++;

            m_Rebinding.Rebind(m_Rebinding.Confirm, Rebinding.KEYBOARD, m_Rebinding.Keyboard.jKey);
        }

        [TearDown]
        public void TearDown()
        {
            m_Rebinding.Destroy();
        }

        [Test]
        public void ThenItIsNamedByItsNewKey()
        {
            m_Rebinding.Prompts.TryGetName("Confirm", out string name);

            Assert.AreEqual("J", name);
        }

        [Test]
        public void ThenAMessageShowingItIsTold()
        {
            Assert.Greater(m_Changes, 0);
        }
    }
}
