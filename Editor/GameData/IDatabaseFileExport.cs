namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The project's one database of a type, exported to the file a player reads: what an <see cref="IGameDataExport" /> asks
    /// of it. A project with none has nothing to export; one with several cannot say which to write, which is a problem.
    /// </summary>
    public interface IDatabaseFileExport
    {
        /// <summary>What stops the export; empty when nothing does.</summary>
        string[] Problems { get; }

        /// <summary>Whether the file holds the database as it is now.</summary>
        bool IsExported { get; }

        /// <summary>Writes the file, where what it holds would change.</summary>
        void Export();

        /// <summary>For a player build: the file written where it would change, the file being the same on every platform.</summary>
        /// <returns>The problems that refuse the build; empty when nothing does.</returns>
        string[] BuildForPlayer();
    }
}
