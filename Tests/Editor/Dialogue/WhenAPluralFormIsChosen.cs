using NUnit.Framework;
using RPGFramework.Core.Dialogue;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Numbers Unicode's rules give as examples of each form, forms counted from 0 in its order.</summary>
    internal sealed class WhenAPluralFormIsChosen
    {
        [TestCase("en-GB", 2)]
        [TestCase("fr-FR", 2)]
        [TestCase("ja-JP", 1)]
        [TestCase("pl-PL", 3)]
        [TestCase("ru-RU", 3)]
        [TestCase("ar-SA", 6)]
        public void ThenALanguageHasItsOwnNumberOfForms(string language, int forms)
        {
            Assert.AreEqual(forms, PluralForms.CountIn(language));
        }

        [TestCase("en-GB", 0,   1)]
        [TestCase("en-GB", 1,   0)]
        [TestCase("fr-FR", 0,   0)]
        [TestCase("fr-FR", 2,   1)]
        [TestCase("cs-CZ", 4,   1)]
        [TestCase("cs-CZ", 5,   2)]
        [TestCase("pl-PL", 22,  1)]
        [TestCase("pl-PL", 12,  2)]
        [TestCase("pl-PL", 21,  2)]
        [TestCase("ru-RU", 21,  0)]
        [TestCase("ru-RU", 11,  2)]
        [TestCase("ar-SA", 0,   0)]
        [TestCase("ar-SA", 2,   2)]
        [TestCase("ar-SA", 103, 3)]
        [TestCase("ar-SA", 111, 4)]
        [TestCase("ar-SA", 100, 5)]
        [TestCase("pt-BR", 0,   0)]
        [TestCase("pt-PT", 0,   1)]
        public void ThenEachNumberTakesItsForm(string language, int number, int form)
        {
            Assert.AreEqual(form, PluralForms.FormOf(language, number));
        }

        [Test]
        public void ThenANegativeNumberTakesItsPositivesForm()
        {
            Assert.AreEqual(0, PluralForms.FormOf("en-GB", -1));
        }
    }
}
