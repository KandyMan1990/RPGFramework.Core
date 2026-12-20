using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEditor;
using UnityEditor.Compilation;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The modules a game's databases name. A database is the game's own code, so each is made and asked for every id;
    /// an id it refuses, throwing in the editor as a game's does for a module it lacks, names none.
    /// </summary>
    internal static class ModuleDatabaseScenes
    {
        /// <summary>
        /// Every module the project's databases name, from the assemblies a player build compiles, so that tests' fakes
        /// are left out. A database with no parameterless constructor cannot be made: a line saying so is added to
        /// <paramref name="unasked" />.
        /// </summary>
        internal static DatabaseModule[] FindInProject(List<string> unasked)
        {
            HashSet<string>          playerAssemblies = PlayerAssemblyNames();
            TypeCache.TypeCollection types            = TypeCache.GetTypesDerivedFrom<IModuleDatabase>();
            List<DatabaseModule>     modules          = new List<DatabaseModule>();

            for (int i = 0; i < types.Count; i++)
            {
                Type   type     = types[i];
                string assembly = type.Assembly.GetName().Name;

                if (type.IsAbstract || type.IsInterface || !playerAssemblies.Contains(assembly))
                {
                    continue;
                }

                const System.Reflection.BindingFlags ANY_INSTANCE = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;

                System.Reflection.ConstructorInfo constructor = type.GetConstructor(ANY_INSTANCE, null, Type.EmptyTypes, null);

                if (constructor == null)
                {
                    unasked.Add($"{type.FullName} has no parameterless constructor, so the build cannot ask it which scenes its modules run in");
                    continue;
                }

                IModuleDatabase database = (IModuleDatabase)constructor.Invoke(null);

                modules.AddRange(Find(database));
            }

            return modules.ToArray();
        }

        /// <summary>The modules <paramref name="database" /> names, asking it for every id.</summary>
        internal static DatabaseModule[] Find(IModuleDatabase database)
        {
            List<DatabaseModule> modules = new List<DatabaseModule>();

            for (int id = 0; id <= byte.MaxValue; id++)
            {
                ModuleDefinition definition;

                try
                {
                    definition = database.GetModule((byte)id);
                }
                catch (Exception)
                {
                    continue;
                }

                if (definition != null && !string.IsNullOrEmpty(definition.Scene))
                {
                    modules.Add(new DatabaseModule((byte)id, definition));
                }
            }

            return modules.ToArray();
        }

        private static HashSet<string> PlayerAssemblyNames()
        {
            Assembly[]      assemblies = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies);
            HashSet<string> names      = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < assemblies.Length; i++)
            {
                names.Add(assemblies[i].name);
            }

            return names;
        }
    }
}
