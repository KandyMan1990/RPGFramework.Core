using NUnit.Framework;

namespace RPGFramework.Core.Tests.Saves
{
    internal sealed class WhenAGameKeepsNoAutosaves
    {
        [Test]
        public void ThenNoneIsWritten()
        {
            PlaythroughWithAutosaves playthrough = new PlaythroughWithAutosaves(0);

            playthrough.AutosaveWith(750);

            Assert.AreEqual(1, playthrough.Storage.Count);
        }
    }
}
