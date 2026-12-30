using NUnit.Framework;
using RPGFramework.Core.Settings;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Saves;

namespace RPGFramework.Core.Tests.Settings
{
    /// <summary>The music's volume changed, and the disk refusing the settings file as it is committed.</summary>
    internal sealed class WhenTheSettingsCannotBeWritten
    {
        private TestVariableMap  m_Map;
        private FakeSaveStorage  m_Storage;
        private ISettingsService m_Settings;
        private ISettingsStore   m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Map      = TestSettings.Map();
            m_Storage  = new FakeSaveStorage();
            m_Settings = TestSettings.Launch(m_Map, m_Storage, out IMemoryService memory);
            m_Store    = new SettingsStore(memory, m_Map);

            m_Store.SetMusicVolume(0.25f);

            m_Storage.RefusesWrites = true;
            m_Settings.Commit();
        }

        [Test]
        public void ThenTheyAreKept()
        {
            Assert.AreEqual(0.25f, m_Store.MusicVolume);
        }

        [Test]
        public void ThenTheNextCommitWritesThem()
        {
            m_Storage.RefusesWrites = false;
            m_Settings.Commit();

            TestSettings.Launch(m_Map, m_Storage, out IMemoryService next);

            ISettingsStore nextLaunch = new SettingsStore(next, m_Map);

            Assert.AreEqual(0.25f, nextLaunch.MusicVolume);
        }
    }
}
