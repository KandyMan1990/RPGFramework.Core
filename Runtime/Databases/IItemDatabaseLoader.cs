using System.Threading.Tasks;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// Reads the game's item database from its file in StreamingAssets, for a module that shows or uses items to hold
    /// while it runs. It holds nothing itself, so nothing of the database stays in memory between the modules that need
    /// it. Bound by Core.
    /// </summary>
    public interface IItemDatabaseLoader
    {
        /// <summary>The database as its file holds it now, the caller's to dispose of when it is done with it.</summary>
        Task<IItemDatabase> LoadAsync();
    }
}
