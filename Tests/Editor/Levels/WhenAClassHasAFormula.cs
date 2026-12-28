using NUnit.Framework;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>Classes whose second level takes a number, each after it so much more than the last.</summary>
    internal sealed class WhenAClassHasAFormula
    {
        [Test]
        public void ThenEveryLevelTakesTheSameWithNothingMore()
        {
            uint[] totals = Curves.Formula(4, 1000, 0, out string problem);

            Assert.That(problem, Is.Null);
            Assert.That(totals, Is.EqualTo(new uint[] { 1000, 2000, 3000 }));
        }

        [Test]
        public void ThenEachLevelTakesMoreThanTheOneBefore()
        {
            uint[] totals = Curves.Formula(4, 100, 50, out string _);

            Assert.That(totals, Is.EqualTo(new uint[] { 100, 250, 450 }));
        }

        [Test]
        public void ThenALevelThatTakesNothingIsAProblem()
        {
            uint[] totals = Curves.Formula(5, 100, -50, out string problem);

            Assert.That(totals, Is.Null);
            Assert.That(problem, Is.EqualTo("level 4 takes 0 experience, where each level takes at least 1"));
        }

        [Test]
        public void ThenMoreThanAMemberCanHaveIsAProblem()
        {
            Curves.Formula(4, 2000000000, 0, out string problem);

            Assert.That(problem, Is.EqualTo("level 4 takes more than 4294967295 experience in all, the most a member can have"));
        }

        [Test]
        public void ThenALastLevelBelowTheFirstIsAProblem()
        {
            Curves.Formula(0, 100, 0, out string problem);

            Assert.That(problem, Is.EqualTo("its last level is 0, where it can be from 1 to 65535"));
        }

        [Test]
        public void ThenAClassOfOneLevelTakesNothing()
        {
            uint[] totals = Curves.Formula(1, 100, 0, out string problem);

            Assert.That(problem, Is.Null);
            Assert.That(totals, Is.Empty);
        }
    }
}
