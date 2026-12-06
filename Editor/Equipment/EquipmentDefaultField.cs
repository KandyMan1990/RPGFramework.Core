using System;
using RPGFramework.Core.Memory;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What a roster record wears in each equipment slot at the start of a new game, chosen by name from the project's
    /// equipment database; the field holds the name's hash, and None, zero, nothing worn.
    /// </summary>
    internal sealed class EquipmentDefaultField : IVariableDefaultField
    {
        string IVariableDefaultField.VariableName => VariablePath.Field(CoreVariables.ROSTER, CoreVariables.ROSTER_EQUIPMENT);

        VisualElement IVariableDefaultField.Create(ulong value, Action<ulong> write, IVariableValueContext context)
        {
            IEquipmentNames equipment = new EquipmentNames();

            return NameDropdown.Create(CoreVariables.ROSTER_EQUIPMENT, equipment.Names, value, write);
        }
    }
}
