using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A class, chosen by name from the project's class database, None for no class; one the database no longer has shows as
    /// written, and the database's export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(ClassNameAttribute))]
    internal sealed class ClassNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property) => NameDropdown.Create(property, ProjectClasses());

        private static IReadOnlyList<string> ProjectClasses()
        {
            List<string> names = new List<string>();
            string[]     paths = ClassExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                IReadOnlyList<ClassEntry> classes = AssetDatabase.LoadAssetAtPath<ClassDatabaseAsset>(paths[i]).Classes;

                for (int j = 0; j < classes.Count; j++)
                {
                    if (!string.IsNullOrEmpty(classes[j].Name))
                    {
                        names.Add(classes[j].Name);
                    }
                }
            }

            names.Sort(StringComparer.Ordinal);

            return names;
        }
    }
}
