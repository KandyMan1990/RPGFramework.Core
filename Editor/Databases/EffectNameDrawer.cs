using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An entry's effect, chosen from the effects its database declares, or none, so a typo cannot make an effect of its
    /// own; an effect no longer declared shows as written, and the export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(EffectNameAttribute))]
    internal sealed class EffectNameDrawer : PropertyDrawer
    {
        private const string NONE = "None";

        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            string             list    = ((EffectNameAttribute)attribute).Effects;
            SerializedProperty effects = property.serializedObject.FindProperty(list);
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
            List<string> names = DeclaredNames.Of(effects, EffectEntry.NAME);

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
