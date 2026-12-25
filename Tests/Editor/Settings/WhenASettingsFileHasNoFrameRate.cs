using NUnit.Framework;
using RPGFramework.Core.Display;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Settings;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Saves;

namespace RPGFramework.Core.Tests.Settings
{
    /// <summary>Settings committed by a build from before the frame rate was one, read by the next.</summary>
    internal sealed class WhenASettingsFileHasNoFrameRate
    {
        private ISettingsStore m_Store;

        [SetUp]
        public void SetUp()
        {
            TestVariableMap  first    = Older();
            FakeSaveStorage  storage  = new FakeSaveStorage();
            ISettingsService settings = TestSettings.Launch(first, storage, out IMemoryService older);

            older.WriteFloat(TestSettings.S, 8, 0.25f);
            settings.Commit();

            TestVariableMap next = Older().Add(CoreVariables.FRAME_RATE, TestSettings.S, VariableWidth.UShort, 24, 60);

            TestSettings.Launch(next, storage, out IMemoryService memory);

            m_Store = new SettingsStore(memory, next);
        }

        [Test]
        public void ThenItIsAFirstLaunchs()
        {
            Assert.AreEqual(60, m_Store.FrameRate);
        }

        [Test]
        public void ThenTheOthersAreThePlayers()
        {
            Assert.AreEqual(0.25f, m_Store.MusicVolume);
        }

        [Test]
        public void ThenOneChosenIsKept()
        {
            m_Store.SetFrameRate(FrameRates.UNLIMITED);

            Assert.AreEqual(FrameRates.UNLIMITED, m_Store.FrameRate);
        }

        private static TestVariableMap Older()
        {
            return new TestVariableMap().Add(CoreVariables.LANGUAGE,             TestSettings.S, VariableWidth.ULong, 0,  0)
                                        .Add(CoreVariables.MUSIC_VOLUME,         TestSettings.S, VariableWidth.Float, 8,  VariableDefaults.FromFloat(1f))
                                        .Add(CoreVariables.SFX_VOLUME,           TestSettings.S, VariableWidth.Float, 12, VariableDefaults.FromFloat(1f))
                                        .Add(CoreVariables.BATTLE_MESSAGE_SPEED, TestSettings.S, VariableWidth.Float, 16, VariableDefaults.FromFloat(0.5f))
                                        .Add(CoreVariables.FIELD_MESSAGE_SPEED,  TestSettings.S, VariableWidth.Float, 20, VariableDefaults.FromFloat(0.5f));
        }
    }
}
