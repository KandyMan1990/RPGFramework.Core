using System;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>Makes a database's inspector, its named entries or its assets master–detail, for another package's database or a game's.</summary>
    public sealed class DatabaseInspectorFactory : IDatabaseInspectorFactory
    {
        VisualElement IDatabaseInspectorFactory.Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy)
            => DatabaseInspector.Create(serializedObject, entries, nameField, newName, namedBy);

        VisualElement IDatabaseInspectorFactory.Create(SerializedObject serializedObject, string entries, string nameField, string newName, Func<string, string[]> namedBy,
                                                       Func<string, VisualElement> more)
            => DatabaseInspector.Create(serializedObject, entries, nameField, newName, namedBy, more);

        VisualElement IDatabaseInspectorFactory.CreateForAssets(SerializedObject serializedObject, string entries, string reference, IListedAssetFactory factory)
            => DatabaseInspector.CreateForAssets(serializedObject, entries, reference, factory);
    }
}
