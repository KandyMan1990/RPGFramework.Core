using System.Collections.Generic;
using RPGFramework.Core.Memory;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The shops' wares on sale only while a variable holds, for the Variable Map's Delete to list.</summary>
    internal sealed class ShopVariableReaders : IVariableReaders
    {
        private readonly ShopDatabaseAsset[] m_Databases;

        /// <summary>The project's shop databases, read as Delete asks.</summary>
        public ShopVariableReaders()
        {
            m_Databases = null;
        }

        internal ShopVariableReaders(ShopDatabaseAsset[] databases)
        {
            m_Databases = databases;
        }

        string[] IVariableReaders.ReadersOf(VariableMapAsset map, string variableName, uint variableId)
        {
            ShopDatabaseAsset[] databases = m_Databases ?? ProjectDatabases();
            List<string>        readers   = new List<string>();

            for (int i = 0; i < databases.Length; i++)
            {
                IReadOnlyList<ShopEntry> shops = databases[i].Shops;

                for (int j = 0; j < shops.Count; j++)
                {
                    AddWares(shops[j], variableName, readers);
                }
            }

            return readers.ToArray();
        }

        private static ShopDatabaseAsset[] ProjectDatabases()
        {
            string[]            paths     = ShopExport.ProjectDatabasePaths();
            ShopDatabaseAsset[] databases = new ShopDatabaseAsset[paths.Length];

            for (int i = 0; i < paths.Length; i++)
            {
                databases[i] = AssetDatabase.LoadAssetAtPath<ShopDatabaseAsset>(paths[i]);
            }

            return databases;
        }

        private static void AddWares(ShopEntry shop, string variableName, List<string> readers)
        {
            for (int i = 0; i < shop.Wares.Count; i++)
            {
                if (IsShownWhen(shop.Wares[i], variableName))
                {
                    readers.Add(Reader(shop, shop.Wares[i]));
                }
            }
        }

        private static bool IsShownWhen(ShopWareEntry ware, string variableName)
        {
            for (int i = 0; i < ware.ShownWhen.Count; i++)
            {
                if (ware.ShownWhen[i] == variableName)
                {
                    return true;
                }
            }

            return false;
        }

        private static string Reader(ShopEntry shop, ShopWareEntry ware) => $"the shop {shop.Name}'s {ware.Label}";
    }
}
