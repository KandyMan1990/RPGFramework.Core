using System.Collections.Generic;
using RPGFramework.Localisation.Editor;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The keys every localisation sheet of the project holds, as its text was last generated.</summary>
    internal sealed class ProjectSheetKeys : ISheetKeys
    {
        private readonly HashSet<string> m_Keys;

        internal ProjectSheetKeys()
        {
            m_Keys = new HashSet<string>();

            string[] guids = AssetDatabase.FindAssets("t:" + nameof(LocalisationSheetAsset));

            for (int i = 0; i < guids.Length; i++)
            {
                LocalisationSheetAsset sheet = AssetDatabase.LoadAssetAtPath<LocalisationSheetAsset>(AssetDatabase.GUIDToAssetPath(guids[i]));
                IReadOnlyList<string>  keys  = sheet.Keys;

                for (int j = 0; j < keys.Count; j++)
                {
                    m_Keys.Add(keys[j]);
                }
            }
        }

        bool ISheetKeys.Holds(string key) => m_Keys.Contains(key);
    }
}
