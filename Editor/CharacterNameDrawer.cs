using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A character, chosen from the project's character databases, so a typo cannot name no one; a character no longer
    /// in any database shows as written, and whatever exports it refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(CharacterNameAttribute))]
    internal sealed class CharacterNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            IReadOnlyList<string> characters = ((ICharacterNames)new CharacterNames()).Names;
            List<string>          choices    = new List<string>(characters.Count);

            for (int i = 0; i < characters.Count; i++)
            {
                choices.Add(characters[i]);
            }

            DropdownField field = new DropdownField(property.displayName) { tooltip = property.tooltip, choices = choices };

            field.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            field.SetValueWithoutNotify(property.stringValue);

            field.RegisterValueChangedCallback(e =>
            {
                property.stringValue = e.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });

            return field;
        }
    }
}
