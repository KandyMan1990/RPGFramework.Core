using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A section that fills its tab, made with its title so the Game Data window never finds it by type.</summary>
    [GameDataFillsTab]
    internal sealed class FakeFillingSection : IGameDataSection
    {
        private const string TAB = "Fields";

        private readonly string m_Title;

        internal FakeFillingSection(string title)
        {
            m_Title = title;
        }

        string IGameDataSection.Tab => TAB;

        int IGameDataSection.Order => 0;

        string IGameDataSection.Title => m_Title;

        VisualElement IGameDataSection.Create() => new VisualElement();
    }
}
