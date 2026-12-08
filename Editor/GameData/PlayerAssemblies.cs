using System;
using UnityEditor.Compilation;
using Assembly = UnityEditor.Compilation.Assembly;

namespace RPGFramework.Core.Editor
{
    /// <summary>The script assemblies a player build compiles, and so the types an asset in a player can be.</summary>
    internal static class PlayerAssemblies
    {
        /// <summary>
        /// Whether a player build compiles the type's assembly: false for an editor assembly's, true for a runtime one's,
        /// and for a precompiled one's, which no script assembly names.
        /// </summary>
        internal static bool Include(Type type)
        {
            string name = type.Assembly.GetName().Name;

            return !Names(CompilationPipeline.GetAssemblies(AssembliesType.Editor), name)
                || Names(CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies), name);
        }

        private static bool Names(Assembly[] assemblies, string name)
        {
            for (int i = 0; i < assemblies.Length; i++)
            {
                if (assemblies[i].name == name)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
