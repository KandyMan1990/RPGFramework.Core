using System;
using RPGFramework.Core.Memory;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;
using RPGFramework.Core.Tests.Store;

namespace RPGFramework.Core.Tests.Saves
{
    /// <summary>
    /// A playthrough with 750 gold, a line already heard, a setting of 5 and a countdown of 60 seconds, its clocks six
    /// tenths into a second, and a made-up save with 9,000 gold and two hours played for it to be put aside for.
    /// </summary>
    internal sealed class PlaythroughWithClocks
    {
        internal const uint GOLD         = 750;
        internal const uint DEFAULT_GOLD = 300;
        internal const uint MADE_UP_GOLD = 9000;
        internal const uint MADE_UP_TIME = 7200;
        internal const uint COUNTDOWN    = 60;
        internal const byte SETTING      = 5;

        private const ushort GOLD_OFFSET  = 20;
        private const ushort HEARD_OFFSET = 1;
        private const int    BANK_BYTES   = 32;

        private readonly TestVariableMap m_Map;
        private readonly FakeFrameClock  m_Clock;

        internal IMemoryService           Memory    { get; }
        internal FakeSaveStorage          Storage   { get; }
        internal ISaveDataService         Saves     { get; }
        internal IPlaythroughAsideService Aside     { get; }
        internal IPlayTimeStore           PlayTime  { get; }
        internal ICountdownStore          Countdown { get; }

        internal PlaythroughWithClocks()
        {
            UpdateManager.ClearListeners();

            m_Map = Clocks.Map().Add("Gold", MemoryBank.Persistent, VariableWidth.UInt, GOLD_OFFSET, DEFAULT_GOLD)
                          .Add(CoreVariables.LOADED_FROM_SAVE, MemoryBank.Session, VariableWidth.Bool, 0, 0)
                          .Add("Heard", MemoryBank.Session, VariableWidth.Bool, HEARD_OFFSET, 0);
            m_Clock = new FakeFrameClock();

            MemoryService memory = TestMemory.Make(BANK_BYTES);

            Memory    = memory;
            Storage   = new FakeSaveStorage();
            Countdown = new CountdownStore(memory, m_Map);
            PlayTime  = new PlayTimeCounter(memory, m_Map, m_Clock, Countdown);

            SaveDataService service = new SaveDataService(memory, memory, m_Map, Storage, PlayTime);

            Saves = service;
            Aside = service;

            Saves.BeginNewGame();
            Saves.TryCommitSave(SaveFiles.FILE_NAME);

            Gold = GOLD;
            Memory.WriteBool(MemoryBank.Session, HEARD_OFFSET, true);
            Memory.WriteByte(MemoryBank.Settings, 0, SETTING);
            Countdown.SetSeconds(COUNTDOWN);

            PlayTime.StartCounting();
            Pass(0.6f);
        }

        internal uint Gold
        {
            get => Memory.ReadUint(MemoryBank.Persistent, GOLD_OFFSET);
            set => Memory.WriteUint(MemoryBank.Persistent, GOLD_OFFSET, value);
        }

        internal bool Heard => Memory.ReadBool(MemoryBank.Session, HEARD_OFFSET);

        internal byte Setting => Memory.ReadByte(MemoryBank.Settings, 0);

        /// <summary>The made-up save, as a save file holds it.</summary>
        internal byte[] MadeUpSave()
        {
            byte[] bank = new byte[BANK_BYTES];

            BitConverter.GetBytes(MADE_UP_TIME).CopyTo(bank, 0);
            BitConverter.GetBytes(MADE_UP_GOLD).CopyTo(bank, GOLD_OFFSET);

            return SaveFiles.Holding(bank, SaveLayouts.Write(m_Map));
        }

        /// <summary>A frame <paramref name="seconds" /> long.</summary>
        internal void Pass(float seconds)
        {
            m_Clock.Seconds = seconds;

            UpdateManager.UpdateListeners();
        }

        internal void Close()
        {
            PlayTime.StopCounting();

            UpdateManager.ClearListeners();
        }
    }
}
