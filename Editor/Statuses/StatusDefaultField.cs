using System;
using RPGFramework.Core.Memory;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A status a roster record's character has at the start of a new game, chosen by name from those of the project's
    /// status database that outlast a battle; the field holds the name's hash, and None, zero, nothing.
    /// </summary>
    internal sealed class StatusDefaultField : IVariableDefaultField
    {
        string IVariableDefaultField.VariableName => VariablePath.Field(CoreVariables.ROSTER, CoreVariables.ROSTER_STATUSES);

        VisualElement IVariableDefaultField.Create(ulong value, Action<ulong> write, IVariableValueContext context)
        {
            IStatusNames statuses = new StatusNames();

            return NameDropdown.Create(CoreVariables.ROSTER_STATUSES, statuses.Lasting, value, write);
        }
    }
}
