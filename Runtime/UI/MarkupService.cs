using System.Collections.Generic;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Input;
using UnityEngine.UIElements;

namespace RPGFramework.Core.UI
{
    /// <summary>
    /// Has a UI's marked-up text read as dialogue's is, with the game's styles, its words and what the player's buttons are
    /// called. Core binds one.
    /// </summary>
    public interface IMarkupService
    {
        /// <summary>
        /// Has every <see cref="MarkupLabel" /> in <paramref name="root" />, itself included, read its text from now on; one
        /// added later needs this again.
        /// </summary>
        void Attach(VisualElement root);
    }

    internal sealed class MarkupService : IMarkupService
    {
        private readonly IDialogueWindowUIProvider m_UIProvider;
        private readonly IButtonPromptService      m_Buttons;
        private readonly IDialogueWords            m_Words;

        public MarkupService(IDialogueWindowUIProvider uiProvider, IButtonPromptService buttons, IDialogueWords words)
        {
            m_UIProvider = uiProvider;
            m_Buttons    = buttons;
            m_Words      = words;
        }

        void IMarkupService.Attach(VisualElement root)
        {
            List<MarkupLabel> labels = root.Query<MarkupLabel>().ToList();

            for (int i = 0; i < labels.Count; i++)
            {
                labels[i].Read(m_UIProvider.TextStyles, m_Buttons, m_Words);
            }
        }
    }
}
