using System;

namespace RPGFramework.Core.Shops
{
    /// <summary>
    /// The goods a game sells beyond the items and the equipment, which Core has already: its spells, or a kind of its
    /// own. A game implements it and binds it in its global installer; Core binds one holding none unless the game has.
    /// </summary>
    public interface IGoodsProviderDatabase
    {
        /// <summary>A provider for each, in the order Sell lists them after the items and the equipment.</summary>
        IGoodsProvider[] Providers { get; }
    }

    /// <summary>The goods of a game that sells none of its own: Core binds it unless the game's installer binds its own.</summary>
    internal sealed class NullGoodsProviderDatabase : IGoodsProviderDatabase
    {
        private readonly IGoodsProvider[] m_Providers;

        internal NullGoodsProviderDatabase()
        {
            m_Providers = Array.Empty<IGoodsProvider>();
        }

        IGoodsProvider[] IGoodsProviderDatabase.Providers => m_Providers;
    }
}
