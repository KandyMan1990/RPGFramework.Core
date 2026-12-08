using RPGFramework.Core.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// A section that can hold unsaved changes, counting each save and discard, made with its title so the Game Data
    /// window never finds it by type.
    /// </summary>
    internal sealed class FakeChangingSection : IGameDataSection, IGameDataSectionChanges
    {
        private const string TAB = "Fields";

        internal bool Unsaved;
        internal int  Saves;
        internal int  Discards;

        private readonly string m_Title;

        internal FakeChangingSection(string title, bool unsaved)
        {
            m_Title  = title;
            Unsaved  = unsaved;
            Saves    = 0;
            Discards = 0;
        }

        string IGameDataSection.Tab => TAB;

        int IGameDataSection.Order => 0;

        string IGameDataSection.Title => m_Title;

        bool IGameDataSectionChanges.HasUnsavedChanges => Unsaved;

        VisualElement IGameDataSection.Create() => new VisualElement();

        void IGameDataSectionChanges.SaveChanges()
        {
            Saves++;
            Unsaved = false;
        }

        void IGameDataSectionChanges.DiscardChanges()
        {
            Discards++;
            Unsaved = false;
        }
    }
}
