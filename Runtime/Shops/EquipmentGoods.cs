using System;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;
using UnityEngine;

namespace RPGFramework.Core.Shops
{
    /// <summary>The equipment database's pieces, as the equipment inventory holds them: one that is worn is not there to sell.</summary>
    internal sealed class EquipmentGoods : IGoodsProvider
    {
        private readonly IEquipmentDatabaseLoader m_Loader;
        private readonly IEquipmentInventoryStore m_Inventory;

        private IEquipmentDatabase m_Database;

        internal EquipmentGoods(IEquipmentDatabaseLoader loader, IEquipmentInventoryStore inventory)
        {
            m_Loader    = loader;
            m_Inventory = inventory;
            m_Database  = null;
        }

        ulong IGoodsProvider.Source => GoodsSources.Equipment;

        GoodsPurchase IGoodsProvider.Purchase => GoodsPurchase.HowMany;

        string[] IGoodsProvider.SheetNames => m_Database.SheetNames;

        async Task IGoodsProvider.LoadAsync()
        {
            m_Database = await m_Loader.LoadAsync();
        }

        void IGoodsProvider.Unload()
        {
            m_Database.Dispose();
            m_Database = null;
        }

        bool IGoodsProvider.TryGetDefinition(ulong goods, out IGoodsDefinition definition)
        {
            bool found = m_Database.TryGetDefinition(goods, out EquipmentDefinition piece);

            definition = piece;

            return found;
        }

        Sprite IGoodsProvider.GetKindIcon(ulong kind) => m_Database.GetKindIcon(kind);

        int IGoodsProvider.GetCount(ulong goods) => m_Inventory.GetItemCount(goods);

        int IGoodsProvider.GetRoom(ulong goods, int record) => m_Inventory.GetRoom(goods);

        void IGoodsProvider.Add(ulong goods, int record, int count)
        {
            m_Inventory.AddItem(goods, count);
        }

        ulong[] IGoodsProvider.GetCarried()
        {
            int carried = 0;

            for (int slot = 0; slot < m_Inventory.SlotCount; slot++)
            {
                if (m_Inventory.GetSlotItem(slot) != 0)
                {
                    carried++;
                }
            }

            ulong[] goods = carried == 0 ? Array.Empty<ulong>() : new ulong[carried];
            int     next  = 0;

            for (int slot = 0; slot < m_Inventory.SlotCount; slot++)
            {
                ulong piece = m_Inventory.GetSlotItem(slot);

                if (piece != 0)
                {
                    goods[next++] = piece;
                }
            }

            return goods;
        }
    }
}
