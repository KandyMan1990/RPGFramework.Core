using System;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>The items and kinds an item file holds, each kind's icon made from its PNG the first time it is asked for.</summary>
    internal sealed class ItemDatabase : IItemDatabase
    {
        private readonly string[]         m_SheetNames;
        private readonly ItemDefinition[] m_Items;
        private readonly DeclaredKinds    m_Kinds;
        private readonly DeclaredEffects  m_Effects;

        internal ItemDatabase(string[] sheetNames, ItemDefinition[] items, DeclaredKinds kinds, DeclaredEffects effects)
        {
            m_SheetNames = sheetNames;
            m_Items      = items;
            m_Kinds      = kinds;
            m_Effects    = effects;
        }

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

        Sprite IItemDatabase.GetKindIcon(ulong kind)
        {
            return m_Kinds.GetIcon(kind);
        }

        ulong IItemDatabase.GetEffectSound(ulong effect)
        {
            return m_Effects.GetSound(effect);
        }

        void IDisposable.Dispose()
        {
            m_Kinds.DestroyIcons();
        }
    }
}
