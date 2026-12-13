using System;
using RPGFramework.Core.Databases;
using UnityEngine;

namespace RPGFramework.Core.Tests.Store
{
    /// <summary>Items held in memory, their text in one sheet, with no icons; whether they were let go.</summary>
    internal sealed class FakeItemDatabase : IItemDatabase
    {
        internal const string SHEET = "Items";

        private readonly ItemDefinition[] m_Items;
        private readonly string[]         m_SheetNames;

        internal FakeItemDatabase(ItemDefinition[] items)
        {
            m_Items      = items;
            m_SheetNames = new[] { SHEET };

            Disposed = false;
        }

        internal bool Disposed { get; private set; }

        string[] IItemDatabase.SheetNames => m_SheetNames;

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
