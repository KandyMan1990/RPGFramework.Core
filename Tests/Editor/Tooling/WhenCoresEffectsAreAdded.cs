using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Items;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Statuses;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>
    /// A database declaring a game's Battle, with a sound, and Core's Heal, with a sound but reading only an Amount, given
    /// Core's effects as its inspector's Add Core's Effects gives them.
    /// </summary>
    internal sealed class WhenCoresEffectsAreAdded
    {
        private const string BATTLE       = "Battle";
        private const ulong  BATTLE_SOUND = 0xBA77;

        private ItemDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ScriptableObject.CreateInstance<ItemDatabaseAsset>();

            ItemAuthoring.AddEffect(m_Asset, CoreItemEffects.HEAL, ItemAuthoring.HEAL_SOUND, ItemAuthoring.AMOUNT, EffectArgumentKind.Number, string.Empty, EffectArgumentKind.None);
            ItemAuthoring.AddEffect(m_Asset, BATTLE, BATTLE_SOUND, "Encounter", EffectArgumentKind.Name, string.Empty, EffectArgumentKind.None);

            SerializedObject database = new SerializedObject(m_Asset);

            CoreEffectDeclarations.AddTo(database, ItemDatabaseAsset.EFFECTS, CoreEffectDeclarations.Items);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenEachIsDeclaredOnceAfterTheGamesOwn()
        {
            string[] names = new string[m_Asset.Effects.Count];

            for (int i = 0; i < names.Length; i++)
            {
                names[i] = m_Asset.Effects[i].Name;
            }

            Assert.That(names, Is.EqualTo(new[] { CoreItemEffects.HEAL, BATTLE, CoreItemEffects.REVIVE, CoreItemEffects.CAMP, CoreItemEffects.CURE }));
        }

        [Test]
        public void ThenOneDeclaredOtherwiseReadsWhatCoreReads()
        {
            EffectEntry heal = m_Asset.Effects[0];

            Assert.That(heal.Second.Label, Is.EqualTo(CoreEffectDeclarations.PERCENT));
            Assert.That(heal.Second.Kind, Is.EqualTo(EffectArgumentKind.Number));
        }

        [Test]
        public void ThenItsSoundIsKept()
        {
            Assert.That(m_Asset.Effects[0].Sound, Is.EqualTo(ItemAuthoring.HEAL_SOUND));
        }

        [Test]
        public void ThenOneAddedHasNoSound()
        {
            Assert.That(m_Asset.Effects[2].Sound, Is.Zero);
        }

        [Test]
        public void ThenTheGamesOwnIsLeftAlone()
        {
            EffectEntry battle = m_Asset.Effects[1];

            Assert.That(battle.First.Kind, Is.EqualTo(EffectArgumentKind.Name));
            Assert.That(battle.Sound, Is.EqualTo(BATTLE_SOUND));
        }

        [Test]
        public void ThenTheDatabaseHasNoProblems()
        {
            string[] problems = ItemExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.Empty);
        }
    }
}
