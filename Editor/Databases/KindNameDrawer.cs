using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An entry's kind, chosen from the kinds its database declares, so a typo cannot make a kind of its own; a kind no
    /// longer declared shows as written, and the export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(KindNameAttribute))]
    internal sealed class KindNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            KindNameAttribute  declared = (KindNameAttribute)attribute;
            SerializedProperty kinds    = property.serializedObject.FindProperty(declared.Kinds);
            DropdownField      field    = new DropdownField(property.displayName) { tooltip = property.tooltip };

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
            field.choices = DeclaredNames.Of(kinds, KindEntry.NAME);
            field.SetValueWithoutNotify(chosen);
        }
    }
}
