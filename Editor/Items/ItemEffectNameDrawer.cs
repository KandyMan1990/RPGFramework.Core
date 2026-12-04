using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An item's effect, chosen from the effects its database declares, or none, so a typo cannot make an effect of its
    /// own; an effect no longer declared shows as written, and the export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(ItemEffectNameAttribute))]
    internal sealed class ItemEffectNameDrawer : PropertyDrawer
    {
        private const string NONE = "None";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty effects = property.serializedObject.FindProperty(ItemDatabaseAsset.EFFECTS);
            DropdownField field = new DropdownField(property.displayName)
            {
                tooltip                     = property.tooltip,
                formatSelectedValueCallback = Format,
                formatListItemCallback      = Format
            };

            field.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            Offer(field, effects, property.stringValue);

            field.RegisterValueChangedCallback(e =>
            {
                property.stringValue = e.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });

            field.TrackPropertyValue(effects, _ => Offer(field, effects, property.stringValue));

            return field;
        }

        private static void Offer(DropdownField field, SerializedProperty effects, string chosen)
        {
            List<string> names = DeclaredItemNames.Of(effects, ItemEffectEntry.NAME);

            names.Insert(0, string.Empty);

            field.choices = names;
            field.SetValueWithoutNotify(chosen);
        }

        private static string Format(string effect)
        {
            return string.IsNullOrEmpty(effect) ? NONE : effect;
        }
    }
}
