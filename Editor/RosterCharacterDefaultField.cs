using System;
using RPGFramework.Core.Memory;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Who a roster record is at the start of a new game, chosen by name from the project's character databases; the
    /// field holds the name's hash, and None, zero, a record no one wears.
    /// </summary>
    internal sealed class RosterCharacterDefaultField : IVariableDefaultField
    {
        string IVariableDefaultField.VariableName => VariablePath.Field(CoreVariables.ROSTER, CoreVariables.ROSTER_CHARACTER);

        VisualElement IVariableDefaultField.Create(ulong value, Action<ulong> write, IVariableValueContext context)
        {
            ICharacterNames characters = new CharacterNames();

            return NameDropdown.Create(CoreVariables.ROSTER_CHARACTER, characters.Names, value, write);
        }
    }
}
