using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's spells as goods, read from its spell database as it is made.</summary>
    internal sealed class SpellGoodsNames : IGoodsNames
    {
        private readonly PricedEntries m_Spells;

        public SpellGoodsNames()
            : this(InProject())
        {
        }

        internal SpellGoodsNames(IReadOnlyList<IGoodsEntry> spells)
        {
            m_Spells = new PricedEntries(spells);
        }

        string IGoodsNames.Source => GoodsSources.SPELLS;

        IReadOnlyList<string> IGoodsNames.Names => m_Spells.Names;

        uint IGoodsNames.GetPrice(string name) => m_Spells.PriceOf(name);

        // The first database's, as a project holds one; its own export refuses several.
        private static IReadOnlyList<IGoodsEntry> InProject()
        {
            string[] paths = SpellExport.ProjectDatabasePaths();

            return paths.Length == 0 ? Array.Empty<IGoodsEntry>() : AssetDatabase.LoadAssetAtPath<SpellDatabaseAsset>(paths[0]).Spells;
        }
    }
}
