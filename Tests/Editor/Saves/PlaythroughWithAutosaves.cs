using RPGFramework.Core.Memory;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// A playthrough the player has saved with 300 gold, in a game keeping <c>slots</c> autosaves, none written yet.
    /// </summary>
    internal sealed class PlaythroughWithAutosaves
    {
        internal const uint SAVED_GOLD = 300;

        private const ushort GOLD_OFFSET = 0;

        private readonly IMemoryService m_Memory;

        internal FakeSaveStorage  Storage { get; }
        internal ISaveDataService Saves   { get; }

        internal PlaythroughWithAutosaves(byte slots)
        {
            TestVariableMap map = new TestVariableMap().Add("Gold", MemoryBank.Persistent, VariableWidth.UInt, GOLD_OFFSET, SAVED_GOLD)
                                                       .Add(CoreVariables.LOADED_FROM_SAVE, MemoryBank.Session, VariableWidth.Bool, 0, 0)
                                                       .Add(CoreVariables.AUTOSAVE_SLOTS, MemoryBank.Session, VariableWidth.Byte, 1, slots);

            Storage = new FakeSaveStorage();
            Saves   = SaveFiles.Service(map, Storage, out m_Memory);

            Saves.BeginSave(SaveFiles.FILE_NAME);
            Saves.CommitSave(SaveFiles.FILE_NAME);
        }

        internal uint Gold => m_Memory.ReadUint(MemoryBank.Persistent, GOLD_OFFSET);

        internal bool LoadedFromSave => m_Memory.ReadBool(MemoryBank.Session, 0);

        internal bool Has(string fileName) => ((ISaveStorage)Storage).Exists(fileName);

        /// <summary>The gold the file holds.</summary>
        internal uint GoldIn(string fileName) => Saves.ReadPreview(fileName).Read<uint>("Gold");

        /// <summary>The game autosaving with the player holding <paramref name="gold" />.</summary>
        internal void AutosaveWith(uint gold)
        {
            m_Memory.WriteUint(MemoryBank.Persistent, GOLD_OFFSET, gold);

            Saves.WriteAutosave();
        }
    }
}
