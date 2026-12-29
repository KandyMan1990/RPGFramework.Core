using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using UnityEngine;

namespace RPGFramework.Core.Shops
{
    /// <summary>
    /// One kind of goods a shop sells or takes: what each is called and costs, how many the party has, how many more it
    /// can take, and giving and taking them. Core has one for the items and one for the equipment; a game writes one for
    /// each kind of its own, the spells its members learn among them, and lists it in its
    /// <see cref="IGoodsProviderDatabase" />. In its editor code an <c>IGoodsNames</c> lists the names a shop's wares can
    /// pick, which Core has for the spells.
    /// </summary>
    public interface IGoodsProvider
    {
        /// <summary>The hash of the goods' name, which a shop's ware and each definition hold: one of <see cref="GoodsSources" />, or a game's own.</summary>
        ulong Source { get; }

        /// <summary>What the shop asks as one is bought: how many, which member it is for, or both.</summary>
        GoodsPurchase Purchase { get; }

        /// <summary>The sheets the goods' keys are in, by their names' hashes, once loaded, for whatever shows their text to load.</summary>
        ulong[] Sheets { get; }

        /// <summary>Reads whatever describes the goods, as a shop that sells or takes some opens.</summary>
        Task LoadAsync();

        /// <summary>Lets go of what <see cref="LoadAsync" /> read, as the shop closes.</summary>
        void Unload();

        /// <summary>
        /// What the goods of this number are, once loaded; false for ones the game does not have. A ware's number is its
        /// name's hash; what the party carries is numbered as <see cref="GetCarried" /> lists it.
        /// </summary>
        bool TryGetDefinition(ulong goods, out IGoodsDefinition definition);

        /// <summary>The icon the goods of a kind show, once loaded; null for none.</summary>
        Sprite GetKindIcon(ulong kind);

        /// <summary>How many of them the party has to sell.</summary>
        int GetCount(ulong goods);

        /// <summary>
        /// How many more of them the party can take, or, of goods bought for a member, the member in this roster record: 0
        /// for a spell they know already. The record is -1 for goods bought for no one.
        /// </summary>
        int GetRoom(ulong goods, int record);

        /// <summary>
        /// Gives some of them, or takes some away with a negative count, as they are bought and sold. The record is the
        /// member they are bought for, -1 for no one and for a sale.
        /// </summary>
        void Add(ulong goods, int record, int count);

        /// <summary>
        /// What the party has of them, in the order Sell lists it, each once; none for goods never sold back. Asked before
        /// they are loaded, so that those the party has none of need not be.
        /// </summary>
        ulong[] GetCarried();
    }
}
