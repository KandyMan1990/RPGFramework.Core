using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Items;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Statuses;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>A spell database declaring a game's Warp, given Core's effects as its inspector's Add Core's Effects gives them.</summary>
    internal sealed class WhenCoresEffectsAreAddedToASpellDatabase
    {
        private const string WARP = "Warp";

        private SpellDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = ScriptableObject.CreateInstance<SpellDatabaseAsset>();

            SpellAuthoring.AddEffect(m_Asset, WARP, 0, "Field", EffectArgumentKind.Name, string.Empty, EffectArgumentKind.None);

            SerializedObject database = new SerializedObject(m_Asset);

            CoreEffectDeclarations.AddTo(database, SpellDatabaseAsset.EFFECTS, CoreEffectDeclarations.Spells);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenEachIsDeclaredButTheCamp()
        {
            string[] names = new string[m_Asset.Effects.Count];

            for (int i = 0; i < names.Length; i++)
            {
                names[i] = m_Asset.Effects[i].Name;
            }

            Assert.That(names, Is.EqualTo(new[] { WARP, CoreItemEffects.HEAL, CoreItemEffects.REVIVE, CoreItemEffects.CURE }));
        }

        [Test]
        public void ThenEachReadsWhatCoreReads()
        {
            EffectEntry revive = m_Asset.Effects[2];

            Assert.That(revive.First.Label, Is.EqualTo(CoreEffectDeclarations.SHARE));
            Assert.That(revive.Second.Label, Is.EqualTo(CoreEffectDeclarations.OF));
        }

        [Test]
        public void ThenTheDatabaseHasNoProblems()
        {
            Assert.That(SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey()), Is.Empty);
        }
    }
}
