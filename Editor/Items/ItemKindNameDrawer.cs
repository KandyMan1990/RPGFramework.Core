using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An item's kind, chosen from the kinds its database declares, so a typo cannot make a kind of its own; a kind no
    /// longer declared shows as written, and the export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(ItemKindNameAttribute))]
    internal sealed class ItemKindNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty kinds = property.serializedObject.FindProperty(ItemDatabaseAsset.KINDS);
            DropdownField      field = new DropdownField(property.displayName) { tooltip = property.tooltip };

            field.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            Offer(field, kinds, property.stringValue);

            field.RegisterValueChangedCallback(e =>
            {
                property.stringValue = e.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });

            field.TrackPropertyValue(kinds, _ => Offer(field, kinds, property.stringValue));

            return field;
        }

        private static void Offer(DropdownField field, SerializedProperty kinds, string chosen)
        {
            List<string> names = new List<string>(kinds.arraySize);

            for (int i = 0; i < kinds.arraySize; i++)
            {
                string name = kinds.GetArrayElementAtIndex(i).FindPropertyRelative(ItemKindEntry.NAME).stringValue;

                if (!string.IsNullOrEmpty(name) && !names.Contains(name))
                {
                    names.Add(name);
                }
            }

            field.choices = names;
            field.SetValueWithoutNotify(chosen);
        }
    }
}
