using System;
using System.Collections.Generic;
using RPGFramework.Core.Audio;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The game's shops and what each sells, as an author writes them. Never part of a build: its inspector's Export
    /// writes them all to one file in StreamingAssets, which a player reads through
    /// <see cref="Databases.IShopDatabaseLoader" />, so a changed shop is a redeployed file. A project has one, or none
    /// where nothing is bought or sold.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Core/Shop Database", fileName = "Shop Database")]
    internal sealed class ShopDatabaseAsset : ScriptableObject
    {
        internal const string TRADE_SOUND = nameof(m_TradeSound);
        internal const string SHOPS       = nameof(m_Shops);

        [SerializeField, SoundName, Tooltip("Plays as something is bought or sold, in every shop; none for the system's Confirm")]
        private ulong m_TradeSound;

        [SerializeField, Tooltip("The game's shops")]
        private ShopEntry[] m_Shops = Array.Empty<ShopEntry>();

        internal ulong TradeSound => m_TradeSound;

        internal IReadOnlyList<ShopEntry> Shops => m_Shops;
    }
}
