using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using Unity.Mathematics;

namespace RPGFramework.Core.Store
{
    /// <summary>
    /// The party as the variables hold it: a record for every playable character in <see cref="CoreVariables.ROSTER" />,
    /// and who is in the party, in order, in <see cref="CoreVariables.PARTY" />. A record's other fields are the game's,
    /// read by name from the record this gives.
    /// <br /><br />
    /// Who leads is apart from the order: whoever <see cref="CoreVariables.LEADER" /> names, in whatever slot they are, or
    /// whoever is in the first slot where it names nobody, or somebody in another party or none.
    /// <br /><br />
    /// A game may have several parties, counted from 0. "The party", here and everywhere, is the one being played; the
    /// others wait, each led by someone unless it is empty. A character is in one party at most, so putting them in one
    /// takes them out of any other.
    /// </summary>
    public interface IPartyStore
    {
        /// <summary>How many slots the party has: the game's party size.</summary>
        int PartySize { get; }

        /// <summary>How many records the roster has.</summary>
        int RosterSize { get; }

        /// <summary>How many parties the game can have at once.</summary>
        int PartyCount { get; }

        /// <summary>The number of the party being played.</summary>
        int ActiveParty { get; }

        /// <summary>Whether the player may switch to another party, kept in <see cref="CoreVariables.PARTY_SWITCH_ENABLED" />.</summary>
        bool IsSwitchEnabled { get; }

        /// <summary>The roster record in a party slot; -1 for an empty slot.</summary>
        int GetRecordInSlot(int slot);

        /// <summary>The roster record in a slot of a party by number, the one being played included; -1 for an empty slot.</summary>
        int GetRecordInSlot(int party, int slot);

        /// <summary>
        /// The roster record at a place of a party by number counted from whoever leads it, 0 the leader and then the other
        /// slots in order; -1 for an empty one.
        /// </summary>
        int GetRecordInLine(int party, int place);

        /// <summary>The number of the party a roster record's character is in; -1 for one in none.</summary>
        int GetPartyOf(int record);

        /// <summary>The character a roster record holds, as its name's hash; zero for a record no one wears.</summary>
        ulong GetCharacter(int record);

        /// <summary>Whether a roster record's character has joined, and so may be put in the party.</summary>
        bool HasJoined(int record);

        /// <summary>Whether the player is kept from taking a roster record's character out of the party they are in, or putting them in one.</summary>
        bool IsLocked(int record);

        /// <summary>The roster record a character holds; -1 for a character no record names.</summary>
        int FindRecord(ulong character);

        /// <summary>The party slot a character is in; -1 for a character not in the party.</summary>
        int FindSlot(ulong character);

        /// <summary>
        /// Puts a character in the first empty slot, joining them too; nothing more for one in the party already. With
        /// no slot empty, they still join.
        /// </summary>
        void AddToParty(ulong character);

        /// <summary>Takes a character out of the party, their slot left empty.</summary>
        void RemoveFromParty(ulong character);

        /// <summary>Fills the party's slots in order with <paramref name="characters" />, each joining, and empties the rest.</summary>
        void SetParty(ulong[] characters);

        /// <summary>Sets a party by number, as the one being played is set.</summary>
        void SetParty(int party, ulong[] characters);

        /// <summary>
        /// Makes another party the one being played, the one played until now waiting as it is. Nothing for the one being
        /// played already, or one with nobody in it.
        /// </summary>
        void PlayParty(int party);

        /// <summary>
        /// Ends a split: the party being played is party 0, everyone else is out of any party, and the player may no longer
        /// switch.
        /// </summary>
        void RejoinParties();

        /// <summary>
        /// Puts a roster record in a slot of a party by number, -1 emptying it, as party select writes the parties it leaves. It
        /// takes nobody out of another: whatever calls it writes every slot they could be in.
        /// </summary>
        void SetRecordInSlot(int party, int slot, int record);

        /// <summary>
        /// A character joins, or leaves and so leaves the party too, their record kept either way. One no record names
        /// takes the first record no one wears.
        /// </summary>
        void SetJoined(ulong character, bool joined);

        /// <summary>
        /// Keeps the player from taking a character out of the party they are in, or putting them in one, or no longer; one
        /// no record names changes nothing. Scripts still move them.
        /// </summary>
        void SetLocked(ulong character, bool locked);

        /// <summary>Names who leads whichever party they are in, or nobody, zero, for whoever is first to lead.</summary>
        void SetLeader(ulong character);
    }

    /// <summary>
    /// Kept in <see cref="CoreVariables.ROSTER" />, <see cref="CoreVariables.PARTY" /> and, for those waiting,
    /// <see cref="CoreVariables.PARTIES" />, so a save holds every party and a new game starts from the map's defaults.
    /// </summary>
    internal sealed class PartyStore : IPartyStore
    {
        private const int NO_PARTY = -1;

        private readonly IMemoryService m_MemoryService;
        private readonly int            m_PartyOffset;
        private readonly int            m_PartySize;
        private readonly int            m_RosterOffset;
        private readonly int            m_RosterSize;
        private readonly int            m_RecordSize;
        private readonly int            m_CharacterOffset;
        private readonly int            m_JoinedOffset;
        private readonly int            m_LockedOffset;
        private readonly int            m_PartiesOffset;
        private readonly int            m_PartyCount;
        private readonly int            m_PartyRecordSize;
        private readonly ushort         m_ActivePartyOffset;
        private readonly ushort         m_SwitchEnabledOffset;
        private readonly ushort         m_LeaderOffset;

        public PartyStore(IMemoryService memoryService, IVariableMap variableMap)
        {
            variableMap.TryGetVariable(CoreVariables.PARTY,                out VariableDefinition party);
            variableMap.TryGetVariable(CoreVariables.ROSTER,               out VariableDefinition roster);
            variableMap.TryGetVariable(CoreVariables.PARTIES,              out VariableDefinition parties);
            variableMap.TryGetVariable(CoreVariables.ACTIVE_PARTY,         out VariableDefinition activeParty);
            variableMap.TryGetVariable(CoreVariables.PARTY_SWITCH_ENABLED, out VariableDefinition switchEnabled);
            variableMap.TryGetVariable(CoreVariables.LEADER,               out VariableDefinition leader);

            m_MemoryService   = memoryService;
            m_PartyOffset     = party.Offset;
            m_PartySize       = party.Count;
            m_RosterOffset    = roster.Offset;
            m_RosterSize      = roster.Count;
            m_RecordSize      = roster.ElementSize;
            m_CharacterOffset = roster.GetFieldOffset(CoreVariables.ROSTER_CHARACTER);
            m_JoinedOffset    = roster.GetFieldOffset(CoreVariables.ROSTER_JOINED);
            m_LockedOffset    = roster.GetFieldOffset(CoreVariables.ROSTER_LOCKED);

            m_PartiesOffset       = parties.Offset + parties.GetFieldOffset(CoreVariables.PARTY_MEMBERS);
            m_PartyCount          = parties.Count;
            m_PartyRecordSize     = parties.ElementSize;
            m_ActivePartyOffset   = (ushort)activeParty.Offset;
            m_SwitchEnabledOffset = (ushort)switchEnabled.Offset;
            m_LeaderOffset        = (ushort)leader.Offset;
        }

        int IPartyStore.PartySize => m_PartySize;

        int IPartyStore.RosterSize => m_RosterSize;

        int IPartyStore.PartyCount => m_PartyCount;

        int IPartyStore.ActiveParty => ActiveParty();

        bool IPartyStore.IsSwitchEnabled => m_MemoryService.ReadBool(MemoryBank.Persistent, m_SwitchEnabledOffset);

        int IPartyStore.GetRecordInSlot(int slot) => RecordInSlot(slot);

        int IPartyStore.GetRecordInSlot(int party, int slot) => RecordInSlot(party, slot);

        int IPartyStore.GetRecordInLine(int party, int place)
        {
            int leading = LeadingSlot(party);
            int slot    = place == 0 ? leading : place <= leading ? place - 1 : place;

            return RecordInSlot(party, slot);
        }

        int IPartyStore.GetPartyOf(int record)
        {
            for (int party = 0; party < m_PartyCount; party++)
            {
                if (SlotOf(party, record) >= 0)
                {
                    return party;
                }
            }

            return -1;
        }

        ulong IPartyStore.GetCharacter(int record) => CharacterOf(record);

        bool IPartyStore.HasJoined(int record) => m_MemoryService.ReadBool(MemoryBank.Persistent, (ushort)(RecordAt(record) + m_JoinedOffset));

        bool IPartyStore.IsLocked(int record) => m_MemoryService.ReadBool(MemoryBank.Persistent, (ushort)(RecordAt(record) + m_LockedOffset));

        int IPartyStore.FindRecord(ulong character) => FindRecord(character);

        int IPartyStore.FindSlot(ulong character)
        {
            int record = FindRecord(character);

            return record < 0 ? -1 : SlotOf(record);
        }

        void IPartyStore.AddToParty(ulong character)
        {
            int record = Join(character);

            if (record < 0 || SlotOf(record) >= 0)
            {
                return;
            }

            int empty = SlotOf(-1);

            if (empty >= 0)
            {
                LeaveOtherParties(record, ActiveParty());
                WriteSlot(empty, record);
            }
        }

        void IPartyStore.RemoveFromParty(ulong character)
        {
            int record = FindRecord(character);

            LeaveParty(record);
        }

        void IPartyStore.SetParty(ulong[] characters) => SetParty(ActiveParty(), characters);

        void IPartyStore.SetParty(int party, ulong[] characters) => SetParty(party, characters);

        void IPartyStore.PlayParty(int party)
        {
            int active = ActiveParty();

            if (party == active || RecordInSlot(party, 0) < 0)
            {
                return;
            }

            CopySlots(PartyAt(active), m_PartyOffset);
            LeadWaitingParty(active);
            CopySlots(m_PartyOffset, PartyAt(party));

            m_MemoryService.WriteByte(MemoryBank.Persistent, m_ActivePartyOffset, (byte)party);
        }

        void IPartyStore.RejoinParties()
        {
            for (int party = 0; party < m_PartyCount; party++)
            {
                for (int slot = 0; slot < m_PartySize; slot++)
                {
                    WriteRecord(PartyAt(party) + slot, -1);
                }
            }

            m_MemoryService.WriteByte(MemoryBank.Persistent, m_ActivePartyOffset, 0);
            m_MemoryService.WriteBool(MemoryBank.Persistent, m_SwitchEnabledOffset, false);
        }

        void IPartyStore.SetRecordInSlot(int party, int slot, int record) => WriteRecord(SlotsOf(party) + slot, record);

        void IPartyStore.SetJoined(ulong character, bool joined)
        {
            if (joined)
            {
                Join(character);
                return;
            }

            int record = FindRecord(character);

            if (record < 0)
            {
                return;
            }

            m_MemoryService.WriteBool(MemoryBank.Persistent, (ushort)(RecordAt(record) + m_JoinedOffset), false);

            LeaveOtherParties(record, NO_PARTY);
        }

        void IPartyStore.SetLocked(ulong character, bool locked)
        {
            int record = FindRecord(character);

            if (record >= 0)
            {
                m_MemoryService.WriteBool(MemoryBank.Persistent, (ushort)(RecordAt(record) + m_LockedOffset), locked);
            }
        }

        void IPartyStore.SetLeader(ulong character) => m_MemoryService.WriteUlong(MemoryBank.Persistent, m_LeaderOffset, character);

        private int LeadingSlot(int party)
        {
            ulong named  = m_MemoryService.ReadUlong(MemoryBank.Persistent, m_LeaderOffset);
            int   record = FindRecord(named);

            return record < 0 ? 0 : math.max(SlotOf(party, record), 0);
        }

        // The record a character joins with, taking the first no one wears when none names them; -1 when none is free.
        private int Join(ulong character)
        {
            int record = FindRecord(character);

            for (int free = 0; free < m_RosterSize && record < 0; free++)
            {
                if (CharacterOf(free) == 0)
                {
                    record = free;

                    m_MemoryService.WriteUlong(MemoryBank.Persistent, (ushort)(RecordAt(record) + m_CharacterOffset), character);
                }
            }

            if (record < 0)
            {
#if UNITY_EDITOR
                UnityEngine.Debug.LogWarning($"{CoreVariables.ROSTER} has no record for character {character:X16} to join with, as every record is worn: give the roster more records");
#endif
                return -1;
            }

            m_MemoryService.WriteBool(MemoryBank.Persistent, (ushort)(RecordAt(record) + m_JoinedOffset), true);

            return record;
        }

        private void LeaveParty(int record)
        {
            for (int slot = 0; slot < m_PartySize && record >= 0; slot++)
            {
                if (RecordInSlot(slot) == record)
                {
                    WriteSlot(slot, -1);
                }
            }
        }

        private void SetParty(int party, ulong[] characters)
        {
            int slots = SlotsOf(party);

            for (int slot = 0; slot < m_PartySize; slot++)
            {
                int record = slot < characters.Length ? Join(characters[slot]) : -1;

                LeaveOtherParties(record, party);
                WriteRecord(slots + slot, record);
            }

            if (party != ActiveParty())
            {
                LeadWaitingParty(party);
            }
        }

        private void LeaveOtherParties(int record, int kept)
        {
            int active = ActiveParty();

            for (int party = 0; party < m_PartyCount && record >= 0; party++)
            {
                if (party == kept)
                {
                    continue;
                }

                if (party == active)
                {
                    LeaveParty(record);
                }
                else
                {
                    LeaveWaitingParty(party, record);
                }
            }
        }

        private void LeaveWaitingParty(int party, int record)
        {
            int slot = SlotOf(party, record);

            if (slot >= 0)
            {
                WriteRecord(PartyAt(party) + slot, -1);
                LeadWaitingParty(party);
            }
        }

        // The next member goes first in a waiting party whose first slot is emptied, as nobody sees it empty there.
        private void LeadWaitingParty(int party)
        {
            int slots = PartyAt(party);

            for (int slot = 1; slot < m_PartySize && RecordAtSlot(slots) < 0; slot++)
            {
                WriteRecord(slots,        RecordAtSlot(slots + slot));
                WriteRecord(slots + slot, -1);
            }
        }

        private void CopySlots(int to, int from)
        {
            for (int slot = 0; slot < m_PartySize; slot++)
            {
                WriteRecord(to + slot, RecordAtSlot(from + slot));
            }
        }

        // The first slot holding the record, -1 matching an empty slot.
        private int SlotOf(int record) => SlotOf(ActiveParty(), record);

        private int SlotOf(int party, int record)
        {
            for (int slot = 0; slot < m_PartySize; slot++)
            {
                if (RecordInSlot(party, slot) == record)
                {
                    return slot;
                }
            }

            return -1;
        }

        private int ActiveParty() => m_MemoryService.ReadByte(MemoryBank.Persistent, m_ActivePartyOffset);

        // Where a waiting party's slots are, and so where the one being played is put away.
        private int PartyAt(int party) => m_PartiesOffset + party * m_PartyRecordSize;

        private int SlotsOf(int party) => party == ActiveParty() ? m_PartyOffset : PartyAt(party);

        private void WriteSlot(int slot, int record) => WriteRecord(m_PartyOffset + slot, record);

        private int RecordInSlot(int slot) => RecordAtSlot(m_PartyOffset + slot);

        private int RecordInSlot(int party, int slot) => RecordAtSlot(SlotsOf(party) + slot);

        private void WriteRecord(int offset, int record)
        {
            m_MemoryService.WriteByte(MemoryBank.Persistent, (ushort)offset, record < 0 ? CoreVariables.EMPTY_PARTY_SLOT : (byte)record);
        }

        private int RecordAtSlot(int offset)
        {
            byte record = m_MemoryService.ReadByte(MemoryBank.Persistent, (ushort)offset);

            return record == CoreVariables.EMPTY_PARTY_SLOT ? -1 : record;
        }

        private ulong CharacterOf(int record) => m_MemoryService.ReadUlong(MemoryBank.Persistent, (ushort)(RecordAt(record) + m_CharacterOffset));

        private int RecordAt(int record) => m_RosterOffset + record * m_RecordSize;

        // Zero names no character, so a record no one wears is never found.
        private int FindRecord(ulong character)
        {
            for (int record = 0; record < m_RosterSize && character != 0; record++)
            {
                if (CharacterOf(record) == character)
                {
                    return record;
                }
            }

            return -1;
        }
    }
}
