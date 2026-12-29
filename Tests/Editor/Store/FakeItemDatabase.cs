using System;
using RPGFramework.Core.Databases;
using RPGFramework.Hashing;
using UnityEngine;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Items held in memory, their text in one sheet, with no icons; whether they were let go.</summary>
    internal sealed class FakeItemDatabase : IItemDatabase
    {
        internal const string SHEET = "Items";

        private readonly ItemDefinition[] m_Items;
        private readonly ulong[]          m_Sheets;

        internal FakeItemDatabase(ItemDefinition[] items)
        {
            m_Items  = items;
            m_Sheets = new[] { Fnv1a64.Hash(SHEET) };

            Disposed = false;
        }

        internal bool Disposed { get; private set; }

        ulong[] IItemDatabase.Sheets => m_Sheets;

        bool IItemDatabase.TryGetDefinition(ulong item, out ItemDefinition definition)
        {
            for (int i = 0; i < m_Items.Length; i++)
            {
                if (m_Items[i].Item == item)
                {
                    definition = m_Items[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        Sprite IItemDatabase.GetKindIcon(ulong kind) => null;

        ulong IItemDatabase.GetEffectSound(ulong effect) => 0UL;

        void IDisposable.Dispose()
        {
            Disposed = true;
        }
    }
}
