using System.Threading.Tasks;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// Reads the game's codex from its file in StreamingAssets, for a module that shows or unlocks entries to hold while
    /// it needs it. It holds nothing itself, so nothing of the codex stays in memory between the modules that need it.
    /// Bound by Core.
    /// </summary>
    public interface ICodexDatabaseLoader
    {
        /// <summary>The codex as its file holds it now, the caller's to dispose of when it is done with it.</summary>
        Task<ICodexDatabase> LoadAsync();
    }
}
