using System.Collections.Generic;
using RPGFramework.Core.Memory;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A codex's entries as <see cref="EntryListView" /> lists them. Every entry added, duplicated or pasted, and every one
    /// given another category, is given the next element of its category's array, never one given before, so no two
    /// entries share a state and a save's state never passes to another entry; its detail shows which. Delete's question
    /// lists the paragraphs that lead to an entry.
    /// </summary>
    internal sealed class CodexEntries : IEntryList
    {
        private const string NEW_NAME = "NewEntry";
        private const string STATE    = "State";
        private const string NOWHERE  = "(none: choose a category)";
        private const string KEPT_IN  = "The element of its category's array its state is kept in, given as it is made or moved";

        private readonly SerializedObject m_SerializedObject;
        private readonly IEntryList       m_Entries;

        /// <param name="serializedObject">The codex's, as its editor has it.</param>
        internal CodexEntries(SerializedObject serializedObject)
        {
            m_SerializedObject = serializedObject;
            m_Entries          = new SerializedEntries(serializedObject, CodexDatabaseAsset.ENTRIES, CodexEntry.NAME, NEW_NAME, LinksTo, null);
        }

        SerializedObject IEntryList.SerializedObject => m_SerializedObject;

        string IEntryList.Path => CodexDatabaseAsset.ENTRIES;

        int IEntryList.Count => m_Entries.Count;

        string IEntryList.NameAt(int index) => m_Entries.NameAt(index);

        string[] IEntryList.Kinds => m_Entries.Kinds;

        bool IEntryList.Copies => m_Entries.Copies;

        string IEntryList.Removal => m_Entries.Removal;

        string IEntryList.RemovalQuestion(int[] chosen) => m_Entries.RemovalQuestion(chosen);

        int[] IEntryList.Add(int kind, int at)
        {
            int[]              added   = m_Entries.Add(kind, at);
            SerializedProperty entries = Entries();

            for (int i = 0; i < added.Length; i++)
            {
                Category(entries, added[i]).stringValue = CategoryFor(entries, added[i]);
            }

            return Give(added);
        }

        int[] IEntryList.Duplicate(int[] chosen, int at) => Give(m_Entries.Duplicate(chosen, at));

        void IEntryList.Remove(int[] chosen) => m_Entries.Remove(chosen);

        string IEntryList.Copy(int[] chosen) => m_Entries.Copy(chosen);

        bool IEntryList.Holds(string text) => m_Entries.Holds(text);

        int[] IEntryList.Paste(string text, int at) => Give(m_Entries.Paste(text, at));

        void IEntryList.Move(int from, int to) => m_Entries.Move(from, to);

        VisualElement IEntryList.Detail(int index)
        {
            VisualElement      detail   = m_Entries.Detail(index);
            SerializedProperty entry    = Entries().GetArrayElementAtIndex(index);
            SerializedProperty category = entry.FindPropertyRelative(CodexEntry.CATEGORY);
            TextField          state    = new TextField(STATE) { isReadOnly = true, tooltip = KEPT_IN };

            state.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            state.SetValueWithoutNotify(PlaceOf(entry));
            detail.Insert(CategoryField(detail) + 1, state);

            detail.TrackPropertyValue(category, _ =>
            {
                if (index >= Entries().arraySize)
                {
                    return;
                }

                Moved(index);
                state.SetValueWithoutNotify(PlaceOf(Entries().GetArrayElementAtIndex(index)));
            });

            return detail;
        }

        /// <summary>Gives an entry just given another category that category's next element.</summary>
        internal void Moved(int index)
        {
            GiveElement(Entries().GetArrayElementAtIndex(index));
            m_SerializedObject.ApplyModifiedProperties();
        }

        private string[] LinksTo(string name)
        {
            SerializedProperty entries = Entries();
            List<string>       links   = new List<string>();

            for (int i = 0; i < entries.arraySize; i++)
            {
                SerializedProperty entry      = entries.GetArrayElementAtIndex(i);
                SerializedProperty paragraphs = entry.FindPropertyRelative(CodexEntry.PARAGRAPHS);

                for (int j = 0; j < paragraphs.arraySize; j++)
                {
                    if (paragraphs.GetArrayElementAtIndex(j).FindPropertyRelative(CodexParagraphEntry.LEADS_TO).stringValue == name)
                    {
                        links.Add($"{entry.FindPropertyRelative(CodexEntry.NAME).stringValue}'s paragraph {j + 1}");
                    }
                }
            }

            return links.ToArray();
        }

        private SerializedProperty Entries() => m_SerializedObject.FindProperty(CodexDatabaseAsset.ENTRIES);

        private SerializedProperty Categories() => m_SerializedObject.FindProperty(CodexDatabaseAsset.CATEGORIES);

        private static SerializedProperty Category(SerializedProperty entries, int index) => entries.GetArrayElementAtIndex(index).FindPropertyRelative(CodexEntry.CATEGORY);

        private int[] Give(int[] places)
        {
            SerializedProperty entries = Entries();

            for (int i = 0; i < places.Length; i++)
            {
                GiveElement(entries.GetArrayElementAtIndex(places[i]));
            }

            return places;
        }

        // Its category's next element, or none for an entry naming no category the codex declares.
        private void GiveElement(SerializedProperty entry)
        {
            SerializedProperty element  = entry.FindPropertyRelative(CodexEntry.ELEMENT);
            SerializedProperty category = FindCategory(entry.FindPropertyRelative(CodexEntry.CATEGORY).stringValue);

            if (category == null)
            {
                element.intValue = CodexEntry.NO_ELEMENT;
                return;
            }

            SerializedProperty next = category.FindPropertyRelative(CodexCategoryEntry.NEXT_ELEMENT);

            element.intValue = next.intValue;
            next.intValue++;
        }

        // The category of the entry before it, as one is added after those it belongs with; else the first.
        private string CategoryFor(SerializedProperty entries, int index)
        {
            if (index > 0)
            {
                return Category(entries, index - 1).stringValue;
            }

            SerializedProperty categories = Categories();

            return categories.arraySize == 0 ? string.Empty : categories.GetArrayElementAtIndex(0).FindPropertyRelative(CodexCategoryEntry.NAME).stringValue;
        }

        private SerializedProperty FindCategory(string name)
        {
            SerializedProperty categories = Categories();

            for (int i = 0; i < categories.arraySize; i++)
            {
                SerializedProperty category = categories.GetArrayElementAtIndex(i);

                if (!string.IsNullOrEmpty(name) && category.FindPropertyRelative(CodexCategoryEntry.NAME).stringValue == name)
                {
                    return category;
                }
            }

            return null;
        }

        // As scripts and the debug room write it: CodexBestiary[12].
        private string PlaceOf(SerializedProperty entry)
        {
            SerializedProperty category = FindCategory(entry.FindPropertyRelative(CodexEntry.CATEGORY).stringValue);
            int                element  = entry.FindPropertyRelative(CodexEntry.ELEMENT).intValue;

            if (category == null || element < 0)
            {
                return NOWHERE;
            }

            return VariablePath.Element(category.FindPropertyRelative(CodexCategoryEntry.ARRAY).stringValue, element);
        }

        private static int CategoryField(VisualElement detail)
        {
            for (int i = 0; i < detail.childCount; i++)
            {
                PropertyField field = detail[i] as PropertyField;

                if (field != null && field.bindingPath.EndsWith(CodexEntry.CATEGORY))
                {
                    return i;
                }
            }

            return detail.childCount - 1;
        }
    }
}
