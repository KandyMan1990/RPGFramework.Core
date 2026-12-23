using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Tests.Input;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>A panel drawn with one picture, Star.</summary>
    internal sealed class WhenAMessageShowsAnIcon
    {
        private ButtonSprites m_Sprites;

        [SetUp]
        public void SetUp()
        {
            m_Sprites = new ButtonSprites("Star");
        }

        [TearDown]
        public void TearDown()
        {
            m_Sprites.Destroy();
        }

        [TestCase("Find the {Icon Star}.")]
        [TestCase("Find the {Icon star}.")]
        public void ThenItIsDrawnByTheSpritesOwnName(string line)
        {
            DialogueText text = Markup.ParseWithSprites(line, m_Sprites.Asset, out List<string> problems);

            StringAssert.Contains("<sprite name=\"Star\">", text.ToLabelText());
            CollectionAssert.IsEmpty(problems);
        }

        [Test]
        public void ThenItTakesOneCharacter()
        {
            Assert.AreEqual("Find the ".Length + 1 + ".".Length, Markup.ParseWithSprites("Find the {Icon Star}.", m_Sprites.Asset, out List<string> _).Text.Length);
        }

        [Test]
        public void ThenOneWithNoSpriteIsAProblemAndShowsItsName()
        {
            DialogueText text = Markup.ParseWithSprites("Find the {Icon Moon}.", m_Sprites.Asset, out List<string> problems);

            Assert.AreEqual("Find the Moon.", text.Text);
            Assert.AreEqual(1, problems.Count);
        }
    }
}
