using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEngine;

namespace RPGFramework.Core.Tests.Equipment
{
    /// <summary>Slots and pieces held in memory, with no sheets and no icons.</summary>
    internal sealed class FakeEquipmentDatabase : IEquipmentDatabase
    {
        private readonly EquipSlotDefinition[] m_Slots;
        private readonly EquipmentDefinition[] m_Pieces;
        private readonly string[]              m_SheetNames;

        internal FakeEquipmentDatabase(EquipSlotDefinition[] slots, EquipmentDefinition[] pieces)
        {
            m_Slots      = slots;
            m_Pieces     = pieces;
            m_SheetNames = Array.Empty<string>();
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

        Sprite IEquipmentDatabase.GetKindIcon(ulong kind) => null;

        void IDisposable.Dispose()
        {
        }
    }
}
