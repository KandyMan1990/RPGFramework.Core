using System;
using System.Collections.Generic;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>A picker of one name from a list, None first, keeping the chosen name or its hash.</summary>
    internal static class NameDropdown
    {
        /// <summary>
        /// A picker over a string that keeps the name itself, empty for None. A name not among the choices stays as it
        /// was, for an export or a build check to report.
        /// </summary>
        internal static DropdownField Create(SerializedProperty property, IReadOnlyList<string> choices)
        {
            return Create(property, property.displayName, property.tooltip, ProviderNames.NONE, choices);
        }

        /// <summary>
        /// The same under a label of its own, its first choice, <paramref name="unset" />, the one an empty string stands for.
        /// </summary>
        internal static DropdownField Create(SerializedProperty property, string label, string tooltip, string unset, IReadOnlyList<string> choices)
        {
            string        name  = property.stringValue;
            DropdownField field = new DropdownField(label, With(unset, choices), 0) { tooltip = tooltip };

            field.SetValueWithoutNotify(string.IsNullOrEmpty(name) ? unset : name);
            field.AddToClassList(BaseField<string>.alignedFieldUssClassName);
            field.RegisterValueChangedCallback(e =>
            {
                property.stringValue = e.newValue == unset ? string.Empty : e.newValue;
                property.serializedObject.ApplyModifiedProperties();
            });

            return field;
        }

        /// <summary>A picker of a value that keeps the name's hash, zero for None.</summary>
        internal static DropdownField Create(string label, IReadOnlyList<string> choices, ulong value, Action<ulong> write)
        {
            List<string>  names  = With(ProviderNames.NONE, choices);
            int           chosen = value == 0 ? 0 : ProviderNames.IndexOfHash(names, value);
            DropdownField field  = new DropdownField(label, names, chosen < 0 ? 0 : chosen);

            if (chosen < 0)
            {
                field.SetValueWithoutNotify(string.Empty);
            }

            field.RegisterValueChangedCallback(e => write(names.IndexOf(e.newValue) == 0 ? 0UL : Fnv1a64.Hash(e.newValue)));

            return field;
        }

        private static List<string> With(string first, IReadOnlyList<string> choices)
        {
            List<string> names = new List<string>(choices.Count + 1) { first };

            for (int i = 0; i < choices.Count; i++)
            {
                names.Add(choices[i]);
            }

            return names;
        }
    }
}
