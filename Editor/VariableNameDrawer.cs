using RPGFramework.Core.Memory;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    [CustomPropertyDrawer(typeof(VariableNameAttribute))]
    internal sealed class VariableNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            VariableNameAttribute named = (VariableNameAttribute)attribute;

            return NameDropdown.Create(property, VariableNames.InProject(named.Width, named.Arrays));
        }
    }
}
