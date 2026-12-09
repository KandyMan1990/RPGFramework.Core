using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A database's named entries master–detail: a searchable list of them by name, several chosen at once, with Add,
    /// Duplicate, Delete, Copy and Paste on a toolbar and each row's context menu, and the chosen entry's fields beside
    /// it. A name is an entry's identity, so Add, Duplicate and Paste give one that is free.
    /// </summary>
    internal sealed class EntryListView : VisualElement
    {
        private const float HEIGHT     = 420f;
        private const float LIST_WIDTH = 240f;
        private const float ROW_HEIGHT = 20f;

        /// <summary>Copied entries' first line, before their type, so a paste takes only entries of its own type.</summary>
        private const string HEADER = "RPG Framework entries: ";

        private const string NO_NAME = "(no name)";
        private const string NONE    = "Choose an entry, or Add one.";
        private const string SEVERAL = " entries chosen: Duplicate, Delete and Copy take them all.";

        private const string DELETE_TITLE   = "Delete";
        private const string DELETE_ONE     = "Delete ";
        private const string DELETE_SEVERAL = "Delete these ";
        private const string DELETE_ENTRIES = " entries?";
        private const string DELETE_NAMED   = "\n\nSomething names what you are deleting, and will name nothing once it is gone:\n\n";

        private const string ADD       = "Add";
        private const string DUPLICATE = "Duplicate";
        private const string DELETE    = "Delete";
        private const string COPY      = "Copy";
        private const string PASTE     = "Paste";

        private readonly SerializedObject       m_SerializedObject;
        private readonly string                 m_EntriesPath;
        private readonly string                 m_NameField;
        private readonly string                 m_NewName;
        private readonly Type                   m_EntryType;
        private readonly Func<string, string[]> m_NamedBy;
        private readonly IClipboard             m_Clipboard;
        private readonly IConfirmDialog         m_Dialog;
        private readonly List<int>              m_Shown;
        private readonly ToolbarSearchField     m_Search;
        private readonly ListView               m_List;
        private readonly ScrollView             m_Detail;
        private readonly ToolbarButton          m_Duplicate;
        private readonly ToolbarButton          m_Delete;
        private readonly ToolbarButton          m_Copy;

        private string m_Filter;
        private int[]  m_Chosen;
        private int    m_Size;

        /// <param name="serializedObject">The database's.</param>
        /// <param name="entriesPath">The array of entries, a field of the database.</param>
        /// <param name="nameField">Each entry's name, relative to the entry.</param>
        /// <param name="newName">What Add names an entry, a number added while it is taken.</param>
        /// <param name="namedBy">What names an entry elsewhere, given its name, for Delete's question to list; null where nothing does.</param>
        /// <param name="clipboard">Where Copy puts entries and Paste reads them.</param>
        /// <param name="dialog">What Delete asks.</param>
        internal EntryListView(SerializedObject serializedObject, string entriesPath, string nameField, string newName,
                               Func<string, string[]> namedBy, IClipboard clipboard, IConfirmDialog dialog)
        {
            m_SerializedObject = serializedObject;
            m_EntriesPath      = entriesPath;
            m_NameField        = nameField;
            m_NewName          = newName;
            m_EntryType        = EntryTypeOf(serializedObject.targetObject.GetType(), entriesPath);
            m_NamedBy          = namedBy;
            m_Clipboard        = clipboard;
            m_Dialog           = dialog;
            m_Shown            = new List<int>();
            m_Search           = new ToolbarSearchField();
            m_List             = new ListView(m_Shown, ROW_HEIGHT, MakeRow, BindRow);
            m_Detail           = new ScrollView();
            m_Duplicate        = new ToolbarButton(Duplicate) { text = DUPLICATE, tooltip = "Copy the chosen entries in place, each given a free name" };
            m_Delete           = new ToolbarButton(Delete) { text = DELETE, tooltip = "Remove the chosen entries, asking first and saying what names them" };
            m_Copy             = new ToolbarButton(Copy) { text = COPY, tooltip = "Put the chosen entries on the clipboard, to paste into a database of the same type, in this project or another" };
            m_Filter           = string.Empty;
            m_Chosen           = Array.Empty<int>();

            m_Search.style.flexGrow = 1;
            m_Search.style.width    = StyleKeyword.Auto;
            m_Search.RegisterValueChangedCallback(changed => Search(changed.newValue));

            m_List.selectionType          =  SelectionType.Multiple;
            m_List.reorderMode            =  ListViewReorderMode.Simple;
            m_List.style.flexGrow         =  1;
            m_List.selectedIndicesChanged += OnChosen;
            m_List.itemIndexChanged       += OnMoved;
            m_List.AddManipulator(new ContextualMenuManipulator(OnListMenu));

            m_Detail.style.paddingLeft  = 4;
            m_Detail.style.paddingRight = 4;

            Toolbar toolbar = new Toolbar();

            toolbar.Add(m_Search);
            toolbar.Add(new ToolbarButton(Add) { text = ADD, tooltip = "Add an entry after the chosen ones, given a free name" });
            toolbar.Add(m_Duplicate);
            toolbar.Add(m_Delete);
            toolbar.Add(m_Copy);
            toolbar.Add(new ToolbarButton(Paste) { text = PASTE, tooltip = "Add the entries on the clipboard after the chosen ones, a taken name made free" });

            TwoPaneSplitView split = new TwoPaneSplitView(0, LIST_WIDTH, TwoPaneSplitViewOrientation.Horizontal);

            split.style.flexGrow = 1;
            split.Add(m_List);
            split.Add(m_Detail);

            style.height = HEIGHT;

            Add(toolbar);
            Add(split);

            this.TrackSerializedObjectValue(serializedObject, _ => OnChanged());

            Refresh();
            ShowDetail();
        }

        internal string EntriesPath => m_EntriesPath;

        /// <summary>Shows only the entries whose names hold <paramref name="text" />, in any case.</summary>
        internal void Search(string text)
        {
            m_Filter = text ?? string.Empty;

            Refresh();
            Choose(ShownOf(m_Chosen));
        }

        /// <summary>Chooses these entries, by their places in the array, as choosing them in the list would.</summary>
        internal void Choose(params int[] entries)
        {
            int[] chosen = (int[])entries.Clone();

            Array.Sort(chosen);

            m_Chosen = chosen;

            List<int> positions = new List<int>();

            for (int i = 0; i < chosen.Length; i++)
            {
                int position = m_Shown.IndexOf(chosen[i]);

                if (position >= 0)
                {
                    positions.Add(position);
                }
            }

            m_List.SetSelectionWithoutNotify(positions);

            if (positions.Count > 0 && m_List.panel != null)
            {
                m_List.ScrollToItem(positions[positions.Count - 1]);
            }

            ShowDetail();
        }

        internal void Add()
        {
            ClearSearch();

            SerializedProperty entries = Entries();
            int                at      = After();

            entries.InsertArrayElementAtIndex(at);

            SerializedProperty added = entries.GetArrayElementAtIndex(at);

            added.boxedValue = Activator.CreateInstance(m_EntryType, true);
            added.FindPropertyRelative(m_NameField).stringValue = FreeName(m_NewName, NamesExcept(entries, at));

            Apply(at);
        }

        internal void Duplicate()
        {
            if (m_Chosen.Length == 0)
            {
                return;
            }

            ClearSearch();
            Insert(Values(m_Chosen), After());
        }

        internal void Delete()
        {
            if (m_Chosen.Length == 0)
            {
                return;
            }

            SerializedProperty entries = Entries();

            if (!m_Dialog.Confirm(DELETE_TITLE, Question(entries), DELETE))
            {
                return;
            }

            for (int i = m_Chosen.Length - 1; i >= 0; i--)
            {
                entries.DeleteArrayElementAtIndex(m_Chosen[i]);
            }

            int next = m_Chosen[0] < entries.arraySize ? m_Chosen[0] : entries.arraySize - 1;

            Apply(next >= 0 ? new[] { next } : Array.Empty<int>());
        }

        internal void Copy()
        {
            if (m_Chosen.Length == 0)
            {
                return;
            }

            object[]      values = Values(m_Chosen);
            StringBuilder text   = new StringBuilder(HEADER).Append(m_EntryType.FullName).Append('\n');

            for (int i = 0; i < values.Length; i++)
            {
                text.Append(EditorJsonUtility.ToJson(values[i])).Append('\n');
            }

            m_Clipboard.Text = text.ToString();
        }

        internal void Paste()
        {
            object[] values = Pasted();

            if (values.Length == 0)
            {
                return;
            }

            ClearSearch();
            Insert(values, After());
        }

        private SerializedProperty Entries() => m_SerializedObject.FindProperty(m_EntriesPath);

        private string NameAt(SerializedProperty entries, int index) => entries.GetArrayElementAtIndex(index).FindPropertyRelative(m_NameField).stringValue;

        private int After() => m_Chosen.Length > 0 ? m_Chosen[m_Chosen.Length - 1] + 1 : Entries().arraySize;

        private void Refresh()
        {
            SerializedProperty entries = Entries();

            m_Size = entries.arraySize;
            m_Shown.Clear();

            for (int i = 0; i < m_Size; i++)
            {
                if (Matches(NameAt(entries, i)))
                {
                    m_Shown.Add(i);
                }
            }

            m_List.reorderable = m_Filter.Length == 0;
            m_List.RefreshItems();
        }

        private bool Matches(string name) => m_Filter.Length == 0 || (name != null && name.IndexOf(m_Filter, StringComparison.OrdinalIgnoreCase) >= 0);

        private void ClearSearch()
        {
            if (m_Filter.Length == 0)
            {
                return;
            }

            m_Search.SetValueWithoutNotify(string.Empty);
            m_Filter = string.Empty;

            Refresh();
        }

        private int[] ShownOf(int[] entries)
        {
            int count = 0;

            for (int i = 0; i < entries.Length; i++)
            {
                if (m_Shown.Contains(entries[i]))
                {
                    count++;
                }
            }

            int[] shown = new int[count];
            int   next  = 0;

            for (int i = 0; i < entries.Length; i++)
            {
                if (m_Shown.Contains(entries[i]))
                {
                    shown[next++] = entries[i];
                }
            }

            return shown;
        }

        private void ShowDetail()
        {
            m_Detail.Clear();
            m_Duplicate.SetEnabled(m_Chosen.Length > 0);
            m_Delete.SetEnabled(m_Chosen.Length > 0);
            m_Copy.SetEnabled(m_Chosen.Length > 0);

            if (m_Chosen.Length != 1)
            {
                m_Detail.Add(new Label(m_Chosen.Length == 0 ? NONE : m_Chosen.Length + SEVERAL));

                return;
            }

            SerializedProperty entry = Entries().GetArrayElementAtIndex(m_Chosen[0]);
            SerializedProperty end   = entry.GetEndProperty();
            SerializedProperty field = entry.Copy();
            bool               enter = true;

            while (field.NextVisible(enter) && !SerializedProperty.EqualContents(field, end))
            {
                enter = false;

                m_Detail.Add(new PropertyField(field.Copy()));
            }

            m_Detail.Bind(m_SerializedObject);
        }

        private void Insert(object[] values, int at)
        {
            SerializedProperty entries  = Entries();
            int[]              inserted = new int[values.Length];

            for (int i = 0; i < values.Length; i++)
            {
                int index = at + i;

                entries.InsertArrayElementAtIndex(index);

                SerializedProperty entry = entries.GetArrayElementAtIndex(index);

                entry.boxedValue = values[i];

                SerializedProperty name = entry.FindPropertyRelative(m_NameField);

                name.stringValue = FreeName(name.stringValue, NamesExcept(entries, index));
                inserted[i]      = index;
            }

            Apply(inserted);
        }

        private void Apply(params int[] chosen)
        {
            m_SerializedObject.ApplyModifiedProperties();

            Refresh();
            Choose(chosen);
        }

        private object[] Values(int[] indices)
        {
            SerializedProperty entries = Entries();
            object[]           values  = new object[indices.Length];

            for (int i = 0; i < indices.Length; i++)
            {
                values[i] = entries.GetArrayElementAtIndex(indices[i]).boxedValue;
            }

            return values;
        }

        private object[] Pasted()
        {
            string text   = m_Clipboard.Text;
            string header = HEADER + m_EntryType.FullName + "\n";

            if (string.IsNullOrEmpty(text))
            {
                return Array.Empty<object>();
            }

            text = text.Replace("\r", string.Empty);

            if (!text.StartsWith(header, StringComparison.Ordinal))
            {
                return Array.Empty<object>();
            }

            string[] lines  = text.Substring(header.Length).Split('\n', StringSplitOptions.RemoveEmptyEntries);
            object[] values = new object[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                values[i] = Activator.CreateInstance(m_EntryType, true);

                EditorJsonUtility.FromJsonOverwrite(lines[i], values[i]);
            }

            return values;
        }

        /// <summary>Delete's question: the chosen entry by name, or how many, then what names each, a line each.</summary>
        private string Question(SerializedProperty entries)
        {
            StringBuilder question = new StringBuilder();

            if (m_Chosen.Length == 1)
            {
                string name = NameAt(entries, m_Chosen[0]);

                question.Append(DELETE_ONE).Append(string.IsNullOrEmpty(name) ? NO_NAME : name).Append('?');
            }
            else
            {
                question.Append(DELETE_SEVERAL).Append(m_Chosen.Length).Append(DELETE_ENTRIES);
            }

            if (m_NamedBy == null)
            {
                return question.ToString();
            }

            int asked = question.Length;

            question.Append(DELETE_NAMED);

            for (int i = 0; i < m_Chosen.Length; i++)
            {
                string   name = NameAt(entries, m_Chosen[i]);
                string[] by   = string.IsNullOrEmpty(name) ? Array.Empty<string>() : m_NamedBy(name);

                for (int j = 0; j < by.Length; j++)
                {
                    question.Append(name).Append(" is named by ").Append(by[j]).Append('\n');
                }
            }

            // Nothing named any of them: the question alone.
            if (question.Length == asked + DELETE_NAMED.Length)
            {
                question.Length = asked;
            }

            return question.ToString();
        }

        private string[] NamesExcept(SerializedProperty entries, int skipped)
        {
            string[] names = new string[entries.arraySize - 1];
            int      next  = 0;

            for (int i = 0; i < entries.arraySize; i++)
            {
                if (i != skipped)
                {
                    names[next++] = NameAt(entries, i);
                }
            }

            return names;
        }

        /// <summary>
        /// The name wanted, or the new name where it is empty, a number in place of any it ends in while it is taken,
        /// in any case: a copy of IronSword is IronSword2, and a copy of that IronSword3.
        /// </summary>
        private string FreeName(string wanted, string[] taken)
        {
            string name = string.IsNullOrEmpty(wanted) ? m_NewName : wanted;

            if (!IsTaken(name, taken))
            {
                return name;
            }

            int end = name.Length;

            while (end > 0 && char.IsDigit(name[end - 1]))
            {
                end--;
            }

            string stem = name.Substring(0, end);

            for (int number = 2;; number++)
            {
                string numbered = stem + number;

                if (!IsTaken(numbered, taken))
                {
                    return numbered;
                }
            }
        }

        private static bool IsTaken(string name, string[] taken)
        {
            for (int i = 0; i < taken.Length; i++)
            {
                if (string.Equals(taken[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private static Type EntryTypeOf(Type database, string field)
        {
            for (Type type = database; type != null; type = type.BaseType)
            {
                FieldInfo info = type.GetField(field, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);

                if (info != null)
                {
                    return info.FieldType.GetElementType();
                }
            }

            return null;
        }

        private VisualElement MakeRow()
        {
            Label row = new Label();

            row.style.unityTextAlign = TextAnchor.MiddleLeft;
            row.style.paddingLeft    = 4;
            row.AddManipulator(new ContextualMenuManipulator(populate => OnRowMenu(populate, row)));

            return row;
        }

        private void BindRow(VisualElement row, int position)
        {
            string name = NameAt(Entries(), m_Shown[position]);

            ((Label)row).text = string.IsNullOrEmpty(name) ? NO_NAME : name;
            row.userData      = position;
        }

        private void OnRowMenu(ContextualMenuPopulateEvent populate, VisualElement row)
        {
            int entry = m_Shown[(int)row.userData];

            if (Array.IndexOf(m_Chosen, entry) < 0)
            {
                Choose(entry);
            }

            AddMenu(populate.menu);
        }

        private void OnListMenu(ContextualMenuPopulateEvent populate)
        {
            // A row's own menu has been filled already, as the event bubbles up from it.
            if (populate.menu.MenuItems().Count == 0)
            {
                AddMenu(populate.menu);
            }
        }

        private void AddMenu(DropdownMenu menu)
        {
            DropdownMenuAction.Status chosen = m_Chosen.Length > 0 ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;
            DropdownMenuAction.Status paste  = Pasted().Length > 0 ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;

            menu.AppendAction(ADD, _ => Add());
            menu.AppendAction(DUPLICATE, _ => Duplicate(), chosen);
            menu.AppendAction(DELETE, _ => Delete(), chosen);
            menu.AppendSeparator();
            menu.AppendAction(COPY, _ => Copy(), chosen);
            menu.AppendAction(PASTE, _ => Paste(), paste);
        }

        private void OnChosen(IEnumerable<int> positions)
        {
            List<int> chosen = new List<int>();

            foreach (int position in positions)
            {
                chosen.Add(m_Shown[position]);
            }

            int[] entries = chosen.ToArray();

            Array.Sort(entries);

            m_Chosen = entries;

            ShowDetail();
        }

        private void OnMoved(int from, int to)
        {
            // Moving is offered only while nothing is searched for, so a place in the list is a place in the array.
            Entries().MoveArrayElement(from, to);

            Apply(to);
        }

        private void OnChanged()
        {
            int size = m_Size;

            m_SerializedObject.Update();
            Refresh();

            // An undo that added or removed entries leaves the chosen places naming others.
            if (m_Size != size)
            {
                Choose();
            }
        }
    }
}
