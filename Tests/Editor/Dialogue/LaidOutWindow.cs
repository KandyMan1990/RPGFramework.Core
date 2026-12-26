using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Dialogue
{
    /// <summary>Core's own window made from a layout and never drawn, and the arrow the layout has, if any.</summary>
    internal sealed class LaidOutWindow : IDialogueWindowUIProvider, IMessageSpeedStore
    {
        private readonly VisualTreeAsset m_Layout;
        private readonly VisualElement   m_Container;
        private readonly IDialogueWindow m_Window;

        internal LaidOutWindow(string layoutPath)
        {
            FakeDialogueWords words = new FakeDialogueWords();

            m_Layout    = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(layoutPath);
            m_Container = new VisualElement();
            m_Window    = new DialogueWindow(this, this, new MarkedUpLabels(words), words);

            m_Window.Init(m_Container);
        }

        internal IDialogueWindow Window => m_Window;

        internal VisualElement Arrow => m_Container.Q<VisualElement>("NextPage");

        internal bool ShowsArrow => Arrow.style.visibility.value == Visibility.Visible;

        VisualTreeAsset IDialogueWindowUIProvider.Get<T>() => m_Layout;

        DialogueTextStyles IDialogueWindowUIProvider.TextStyles => null;

        bool IMessageSpeedStore.PressFinishesTyping => false;

        float IMessageSpeedStore.WindowSeconds => 0f;

        float IMessageSpeedStore.GetCharactersPerSecond(float messageSpeed) => 40f;
    }
}
