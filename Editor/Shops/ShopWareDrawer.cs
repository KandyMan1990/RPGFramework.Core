using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A shop's ware: one picker over everything the project's goods put a price on, <c>Items/Potion</c> and
    /// <c>Spells/Mend</c>, above the variables it is on sale for. One no longer there, or no longer priced, shows as
    /// written, and the export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(ShopWareEntry))]
    internal sealed class ShopWareDrawer : PropertyDrawer
    {
        private const string LABEL = "Ware";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VisualElement root = new VisualElement();

            root.Add(new WareField(LABEL, property.FindPropertyRelative(ShopWareEntry.SOURCE), property.FindPropertyRelative(ShopWareEntry.NAME), true));
            root.Add(new PropertyField(property.FindPropertyRelative(ShopWareEntry.SHOWN_WHEN)));

            return root;
        }
    }
}
