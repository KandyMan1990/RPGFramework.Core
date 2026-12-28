using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Hashing;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>Two classes exported, one by a formula and one typed, and read back as Core reads them as the game starts.</summary>
    internal sealed class WhenClassesAreExported
    {
        private const string LOCATION = "StreamingAssets/Classes.bin";
        private const string WARRIOR  = "Warrior";
        private const string HEALER   = "Healer";

        private ClassDatabaseAsset       m_Asset;
        private byte[]                   m_File;
        private FakeStreamingAssetLoader m_StreamingAssets;
        private IClassDatabase           m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ClassAuthoring.Empty();

            ClassAuthoring.AddFormula(m_Asset, WARRIOR, 99, 1000, 0);
            ClassAuthoring.AddTyped(m_Asset, HEALER, 3, "10 25");

            m_File            = ClassExport.Write(m_Asset);
            m_StreamingAssets = new FakeStreamingAssetLoader(m_File);
            m_Database        = Load(m_StreamingAssets);
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheyAreReadFromTheClassFile()
        {
            Assert.That(m_StreamingAssets.Asked, Is.EqualTo(LOCATION));
        }

        [Test]
        public void ThenAClassHoldsItsLastLevelAndWhatEachTakes()
        {
            ClassDefinition healer = Find(HEALER);

            Assert.That(healer.LastLevel, Is.EqualTo(3));
            Assert.That(healer.GetExperienceAt(1), Is.Zero);
            Assert.That(healer.GetExperienceAt(2), Is.EqualTo(10));
            Assert.That(healer.GetExperienceAt(3), Is.EqualTo(35));
        }

        [Test]
        public void ThenAClassHoldsEveryLevelToItsLast()
        {
            ClassDefinition warrior = Find(WARRIOR);

            Assert.That(warrior.LastLevel, Is.EqualTo(99));
            Assert.That(warrior.GetExperienceAt(99), Is.EqualTo(98000));
        }

        [Test]
        public void ThenAClassTheGameLacksIsNotFound()
        {
            Assert.That(m_Database.TryGetDefinition(Fnv1a64.Hash("Thief"), out ClassDefinition _), Is.False);
        }

        [Test]
        public void ThenTheFileIsCurrent()
        {
            Assert.That(ClassExport.IsCurrent(m_File, m_Asset), Is.True);
        }

        [Test]
        public void ThenAnotherClassMakesTheFileStale()
        {
            ClassAuthoring.AddFormula(m_Asset, "Thief", 99, 1000, 0);

            Assert.That(ClassExport.IsCurrent(m_File, m_Asset), Is.False);
        }

        [Test]
        public void ThenAGameWithNoFileHasNoClasses()
        {
            IClassDatabase none = Load(new FakeStreamingAssetLoader(null));

            Assert.That(none.TryGetDefinition(Fnv1a64.Hash(WARRIOR), out ClassDefinition _), Is.False);
        }

        [Test]
        public void ThenAClassWhoseLevelsCannotBeWorkedOutIsRefused()
        {
            ClassAuthoring.AddTyped(m_Asset, "Thief", 3, "10");

            string[] problems = ClassExport.Problems(m_Asset, Array.Empty<CharacterDefinition>());

            Assert.That(problems, Is.EqualTo(new[] { "Thief's levels: it has 1 numbers, where a last level of 3 needs 2: one for each level from the second" }));
        }

        [Test]
        public void ThenTwoClassesOfOneNameAreRefused()
        {
            ClassAuthoring.AddFormula(m_Asset, WARRIOR, 99, 1000, 0);

            string[] problems = ClassExport.Problems(m_Asset, Array.Empty<CharacterDefinition>());

            Assert.That(problems, Is.EqualTo(new[] { "Classes 0 and 2 are both named Warrior" }));
        }

        private ClassDefinition Find(string name)
        {
            m_Database.TryGetDefinition(Fnv1a64.Hash(name), out ClassDefinition definition);

            return definition;
        }

        private static IClassDatabase Load(FakeStreamingAssetLoader streamingAssets)
        {
            ClassDatabase        database = new ClassDatabase(streamingAssets, LOCATION);
            IClassDatabaseLoader loader   = database;

            loader.LoadAsync().GetAwaiter().GetResult();

            return database;
        }
    }
}
