using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's items as goods, read from its item database as it is made.</summary>
    internal sealed class ItemGoodsNames : IGoodsNames
    {
        private readonly PricedEntries m_Items;

        public ItemGoodsNames()
            : this(InProject())
        {
        }

        internal ItemGoodsNames(IReadOnlyList<IGoodsEntry> items)
        {
            m_Items = new PricedEntries(items);
        }

        string IGoodsNames.Source => GoodsSources.ITEMS;

        IReadOnlyList<string> IGoodsNames.Names => m_Items.Names;

        uint IGoodsNames.GetPrice(string name) => m_Items.PriceOf(name);

        // The first database's, as a project holds one; its own export refuses several.
        private static IReadOnlyList<IGoodsEntry> InProject()
        {
            string[] paths = ItemExport.ProjectDatabasePaths();

            return paths.Length == 0 ? Array.Empty<IGoodsEntry>() : AssetDatabase.LoadAssetAtPath<ItemDatabaseAsset>(paths[0]).Items;
        }
    }
}
