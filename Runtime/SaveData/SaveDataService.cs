using System;
using System.Collections.Generic;
using System.Globalization;
using RPGFramework.Core.Data;
using RPGFramework.Core.Memory;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Store;

namespace RPGFramework.Core.SaveData
{
    /// <summary>
    /// The playthrough's saves: beginning one from a file or a new game, writing it, and listing, previewing and
    /// deleting the save files in the player's data folder. A save is the persistent memory bank.
    /// </summary>
    public interface ISaveDataService
    {
        /// <summary>
        /// Begin a new game: every variable at its default. Nothing is written, and there is no current save, until the
        /// player saves.
        /// </summary>
        void BeginNewGame();

        /// <summary>
        /// Begin a playthrough from a save file, one whose <see cref="SavePreview.CanLoad" /> is true.
        /// </summary>
        void BeginSave(string filename);

        /// <summary>
        /// The file the playthrough was begun from or last saved to; null for a new game not yet saved. It no longer exists
        /// if the save was deleted while it played.
        /// </summary>
        string GetCurrentSaveFileName();

        /// <summary>
        /// Write the playthrough to a save file, which becomes the current one. False when it cannot be written, as on a full
        /// disk or over a file another program holds: that is logged, and the file and the current one are as they were.
        /// </summary>
        bool TryCommitSave(string filename);

        /// <summary>
        /// Write the playthrough to an autosave: a save file of the game's own, apart from the player's slots. The first
        /// not written yet is taken, then the oldest of the <see cref="CoreVariables.AUTOSAVE_SLOTS" /> the game keeps; a
        /// game keeping none writes nothing. The current file stays the player's. A write that fails, as on a full disk,
        /// is logged, the older autosave left as it was.<br /><br />
        /// Not while a tutorial plays, from a menu's command or an item's effect say: the save it is played on would be
        /// written in place of the player's (<see cref="IPlaythroughAsideService" />).
        /// </summary>
        void WriteAutosave();

        /// <summary>Deletes the save file. False when it cannot be deleted, which is logged.</summary>
        bool TryDeleteSave(string filename);

        /// <summary>
        /// The names of the save files in the player's data folder, autosaves among them, in no particular order.
        /// </summary>
        string[] GetListOfSaveFiles();

        /// <summary>The lowest-numbered save file name no file has yet; false when every slot is taken.</summary>
        bool TryGetUnusedSaveFileName(out string filename);

        /// <summary>
        /// What a save slot shows of the file — when it was written, the values read from it, and whether it can be
        /// loaded — without beginning it. One that cannot be read, as another program holds it say, is shown as damaged.
        /// </summary>
        SavePreview ReadPreview(string filename);

        /// <summary>
        /// The playthrough in progress as a save made now would hold it, read as a save's preview is, so what shows a
        /// save's values — the party, a record's field by name — shows the game's own. A copy: read it again after a
        /// change.
        /// </summary>
        SavePreview PreviewPlaythrough();
    }

    /// <summary>
    /// Whether a save can be loaded, and if not, why.
    /// </summary>
    internal enum SaveState
    {
        Loadable,
        FromNewerVersion,
        Damaged
    }

    internal sealed class SaveDataService : ISaveDataService, IPlaythroughAsideService
#if ENABLE_RPG_FRAMEWORK_DEBUG
        , IDebugSaveDataService
#endif
    {
        private const string SAVE_FILE_PREFIX     = "save";
        private const string AUTOSAVE_FILE_PREFIX = "autosave";
        private const string SAVE_FILE_EXTENSION  = ".sav";
        private const int    SAVE_INDEX_DIGITS    = 3;

#if UNITY_EDITOR
        internal static readonly string SAVE_FILE_SEARCH_PATTERN     = SAVE_FILE_PREFIX     + new string('?', SAVE_INDEX_DIGITS) + SAVE_FILE_EXTENSION;
        internal static readonly string AUTOSAVE_FILE_SEARCH_PATTERN = AUTOSAVE_FILE_PREFIX + new string('?', SAVE_INDEX_DIGITS) + SAVE_FILE_EXTENSION;
#endif

        private readonly Dictionary<ulong, SectionBlob> m_Sections;
        private readonly IMemoryBankAccess              m_MemoryBankAccess;
        private readonly IMemoryService                 m_MemoryService;
        private readonly IVariableMap                   m_VariableMap;
        private readonly ISaveStorage                   m_SaveStorage;
        private readonly IPlayTimeStore                 m_PlayTimeStore;
        private readonly BankFileFormat                 m_Format;

        private string m_CurrentFileName;

        // The banks of a playthrough put aside; null while none is.
        private byte[] m_AsidePersistent;
        private byte[] m_AsideSession;

        public SaveDataService(IMemoryBankAccess memoryBankAccess,
                               IMemoryService    memoryService,
                               IVariableMap      variableMap,
                               ISaveStorage      saveStorage,
                               IPlayTimeStore    playTimeStore)
        {
            m_Sections         = new Dictionary<ulong, SectionBlob>();
            m_MemoryBankAccess = memoryBankAccess;
            m_MemoryService    = memoryService;
            m_VariableMap      = variableMap;
            m_SaveStorage      = saveStorage;
            m_PlayTimeStore    = playTimeStore;
            m_Format           = new BankFileFormat(variableMap, MemoryBank.Persistent, memoryBankAccess.GetByteCount(MemoryBank.Persistent),
                                                    FrameworkSaveSections.PERSISTENT_MEMORY, FrameworkSaveSections.PERSISTENT_MEMORY_LAYOUT);
            m_CurrentFileName  = null;
            m_AsidePersistent  = null;
            m_AsideSession     = null;
        }

        void ISaveDataService.BeginNewGame()
        {
            Begin(null, m_Format.DefaultBank(), new Dictionary<ulong, SectionBlob>(), false);
        }

        // Read whole before anything changes, so the playthrough being left is untouched by a save that cannot be loaded.
        void ISaveDataService.BeginSave(string filename)
        {
            Dictionary<ulong, SectionBlob> sections = new Dictionary<ulong, SectionBlob>();

            SaveState state = Read(filename, sections, out byte[] bank);

            if (state != SaveState.Loadable)
            {
                throw new InvalidOperationException($"{nameof(SaveDataService)}::{nameof(ISaveDataService.BeginSave)} {filename} cannot be loaded ({state}). Offer only saves whose {nameof(SavePreview)}.{nameof(SavePreview.CanLoad)} is true");
            }

            Begin(filename, bank, sections, true);
        }

        string ISaveDataService.GetCurrentSaveFileName()
        {
            string filename = m_CurrentFileName;

            return filename;
        }

        bool ISaveDataService.TryCommitSave(string filename)
        {
            if (!TryWrite(filename))
            {
                return false;
            }

            m_CurrentFileName = filename;

            return true;
        }

        // Nobody waits on an autosave, so there is nobody to answer a failed one but the storage's log.
        void ISaveDataService.WriteAutosave()
        {
            string filename = NextAutosaveFileName();

            if (filename != null)
            {
                TryWrite(filename);
            }
        }

        bool ISaveDataService.TryDeleteSave(string filename)
        {
            return m_SaveStorage.TryDelete(filename);
        }

        SavePreview ISaveDataService.ReadPreview(string filename)
        {
            SaveState state = Read(filename, new Dictionary<ulong, SectionBlob>(), out byte[] bank);

            SavePreview preview = new SavePreview(filename, m_SaveStorage.GetLastWriteTime(filename), bank, m_VariableMap, state);

            return preview;
        }

        SavePreview ISaveDataService.PreviewPlaythrough()
        {
            return new SavePreview(m_CurrentFileName, DateTime.Now, m_MemoryBankAccess.Copy(MemoryBank.Persistent), m_VariableMap, SaveState.Loadable);
        }

        string[] ISaveDataService.GetListOfSaveFiles()
        {
            string[] candidates = m_SaveStorage.GetFileNames();
            int      count      = 0;

            for (int i = 0; i < candidates.Length; i++)
            {
                if (IsSaveFile(candidates[i]))
                {
                    count++;
                }
            }

            string[] filenames = new string[count];
            int      next      = 0;

            for (int i = 0; i < candidates.Length; i++)
            {
                if (IsSaveFile(candidates[i]))
                {
                    filenames[next++] = candidates[i];
                }
            }

            return filenames;
        }

        // The save's other sections are not the playthrough's, so are read and dropped. One that cannot be read plays on the
        // map's defaults.
        void IPlaythroughAsideService.PutAside(byte[] save)
        {
            m_Format.Read(save, new Dictionary<ulong, SectionBlob>(), out byte[] bank);

            m_PlayTimeStore.PauseCounting();

            m_AsidePersistent = m_MemoryBankAccess.Copy(MemoryBank.Persistent);
            m_AsideSession    = m_MemoryBankAccess.Copy(MemoryBank.Session);

            Restore(bank, false);
        }

        void IPlaythroughAsideService.PutBack()
        {
            m_MemoryBankAccess.Restore(MemoryBank.Persistent, m_AsidePersistent);
            m_MemoryBankAccess.Restore(MemoryBank.Session, m_AsideSession);

            m_AsidePersistent = null;
            m_AsideSession    = null;

            m_PlayTimeStore.ResumeCounting();
        }

#if ENABLE_RPG_FRAMEWORK_DEBUG
        byte[] IDebugSaveDataService.CaptureSave()
        {
            return m_Format.Write(m_Sections, m_MemoryBankAccess.Copy(MemoryBank.Persistent));
        }

        // Arriving as a new game does, so a module enters by its own way in rather than where a save was made.
        bool IDebugSaveDataService.TryBeginSave(byte[] save)
        {
            Dictionary<ulong, SectionBlob> sections = new Dictionary<ulong, SectionBlob>();

            if (m_Format.Read(save, sections, out byte[] bank) != SaveState.Loadable)
            {
                return false;
            }

            Begin(null, bank, sections, false);

            return true;
        }
#endif

        bool ISaveDataService.TryGetUnusedSaveFileName(out string filename)
        {
            HashSet<byte> usedIndices = GetUsedSaveSlotIndices();

            for (int index = 0; index <= byte.MaxValue; index++)
            {
                if (usedIndices.Contains((byte)index))
                {
                    continue;
                }

                filename = BuildFileName(SAVE_FILE_PREFIX, (byte)index);

                return true;
            }

            filename = null;

            return false;
        }

        // The first with no file yet, else the one written longest ago; null for a game that keeps none.
        private string NextAutosaveFileName()
        {
            m_VariableMap.TryGetVariable(CoreVariables.AUTOSAVE_SLOTS, out VariableDefinition variable);

            byte     slots         = m_MemoryService.ReadByte(MemoryBank.Session, (ushort)variable.Offset);
            string   oldest        = null;
            DateTime oldestWritten = DateTime.MaxValue;

            for (int index = 0; index < slots; index++)
            {
                string filename = BuildFileName(AUTOSAVE_FILE_PREFIX, (byte)index);

                if (!m_SaveStorage.Exists(filename))
                {
                    return filename;
                }

                DateTime written = m_SaveStorage.GetLastWriteTime(filename);

                if (written < oldestWritten)
                {
                    oldest        = filename;
                    oldestWritten = written;
                }
            }

            return oldest;
        }

        private SaveState Read(string filename, Dictionary<ulong, SectionBlob> sections, out byte[] bank)
        {
            if (m_SaveStorage.TryRead(filename, out byte[] file))
            {
                return m_Format.Read(file, sections, out bank);
            }

            bank = m_Format.DefaultBank();

            return SaveState.Damaged;
        }

        private bool TryWrite(string filename)
        {
            byte[] file = m_Format.Write(m_Sections, m_MemoryBankAccess.Copy(MemoryBank.Persistent));

            return m_SaveStorage.TryWrite(filename, file);
        }

        private static string BuildFileName(string prefix, byte index)
        {
            string filename = prefix + index.ToString("D" + SAVE_INDEX_DIGITS, CultureInfo.InvariantCulture) + SAVE_FILE_EXTENSION;

            return filename;
        }

        private HashSet<byte> GetUsedSaveSlotIndices()
        {
            HashSet<byte> usedIndices = new HashSet<byte>();

            string[] files = m_SaveStorage.GetFileNames();

            for (int i = 0; i < files.Length; i++)
            {
                if (TryGetIndex(files[i], SAVE_FILE_PREFIX, out byte index))
                {
                    usedIndices.Add(index);
                }
            }

            return usedIndices;
        }

        internal static bool IsAutosaveFile(string filename) => TryGetIndex(filename, AUTOSAVE_FILE_PREFIX, out byte _);

        private static bool IsSaveFile(string filename) => TryGetIndex(filename, SAVE_FILE_PREFIX, out byte _) || IsAutosaveFile(filename);

        private static bool TryGetIndex(string filename, string prefix, out byte index)
        {
            index = 0;

            if (filename.Length != prefix.Length + SAVE_INDEX_DIGITS + SAVE_FILE_EXTENSION.Length)
            {
                return false;
            }

            if (!filename.StartsWith(prefix, StringComparison.Ordinal))
            {
                return false;
            }

            if (!filename.EndsWith(SAVE_FILE_EXTENSION, StringComparison.Ordinal))
            {
                return false;
            }

            bool parsed = byte.TryParse(filename.AsSpan(prefix.Length, SAVE_INDEX_DIGITS),
                                        NumberStyles.None, CultureInfo.InvariantCulture, out index);

            return parsed;
        }

        private void SetLoadedFromSave(bool loaded)
        {
            m_VariableMap.TryGetVariable(CoreVariables.LOADED_FROM_SAVE, out VariableDefinition variable);

            m_MemoryService.WriteBool(MemoryBank.Session, (ushort)variable.Offset, loaded);
        }

        private void Begin(string filename, byte[] bank, Dictionary<ulong, SectionBlob> sections, bool loadedFromSave)
        {
            m_CurrentFileName = filename;

            m_Sections.Clear();

            foreach (KeyValuePair<ulong, SectionBlob> section in sections)
            {
                m_Sections[section.Key] = section.Value;
            }

            Restore(bank, loadedFromSave);
        }

        // Session state is what survives a module change but not a restart, and beginning from a save is a restart —
        // NPC positions and "have I already heard this line" belong to the playthrough being left, not the one entered.
        private void Restore(byte[] bank, bool loadedFromSave)
        {
            m_MemoryBankAccess.Clear(MemoryBank.Session);
            VariableDefaults.Write(m_MemoryService, m_VariableMap, MemoryBank.Session);
            SetLoadedFromSave(loadedFromSave);

            m_MemoryBankAccess.Restore(MemoryBank.Persistent, bank);
        }
    }
}
