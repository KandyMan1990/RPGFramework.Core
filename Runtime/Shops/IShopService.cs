using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Store;
using Unity.Mathematics;
#if UNITY_EDITOR
using System;
using UnityEngine;
#endif

namespace RPGFramework.Core.Shops
{
    /// <summary>
    /// The rules of a trade, whatever shows the shop: what goods cost and fetch there, how many the party can buy and
    /// sell, and buying and selling them for the party's money. What each kind of goods is, and what it is to have one,
    /// its <see cref="IGoodsProvider" /> says; a price is the goods' own, then the game's <see cref="IShopProvider" />'s.
    /// The definitions are those a loaded provider answered with. Core binds it.
    /// </summary>
    public interface IShopService
    {
        /// <summary>
        /// Every kind of goods there is to trade, in the order Sell lists them: the items, the equipment, then the game's.
        /// Whatever opens a shop loads those it needs, and lets them go as it closes.
        /// </summary>
        IReadOnlyList<IGoodsProvider> Providers { get; }

        /// <summary>The provider of the goods of this name, which the game gives for whatever its shops sell.</summary>
        IGoodsProvider GetProvider(ulong source);

        /// <summary>What one costs in this shop now, at least 1; 0 for goods no shop sells.</summary>
        uint GetPrice(ulong shop, IGoodsDefinition goods);

        /// <summary>What this shop gives for one now; 0 for goods it does not take.</summary>
        uint GetSellPrice(ulong shop, IGoodsDefinition goods);

        /// <summary>
        /// How many the party can buy now: as many as its money pays for and there is room for, the room of the member in
        /// this roster record for goods bought for one, the record -1 for any others.
        /// </summary>
        int GetMostToBuy(ulong shop, IGoodsDefinition goods, int record);

        /// <summary>How many the party can sell now: all it has, or 0 for goods this shop does not take.</summary>
        int GetMostToSell(ulong shop, IGoodsDefinition goods);

        /// <summary>
        /// Buys this many, for the member in this roster record or, with -1, for no one; whether it did, as it does nothing
        /// for more than <see cref="GetMostToBuy" /> allows.
        /// </summary>
        bool Buy(ulong shop, IGoodsDefinition goods, int record, int count);

        /// <summary>
        /// Sells this many; whether it did, as it does nothing for more than <see cref="GetMostToSell" /> allows. Money past
        /// the game's maximum is lost.
        /// </summary>
        bool Sell(ulong shop, IGoodsDefinition goods, int count);
    }

    internal sealed class ShopService : IShopService
    {
        private const int NO_MEMBER = -1;

        private readonly IGoodsProvider[] m_Providers;
        private readonly IShopProvider    m_Prices;
        private readonly IMoneyStore      m_Money;

        internal ShopService(IItemDatabaseLoader      items,
                             IInventoryStore          inventory,
                             IEquipmentDatabaseLoader equipment,
                             IEquipmentInventoryStore equipmentInventory,
                             IGoodsProviderDatabase   gamesGoods,
                             IShopProvider            prices,
                             IMoneyStore              money)
        {
            IGoodsProvider[] games = gamesGoods.Providers;

            m_Providers    = new IGoodsProvider[games.Length + 2];
            m_Providers[0] = new ItemGoods(items, inventory);
            m_Providers[1] = new EquipmentGoods(equipment, equipmentInventory);
            m_Prices       = prices;
            m_Money        = money;

            games.CopyTo(m_Providers, 2);
#if UNITY_EDITOR
            WarnOfCoresNames(games);
#endif
        }

        IReadOnlyList<IGoodsProvider> IShopService.Providers => m_Providers;

        IGoodsProvider IShopService.GetProvider(ulong source) => ProviderOf(source);

        uint IShopService.GetPrice(ulong shop, IGoodsDefinition goods) => PriceOf(shop, goods);

        uint IShopService.GetSellPrice(ulong shop, IGoodsDefinition goods) => SellPriceOf(shop, goods);

        int IShopService.GetMostToBuy(ulong shop, IGoodsDefinition goods, int record) => MostToBuy(shop, goods, record);

        int IShopService.GetMostToSell(ulong shop, IGoodsDefinition goods) => MostToSell(shop, goods);

        bool IShopService.Buy(ulong shop, IGoodsDefinition goods, int record, int count)
        {
            if (count < 1 || count > MostToBuy(shop, goods, record))
            {
                return false;
            }

            long total = (long)PriceOf(shop, goods) * count;

            m_Money.AddMoney(-total);
            ProviderOf(goods.Source).Add(goods.Name, record, count);

            return true;
        }

        bool IShopService.Sell(ulong shop, IGoodsDefinition goods, int count)
        {
            if (count < 1 || count > MostToSell(shop, goods))
            {
                return false;
            }

            long total = (long)SellPriceOf(shop, goods) * count;

            ProviderOf(goods.Source).Add(goods.Name, NO_MEMBER, -count);
            m_Money.AddMoney(total);

            return true;
        }

        private IGoodsProvider ProviderOf(ulong source)
        {
            for (int i = 0; i < m_Providers.Length; i++)
            {
                if (m_Providers[i].Source == source)
                {
                    return m_Providers[i];
                }
            }

#if UNITY_EDITOR
            throw new InvalidOperationException($"A shop names goods, {Describe(source)}, with no {nameof(IGoodsProvider)} in the game's {nameof(IGoodsProviderDatabase)}: give the game one for them");
#else
            return null;
#endif
        }

        private uint PriceOf(ulong shop, IGoodsDefinition goods)
        {
            return goods.Price == 0 ? 0 : math.max(1u, m_Prices.GetPrice(shop, goods, goods.Price));
        }

        private uint SellPriceOf(ulong shop, IGoodsDefinition goods)
        {
            return goods.SellPrice == 0 ? 0 : m_Prices.GetSellPrice(shop, goods, goods.SellPrice);
        }

        private int MostToBuy(ulong shop, IGoodsDefinition goods, int record)
        {
            uint price = PriceOf(shop, goods);

            if (price == 0)
            {
                return 0;
            }

            uint affordable = m_Money.Money / price;
            int  room       = ProviderOf(goods.Source).GetRoom(goods.Name, record);

            return affordable < room ? (int)affordable : room;
        }

        private int MostToSell(ulong shop, IGoodsDefinition goods)
        {
            if (SellPriceOf(shop, goods) == 0)
            {
                return 0;
            }

            return ProviderOf(goods.Source).GetCount(goods.Name);
        }

#if UNITY_EDITOR
        private static string Describe(ulong source) => source == GoodsSources.Spells ? GoodsSources.SPELLS : $"0x{source:X16}";

        private static void WarnOfCoresNames(IGoodsProvider[] games)
        {
            for (int i = 0; i < games.Length; i++)
            {
                if (games[i].Source == GoodsSources.Items || games[i].Source == GoodsSources.Equipment)
                {
                    Debug.LogWarning($"The game's {nameof(IGoodsProviderDatabase)} holds {games[i].GetType().Name} under the name of Core's items or equipment, which Core's own answers: give the game's goods a name of their own");
                }
            }
        }
#endif
    }
}
