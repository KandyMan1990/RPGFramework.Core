using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A class, chosen by name from the project's class database, None for no class; one the database no longer has shows as
    /// written, and the characters' export refuses it.
    /// </summary>
    [CustomPropertyDrawer(typeof(ClassNameAttribute))]
    internal sealed class ClassNameDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property) => NameDropdown.Create(property, ProjectClasses());

        private static IReadOnlyList<string> ProjectClasses()
        {
            List<string> names = new List<string>(ClassExport.ProjectClassNames());

            names.Sort(StringComparer.Ordinal);

            return names;
        }
    }
}
