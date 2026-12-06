using System.Threading.Tasks;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// Reads the game's equipment database from its file in StreamingAssets, for a module that shows or changes what
    /// members wear to hold while it runs. It holds nothing itself, so nothing of the database stays in memory between
    /// the modules that need it. Bound by Core.
    /// </summary>
    public interface IEquipmentDatabaseLoader
    {
        /// <summary>The database as its file holds it now, to be disposed of once its caller is done with it.</summary>
        Task<IEquipmentDatabase> LoadAsync();
    }
}
