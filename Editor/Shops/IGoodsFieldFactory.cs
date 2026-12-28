using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Makes the picker a shop's ware has, over everything the project's goods name, <c>Items/Potion</c> and
    /// <c>Equipment/IronSword</c>, for another package's inspector, or a game's, that names goods: what an enemy drops, say.
    /// </summary>
    public interface IGoodsFieldFactory
    {
        /// <summary>
        /// A picker writing the goods' source and their own name to two strings, what is written already shown even where
        /// nothing answers to it.
        /// </summary>
        /// <param name="label">What the field is called.</param>
        /// <param name="source">The string naming what the goods are one of, whose hash is their <c>GoodsSources</c>.</param>
        /// <param name="name">The string holding the goods' own name.</param>
        /// <param name="pricedOnly">Whether goods with no price, which no shop sells, are left out.</param>
        VisualElement Create(string label, SerializedProperty source, SerializedProperty name, bool pricedOnly);
    }
}
