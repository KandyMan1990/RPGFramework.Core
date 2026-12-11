using System;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The Variable Map's variables as <see cref="EntryListView" /> lists them, filtered by bank. Add makes a value or a
    /// record in the bank shown, and the map gives every variable added, duplicated or pasted the next id and a free
    /// offset. Delete's question lists what reads each variable, and a variable a package requires is never deleted.
    /// </summary>
    internal sealed class MapVariables : IEntryList, IEntryFilter
    {
        private const string NAME        = "m_Name";
        private const string ID          = "m_Id";
        private const string BANK        = "m_Bank";
        private const string VALUE       = "Value";
        private const string RECORD      = "Record";
        private const string NEW_VALUE   = "NewVariable";
        private const string NEW_RECORD  = "NewRecord";
        private const string FIRST_FIELD = "field0";
        private const string ALL         = "All";
        private const string PLACE       = "Place new variables";
        private const string SEPARATOR   = ", ";
        private const string LINE        = "\n";
        private const string PARAGRAPH   = "\n\n";

        private const string NO_NAME        = "(no name)";
        private const string DELETE         = "Delete";
        private const string DELETE_ONE     = "Delete {0}?";
        private const string DELETE_SEVERAL = "Delete these {0} variables?";
        private const string READ           = "Something reads what you are deleting, and will find nothing once it is gone:";
        private const string READ_BY        = "{0} is read by {1}";
        private const string STAYS          = "{0} is required by {1}, whose code reads it by name, so it stays.";
        private const string REQUIRED       = "Required by {0}, whose code reads it by name: Delete leaves it, and its bank and width are as {0} declares them.";

        private readonly SerializedObject   m_SerializedObject;
        private readonly VariableMapAsset   m_Map;
        private readonly IEntryList         m_Entries;
        private readonly IVariableReaders[] m_Readers;
        private readonly string[]           m_Kinds;
        private readonly MemoryBank[]       m_Banks;
        private readonly string[]           m_Choices;

        private MemoryBank m_Bank;

        /// <param name="serializedObject">The map's, as its editor has it.</param>
        /// <param name="readers">What reads a variable, for Delete's question to list.</param>
        internal MapVariables(SerializedObject serializedObject, IVariableReaders[] readers)
        {
            m_SerializedObject = serializedObject;
            m_Map              = (VariableMapAsset)serializedObject.targetObject;
            m_Entries          = new SerializedEntries(serializedObject, VariableMapAsset.VARIABLES, NAME, NEW_VALUE, null, null);
            m_Readers          = readers;
            m_Kinds            = new[] { VALUE, RECORD };
            m_Banks            = (MemoryBank[])Enum.GetValues(typeof(MemoryBank));
            m_Choices          = new string[m_Banks.Length + 1];
            m_Bank             = MemoryBank.Persistent;

            m_Choices[0] = ALL;

            for (int i = 0; i < m_Banks.Length; i++)
            {
                m_Choices[i + 1] = m_Banks[i].ToString();
            }
        }

        SerializedObject IEntryList.SerializedObject => m_SerializedObject;

        string IEntryList.Path => VariableMapAsset.VARIABLES;

        int IEntryList.Count => m_Entries.Count;

        string[] IEntryList.Kinds => m_Kinds;

        bool IEntryList.Copies => true;

        string IEntryList.Removal => DELETE;

        string[] IEntryFilter.Choices => m_Choices;

        string IEntryList.NameAt(int index) => m_Entries.NameAt(index);

        string IEntryList.RemovalQuestion(int[] chosen)
        {
            SerializedProperty variables = Variables();
            List<string>       read      = new List<string>();
            List<string>       stays     = new List<string>();

            for (int i = 0; i < chosen.Length; i++)
            {
                SerializedProperty variable  = variables.GetArrayElementAtIndex(chosen[i]);
                string             name      = variable.FindPropertyRelative(NAME).stringValue;
                string             shown     = string.IsNullOrEmpty(name) ? NO_NAME : name;
                string[]           declarers = RequiredVariables.DeclarersOf(name);

                if (declarers.Length > 0)
                {
                    string by = string.Join(SEPARATOR, declarers);

                    stays.Add(string.Format(STAYS, shown, by));

                    continue;
                }

                uint id = variable.FindPropertyRelative(ID).uintValue;

                for (int j = 0; j < m_Readers.Length; j++)
                {
                    string[] readers = m_Readers[j].ReadersOf(m_Map, name, id);

                    for (int k = 0; k < readers.Length; k++)
                    {
                        read.Add(string.Format(READ_BY, shown, readers[k]));
                    }
                }
            }

            string first    = NameAt(chosen[0]);
            string question = chosen.Length == 1 ? string.Format(DELETE_ONE, string.IsNullOrEmpty(first) ? NO_NAME : first) : string.Format(DELETE_SEVERAL, chosen.Length);

            if (read.Count > 0)
            {
                string lines = string.Join(LINE, read);

                question += PARAGRAPH + READ + PARAGRAPH + lines;
            }

            if (stays.Count > 0)
            {
                string lines = string.Join(LINE, stays);

                question += PARAGRAPH + lines;
            }

            return question;
        }

        int[] IEntryList.Add(int kind, int at)
        {
            SerializedProperty variables = Variables();
            string             name      = FreeName(kind == 0 ? NEW_VALUE : NEW_RECORD);

            variables.InsertArrayElementAtIndex(at);
            variables.GetArrayElementAtIndex(at).boxedValue = kind == 0 ? NewValue(name) : NewRecord(name);

            return Place(new[] { at });
        }

        int[] IEntryList.Duplicate(int[] chosen, int at) => Place(m_Entries.Duplicate(chosen, at));

        void IEntryList.Remove(int[] chosen) => m_Entries.Remove(Deletable(chosen));

        string IEntryList.Copy(int[] chosen) => m_Entries.Copy(chosen);

        bool IEntryList.Holds(string text) => m_Entries.Holds(text);

        int[] IEntryList.Paste(string text, int at) => Place(m_Entries.Paste(text, at));

        void IEntryList.Move(int from, int to) => m_Entries.Move(from, to);

        VisualElement IEntryList.Detail(int index)
        {
            VisualElement      detail    = new VisualElement();
            SerializedProperty variable  = Variables().GetArrayElementAtIndex(index);
            string             name      = variable.FindPropertyRelative(NAME).stringValue;
            string[]           declarers = RequiredVariables.DeclarersOf(name);

            if (declarers.Length > 0)
            {
                string by = string.Join(SEPARATOR, declarers);

                detail.Add(new HelpBox(string.Format(REQUIRED, by), HelpBoxMessageType.Info));
            }

            VariableDetail.Build(detail, variable);
            detail.Bind(m_SerializedObject);

            return detail;
        }

        bool IEntryFilter.Shows(int choice, int index)
            => choice == 0 || (MemoryBank)Variables().GetArrayElementAtIndex(index).FindPropertyRelative(BANK).enumValueFlag == m_Banks[choice - 1];

        void IEntryFilter.Choose(int choice)
        {
            m_Bank = choice == 0 ? MemoryBank.Persistent : m_Banks[choice - 1];
        }

        private SerializedProperty Variables() => m_SerializedObject.FindProperty(VariableMapAsset.VARIABLES);

        private string NameAt(int index) => m_Entries.NameAt(index);

        /// <summary>
        /// The insertion recorded for undo, then the map's placing of what it inserted, in the same step, so a redo
        /// brings back the ids and offsets it gave.
        /// </summary>
        private int[] Place(int[] places)
        {
            m_SerializedObject.ApplyModifiedProperties();

            Undo.RecordObject(m_Map, PLACE);

            m_Map.PlaceNew(places);

            EditorUtility.SetDirty(m_Map);
            m_SerializedObject.Update();

            return places;
        }

        private int[] Deletable(int[] chosen)
        {
            bool[] required = new bool[chosen.Length];
            int    count    = 0;

            for (int i = 0; i < chosen.Length; i++)
            {
                string name = NameAt(chosen[i]);

                required[i] = RequiredVariables.DeclarersOf(name).Length > 0;

                if (!required[i])
                {
                    count++;
                }
            }

            int[] deletable = new int[count];
            int   next      = 0;

            for (int i = 0; i < chosen.Length; i++)
            {
                if (!required[i])
                {
                    deletable[next++] = chosen[i];
                }
            }

            return deletable;
        }

        private string FreeName(string wanted)
        {
            int      count = m_Entries.Count;
            string[] names = new string[count];

            for (int i = 0; i < count; i++)
            {
                names[i] = NameAt(i);
            }

            return EntryNames.Free(wanted, wanted, name => EntryNames.Holds(names, name));
        }

        private VariableDefinition NewValue(string name) => new VariableDefinition(0, name, m_Bank, VariableWidth.Byte, 1, 0, string.Empty, 0);

        private VariableDefinition NewRecord(string name)
            => new VariableDefinition(0, name, m_Bank, new[] { new VariableRecordField(FIRST_FIELD, VariableWidth.Byte, 1, 0) }, 1, 0, string.Empty);
    }
}
