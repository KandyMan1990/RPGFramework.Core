using System;
using RPGFramework.Core.Databases;

namespace RPGFramework.Core.Tests.Modules.Build
{
    /// <summary>A game's database as the samples write it, refusing in the editor an id it has no module for.</summary>
    internal sealed class TwoModuleDatabase : IModuleDatabase
    {
        internal const byte FIELD = 3;
        internal const byte MENU  = 200;

        ModuleDefinition IModuleDatabase.GetModule(byte moduleId)
        {
            return moduleId switch
                   {
                       FIELD => new ModuleDefinition(typeof(IModuleBindings), "FieldModule"),
                       MENU  => new ModuleDefinition(typeof(IModuleBindings), "MenuModule"),
                       _     => throw new ArgumentOutOfRangeException(nameof(moduleId), moduleId, null)
                   };
        }
    }
}
