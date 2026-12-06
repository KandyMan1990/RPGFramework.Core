using System;
using RPGFramework.Core.Memory;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The piece an equipment inventory slot holds at the start of a new game, chosen by name from the project's
    /// equipment database; the field holds the name's hash, and None, zero, an empty slot.
    /// </summary>
    internal sealed class EquipmentInventoryItemDefaultField : IVariableDefaultField
    {
        string IVariableDefaultField.VariableName => VariablePath.Field(CoreVariables.EQUIPMENT_INVENTORY, CoreVariables.INVENTORY_ITEM);

        VisualElement IVariableDefaultField.Create(ulong value, Action<ulong> write, IVariableValueContext context)
        {
            IEquipmentNames equipment = new EquipmentNames();

            return NameDropdown.Create(CoreVariables.INVENTORY_ITEM, equipment.Names, value, write);
        }
    }
}
