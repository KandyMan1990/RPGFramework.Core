using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A database's inspector: each of its fields as the default inspector draws it, but its array of named entries
    /// master–detail, through <see cref="EntryListView" />.
    /// </summary>
    internal static class DatabaseInspector
    {
        private const string SCRIPT = "m_Script";

        /// <param name="serializedObject">The database's, as its editor has it.</param>
        /// <param name="entries">The array of entries, a field of the database.</param>
        /// <param name="nameField">Each entry's name, relative to the entry.</param>
        /// <param name="newName">What Add names an entry, a number added while it is taken.</param>
        /// <param name="namedBy">What names an entry elsewhere, given its name, for Delete's question to list; null where nothing does.</param>
        internal static VisualElement Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy)
        {
            EntryListView list = new EntryListView(serializedObject, entries, nameField, newName, namedBy, new SystemClipboard(), new ConfirmDialog());

            return Create(serializedObject, list);
        }

        private static VisualElement Create(SerializedObject serializedObject, EntryListView entries)
        {
            VisualElement      root     = new VisualElement();
            SerializedProperty property = serializedObject.GetIterator();
            bool               enter    = true;

            while (property.NextVisible(enter))
            {
                enter = false;

                if (property.propertyPath == entries.EntriesPath)
                {
                    root.Add(Heading(property));
                    root.Add(entries);

                    continue;
                }

                PropertyField field = new PropertyField(property.Copy());

                field.SetEnabled(property.propertyPath != SCRIPT);
                root.Add(field);
            }

            return root;
        }

        private static Label Heading(SerializedProperty entries)
        {
            Label heading = new Label(entries.displayName) { tooltip = entries.tooltip };

            heading.style.unityFontStyleAndWeight = FontStyle.Bold;
            heading.style.marginTop               = 6;
            heading.style.marginBottom            = 2;
            heading.style.marginLeft              = 3;

            return heading;
        }
    }
}
