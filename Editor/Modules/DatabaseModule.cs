using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Editor
{
    /// <summary>A module a game's database names, with the id it is asked for by.</summary>
    internal sealed class DatabaseModule
    {
        internal readonly byte             Id;
        internal readonly ModuleDefinition Definition;

        internal DatabaseModule(byte id, ModuleDefinition definition)
        {
            Id         = id;
            Definition = definition;
        }
    }
}
