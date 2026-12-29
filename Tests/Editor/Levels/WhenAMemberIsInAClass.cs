using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Levels;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Levels
{
    /// <summary>A roster of a character in a class of three levels, one in no class, and a record no one wears.</summary>
    internal sealed class WhenAMemberIsInAClass
    {
        private const string CLASS     = "Warrior";
        private const string IN_CLASS  = "Fighter";
        private const string CLASSLESS = "Traveller";

        private ClassDatabaseAsset     m_Classes;
        private CharacterDatabaseAsset m_Characters;
        private ILevelProvider         m_Provider;

        [SetUp]
        public void SetUp()
        {
            m_Classes = ClassAuthoring.Empty();
            ClassAuthoring.AddFormula(m_Classes, CLASS, 3, 100, 50);

            m_Characters = CharacterAuthoring.Empty();
            CharacterAuthoring.Add(m_Characters, IN_CLASS,  string.Empty, CLASS,        null);
            CharacterAuthoring.Add(m_Characters, CLASSLESS, string.Empty, string.Empty, null);

            LevelledRoster       roster = new LevelledRoster();
            ClassDatabase        loaded = new ClassDatabase(new FakeStreamingAssetLoader(ClassExport.Write(m_Classes)), "Classes.bin");
            IClassDatabaseLoader loader = loaded;

            loader.LoadAsync().GetAwaiter().GetResult();

            m_Provider = new ClassLevelProvider(roster.WornBy(Fnv1a64.Hash(IN_CLASS), Fnv1a64.Hash(CLASSLESS)), CharacterAuthoring.Load(m_Characters), loaded);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Classes);
            Object.DestroyImmediate(m_Characters);
        }

        [Test]
        public void ThenTheirLastLevelIsTheClasss()
        {
            Assert.That(m_Provider.GetLastLevel(0), Is.EqualTo(3));
        }

        [Test]
        public void ThenEachLevelTakesWhatTheClassSays()
        {
            uint[] totals = { m_Provider.GetExperienceAt(0, 1), m_Provider.GetExperienceAt(0, 2), m_Provider.GetExperienceAt(0, 3) };

            Assert.That(totals, Is.EqualTo(new uint[] { 0, 100, 250 }));
        }

        [Test]
        public void ThenACharacterWithNoClassGainsNone()
        {
            Assert.That(m_Provider.GetLastLevel(1), Is.Zero);
        }

        [Test]
        public void ThenARecordNoOneWearsGainsNone()
        {
            Assert.That(m_Provider.GetLastLevel(2), Is.Zero);
        }
    }
}
