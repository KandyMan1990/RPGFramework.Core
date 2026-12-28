using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Items;
using RPGFramework.Core.Tests.Databases;
using RPGFramework.Core.Tests.Statuses;
using UnityEngine;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>The usual spell database, which can be exported, each test giving it one flaw that stops the export.</summary>
    internal sealed class WhenASpellDatabaseIsChecked
    {
        private SpellDatabaseAsset m_Asset;

        [SetUp]
        public void SetUp()
        {
            m_Asset = SpellAuthoring.Usual();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(m_Asset);
        }

        [Test]
        public void ThenTheUsualDatabaseHasNoProblems()
        {
            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.Empty);
        }

        [Test]
        public void ThenASpellWithNoNameIsAProblem()
        {
            SpellAuthoring.SetSpellText(m_Asset, SpellAuthoring.SOOTHE_SPELL, SpellEntry.NAME, string.Empty);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Spell 1 has no name" }));
        }

        [Test]
        public void ThenTwoSpellsOfOneNameAreAProblem()
        {
            SpellAuthoring.SetSpellText(m_Asset, SpellAuthoring.EMBER_SPELL, SpellEntry.NAME, SpellAuthoring.MEND);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Spells 0 and 2 are both named Mend" }));
        }

        [Test]
        public void ThenAKeyNotWrittenSheetSlashKeyIsAProblem()
        {
            SpellAuthoring.SetSpellText(m_Asset, SpellAuthoring.MEND_SPELL, SpellEntry.DESCRIPTION_KEY, "MendHelp");

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Mend's description key 'MendHelp' is not written Sheet/Key" }));
        }

        [Test]
        public void ThenAnEffectWithNoNameIsAProblem()
        {
            SpellAuthoring.AddEffect(m_Asset, string.Empty, 0, string.Empty, EffectArgumentKind.None, string.Empty, EffectArgumentKind.None);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Effect 1 has no name" }));
        }

        [Test]
        public void ThenTwoEffectsOfOneNameAreAProblem()
        {
            SpellAuthoring.AddEffect(m_Asset, SpellAuthoring.HEAL, 0, SpellAuthoring.AMOUNT, EffectArgumentKind.Number, SpellAuthoring.PERCENT, EffectArgumentKind.Number);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Effects 0 and 1 are both named Heal" }));
        }

        [Test]
        public void ThenASpellCastInTheMenuWithNoEffectIsAProblem()
        {
            SpellAuthoring.SetSpellEffect(m_Asset, SpellAuthoring.MEND_SPELL, string.Empty, ItemTarget.One, false);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Mend can be used in the menu but has no effect" }));
        }

        [Test]
        public void ThenAnEffectTheDatabaseDoesNotDeclareIsAProblem()
        {
            SpellAuthoring.SetSpellEffect(m_Asset, SpellAuthoring.SOOTHE_SPELL, "Fly", ItemTarget.All, false);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Soothe's effect 'Fly' is not one the database declares" }));
        }

        [Test]
        public void ThenANameArgumentLeftEmptyIsAProblem()
        {
            SpellAuthoring.AddEffect(m_Asset, "Warp", 0, "Field", EffectArgumentKind.Name, string.Empty, EffectArgumentKind.None);
            SpellAuthoring.SetSpellEffect(m_Asset, SpellAuthoring.EMBER_SPELL, "Warp", ItemTarget.None, false);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Ember's Field names nothing" }));
        }

        [Test]
        public void ThenFindingAMemberForASpellNotCastOnOneIsAProblem()
        {
            SpellAuthoring.SetSpellEffect(m_Asset, SpellAuthoring.SOOTHE_SPELL, SpellAuthoring.HEAL, ItemTarget.All, true);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Soothe starts on a member it would change, but is not used on one member" }));
        }

        [Test]
        public void ThenOneOfCoresEffectsDeclaredOtherwiseIsAProblem()
        {
            SpellAuthoring.AddEffect(m_Asset, CoreItemEffects.REVIVE, 0, SpellAuthoring.AMOUNT, EffectArgumentKind.Number, string.Empty, EffectArgumentKind.None);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Revive is Core's effect, which reads Share, a number, and Of, a number: Add Core's Effects declares it so" }));
        }

        [Test]
        public void ThenAHealOfNothingIsAProblem()
        {
            SpellAuthoring.SetSpellNumber(m_Asset, SpellAuthoring.MEND_SPELL, SpellEntry.FIRST_ARGUMENT, 0);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.EqualTo(new[] { "Mend heals nothing: give it an Amount, a Percent or both" }));
        }

        [Test]
        public void ThenACampIsTheGamesOwn()
        {
            SpellAuthoring.AddEffect(m_Asset, CoreItemEffects.CAMP, 0, SpellAuthoring.AMOUNT, EffectArgumentKind.Number, string.Empty, EffectArgumentKind.None);

            string[] problems = SpellExport.Problems(m_Asset, new FakeStatusNames(), new EveryKey());

            Assert.That(problems, Is.Empty);
        }
    }
}
