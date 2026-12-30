using NUnit.Framework;
using RPGFramework.Core.Settings;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Saves;

namespace RPGFramework.Core.Tests.Settings
{
    /// <summary>The music's volume changed and committed, then committed again.</summary>
    internal sealed class WhenSettingsAreCommittedUnchanged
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
            m_Settings.Commit();
            m_Settings.Commit();
        }

        [Test]
        public void ThenTheFileIsWrittenOnce()
        {
            Assert.AreEqual(1, m_Storage.Writes);
        }

        [Test]
        public void ThenItIsWrittenAgainOnceOneChanges()
        {
            m_Store.SetMusicVolume(0.5f);
            m_Settings.Commit();

            Assert.AreEqual(2, m_Storage.Writes);
        }

        [Test]
        public void ThenALaunchChangingNothingWritesNothing()
        {
            ISettingsService settings = TestSettings.Launch(m_Map, m_Storage, out _);

            settings.Commit();

            Assert.AreEqual(1, m_Storage.Writes);
        }
    }
}
