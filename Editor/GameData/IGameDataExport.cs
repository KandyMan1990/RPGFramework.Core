using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes what a player reads of one tab's data in the Game Data window (RPG Framework › Game Data) — a file,
    /// bundles, a generated script — run by its tab's Export and by Export All, in order, and by every player build,
    /// before it starts, through <see cref="BuildForPlayer" />. The window and the build find every implementation by
    /// type, so each needs a public parameterless constructor.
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
        /// <param name="rebuild">
        /// Whether to build afresh what an earlier export left to be reused, such as bundles Unity builds again only where
        /// they changed, as the window's Rebuild All asks; an export that keeps nothing between runs ignores it.
        /// </param>
        /// <returns>
        /// Whether it wrote a script. The window asks for a compile once every export has run, as building bundles in
        /// the same editor call drops the compile a script's write starts.
        /// </returns>
        bool Export(bool rebuild);

        /// <summary>
        /// What a player build runs before it starts, in Export All's order: rewrites what <see cref="Export" /> writes
        /// that is data — a file, bundles, for <paramref name="platform" /> — wherever it would change, and compares what
        /// is code, as a build cannot compile a script it writes.
        /// </summary>
        /// <param name="platform">The platform the player is built for, whose bundles it ships.</param>
        /// <param name="rebuild">Whether to build afresh what an earlier build left to be reused, as Unity's Clean Build asks.</param>
        /// <returns>
        /// What refuses the build: its <see cref="Problems" /> where they stop it, and a script that would change, which
        /// Export All writes; empty when nothing does.
        /// </returns>
        string[] BuildForPlayer(BuildTarget platform, bool rebuild);
    }
}
