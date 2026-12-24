using System;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Input;
using RPGFramework.Core.Tests.Dialogue;
using RPGFramework.Core.UI;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>
    /// What a menu's marked-up labels are read with: Core's service over a game with no styles, the words a test gives it
    /// and one action, Confirm, on whatever control the test says.
    /// </summary>
    internal sealed class MarkedUpLabels : IButtonPromptService, IDialogueWindowUIProvider
    {
        private readonly IMarkupService m_Service;

        private string m_Confirm;
        private Action m_OnChanged;

        internal MarkedUpLabels(FakeDialogueWords words)
        {
            m_Service = new MarkupService(this, this, words);
            m_Confirm = "Cross";
        }

        internal IMarkupService Service => m_Service;

        /// <summary>Whether a label is waiting to hear of a change.</summary>
        internal bool IsHeard => m_OnChanged != null;

        /// <summary>Puts Confirm on another control, as when the player picks up another device.</summary>
        internal void Confirm(string control)
        {
            m_Confirm = control;
            m_OnChanged?.Invoke();
        }

        event Action IButtonPromptService.OnChanged
        {
            add => m_OnChanged += value;
            remove => m_OnChanged -= value;
        }

        InputDevice IButtonPromptService.Device => null;

        bool IButtonNames.TryGetName(string button, out string name)
        {
            name = m_Confirm;

            return button == "Confirm";
        }

        bool IButtonNames.TryGetIcon(string button, SpriteAsset icons, out string icon)
        {
            icon = null;

            return false;
        }

        VisualTreeAsset IDialogueWindowUIProvider.Get<T>() => throw new NotSupportedException();

        DialogueTextStyles IDialogueWindowUIProvider.TextStyles => null;

        void IDisposable.Dispose()
        {
        }
    }
}
