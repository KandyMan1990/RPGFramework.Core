using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// Two characters exported and read back as Core reads them as the game starts: a Knight with a name, a class and a
    /// portrait, and a Shadow with none of them. Nothing holds the portraits.
    /// </summary>
    internal sealed class WhenTheCharactersAreExported
    {
        private const string KNIGHT   = "Knight";
        private const string SHADOW   = "Shadow";
        private const string NAME_KEY = "Characters/Knight";
        private const string CLASS    = "Warrior";

        private Sprite                   m_Portrait;
        private CharacterDatabaseAsset   m_Asset;
        private byte[]                   m_File;
        private FakeStreamingAssetLoader m_StreamingAssets;
        private ICharacterDatabase       m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Portrait = ItemAuthoring.Icon();
            m_Asset    = CharacterAuthoring.Empty();

            CharacterAuthoring.Add(m_Asset, KNIGHT, NAME_KEY,     CLASS,        m_Portrait);
            CharacterAuthoring.Add(m_Asset, SHADOW, string.Empty, string.Empty, null);

            m_File            = CharacterExport.Write(m_Asset, new FakeIconEncoder(1));
            m_StreamingAssets = new FakeStreamingAssetLoader(m_File);
            m_Database        = CharacterAuthoring.Load(m_StreamingAssets, new CharacterPortraits(m_StreamingAssets, CharacterAuthoring.LOCATION));
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Portrait);
        }

        [Test]
        public void ThenTheyAreReadFromTheCharacterFile()
        {
            Assert.That(m_StreamingAssets.Asked, Is.EqualTo(CharacterAuthoring.LOCATION));
        }

        [Test]
        public void ThenEachIsFoundByItsName()
        {
            CharacterDefinition[] found = { Find(KNIGHT), Find(SHADOW) };

            Assert.That(found, Has.None.Null);
        }

        [Test]
        public void ThenItsNamesKeyAndSheetGoWithIt()
        {
            ulong[] name = { Find(KNIGHT).NameKey, Find(KNIGHT).NameSheet };

            Assert.That(name, Is.EqualTo(new[] { Fnv1a64.Hash(NAME_KEY), Fnv1a64.Hash("Characters") }));
        }

        [Test]
        public void ThenItsClassGoesWithIt()
        {
            Assert.That(Find(KNIGHT).Class, Is.EqualTo(Fnv1a64.Hash(CLASS)));
        }

        [Test]
        public void ThenOneWithNoNameOrClassHoldsZeros()
        {
            ulong[] blank = { Find(SHADOW).NameKey, Find(SHADOW).NameSheet, Find(SHADOW).Class };

            Assert.That(blank, Is.EqualTo(new ulong[] { 0, 0, 0 }));
        }

        [Test]
        public void ThenNoPortraitIsKept()
        {
            Assert.That(Find(KNIGHT).Portrait, Is.Null);
        }

        [Test]
        public void ThenTheFileIsCurrent()
        {
            Assert.That(CharacterExport.IsCurrent(m_File, m_Asset, new FakeIconEncoder(1)), Is.True);
        }

        [Test]
        public void ThenAnotherCharacterMakesTheFileStale()
        {
            CharacterAuthoring.Add(m_Asset, "Mage", string.Empty, string.Empty, null);

            Assert.That(CharacterExport.IsCurrent(m_File, m_Asset, new FakeIconEncoder(1)), Is.False);
        }

        [Test]
        public void ThenAChangedPortraitMakesTheFileStale()
        {
            Assert.That(CharacterExport.IsCurrent(m_File, m_Asset, new FakeIconEncoder(2)), Is.False);
        }

        [Test]
        public void ThenTwoOfOneNameAreRefused()
        {
            CharacterAuthoring.Add(m_Asset, KNIGHT, string.Empty, string.Empty, null);

            string[] problems = CharacterExport.Problems(m_Asset, new[] { CLASS }, new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Characters 0 and 2 are both named Knight" }));
        }

        [Test]
        public void ThenANameNoSheetHoldsIsRefused()
        {
            string[] problems = CharacterExport.Problems(m_Asset, new[] { CLASS }, new EveryKeyBut(NAME_KEY));

            Assert.That(problems, Has.Length.EqualTo(1).And.All.Contain(NAME_KEY));
        }

        private CharacterDefinition Find(string name)
        {
            m_Database.TryGetDefinition(Fnv1a64.Hash(name), out CharacterDefinition definition);

            return definition;
        }
    }
}
