using System;
using RPGFramework.Core.Memory;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The item an inventory slot holds at the start of a new game, chosen by name from the project's item database;
    /// the field holds the name's hash, and None, zero, an empty slot.
    /// </summary>
    internal sealed class InventoryItemDefaultField : IVariableDefaultField
    {
        string IVariableDefaultField.VariableName => VariablePath.Field(CoreVariables.INVENTORY, CoreVariables.INVENTORY_ITEM);

        VisualElement IVariableDefaultField.Create(ulong value, Action<ulong> write, IVariableValueContext context)
        {
            IItemNames items = new ItemNames();

            return NameDropdown.Create(CoreVariables.INVENTORY_ITEM, items.Names, value, write);
        }
    }
}
