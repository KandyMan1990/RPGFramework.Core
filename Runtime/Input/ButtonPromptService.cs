using System;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Input
{
    /// <summary>What the button of an action, as a message names it, is called and drawn as.</summary>
    internal interface IButtonNames
    {
        /// <param name="button">An action, <c>Confirm</c> or <c>Battle/Confirm</c>, or a direction after one, <c>Movement up</c>.</param>
        /// <param name="name">What its control is called, or a dash where nothing is bound.</param>
        /// <returns>False where there is no such action, or it has no such direction.</returns>
        bool TryGetName(string button, out string name);

        /// <param name="button">As for <see cref="TryGetName" />.</param>
        /// <param name="icons">The sprites the text is drawn with; null for none.</param>
        /// <param name="icon">The name of the one that is its control's.</param>
        /// <returns>False where there is none, and the name is what to show.</returns>
        bool TryGetIcon(string button, SpriteAsset icons, out string icon);
    }

    /// <summary>The names of the player's buttons on the device they last used, as they are bound now.</summary>
    internal interface IButtonPromptService : IButtonNames, IDisposable
    {
        /// <summary>The player has turned to another device, or a binding has changed, so a name shown may be out of date.</summary>
        event Action OnChanged;

        /// <summary>
        /// The last device to have acted, never a mouse, a pen or a touch; until one has, or once it is unplugged, a pad
        /// that is connected, or else the keyboard. Null where there is neither.
        /// </summary>
        InputDevice Device { get; }
    }

    internal sealed class ButtonPromptService : IButtonPromptService
    {
        event Action IButtonPromptService.OnChanged
        {
            add => m_OnChanged += value;
            remove => m_OnChanged -= value;
        }

        private readonly InputActionAsset m_Actions;

        private event Action m_OnChanged;

        private InputDevice m_LastUsed;

        InputDevice IButtonPromptService.Device => Device;

        private InputDevice Device => m_LastUsed != null && m_LastUsed.added ? m_LastUsed : FirstDevice();

        internal ButtonPromptService(IInputActionsProvider actions)
        {
            m_Actions = actions.Actions;

            for (int i = 0; m_Actions != null && i < m_Actions.actionMaps.Count; i++)
            {
                m_Actions.actionMaps[i].actionTriggered += OnActionTriggered;
            }

            InputSystem.onActionChange += OnActionChange;
        }

        void IDisposable.Dispose()
        {
            for (int i = 0; m_Actions != null && i < m_Actions.actionMaps.Count; i++)
            {
                m_Actions.actionMaps[i].actionTriggered -= OnActionTriggered;
            }

            InputSystem.onActionChange -= OnActionChange;
        }

        bool IButtonNames.TryGetName(string button, out string name)
        {
            bool found = ActionBindings.TryFindAction(m_Actions, button, out InputAction action, out string part);

            name = found ? ActionBindings.NameOnDevice(action, part, Device) : string.Empty;

            return found;
        }

        bool IButtonNames.TryGetIcon(string button, SpriteAsset icons, out string icon)
        {
            icon = null;

            return ActionBindings.TryFindAction(m_Actions, button, out InputAction action, out string part) &&
                   ActionBindings.TryFindControl(action, part, Device, out InputControl control)            &&
                   ButtonIcons.TryFind(icons, control, out icon);
        }

        // A stick at rest drifts enough to perform its action, but not to be actuated.
        private void OnActionTriggered(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }

            InputDevice device  = context.control.device;
            Pointer     pointer = device as Pointer;

            if (pointer != null || !context.control.IsActuated())
            {
                return;
            }

            bool turned = device != Device;

            m_LastUsed = device;

            if (turned)
            {
                m_OnChanged?.Invoke();
            }
        }

        // Raised by a rebinding, and by a device plugged in or unplugged.
        private void OnActionChange(object changed, InputActionChange change)
        {
            if (change == InputActionChange.BoundControlsChanged)
            {
                m_OnChanged?.Invoke();
            }
        }

        private static InputDevice FirstDevice()
        {
            return Gamepad.all.Count > 0 ? Gamepad.all[0] : Keyboard.current;
        }
    }
}
