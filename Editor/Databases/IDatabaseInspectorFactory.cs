using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Makes a database's inspector as Core's databases have it, for another package's database or a game's: each field
    /// as the default inspector draws it, but its array of named entries, or of assets, master–detail — a list searched
    /// by name, Add, Duplicate, Delete or Remove, Copy and Paste, and the chosen entry beside it.
    /// </summary>
    public interface IDatabaseInspectorFactory
    {
        /// <summary>The inspector of a database of named entries, each a value in its array.</summary>
        /// <param name="serializedObject">The database's, as its editor has it.</param>
        /// <param name="entries">The array of entries, a field of the database, such as <c>m_Enemies</c>.</param>
        /// <param name="nameField">Each entry's name, its identity, relative to the entry, such as <c>m_Name</c>.</param>
        /// <param name="newName">What Add names an entry, such as NewEnemy, a number added while it is taken.</param>
        /// <param name="namedBy">What names an entry elsewhere, given its name, for Delete's question to list; null where nothing does.</param>
        VisualElement Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy);

        /// <summary>As the other, the chosen entry showing something of its own below its fields.</summary>
        /// <param name="serializedObject">The database's, as its editor has it.</param>
        /// <param name="entries">The array of entries, a field of the database, such as <c>m_Enemies</c>.</param>
        /// <param name="nameField">Each entry's name, its identity, relative to the entry, such as <c>m_Name</c>.</param>
        /// <param name="newName">What Add names an entry, such as NewEnemy, a number added while it is taken.</param>
        /// <param name="namedBy">What names an entry elsewhere, given its name, for Delete's question to list; null where nothing does.</param>
        /// <param name="more">What the chosen entry shows below its fields, given its name.</param>
        VisualElement Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy,
                             Func<string, VisualElement> more);

        /// <summary>
        /// The inspector of a list of assets, each named by its file: Add makes one through the factory, Duplicate copies
        /// the file, Remove takes it off the list and keeps it, and the chosen asset's own inspector shows beside the
        /// list, or for a prefab, Open Prefab.
        /// </summary>
        /// <param name="serializedObject">The list's owner's, as its editor has it.</param>
        /// <param name="entries">The array, a field of the owner, such as <c>m_Arenas</c>.</param>
        /// <param name="reference">The asset within each element, relative to it, such as <c>Prefab</c>; empty where the element is the asset.</param>
        /// <param name="factory">What Add makes.</param>
        VisualElement CreateForAssets(SerializedObject serializedObject, string entries, string reference, IListedAssetFactory factory);
    }
}
