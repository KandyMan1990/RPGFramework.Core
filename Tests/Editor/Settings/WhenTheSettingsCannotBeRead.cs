using NUnit.Framework;
using RPGFramework.Core.Settings;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Saves;

namespace RPGFramework.Core.Tests.Settings
{
    /// <summary>The player's settings file, the music at a quarter, held by something else as the game starts.</summary>
    internal sealed class WhenTheSettingsCannotBeRead
    {
        private TestVariableMap  m_Map;
        private FakeSaveStorage  m_Storage;
        private ISettingsService m_Settings;
        private ISettingsStore   m_Store;

        [SetUp]
        public void SetUp()
        {
            m_Map     = TestSettings.Map();
            m_Storage = new FakeSaveStorage();

            ISettingsService settings = TestSettings.Launch(m_Map, m_Storage, out IMemoryService memory);
            ISettingsStore   store    = new SettingsStore(memory, m_Map);

            store.SetMusicVolume(0.25f);
            settings.Commit();

            m_Storage.Unreadable = SettingsService.SETTINGS_FILE_NAME;

            m_Settings = TestSettings.Launch(m_Map, m_Storage, out IMemoryService next);
            m_Store    = new SettingsStore(next, m_Map);
        }

        [Test]
        public void ThenEachIsAtItsDefault()
        {
            Assert.AreEqual(1f, m_Store.MusicVolume);
        }

        [Test]
        public void ThenTheDefaultsAreNotWrittenOverThem()
        {
            m_Settings.Commit();

            m_Storage.Unreadable = null;

            TestSettings.Launch(m_Map, m_Storage, out IMemoryService later);

            ISettingsStore laterLaunch = new SettingsStore(later, m_Map);

            Assert.AreEqual(0.25f, laterLaunch.MusicVolume);
        }
    }
}
