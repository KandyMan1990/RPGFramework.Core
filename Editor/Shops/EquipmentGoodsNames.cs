using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's pieces of equipment as goods, read from its equipment database as it is made.</summary>
    internal sealed class EquipmentGoodsNames : IGoodsNames
    {
        private readonly PricedEntries m_Pieces;

        public EquipmentGoodsNames()
            : this(InProject())
        {
        }

        internal EquipmentGoodsNames(IReadOnlyList<IGoodsEntry> pieces)
        {
            m_Pieces = new PricedEntries(pieces);
        }

        string IGoodsNames.Source => GoodsSources.EQUIPMENT;

        IReadOnlyList<string> IGoodsNames.Names => m_Pieces.Names;

        uint IGoodsNames.GetPrice(string name) => m_Pieces.PriceOf(name);

        // The first database's, as a project holds one; its own export refuses several.
        private static IReadOnlyList<IGoodsEntry> InProject()
        {
            string[] paths = EquipmentExport.ProjectDatabasePaths();

            return paths.Length == 0 ? Array.Empty<IGoodsEntry>() : AssetDatabase.LoadAssetAtPath<EquipmentDatabaseAsset>(paths[0]).Pieces;
        }
    }
}
