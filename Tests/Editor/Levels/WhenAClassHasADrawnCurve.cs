using NUnit.Framework;
using UnityEngine;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>Classes whose levels follow a curve from the first level to the last, up to the last's total.</summary>
    internal sealed class WhenAClassHasADrawnCurve
    {
        [Test]
        public void ThenAStraightLineSharesTheTotalOut()
        {
            uint[] totals = Curves.Drawn(5, AnimationCurve.Linear(0f, 0f, 1f, 1f), 1000, out string problem);

            Assert.That(problem, Is.Null);
            Assert.That(totals, Is.EqualTo(new uint[] { 250, 500, 750, 1000 }));
        }

        [Test]
        public void ThenOnlyItsShapeCounts()
        {
            uint[] totals = Curves.Drawn(5, AnimationCurve.Linear(0f, 20f, 1f, 60f), 1000, out string _);

            Assert.That(totals, Is.EqualTo(new uint[] { 250, 500, 750, 1000 }));
        }

        [Test]
        public void ThenARisingCurveMakesLaterLevelsTakeMore()
        {
            AnimationCurve square = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0f), new Keyframe(1f, 1f, 2f, 2f));
            uint[]         totals = Curves.Drawn(5, square, 1600, out string _);

            Assert.That(totals, Is.EqualTo(new uint[] { 100, 400, 900, 1600 }));
        }

        [Test]
        public void ThenACurveThatFallsPartWayIsAProblem()
        {
            AnimationCurve hill = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 2f), new Keyframe(1f, 1f));

            uint[] totals = Curves.Drawn(5, hill, 1000, out string problem);

            Assert.That(totals, Is.Null);
            Assert.That(problem, Does.Contain("where each level takes at least 1"));
        }

        [Test]
        public void ThenACurveThatEndsNoHigherIsAProblem()
        {
            Curves.Drawn(5, AnimationCurve.Linear(0f, 1f, 1f, 1f), 1000, out string problem);

            Assert.That(problem, Is.EqualTo("its curve ends no higher than it starts"));
        }
    }
}
