using UnityEngine;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Tests.Input
{
    /// <summary>A game's button icons: a sprite for each name, as its Sprite Asset lists them.</summary>
    internal sealed class ButtonSprites
    {
        internal ButtonSprites(params string[] names)
        {
            Asset = ScriptableObject.CreateInstance<SpriteAsset>();

            for (int i = 0; i < names.Length; i++)
            {
                Asset.spriteCharacterTable.Add(new SpriteCharacter { name = names[i] });
            }
        }

        internal SpriteAsset Asset { get; }

        internal void Destroy()
        {
            Object.DestroyImmediate(Asset);
        }
    }
}
