namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes what a player reads of one tab's data in the Game Data window (RPG Framework › Game Data) — a file,
    /// bundles, a generated script — run by its tab's Export and by Export All, in order. The window finds every
    /// implementation by type, so each needs a public parameterless constructor.
    /// </summary>
    public interface IGameDataExport
    {
        /// <summary>The tab whose Export runs it, by name: one of <see cref="GameDataTabs" />, or a game's own.</summary>
        string Tab { get; }

        /// <summary>
        /// Its place in Export All, lowest first, after whatever its checks read: one of
        /// <see cref="GameDataExportOrder" />, or a game's own between two.
        /// </summary>
        int Order { get; }

        /// <summary>What stops it, reported in its place when it is refused; empty when nothing does.</summary>
        string[] Problems { get; }

        /// <summary>
        /// Whether what it last wrote holds the data as it is now; the window marks its tab when not. True where it
        /// cannot tell, and where there is nothing to export.
        /// </summary>
        bool IsExported { get; }

        /// <summary>Writes, once nothing stops it.</summary>
        /// <returns>
        /// Whether it wrote a script. The window asks for a compile once every export has run, as building bundles in
        /// the same editor call drops the compile a script's write starts.
        /// </returns>
        bool Export();
    }
}
