using System;
using System.Collections.Generic;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The shops a picker can name, for anything that opens one by its name's hash, and whether the game has any.</summary>
    public interface IShopNames
    {
        /// <summary>Every shop in the project's shop database, each once, sorted.</summary>
        IReadOnlyList<string> Names { get; }
    }

    /// <summary><see cref="IShopNames" /> read from the project's shop database as it is made.</summary>
    public sealed class ShopNames : IShopNames
    {
        private readonly List<string> m_Names;

        public ShopNames()
        {
            m_Names = new List<string>();

            string[] paths = ShopExport.ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                ShopDatabaseAsset        database = AssetDatabase.LoadAssetAtPath<ShopDatabaseAsset>(paths[i]);
                IReadOnlyList<ShopEntry> shops    = database.Shops;

                for (int j = 0; j < shops.Count; j++)
                {
                    string name = shops[j].Name;

                    if (!string.IsNullOrEmpty(name) && !m_Names.Contains(name))
                    {
                        m_Names.Add(name);
                    }
                }
            }

            m_Names.Sort(StringComparer.Ordinal);
        }

        IReadOnlyList<string> IShopNames.Names => m_Names;
    }
}
