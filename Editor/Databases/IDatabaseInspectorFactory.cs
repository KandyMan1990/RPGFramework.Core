using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Makes a database's inspector as Core's databases have it, for another package's database or a game's: each field
    /// as the default inspector draws it, but its array of named entries master–detail — a list searched by name, Add,
    /// Duplicate, Delete, Copy and Paste, and the chosen entry's fields beside it.
    /// </summary>
    public interface IDatabaseInspectorFactory
    {
        /// <param name="serializedObject">The database's, as its editor has it.</param>
        /// <param name="entries">The array of entries, a field of the database, such as <c>m_Enemies</c>.</param>
        /// <param name="nameField">Each entry's name, its identity, relative to the entry, such as <c>m_Name</c>.</param>
        /// <param name="newName">What Add names an entry, such as NewEnemy, a number added while it is taken.</param>
        /// <param name="namedBy">What names an entry elsewhere, given its name, for Delete's question to list; null where nothing does.</param>
        VisualElement Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy);
    }
}
