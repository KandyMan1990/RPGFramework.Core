using System;
using System.Collections.Generic;
using RPGFramework.Core.Input;

namespace RPGFramework.Core.Editor
{
    /// <summary>The buttons a module's code reads by name, for anything that presses one by it.</summary>
    public interface IButtonActionNames
    {
        /// <summary>
        /// Every button action declared as read in the module's scene (<see cref="IRequiredActions" />), a game's own code's
        /// among them, each once.
        /// </summary>
        IReadOnlyList<string> Names { get; }
    }

    /// <summary><see cref="IButtonActionNames" /> read from the project's declarations as it is made.</summary>
    public sealed class ButtonActionNames : IButtonActionNames
    {
        private readonly List<string> m_Names;

        /// <param name="module">The module's component in its scene, as each declaration names it.</param>
        public ButtonActionNames(Type module)
        {
            IRequiredActions[] declared = RequiredActions.FindAll();

            m_Names = new List<string>();

            for (int i = 0; i < declared.Length; i++)
            {
                if (declared[i].Module == module)
                {
                    AddButtons(declared[i].Actions);
                }
            }
        }

        IReadOnlyList<string> IButtonActionNames.Names => m_Names;

        private void AddButtons(IReadOnlyList<RequiredAction> actions)
        {
            for (int i = 0; i < actions.Count; i++)
            {
                if (actions[i].Kind == RequiredActionKind.Button && !m_Names.Contains(actions[i].Name))
                {
                    m_Names.Add(actions[i].Name);
                }
            }
        }
    }
}
