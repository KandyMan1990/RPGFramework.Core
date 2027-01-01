using System;
using RPGFramework.Core.Memory;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Who leads at the start of a new game, chosen by name from the project's character databases; None, zero, leaves it to
    /// whoever is first in the party.
    /// </summary>
    internal sealed class LeaderDefaultField : IVariableDefaultField
    {
        string IVariableDefaultField.VariableName => CoreVariables.LEADER;

        VisualElement IVariableDefaultField.Create(ulong value, Action<ulong> write, IVariableValueContext context)
        {
            ICharacterNames characters = new CharacterNames();

            return NameDropdown.Create(CoreVariables.LEADER, characters.Names, value, write);
        }
    }
}
