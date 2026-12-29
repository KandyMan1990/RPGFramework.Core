using System;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Hashing;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>A Knight's portrait held by two screens, one open over the other, each letting go of it in turn.</summary>
    internal sealed class WhenThePortraitsAreLetGo
    {
        private const string KNIGHT   = "Knight";
        private const string NAME_KEY = "Characters/Knight";

        private Sprite                   m_Portrait;
        private CharacterDatabaseAsset   m_Asset;
        private CharacterPortraits       m_Portraits;
        private ICharacterPortraitLoader m_Loader;
        private CharacterDefinition      m_Knight;
        private Sprite                   m_Shown;

        [SetUp]
        public void SetUp()
        {
            m_Portrait = ItemAuthoring.Icon();
            m_Asset    = CharacterAuthoring.Empty();

            CharacterAuthoring.Add(m_Asset, KNIGHT, NAME_KEY, string.Empty, m_Portrait);

            FakeStreamingAssetLoader file = new FakeStreamingAssetLoader(CharacterExport.Write(m_Asset, new FakeIconEncoder(1)));

            m_Portraits = new CharacterPortraits(file, CharacterAuthoring.LOCATION);
            m_Loader    = m_Portraits;

            CharacterAuthoring.Load(file, m_Portraits).TryGetDefinition(Fnv1a64.Hash(KNIGHT), out m_Knight);

            m_Loader.LoadAsync().GetAwaiter().GetResult();
            m_Loader.LoadAsync().GetAwaiter().GetResult();

            m_Shown = m_Knight.Portrait;

            m_Loader.Release();
        }

        [TearDown]
        public void TearDown()
        {
            IDisposable portraits = m_Portraits;

            portraits.Dispose();
            Object.DestroyImmediate(m_Asset);
            ItemAuthoring.Destroy(m_Portrait);
        }

        [Test]
        public void ThenTheScreenLeftKeepsThem()
        {
            Assert.That(m_Knight.Portrait, Is.SameAs(m_Shown));
            Assert.That(m_Shown.rect.size, Is.EqualTo(new Vector2(4f, 2f)));
        }

        [Test]
        public void ThenNoneIsKept()
        {
            m_Loader.Release();

            Assert.That(m_Shown == null, Is.True);
            Assert.That(m_Knight.Portrait, Is.Null);
        }

        [Test]
        public void ThenTheNamesStay()
        {
            m_Loader.Release();

            Assert.That(m_Knight.NameKey, Is.EqualTo(Fnv1a64.Hash(NAME_KEY)));
        }

        [Test]
        public void ThenTheNextScreenReadsThemAgain()
        {
            m_Loader.Release();
            m_Loader.LoadAsync().GetAwaiter().GetResult();

            Assert.That(m_Knight.Portrait != null, Is.True);
        }
    }
}
