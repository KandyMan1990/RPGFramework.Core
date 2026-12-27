using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion given 50 and 0, its effect saying how much it really did.</summary>
    internal sealed class WhenAnEffectReportsWhatItDid
    {
        [Test]
        public void ThenThatIsTheNumberTheItemsTextShows()
        {
            ItemUseResult result = Use(new EffectResult(20), ItemTarget.One, new[] { 2 });

            Assert.That(result.FirstAmount, Is.EqualTo(20));
        }

        [Test]
        public void ThenANumberItDoesNotGiveIsStillTheItems()
        {
            ItemUseResult result = Use(new EffectResult(20), ItemTarget.One, new[] { 2 });

            Assert.That(result.SecondAmount, Is.Zero);
        }

        [Test]
        public void ThenItMayGiveBoth()
        {
            ItemUseResult result = Use(new EffectResult(20, 3), ItemTarget.One, new[] { 2 });

            Assert.That(result.FirstAmount, Is.EqualTo(20));
            Assert.That(result.SecondAmount, Is.EqualTo(3));
        }

        [Test]
        public void ThenNothingIsStillAnAnswer()
        {
            Assert.That(Use(new EffectResult(0), ItemTarget.One, new[] { 2 }).FirstAmount, Is.Zero);
        }

        [Test]
        public void ThenItIsNoOutcome()
        {
            Assert.That(Use(new EffectResult(20), ItemTarget.One, new[] { 2 }).Outcome, Is.Zero);
        }

        [Test]
        public void ThenOneUsedOnAllShowsTheFirstMembers()
        {
            Assert.That(Use(new EffectResult(20), ItemTarget.All, new[] { 0, 1, 2 }).FirstAmount, Is.EqualTo(20));
        }

        private static ItemUseResult Use(EffectResult answered, ItemTarget target, int[] records)
        {
            FakeItemEffect  effect  = new FakeItemEffect(true, new[] { 0, 2 }, answered);
            IItemUseService service = ItemUses.Service(Inventories.Store(ItemUses.Memory(ItemUses.POTIONS)), effect);

            return service.Use(ItemUses.Potion(target, true), records);
        }
    }
}
