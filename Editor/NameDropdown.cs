using System;
using System.Collections.Generic;
using RPGFramework.Hashing;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>A picker of one name from a list, None first, writing the chosen name's hash, zero for None.</summary>
    internal static class NameDropdown
    {
        internal static DropdownField Create(string label, IReadOnlyList<string> choices, ulong value, Action<ulong> write)
        {
            List<string> names = new List<string>(choices.Count + 1) { ProviderNames.NONE };

            for (int i = 0; i < choices.Count; i++)
            {
                names.Add(choices[i]);
            }

            int           chosen = value == 0 ? 0 : ProviderNames.IndexOfHash(names, value);
            DropdownField field  = new DropdownField(label, names, chosen < 0 ? 0 : chosen);

            if (chosen < 0)
            {
                field.SetValueWithoutNotify(string.Empty);
            }

            field.RegisterValueChangedCallback(e => write(names.IndexOf(e.newValue) == 0 ? 0UL : Fnv1a64.Hash(e.newValue)));

            return field;
        }
    }
}
