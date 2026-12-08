using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>Whether a player can load an asset of a type, which decides where the Game Data window's Create puts it.</summary>
    internal sealed class WhenATypeIsCheckedForAPlayer
    {
        [Test]
        public void ThenARuntimeTypeIsIncluded()
        {
            Assert.IsTrue(PlayerAssemblies.Include(typeof(VariableMapAsset)));
        }

        [Test]
        public void ThenAnEditorTypeIsNot()
        {
            Assert.IsFalse(PlayerAssemblies.Include(typeof(ItemDatabaseAsset)));
        }

        [Test]
        public void ThenAPrecompiledTypeIsIncluded()
        {
            Assert.IsTrue(PlayerAssemblies.Include(typeof(UnityEngine.ScriptableObject)));
        }
    }
}
