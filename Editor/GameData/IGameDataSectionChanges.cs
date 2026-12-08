namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An <see cref="IGameDataSection" /> holding edits it has not yet written to its assets, as the Fields tab holds a
    /// field's prefab as a copy: the window asks before it closes with any, as Unity asks of any window.
    /// </summary>
    public interface IGameDataSectionChanges
    {
        /// <summary>Whether it holds edits not yet saved.</summary>
        bool HasUnsavedChanges { get; }

        /// <summary>Saves them. One it cannot save leaves <see cref="HasUnsavedChanges" /> set, and the window open.</summary>
        void SaveChanges();

        /// <summary>
        /// Drops them, and lets go of whatever held them: the window calls it as it closes, once any the author kept are
        /// saved.
        /// </summary>
        void DiscardChanges();
    }
}
