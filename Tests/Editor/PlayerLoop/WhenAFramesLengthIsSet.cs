using NUnit.Framework;
using RPGFramework.Core.PlayerLoop;
using UnityEngine;

namespace RPGFramework.Core.Tests.PlayerLoop
{
    /// <summary>A game recorded or tested at a frame length of its own, through Unity's capture time.</summary>
    internal sealed class WhenAFramesLengthIsSet
    {
        private const float FRAME = 1f / 60f;

        [SetUp]
        public void SetUp()
        {
            Time.captureDeltaTime = FRAME;
        }

        [TearDown]
        public void TearDown()
        {
            Time.captureDeltaTime = 0f;
        }

        [Test]
        public void ThenRealTimeIsCountedByIt()
        {
            Assert.That(FrameTime.Unscaled, Is.EqualTo(FRAME).Within(0.0001f));
        }

        [Test]
        public void ThenUnitysOwnIsCountedOnceItIsNot()
        {
            Time.captureDeltaTime = 0f;

            Assert.That(FrameTime.Unscaled, Is.EqualTo(Time.unscaledDeltaTime));
        }
    }
}
