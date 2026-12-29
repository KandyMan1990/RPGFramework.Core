using System.Threading.Tasks;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Core starting a game whose StreamingAssets holds no characters' file.</summary>
    internal sealed class WhenThereIsNoCharacterFile
    {
        private ICharacterDatabase       m_Database;
        private ICharacterPortraitLoader m_Loader;

        [SetUp]
        public void SetUp()
        {
            FakeStreamingAssetLoader none      = new FakeStreamingAssetLoader(null);
            CharacterPortraits       portraits = new CharacterPortraits(none, CharacterAuthoring.LOCATION);

            m_Database = CharacterAuthoring.Load(none, portraits);
            m_Loader   = portraits;
        }

        [Test]
        public void ThenNoCharacterIsFound()
        {
            Assert.That(m_Database.TryGetDefinition(Fnv1a64.Hash("Knight"), out CharacterDefinition _), Is.False);
        }

        [Test]
        public void ThenAMenuCanStillAskForThePortraits()
        {
            Task loading = m_Loader.LoadAsync();

            m_Loader.Release();

            Assert.That(loading.IsCompletedSuccessfully, Is.True);
        }
    }
}
