using RPGFramework.Core.Input;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Tests.Input
{
    /// <summary>The actions a test made, in place of the project's.</summary>
    internal sealed class FixedActions : IInputActionsProvider
    {
        private readonly InputActionAsset m_Actions;

        internal FixedActions(InputActionAsset actions)
        {
            m_Actions = actions;
        }

        InputActionAsset IInputActionsProvider.Actions => m_Actions;
    }
}
