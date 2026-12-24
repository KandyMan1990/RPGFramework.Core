using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The usual spell database exported, and loaded through the loader from a file held in memory.</summary>
    internal sealed class WhenTheSpellDatabaseIsLoaded
    {
        private const string LOCATION = "StreamingAssets/Spells.bin";

        private SpellDatabaseAsset       m_Asset;
        private FakeStreamingAssetLoader m_StreamingAssets;
        private ISpellDatabase           m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Asset = SpellAuthoring.Usual();

            byte[] file = SpellExport.Write(m_Asset, new EveryKey());

            m_StreamingAssets = new FakeStreamingAssetLoader(file);

            ISpellDatabaseLoader loader = new SpellDatabaseLoader(m_StreamingAssets, LOCATION);

            m_Database = loader.LoadAsync().GetAwaiter().GetResult();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenItIsReadFromTheSpellFile()
        {
            Assert.That(m_StreamingAssets.Asked, Is.EqualTo(LOCATION));
        }

        [Test]
        public void ThenItHoldsTheSpells()
        {
            ulong mend  = Fnv1a64.Hash(SpellAuthoring.MEND);
            bool  found = m_Database.TryGetDefinition(mend, out _);

            Assert.That(found, Is.True);
        }
    }
}
