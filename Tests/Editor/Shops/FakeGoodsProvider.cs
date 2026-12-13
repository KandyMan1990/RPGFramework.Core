using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Shops;
using UnityEngine;

namespace RPGFramework.Core.Tests.Shops
{
    /// <summary>
    /// One kind of goods a game sells, its provider database holding it alone: how many more each member can take, by
    /// roster record, or the party where they are bought for no one; and what is given, counted by whom it is for.
    /// </summary>
    internal sealed class FakeGoodsProvider : IGoodsProvider, IGoodsProviderDatabase
    {
        private const int NO_MEMBER = -1;

        private readonly ulong                  m_Source;
        private readonly GoodsPurchase          m_Purchase;
        private readonly int[]                  m_Room;
        private readonly Dictionary<ulong, int> m_Counts;
        private readonly Dictionary<int, int>   m_Given;

        internal FakeGoodsProvider(ulong source, GoodsPurchase purchase, int[] room)
        {
            m_Source   = source;
            m_Purchase = purchase;
            m_Room     = room;
            m_Counts   = new Dictionary<ulong, int>();
            m_Given    = new Dictionary<int, int>();
        }

        /// <summary>How many were given to the member in this roster record, or, with -1, to no one.</summary>
        internal int GivenTo(int record) => m_Given.TryGetValue(record, out int given) ? given : 0;

        internal void Carry(ulong goods, int count)
        {
            m_Counts[goods] = count;
        }

        IGoodsProvider[] IGoodsProviderDatabase.Providers => new IGoodsProvider[] { this };

        ulong IGoodsProvider.Source => m_Source;

        GoodsPurchase IGoodsProvider.Purchase => m_Purchase;

        string[] IGoodsProvider.SheetNames => Array.Empty<string>();

        Task IGoodsProvider.LoadAsync() => Task.CompletedTask;

        void IGoodsProvider.Unload()
        {
        }

        bool IGoodsProvider.TryGetDefinition(ulong goods, out IGoodsDefinition definition)
        {
            definition = null;
            return false;
        }

        Sprite IGoodsProvider.GetKindIcon(ulong kind) => null;

        int IGoodsProvider.GetCount(ulong goods) => CountOf(goods);

        int IGoodsProvider.GetRoom(ulong goods, int record) => m_Room[record == NO_MEMBER ? 0 : record];

        void IGoodsProvider.Add(ulong goods, int record, int count)
        {
            m_Counts[goods] = CountOf(goods) + count;
            m_Given[record] = GivenTo(record) + count;
        }

        ulong[] IGoodsProvider.GetCarried()
        {
            ulong[] carried = new ulong[m_Counts.Count];

            m_Counts.Keys.CopyTo(carried, 0);

            return carried;
        }

        private int CountOf(ulong goods) => m_Counts.TryGetValue(goods, out int count) ? count : 0;
    }
}
