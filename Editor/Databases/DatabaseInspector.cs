using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A database's inspector: each of its fields as the default inspector draws it, but its array of named entries, or
    /// of assets, master–detail, through <see cref="EntryListView" />.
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
            => Create(serializedObject, entries, nameField, newName, namedBy, null);

        /// <param name="serializedObject">The database's, as its editor has it.</param>
        /// <param name="entries">The array of entries, a field of the database.</param>
        /// <param name="nameField">Each entry's name, relative to the entry.</param>
        /// <param name="newName">What Add names an entry, a number added while it is taken.</param>
        /// <param name="namedBy">What names an entry elsewhere, given its name, for Delete's question to list; null where nothing does.</param>
        /// <param name="more">What the chosen entry shows below its fields, given its name; null for nothing.</param>
        internal static VisualElement Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy,
                                             Func<string, VisualElement> more)
        {
            IEntryList list = new SerializedEntries(serializedObject, entries, nameField, newName, namedBy, more);

            return Around(serializedObject, new EntryListView(list, new SystemClipboard(), new ConfirmDialog()));
        }

        /// <param name="serializedObject">The list's owner's, as its editor has it.</param>
        /// <param name="entries">The array, a field of the owner.</param>
        /// <param name="reference">The asset within each element, relative to it; empty where the element is the asset.</param>
        /// <param name="factory">What Add makes.</param>
        internal static VisualElement CreateForAssets(SerializedObject serializedObject, string entries, string reference, IListedAssetFactory factory)
        {
            IEntryList list = new ListedAssets(serializedObject, entries, reference, factory);

            return Around(serializedObject, new EntryListView(list, new SystemClipboard(), new ConfirmDialog()));
        }

        /// <summary>Every field of the owner as the default inspector draws it, the list in its array's place, bound.</summary>
        internal static VisualElement Around(SerializedObject serializedObject, EntryListView entries)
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

            root.Bind(serializedObject);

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
