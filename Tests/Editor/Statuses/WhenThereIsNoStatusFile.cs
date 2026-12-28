using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>Core starting a game whose StreamingAssets holds no statuses' file.</summary>
    internal sealed class WhenThereIsNoStatusFile
    {
        private IStatusDatabase m_Database;
        private ulong           m_Poison;

        [SetUp]
        public void SetUp()
        {
            StatusDatabase        database = new StatusDatabase(new FakeStreamingAssetLoader(null), "StreamingAssets/Statuses.bin");
            IStatusDatabaseLoader loader   = database;

            loader.LoadAsync().GetAwaiter().GetResult();

            m_Database = database;
            m_Poison   = Fnv1a64.Hash(StatusAuthoring.POISON);
        }

        [Test]
        public void ThenTheGameHasNoStatuses()
        {
            Assert.That(m_Database.Statuses, Is.Empty);
        }

        [Test]
        public void ThenNoStatusIsFound()
        {
            Assert.That(m_Database.TryGetDefinition(m_Poison, out StatusDefinition _), Is.False);
        }

        [Test]
        public void ThenNoStatusHasAnIcon()
        {
            Assert.That(m_Database.GetIcon(m_Poison), Is.Null);
        }
    }
}
