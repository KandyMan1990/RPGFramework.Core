using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A bundle built before one of its scripts was deleted from the project.</summary>
    internal sealed class WhenABundlesScriptIsGone
    {
        private const string MANIFEST = "- Class: 114\n  Script: {fileID: 11500000, guid: 0123456789abcdef0123456789abcdef, type: 3}\n";

        [Test]
        public void ThenItIsLeftOut()
        {
            Assert.AreEqual("<linker />", BundledTypes.LinkXml(new[] { MANIFEST }, new FakeUnityTypes()));
        }
    }
}
