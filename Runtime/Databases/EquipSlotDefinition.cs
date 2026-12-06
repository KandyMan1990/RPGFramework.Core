using System;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// One of the slots a member wears equipment in, as its database's file holds it: the hash of its name and of the key
    /// of its name as the player reads it, the kinds of piece it takes, whether it may be left empty, and its sound.
    /// </summary>
    public sealed class EquipSlotDefinition
    {
        private readonly ulong   m_Slot;
        private readonly ulong   m_NameKey;
        private readonly ulong[] m_Kinds;
        private readonly bool    m_CanBeEmpty;
        private readonly ulong   m_Sound;

        internal EquipSlotDefinition(ulong slot, ulong nameKey, ulong[] kinds, bool canBeEmpty, ulong sound)
        {
            m_Slot       = slot;
            m_NameKey    = nameKey;
            m_Kinds      = kinds;
            m_CanBeEmpty = canBeEmpty;
            m_Sound      = sound;
        }

        /// <summary>The slot's name hash.</summary>
        public ulong Slot => m_Slot;

        /// <summary>The hash of the key of the slot's name as the player reads it, <c>Sheet/Key</c>; 0 for none.</summary>
        public ulong NameKey => m_NameKey;

        /// <summary>Whether the slot may be left empty, so what it holds can be taken off.</summary>
        public bool CanBeEmpty => m_CanBeEmpty;

        /// <summary>The name hash of the sound that plays as a piece goes on in this slot; 0 for Confirm.</summary>
        public ulong Sound => m_Sound;

        /// <summary>Whether the slot takes pieces of this kind, by the kind's name hash.</summary>
        public bool Takes(ulong kind)
        {
            return Array.IndexOf(m_Kinds, kind) >= 0;
        }
    }
}
