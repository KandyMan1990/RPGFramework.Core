using NUnit.Framework;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>A script taking away the Bronze sword the Hero left with, none being carried.</summary>
    internal sealed class WhenAPieceIsTakenAwayFromSomeoneWhoLeft
    {
        [Test]
        public void ThenTheyKeepIt()
        {
            EquipmentGame game = new EquipmentGame(false);

            game.Service.TakeAway(EquipmentGame.BRONZE, 1);

            Assert.That(game.Equipment.GetEquipped(EquipmentGame.HERO_RECORD, EquipmentGame.WEAPON), Is.EqualTo(EquipmentGame.BRONZE));
        }
    }
}
