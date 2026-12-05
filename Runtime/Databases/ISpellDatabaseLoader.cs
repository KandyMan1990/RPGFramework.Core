using System.Threading.Tasks;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// Reads the game's spell database from its file in StreamingAssets, for a module that lists or casts spells to hold
    /// while it runs. It holds nothing itself, so nothing of the database stays in memory between the modules that need
    /// it. Bound by Core.
    /// </summary>
    public interface ISpellDatabaseLoader
    {
        /// <summary>The database as its file holds it now.</summary>
        Task<ISpellDatabase> LoadAsync();
    }
}
