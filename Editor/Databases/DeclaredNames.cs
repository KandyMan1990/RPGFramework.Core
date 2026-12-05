using System.Collections.Generic;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The names a database declares in one of its lists — its effects, an item database's kinds — for a dropdown to
    /// offer.
    /// </summary>
    internal static class DeclaredNames
    {
        /// <summary>Each name in the list once, in the list's order, empty names left out.</summary>
        internal static List<string> Of(SerializedProperty list, string nameField)
        {
            List<string> names = new List<string>(list.arraySize);

            for (int i = 0; i < list.arraySize; i++)
            {
                string name = list.GetArrayElementAtIndex(i).FindPropertyRelative(nameField).stringValue;

                if (!string.IsNullOrEmpty(name) && !names.Contains(name))
                {
                    names.Add(name);
                }
            }

            return names;
        }
    }
}
