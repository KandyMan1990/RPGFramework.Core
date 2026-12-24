using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Memory;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The project's scenario assets by name, for another package's editor: written as save files, and made from saves
    /// captured in play.
    /// </summary>
    public interface IScenarioLibrary
    {
        /// <summary>The type of a scenario's asset, for <see cref="IProjectAssetInspectorFactory" /> to show.</summary>
        Type AssetType { get; }

        /// <summary>The name of every scenario in the project with a variable map to be written by, each once, sorted.</summary>
        string[] FindNames();

        /// <summary>
        /// The scenario of that name as a save file, as the game would have written one in that state; false where
        /// <see cref="FindNames" /> lists none.
        /// </summary>
        bool TryWriteSave(string name, out byte[] save);

        /// <summary>
        /// A save made the scenario of that name with its values replaced, or a new one beside the project's others — in
        /// <c>Assets/Scenarios</c> for the first; false for a save that cannot be read, or with no variable map in the
        /// project.
        /// </summary>
        bool TryCapture(string name, byte[] save);
    }

    /// <summary><see cref="IScenarioLibrary" /> over the project's assets.</summary>
    public sealed class ScenarioLibrary : IScenarioLibrary
    {
        private const string FIRST_FOLDER = "Assets/Scenarios";

        // One per variable map, as laying a map's values out reads every variable.
        private readonly Dictionary<VariableMapAsset, IPersistentValues> m_ValuesByMap;

        public ScenarioLibrary()
        {
            m_ValuesByMap = new Dictionary<VariableMapAsset, IPersistentValues>();
        }

        Type IScenarioLibrary.AssetType => typeof(ScenarioAsset);

        string[] IScenarioLibrary.FindNames()
        {
            ScenarioAsset[] scenarios = FindAll();
            List<string>    names     = new List<string>(scenarios.Length);

            for (int i = 0; i < scenarios.Length; i++)
            {
                if (!names.Contains(scenarios[i].name))
                {
                    names.Add(scenarios[i].name);
                }
            }

            names.Sort(StringComparer.Ordinal);

            return names.ToArray();
        }

        bool IScenarioLibrary.TryWriteSave(string name, out byte[] save)
        {
            ScenarioAsset scenario = Find(FindAll(), name);

            save = null;

            if (scenario == null)
            {
                return false;
            }

            IPersistentValues values = ValuesOf(scenario.VariableMap);

            save = values.WriteSave(scenario.ToBank(values));

            return true;
        }

        /// <summary>Every scenario in the project with a variable map to be written by.</summary>
        internal ScenarioAsset[] FindAll()
        {
            string[]        guids  = AssetDatabase.FindAssets("t:" + nameof(ScenarioAsset));
            ScenarioAsset[] loaded = new ScenarioAsset[guids.Length];
            int             count  = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                loaded[i] = AssetDatabase.LoadAssetAtPath<ScenarioAsset>(AssetDatabase.GUIDToAssetPath(guids[i]));

                if (IsWritable(loaded[i]))
                {
                    count++;
                }
            }

            ScenarioAsset[] scenarios = new ScenarioAsset[count];
            int             next      = 0;

            for (int i = 0; i < loaded.Length; i++)
            {
                if (IsWritable(loaded[i]))
                {
                    scenarios[next++] = loaded[i];
                }
            }

            return scenarios;
        }

        private static bool IsWritable(ScenarioAsset scenario)
        {
            return scenario != null && scenario.VariableMap != null;
        }

        private static ScenarioAsset Find(ScenarioAsset[] scenarios, string name)
        {
            for (int i = 0; i < scenarios.Length; i++)
            {
                if (scenarios[i].name == name)
                {
                    return scenarios[i];
                }
            }

            return null;
        }

        bool IScenarioLibrary.TryCapture(string name, byte[] save)
        {
            ScenarioAsset[]  scenarios = FindAll();
            ScenarioAsset    existing  = Find(scenarios, name);
            VariableMapAsset map       = existing == null ? FindVariableMap() : existing.VariableMap;

            if (map == null)
            {
                return false;
            }

            IPersistentValues values = ValuesOf(map);

            if (!values.TryReadSave(save, out byte[] bank))
            {
                return false;
            }

            if (existing != null)
            {
                existing.TakeFrom(map, values, bank);
                EditorUtility.SetDirty(existing);
                AssetDatabase.SaveAssetIfDirty(existing);

                return true;
            }

            string folder = scenarios.Length > 0 ? Path.GetDirectoryName(AssetDatabase.GetAssetPath(scenarios[0])).Replace('\\', '/') : FIRST_FOLDER;

            if (!AssetDatabase.IsValidFolder(folder))
            {
                AssetDatabase.CreateFolder(Path.GetDirectoryName(folder), Path.GetFileName(folder));
            }

            ScenarioAsset captured = ScriptableObject.CreateInstance<ScenarioAsset>();

            captured.TakeFrom(map, values, bank);
            AssetDatabase.CreateAsset(captured, folder + "/" + name + ".asset");

            return true;
        }

        /// <summary>The project's variable map, the first if there are several.</summary>
        internal VariableMapAsset FindVariableMap()
        {
            string[] maps = AssetDatabase.FindAssets("t:" + nameof(VariableMapAsset));

            return maps.Length == 0 ? null : AssetDatabase.LoadAssetAtPath<VariableMapAsset>(AssetDatabase.GUIDToAssetPath(maps[0]));
        }

        // The map's persistent values, laid out once.
        private IPersistentValues ValuesOf(VariableMapAsset map)
        {
            if (!m_ValuesByMap.TryGetValue(map, out IPersistentValues values))
            {
                values             = new PersistentValues(map, map);
                m_ValuesByMap[map] = values;
            }

            return values;
        }
    }
}
