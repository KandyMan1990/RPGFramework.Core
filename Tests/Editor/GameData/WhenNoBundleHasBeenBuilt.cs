using System;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A project with no asset bundle, or none built yet.</summary>
    internal sealed class WhenNoBundleHasBeenBuilt
    {
        [Test]
        public void ThenNothingIsNamed()
        {
            Assert.AreEqual("<linker />", BundledTypes.LinkXml(Array.Empty<string>(), new FakeUnityTypes()));
        }
    }
}
