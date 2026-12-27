using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Items;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Items
{
    /// <summary>A Potion given 50 and 0 whose effect changes the member in record 2 and has nothing to say.</summary>
    internal sealed class WhenAnEffectReportsNothing
    {
        [Test]
        public void ThenTheItemsTextShowsTheItemsOwnNumbers()
        {
            Assert.That(Use(2).FirstAmount, Is.EqualTo(50));
        }

        [Test]
        public void ThenSoItDoesWhereNoOneIsChanged()
        {
            ItemUseResult result = Use(1);

            Assert.That(result.Used, Is.False);
            Assert.That(result.FirstAmount, Is.EqualTo(50));
        }

        [Test]
        public void ThenThereIsNoOutcome()
        {
            Assert.That(Use(2).Outcome, Is.Zero);
        }

        private static ItemUseResult Use(int record)
        {
            FakeItemEffect  effect  = new FakeItemEffect(true, new[] { 2 }, default(EffectResult));
            IItemUseService service = ItemUses.Service(Inventories.Store(ItemUses.Memory(ItemUses.POTIONS)), effect);

            return service.Use(ItemUses.Potion(ItemTarget.One, true), new[] { record });
        }
    }
}
