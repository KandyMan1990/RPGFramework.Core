using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Tests.Tooling;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>
    /// The usual spell database with a second effect, Warp, reading a Field's name and Anywhere, a yes or no, and a Warp
    /// spell cast on no one, written 5 where its yes is kept; Mend starting on a member it would change; and a number left
    /// in Ember's first argument, which it has no effect to read. Exported and read back as a player reads it.
    /// </summary>
    internal sealed class WhenASpellFileHoldsEffects
    {
        private const string WARP       = "Warp";
        private const string FIELD      = "Entrance";
        private const int    WARP_SPELL = 3;

        private SpellDatabaseAsset m_Asset;
        private ISpellDatabase     m_Database;

        [SetUp]
        public void SetUp()
        {
            m_Asset = SpellAuthoring.Usual();

            SpellAuthoring.AddEffect(m_Asset, WARP, 0, "Field", EffectArgumentKind.Name, "Anywhere", EffectArgumentKind.Toggle);
            SpellAuthoring.AddSpell(m_Asset, WARP, "Magic/Warp", string.Empty, true, false);
            SpellAuthoring.SetSpellEffect(m_Asset, WARP_SPELL, WARP, ItemTarget.None, false);
            SpellAuthoring.SetSpellName(m_Asset, WARP_SPELL, SpellEntry.FIRST_ARGUMENT, FIELD);
            SpellAuthoring.SetSpellNumber(m_Asset, WARP_SPELL, SpellEntry.SECOND_ARGUMENT, 5);

            SpellAuthoring.SetSpellEffect(m_Asset, SpellAuthoring.MEND_SPELL, SpellAuthoring.HEAL, ItemTarget.One, true);
            SpellAuthoring.SetSpellNumber(m_Asset, SpellAuthoring.EMBER_SPELL, SpellEntry.FIRST_ARGUMENT, 9);

            byte[] file = SpellExport.Write(m_Asset, new EveryKey());

            m_Database = SpellFile.Read(file);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenASpellHoldsItsEffect()
        {
            SpellDefinition mend = Definition(SpellAuthoring.MEND);

            Assert.That(mend.Effect, Is.EqualTo(Fnv1a64.Hash(SpellAuthoring.HEAL)));
        }

        [Test]
        public void ThenASpellWithNoEffectHoldsZero()
        {
            SpellDefinition ember = Definition(SpellAuthoring.EMBER);

            Assert.That(ember.Effect, Is.Zero);
        }

        [Test]
        public void ThenEachSpellHoldsWhomItIsCastOn()
        {
            ItemTarget[] targets = { Definition(SpellAuthoring.MEND).Target, Definition(SpellAuthoring.SOOTHE).Target, Definition(WARP).Target };

            Assert.That(targets, Is.EqualTo(new[] { ItemTarget.One, ItemTarget.All, ItemTarget.None }));
        }

        [Test]
        public void ThenWhetherChoosingWhomFindsAMemberComesBack()
        {
            Assert.That(Definition(SpellAuthoring.MEND).FindsTarget, Is.True);
            Assert.That(Definition(SpellAuthoring.SOOTHE).FindsTarget, Is.False);
        }

        [Test]
        public void ThenANumberArgumentHoldsTheNumber()
        {
            Assert.That(Definition(SpellAuthoring.MEND).FirstArgument, Is.EqualTo(SpellAuthoring.MEND_AMOUNT));
            Assert.That(Definition(SpellAuthoring.SOOTHE).FirstArgument, Is.EqualTo(SpellAuthoring.SOOTHE_AMOUNT));
        }

        [Test]
        public void ThenANameArgumentHoldsTheNamesHash()
        {
            long field = unchecked((long)Fnv1a64.Hash(FIELD));

            Assert.That(Definition(WARP).FirstArgument, Is.EqualTo(field));
        }

        [Test]
        public void ThenAYesIsOne()
        {
            Assert.That(Definition(WARP).SecondArgument, Is.EqualTo(1));
        }

        [Test]
        public void ThenAnArgumentOfASpellWithNoEffectIsZero()
        {
            Assert.That(Definition(SpellAuthoring.EMBER).FirstArgument, Is.Zero);
        }

        [Test]
        public void ThenAnEffectsSoundComesBack()
        {
            ulong sound = m_Database.GetEffectSound(Fnv1a64.Hash(SpellAuthoring.HEAL));

            Assert.That(sound, Is.EqualTo(SpellAuthoring.HEAL_SOUND));
        }

        [Test]
        public void ThenAnEffectWithNoSoundAndOneNotDeclaredHaveNone()
        {
            ulong warp = m_Database.GetEffectSound(Fnv1a64.Hash(WARP));
            ulong fly  = m_Database.GetEffectSound(Fnv1a64.Hash("Fly"));

            Assert.That(warp, Is.Zero);
            Assert.That(fly, Is.Zero);
        }

        private SpellDefinition Definition(string spell)
        {
            m_Database.TryGetDefinition(Fnv1a64.Hash(spell), out SpellDefinition definition);

            return definition;
        }
    }
}
