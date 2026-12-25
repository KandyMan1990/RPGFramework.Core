using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>A game keeping one autosave, the disk full as it is written again.</summary>
    internal sealed class WhenAnAutosaveCannotBeWritten
    {
        [Test]
        public void ThenItIsLoggedAndTheOlderOneKept()
        {
            PlaythroughWithAutosaves playthrough = new PlaythroughWithAutosaves(1);

            playthrough.AutosaveWith(1);

            playthrough.Storage.IsFull = true;

            LogAssert.Expect(LogType.Exception, new Regex("The disk is full"));

            playthrough.AutosaveWith(2);

            Assert.IsTrue(playthrough.Has("autosave000.sav"));
            Assert.AreEqual(1, playthrough.GoldIn("autosave000.sav"));
        }
    }
}
