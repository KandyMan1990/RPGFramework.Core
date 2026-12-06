using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>The slots, pieces and kinds an equipment file holds, each kind's icon made the first time it is asked for.</summary>
    internal sealed class EquipmentDatabase : IEquipmentDatabase
    {
        private readonly string[]              m_SheetNames;
        private readonly EquipSlotDefinition[] m_Slots;
        private readonly EquipmentDefinition[] m_Pieces;
        private readonly DeclaredKinds         m_Kinds;

        internal EquipmentDatabase(string[] sheetNames, EquipSlotDefinition[] slots, EquipmentDefinition[] pieces, DeclaredKinds kinds)
        {
            m_SheetNames = sheetNames;
            m_Slots      = slots;
            m_Pieces     = pieces;
            m_Kinds      = kinds;
        }

        string[] IEquipmentDatabase.SheetNames => m_SheetNames;

        IReadOnlyList<EquipSlotDefinition> IEquipmentDatabase.Slots => m_Slots;

        bool IEquipmentDatabase.TryGetDefinition(ulong piece, out EquipmentDefinition definition)
        {
            for (int i = 0; i < m_Pieces.Length; i++)
            {
                if (m_Pieces[i].Piece == piece)
                {
                    definition = m_Pieces[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        Sprite IEquipmentDatabase.GetKindIcon(ulong kind)
        {
            return m_Kinds.GetIcon(kind);
        }

        void IDisposable.Dispose()
        {
            m_Kinds.DestroyIcons();
        }
    }
}
