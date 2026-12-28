using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>The usual status database exported, and read back as Core reads it as the game starts.</summary>
    internal sealed class WhenTheStatusesAreExported
    {
        private const string LOCATION = "StreamingAssets/Statuses.bin";

        private Sprite                   m_Icon;
        private StatusDatabaseAsset      m_Asset;
        private byte[]                   m_File;
        private FakeStreamingAssetLoader m_StreamingAssets;
        private StatusDatabase           m_Loaded;
        private IStatusDatabase          m_Database;
        private ulong                    m_Poison;
        private ulong                    m_Silence;
        private ulong                    m_Zombie;

        [SetUp]
        public void SetUp()
        {
            m_Icon            = ItemAuthoring.Icon();
            m_Asset           = StatusAuthoring.Usual(m_Icon);
            m_File            = StatusExport.Write(m_Asset, new FakeIconEncoder(1));
            m_StreamingAssets = new FakeStreamingAssetLoader(m_File);
            m_Loaded          = new StatusDatabase(m_StreamingAssets, LOCATION);
            m_Database        = m_Loaded;
            m_Poison          = Fnv1a64.Hash(StatusAuthoring.POISON);
            m_Silence         = Fnv1a64.Hash(StatusAuthoring.SILENCE);
            m_Zombie          = Fnv1a64.Hash(StatusAuthoring.ZOMBIE);

            IStatusDatabaseLoader loader = m_Loaded;

            loader.LoadAsync().GetAwaiter().GetResult();
        }

        [TearDown]
        public void TearDown()
        {
            System.IDisposable loaded = m_Loaded;

            loaded.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Icon);
        }

        [Test]
        public void ThenTheyAreReadFromTheStatusFile()
        {
            Assert.That(m_StreamingAssets.Asked, Is.EqualTo(LOCATION));
        }

        [Test]
        public void ThenTheyComeBackInTheirOrder()
        {
            ulong[] statuses = { m_Database.Statuses[0].Status, m_Database.Statuses[1].Status, m_Database.Statuses[2].Status };

            Assert.That(m_Database.Statuses.Count, Is.EqualTo(3));
            Assert.That(statuses, Is.EqualTo(new[] { m_Poison, m_Silence, m_Zombie }));
        }

        [Test]
        public void ThenAStatusIsFoundByItsNamesHash()
        {
            bool found = m_Database.TryGetDefinition(m_Silence, out StatusDefinition silence);

            Assert.That(found, Is.True);
            Assert.That(silence.Status, Is.EqualTo(m_Silence));
        }

        [Test]
        public void ThenAStatusHoldsItsNamesKey()
        {
            ulong key = Fnv1a64.Hash(StatusAuthoring.POISON_NAME);

            Assert.That(m_Database.Statuses[0].NameKey, Is.EqualTo(key));
        }

        [Test]
        public void ThenAStatusWithNoKeyHoldsZero()
        {
            Assert.That(m_Database.Statuses[1].NameKey, Is.Zero);
        }

        [Test]
        public void ThenOnlyTheStatusThatStopsCastingDoes()
        {
            bool[] stops = { m_Database.Statuses[0].StopsCasting, m_Database.Statuses[1].StopsCasting, m_Database.Statuses[2].StopsCasting };

            Assert.That(stops, Is.EqualTo(new[] { false, true, false }));
        }

        [Test]
        public void ThenOnlyTheStatusThatRefusesHealingDoes()
        {
            bool[] refuses = { m_Database.Statuses[0].RefusesHealing, m_Database.Statuses[1].RefusesHealing, m_Database.Statuses[2].RefusesHealing };

            Assert.That(refuses, Is.EqualTo(new[] { false, false, true }));
        }

        [Test]
        public void ThenAStatusHoldsWhatItCostsToWalkWith()
        {
            StatusDefinition poison = m_Database.Statuses[0];

            Assert.That(poison.WalkSeconds, Is.EqualTo(StatusAuthoring.POISON_EVERY));
            Assert.That(poison.WalkAmount, Is.EqualTo(StatusAuthoring.POISON_AMOUNT));
            Assert.That(poison.WalkPercent, Is.EqualTo(StatusAuthoring.POISON_PERCENT));
            Assert.That(poison.WalkSound, Is.EqualTo(StatusAuthoring.POISON_SOUND));
        }

        [Test]
        public void ThenAStatussIconIsMadeFromTheFilesEnd()
        {
            Sprite  icon = m_Database.GetIcon(m_Poison);
            Vector2 size = new Vector2(4f, 2f);

            Assert.That(icon.rect.size, Is.EqualTo(size));
        }

        [Test]
        public void ThenAStatusWithNoIconHasNone()
        {
            Assert.That(m_Database.GetIcon(m_Silence), Is.Null);
        }

        [Test]
        public void ThenTheFileIsCurrent()
        {
            bool current = StatusExport.IsCurrent(m_File, m_Asset, new FakeIconEncoder(1));

            Assert.That(current, Is.True);
        }

        [Test]
        public void ThenAChangedStatusMakesTheFileStale()
        {
            StatusAuthoring.SetBox(m_Asset, 0, StatusEntry.STOPS_CASTING, true);

            bool current = StatusExport.IsCurrent(m_File, m_Asset, new FakeIconEncoder(1));

            Assert.That(current, Is.False);
        }

        [Test]
        public void ThenAChangedIconMakesTheFileStale()
        {
            bool current = StatusExport.IsCurrent(m_File, m_Asset, new FakeIconEncoder(2));

            Assert.That(current, Is.False);
        }
    }
}
