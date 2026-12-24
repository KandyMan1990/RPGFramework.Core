using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An entry chosen from those of the codex being edited, in its order, or none; one no longer there shows as written,
    /// and the export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(CodexEntryNameAttribute))]
    internal sealed class CodexEntryNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedProperty entries = property.serializedObject.FindProperty(CodexDatabaseAsset.ENTRIES);
            List<string>       names   = DeclaredNames.Of(entries, CodexEntry.NAME);

            return NameDropdown.Create(property, names);
        }
    }
}
