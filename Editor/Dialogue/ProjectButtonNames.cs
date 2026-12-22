using RPGFramework.Core.Input;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// The buttons of the project-wide actions as the keyboard names them, for text read in the editor, where no device is
    /// in use.
    /// </summary>
    internal sealed class ProjectButtonNames : IButtonNames
    {
        bool IButtonNames.TryGetName(string button, out string name)
        {
            bool found = ActionBindings.TryFindAction(InputActionsCheck.ProjectWideActions(), button, out InputAction action, out string part);

            name = found ? ActionBindings.NameOnDevice(action, part, Keyboard.current) : string.Empty;

            return found;
        }

        bool IButtonNames.TryGetIcon(string button, SpriteAsset icons, out string icon)
        {
            icon = null;

            return false;
        }
    }
}
