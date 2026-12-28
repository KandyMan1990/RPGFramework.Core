using NUnit.Framework;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>Classes with a number for each level from the second, as a column pasted from a spreadsheet has.</summary>
    internal sealed class WhenAClassHasItsNumbersTyped
    {
        [Test]
        public void ThenEachLevelTakesItsNumber()
        {
            uint[] totals = Curves.Typed(4, "10\n25\r\n 40\n", out string problem);

            Assert.That(problem, Is.Null);
            Assert.That(totals, Is.EqualTo(new uint[] { 10, 35, 75 }));
        }

        [Test]
        public void ThenTooFewIsAProblem()
        {
            Curves.Typed(4, "10 25", out string problem);

            Assert.That(problem, Is.EqualTo("it has 2 numbers, where a last level of 4 needs 3: one for each level from the second"));
        }

        [Test]
        public void ThenANumberWithACommaIsAProblem()
        {
            Curves.Typed(4, "10 1,000 40", out string problem);

            Assert.That(problem, Is.EqualTo("'1,000', what level 3 takes, is no whole number: write it in digits alone"));
        }

        [Test]
        public void ThenNoneAtAllIsAProblem()
        {
            Curves.Typed(2, null, out string problem);

            Assert.That(problem, Does.StartWith("it has 0 numbers"));
        }
    }
}
