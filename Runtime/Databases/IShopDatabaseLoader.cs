using System.Threading.Tasks;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// Reads the game's shop database from its file in StreamingAssets, for whatever opens a shop to hold while it is
    /// open. It holds nothing itself, so nothing of the database stays in memory between the shops opened. Bound by Core.
    /// </summary>
    public interface IShopDatabaseLoader
    {
        /// <summary>The database as its file holds it now.</summary>
        Task<IShopDatabase> LoadAsync();
    }
}
