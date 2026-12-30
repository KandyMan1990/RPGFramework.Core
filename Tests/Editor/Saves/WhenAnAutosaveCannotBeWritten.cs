using NUnit.Framework;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>A game keeping one autosave, the disk refusing it as it is written again.</summary>
    internal sealed class WhenAnAutosaveCannotBeWritten
    {
        [Test]
        public void ThenTheOlderOneIsKept()
        {
            PlaythroughWithAutosaves playthrough = new PlaythroughWithAutosaves(1);

            playthrough.AutosaveWith(1);

            playthrough.Storage.RefusesWrites = true;

            playthrough.AutosaveWith(2);

            Assert.IsTrue(playthrough.Has("autosave000.sav"));
            Assert.AreEqual(1, playthrough.GoldIn("autosave000.sav"));
        }
    }
}
