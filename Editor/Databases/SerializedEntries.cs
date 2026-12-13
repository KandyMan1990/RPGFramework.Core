using System;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A database's named entries, values in a serialized array: Add, Duplicate and Paste give a free name, Copy writes
    /// each entry as Unity's JSON, an asset it names by its GUID, and Delete's question lists what names an entry.
    /// </summary>
    internal sealed class SerializedEntries : IEntryList
    {
        /// <summary>Copied entries' first line, before their type, so a paste takes only entries of its own type.</summary>
        private const string HEADER = "RPG Framework entries: ";

        private const string NO_NAME        = "(no name)";
        private const string DELETE         = "Delete";
        private const string DELETE_ONE     = "Delete ";
        private const string DELETE_SEVERAL = "Delete these ";
        private const string DELETE_ENTRIES = " entries?";
        private const string DELETE_NAMED   = "\n\nSomething names what you are deleting, and will name nothing once it is gone:\n\n";
        private const string NAMED_BY       = " is named by ";

        private const float FOLDOUT_ARROW = 12f;

        private readonly SerializedObject              m_SerializedObject;
        private readonly string                        m_Path;
        private readonly string                        m_NameField;
        private readonly string                        m_NewName;
        private readonly Type                          m_EntryType;
        private readonly Func<string, string[]>        m_NamedBy;
        private readonly Func<string, VisualElement>   m_More;
        private readonly string[]                      m_Kinds;

        /// <param name="serializedObject">The database's.</param>
        /// <param name="path">The array of entries, a field of the database.</param>
        /// <param name="nameField">Each entry's name, relative to the entry.</param>
        /// <param name="newName">What Add names an entry, a number added while it is taken.</param>
        /// <param name="namedBy">What names an entry elsewhere, given its name, for Delete's question to list; null where nothing does.</param>
        /// <param name="more">What the chosen entry shows below its fields, given its name; null for nothing.</param>
        internal SerializedEntries(SerializedObject serializedObject, string path, string nameField, string newName,
                                   Func<string, string[]> namedBy, Func<string, VisualElement> more)
        {
            m_SerializedObject = serializedObject;
            m_Path             = path;
            m_NameField        = nameField;
            m_NewName          = newName;
            m_EntryType        = EntryTypeOf(serializedObject.targetObject.GetType(), path);
            m_NamedBy          = namedBy;
            m_More             = more;
            m_Kinds            = new[] { newName };
        }

        SerializedObject IEntryList.SerializedObject => m_SerializedObject;

        string IEntryList.Path => m_Path;

        int IEntryList.Count => Entries().arraySize;

        string[] IEntryList.Kinds => m_Kinds;

        bool IEntryList.Copies => true;

        string IEntryList.Removal => DELETE;

        string IEntryList.NameAt(int index) => NameAt(Entries(), index);

        string IEntryList.RemovalQuestion(int[] chosen)
        {
            SerializedProperty entries  = Entries();
            StringBuilder      question = new StringBuilder();

            if (chosen.Length == 1)
            {
                string name = NameAt(entries, chosen[0]);

                question.Append(DELETE_ONE).Append(string.IsNullOrEmpty(name) ? NO_NAME : name).Append('?');
            }
            else
            {
                question.Append(DELETE_SEVERAL).Append(chosen.Length).Append(DELETE_ENTRIES);
            }

            if (m_NamedBy == null)
            {
                return question.ToString();
            }

            int asked = question.Length;

            question.Append(DELETE_NAMED);

            for (int i = 0; i < chosen.Length; i++)
            {
                string   name = NameAt(entries, chosen[i]);
                string[] by   = string.IsNullOrEmpty(name) ? Array.Empty<string>() : m_NamedBy(name);

                for (int j = 0; j < by.Length; j++)
                {
                    question.Append(name).Append(NAMED_BY).Append(by[j]).Append('\n');
                }
            }

            // Nothing named any of them: the question alone.
            if (question.Length == asked + DELETE_NAMED.Length)
            {
                question.Length = asked;
            }

            return question.ToString();
        }

        int[] IEntryList.Add(int kind, int at)
        {
            SerializedProperty entries = Entries();

            entries.InsertArrayElementAtIndex(at);

            SerializedProperty added = entries.GetArrayElementAtIndex(at);

            added.boxedValue = Activator.CreateInstance(m_EntryType, true);
            added.FindPropertyRelative(m_NameField).stringValue = FreeName(m_NewName, entries, at);

            return new[] { at };
        }

        int[] IEntryList.Duplicate(int[] chosen, int at) => Insert(Values(chosen), at);

        void IEntryList.Remove(int[] chosen)
        {
            SerializedProperty entries = Entries();

            for (int i = chosen.Length - 1; i >= 0; i--)
            {
                entries.DeleteArrayElementAtIndex(chosen[i]);
            }
        }

        string IEntryList.Copy(int[] chosen)
        {
            object[]      values = Values(chosen);
            StringBuilder text   = new StringBuilder(Header());

            for (int i = 0; i < values.Length; i++)
            {
                text.Append(EditorJsonUtility.ToJson(values[i])).Append('\n');
            }

            return text.ToString();
        }

        bool IEntryList.Holds(string text) => Lines(text).Length > 0;

        int[] IEntryList.Paste(string text, int at)
        {
            string[] lines  = Lines(text);
            object[] values = new object[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                values[i] = Activator.CreateInstance(m_EntryType, true);

                EditorJsonUtility.FromJsonOverwrite(lines[i], values[i]);
            }

            return Insert(values, at);
        }

        void IEntryList.Move(int from, int to) => Entries().MoveArrayElement(from, to);

        VisualElement IEntryList.Detail(int index)
        {
            VisualElement      detail = new VisualElement();
            SerializedProperty entry  = Entries().GetArrayElementAtIndex(index);
            SerializedProperty end    = entry.GetEndProperty();
            SerializedProperty field  = entry.Copy();
            bool               enter  = true;

            while (field.NextVisible(enter) && !SerializedProperty.EqualContents(field, end))
            {
                enter = false;

                detail.Add(new PropertyField(field.Copy()));
            }

            // A foldout's arrow is drawn to the left of its fields.
            detail.style.paddingLeft = FOLDOUT_ARROW;
            detail.Bind(m_SerializedObject);

            if (m_More != null)
            {
                detail.Add(m_More(NameAt(Entries(), index)));
            }

            return detail;
        }

        private SerializedProperty Entries() => m_SerializedObject.FindProperty(m_Path);

        private string NameAt(SerializedProperty entries, int index) => entries.GetArrayElementAtIndex(index).FindPropertyRelative(m_NameField).stringValue;

        private string Header() => HEADER + m_EntryType.FullName + "\n";

        private int[] Insert(object[] values, int at)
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

                name.stringValue = FreeName(name.stringValue, entries, index);
                inserted[i]      = index;
            }

            return inserted;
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

        private string[] Lines(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return Array.Empty<string>();
            }

            string header = Header();

            text = text.Replace("\r", string.Empty);

            if (!text.StartsWith(header, StringComparison.Ordinal))
            {
                return Array.Empty<string>();
            }

            return text.Substring(header.Length).Split('\n', StringSplitOptions.RemoveEmptyEntries);
        }

        private string FreeName(string wanted, SerializedProperty entries, int skipped)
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

            return EntryNames.Free(wanted, m_NewName, name => EntryNames.Holds(names, name));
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
    }
}
