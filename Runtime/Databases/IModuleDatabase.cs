namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// What each module id names, for Core to load and enter. Bound by the game, which knows its modules, its own
    /// included.
    /// </summary>
    public interface IModuleDatabase
    {
        /// <summary>The module with this id.</summary>
        ModuleDefinition GetModule(byte moduleId);
    }
}
