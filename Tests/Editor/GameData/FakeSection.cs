using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A section made with its tab, order and title, so the Game Data window never finds it by type.</summary>
    internal sealed class FakeSection : IGameDataSection
    {
        private readonly string m_Tab;
        private readonly int    m_Order;
        private readonly string m_Title;

        internal FakeSection(string tab, int order, string title)
        {
            m_Tab   = tab;
            m_Order = order;
            m_Title = title;
        }

        string IGameDataSection.Tab => m_Tab;

        int IGameDataSection.Order => m_Order;

        string IGameDataSection.Title => m_Title;

        VisualElement IGameDataSection.Create() => new Label(m_Title);
    }
}
