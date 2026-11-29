using System;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Hashing;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The item an inventory slot holds at the start of a new game, chosen by name from the project's item database;
    /// the field holds the name's hash, and None, zero, an empty slot.
    /// </summary>
    internal sealed class InventoryItemDefaultField : IVariableDefaultField
    {
        string IVariableDefaultField.VariableName => CoreVariables.INVENTORY + "." + CoreVariables.INVENTORY_ITEM;

        VisualElement IVariableDefaultField.Create(ulong value, Action<ulong> write, IVariableValueContext context)
        {
            IReadOnlyList<string> items = ((IItemNames)new ItemNames()).Names;
            List<string>          names = new List<string>(items.Count + 1) { ProviderNames.NONE };

            for (int i = 0; i < items.Count; i++)
            {
                names.Add(items[i]);
            }

            int chosen = value == 0 ? 0 : ProviderNames.IndexOfHash(names, value);

            DropdownField field = new DropdownField(CoreVariables.INVENTORY_ITEM, names, Mathf.Max(0, chosen));

            if (chosen < 0)
            {
                field.SetValueWithoutNotify(string.Empty);
            }

            field.RegisterValueChangedCallback(e => write(names.IndexOf(e.newValue) == 0 ? 0UL : Fnv1a64.Hash(e.newValue)));

            return field;
        }
    }
}
