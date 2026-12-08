using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A section of one of the Game Data window's tabs (RPG Framework › Game Data): a package's data, or a game's own,
    /// shown where an author edits the rest. The window finds every implementation by type and gathers the sections
    /// naming one tab onto its page, so each needs a public parameterless constructor.
    /// </summary>
    public interface IGameDataSection
    {
        /// <summary>The tab it sits in, by name: one of <see cref="GameDataTabs" />, or a game's own.</summary>
        string Tab { get; }

        /// <summary>
        /// Its place among its tab's sections, lowest first. A tab takes its place in the list from its first
        /// section's.
        /// </summary>
        int Order { get; }

        /// <summary>Its heading, where its tab has several sections.</summary>
        string Title { get; }

        /// <summary>Its content, made the first time its tab is shown.</summary>
        VisualElement Create();
    }
}
