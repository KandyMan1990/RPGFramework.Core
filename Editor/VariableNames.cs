using System;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The names of the single variables of one width a map holds outside Temp, or of its arrays of that width, ordered by
    /// name: what a <see cref="VariableNameAttribute" /> offers.
    /// </summary>
    internal static class VariableNames
    {
        /// <param name="arrays">Whether arrays of more than one element are wanted, in place of single variables.</param>
        internal static string[] Of(IVariableMap map, VariableWidth width, bool arrays)
        {
            IReadOnlyList<VariableDefinition> variables = map.Variables;
            string[]                          names     = new string[variables.Count];
            int                               count     = 0;

            for (int i = 0; i < variables.Count; i++)
            {
                VariableDefinition variable = variables[i];

                if (variable.Width == width && variable.Count > 1 == arrays && !variable.IsRecord && variable.Bank != MemoryBank.Temp)
                {
                    names[count++] = variable.Name;
                }
            }

            string[] of = new string[count];

            Array.Copy(names, of, count);
            Array.Sort(of, string.CompareOrdinal);

            return of;
        }

        // Every map's, once each: a project normally holds one.
        internal static string[] InProject(VariableWidth width) => InProject(width, false);

        internal static string[] InProject(VariableWidth width, bool arrays)
        {
            string[]     guids = AssetDatabase.FindAssets("t:" + nameof(VariableMapAsset));
            List<string> names = new List<string>();

            for (int i = 0; i < guids.Length; i++)
            {
                VariableMapAsset map = AssetDatabase.LoadAssetAtPath<VariableMapAsset>(AssetDatabase.GUIDToAssetPath(guids[i]));
                string[]         of  = Of(map, width, arrays);

                for (int j = 0; j < of.Length; j++)
                {
                    if (!names.Contains(of[j]))
                    {
                        names.Add(of[j]);
                    }
                }
            }

            names.Sort(string.CompareOrdinal);

            return names.ToArray();
        }
    }
}
