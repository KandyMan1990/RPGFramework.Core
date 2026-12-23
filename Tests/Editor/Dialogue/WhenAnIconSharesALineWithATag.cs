using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue.UI;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A speaker's line holding what would be a rich text tag, beside a button shown by its icon.</summary>
    internal sealed class WhenAnIconSharesALineWithATag
    {
        private const string LINE = "Guard\n<b>Press</b> {Button Confirm} if 1 < 2.";

        // A '<', cut off from what follows it.
        private const string CUT = "<</noparse><noparse>";

        private Label            m_Label;
        private DialogueTextView m_View;

        [SetUp]
        public void SetUp()
        {
            m_Label = new Label();
            m_View  = new DialogueTextView(m_Label);

            m_View.Show(Markup.ParseWithIcon(LINE, "Gamepad/buttonSouth", out List<string> _));
        }

        [Test]
        public void ThenTheIconIsDrawnAndTheTagIsWords()
        {
            Assert.IsTrue(m_Label.enableRichText, "the icon was left as words");
            Assert.AreEqual("<noparse>Guard\n" + CUT + "b>Press" + CUT + "/b> </noparse><sprite name=\"Gamepad/buttonSouth\"><noparse> if 1 " + CUT + " 2.</noparse>", m_Label.text);
        }

        [Test]
        public void ThenALineWithNoIconAfterItIsPlainText()
        {
            m_View.Show(Markup.Parse(LINE, out List<string> _));

            Assert.IsFalse(m_Label.enableRichText, "the tag was read as one");
            Assert.AreEqual("Guard\n<b>Press</b> Cross if 1 < 2.", m_Label.text);
        }
    }
}
