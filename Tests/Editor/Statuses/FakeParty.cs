using RPGFramework.Core.Store;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A party of the roster records given, -1 an empty slot, for what only asks who is in it.</summary>
    internal sealed class FakeParty : IPartyStore
    {
        private readonly int[] m_Records;

        internal FakeParty(params int[] records)
        {
            m_Records = records;
        }

        int IPartyStore.PartySize => m_Records.Length;

        int IPartyStore.RosterSize => 8;

        int IPartyStore.GetRecordInSlot(int slot) => m_Records[slot];

        ulong IPartyStore.GetCharacter(int record) => (ulong)record + 1;

        bool IPartyStore.HasJoined(int record) => true;

        bool IPartyStore.IsLocked(int record) => false;

        int IPartyStore.FindRecord(ulong character) => (int)character - 1;

        int IPartyStore.FindSlot(ulong character) => System.Array.IndexOf(m_Records, (int)character - 1);

        void IPartyStore.AddToParty(ulong character)
        {
        }

        void IPartyStore.RemoveFromParty(ulong character)
        {
        }

        void IPartyStore.SetParty(ulong[] characters)
        {
        }

        void IPartyStore.SetRecordInSlot(int slot, int record)
        {
            m_Records[slot] = record;
        }

        void IPartyStore.SetJoined(ulong character, bool joined)
        {
        }

        void IPartyStore.SetLocked(ulong character, bool locked)
        {
        }
    }
}
