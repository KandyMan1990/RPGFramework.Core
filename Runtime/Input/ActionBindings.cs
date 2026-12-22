using System;
using UnityEngine.InputSystem;

namespace RPGFramework.Core.Input
{
    /// <summary>Which of an action's bindings serves a scheme or a device, and what the device calls the control it is on.</summary>
    internal static class ActionBindings
    {
        private const string NO_CONTROL = "-";

        /// <summary>
        /// The action a message's button names: <c>Confirm</c>, <c>Battle/Confirm</c>, or a direction after one,
        /// <c>Movement up</c>.
        /// </summary>
        /// <param name="actions">The game's actions.</param>
        /// <param name="button">The name as it was written.</param>
        /// <param name="action">The action, or null where there is none.</param>
        /// <param name="part">The direction, or empty for the whole action.</param>
        internal static bool TryFindAction(InputActionAsset actions, string button, out InputAction action, out string part)
        {
            action = Find(actions, button);
            part   = string.Empty;

            if (action != null)
            {
                return true;
            }

            int space = button.LastIndexOf(' ');

            if (space < 0)
            {
                return false;
            }

            action = Find(actions, button.Substring(0, space).TrimEnd());
            part   = button.Substring(space + 1);

            return action != null && HasPart(action, part);
        }

        /// <summary>The first binding in <paramref name="scheme" /> of a direction, or of the whole action where <paramref name="part" /> is empty.</summary>
        internal static bool TryFindInScheme(InputAction action, string part, string scheme, out int index)
        {
            index = -1;

            for (int i = 0; i < action.bindings.Count; i++)
            {
                InputBinding binding = action.bindings[i];
                bool         serves  = string.IsNullOrEmpty(part) ? IsWhole(binding) : IsPart(binding, part);

                if (serves && IsInGroup(binding.groups, scheme))
                {
                    index = i;
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// What <paramref name="device" /> calls the control of the action's first binding on it, or a dash where it has
        /// none. A direction is the whole stick where that is what is bound; an action of four keys is all four.
        /// </summary>
        internal static string NameOnDevice(InputAction action, string part, InputDevice device)
        {
            if (!TryFindOnDevice(action, part, device, out int index, out InputControl control))
            {
                return NO_CONTROL;
            }

            return control != null ? NameOf(control) : action.GetBindingDisplayString(index);
        }

        /// <summary>The control <see cref="NameOnDevice" /> names; false where it is a dash or four keys.</summary>
        internal static bool TryFindControl(InputAction action, string part, InputDevice device, out InputControl control)
        {
            return TryFindOnDevice(action, part, device, out _, out control) && control != null;
        }

        /// <summary>The control bound, on the device, or null where it has none.</summary>
        internal static InputControl ControlOn(InputDevice device, InputBinding binding)
        {
            return device == null ? null : InputControlPath.TryFindControl(device, binding.effectivePath);
        }

        /// <summary>
        /// What its own device calls the control. Unity's display string for a binding names it as the first device
        /// connected does, so an Xbox pad's name while a PlayStation pad is held.
        /// </summary>
        internal static string NameOf(InputControl control)
        {
            return string.IsNullOrEmpty(control.shortDisplayName) ? control.displayName : control.shortDisplayName;
        }

        // A composite is found with no one control.
        private static bool TryFindOnDevice(InputAction action, string part, InputDevice device, out int index, out InputControl control)
        {
            bool whole = string.IsNullOrEmpty(part);

            control = null;

            for (index = 0; index < action.bindings.Count; index++)
            {
                InputBinding binding = action.bindings[index];

                if (binding.isComposite)
                {
                    if (whole && IsCompositeOnDevice(action, index, device))
                    {
                        return true;
                    }

                    continue;
                }

                control = IsWhole(binding) || IsPart(binding, part) ? ControlOn(device, binding) : null;

                if (control != null)
                {
                    return true;
                }
            }

            return false;
        }

        // The Input System throws on a slash with nothing on one side of it, as a writer has it half way through Battle/Confirm.
        private static InputAction Find(InputActionAsset actions, string name)
        {
            bool halfWritten = name.StartsWith("/") || name.EndsWith("/");

            return actions == null || halfWritten ? null : actions.FindAction(name);
        }

        private static bool HasPart(InputAction action, string part)
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (IsPart(action.bindings[i], part))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsCompositeOnDevice(InputAction action, int composite, InputDevice device)
        {
            for (int i = composite + 1; i < action.bindings.Count && action.bindings[i].isPartOfComposite; i++)
            {
                if (ControlOn(device, action.bindings[i]) != null)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsWhole(InputBinding binding)
        {
            return !binding.isComposite && !binding.isPartOfComposite;
        }

        private static bool IsPart(InputBinding binding, string part)
        {
            return binding.isPartOfComposite && string.Equals(binding.name, part, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsInGroup(string groups, string scheme)
        {
            string[] names = (groups ?? string.Empty).Split(InputBinding.Separator);

            return Array.IndexOf(names, scheme) >= 0;
        }
    }
}
