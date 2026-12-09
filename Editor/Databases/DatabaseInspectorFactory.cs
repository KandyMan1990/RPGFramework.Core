using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>Makes a database's inspector, its named entries master–detail, for another package's database or a game's.</summary>
    public sealed class DatabaseInspectorFactory : IDatabaseInspectorFactory
    {
        VisualElement IDatabaseInspectorFactory.Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy)
            => DatabaseInspector.Create(serializedObject, entries, nameField, newName, namedBy);
    }
}
