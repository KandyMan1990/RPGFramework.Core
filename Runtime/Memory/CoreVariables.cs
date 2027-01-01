using System.Collections.Generic;
using RPGFramework.Core.SharedTypes;
using Unity.Scripting.LifecycleManagement;

namespace RPGFramework.Core.Memory
{
    /// <summary>
    /// The variables Core itself requires of every game's map.
    /// </summary>
    [NoAutoStaticsCleanup]
    public sealed class CoreVariables
#if UNITY_EDITOR
        : IRequiredVariables
#endif
    {
        /// <summary>
        /// The module the playthrough is in. Its default is where a new game begins; a module that is a place
        /// the player can be — not a menu, not a battle — writes itself here on entering, so a save resumes in
        /// it.
        /// </summary>
        public const string CURRENT_MODULE = "CurrentModule";

        /// <summary>
        /// Whether the playthrough came from a save file rather than a new game. Set when a save is loaded; the
        /// module the save resumes in uses it to put the player back where the save was made, then clears it, so
        /// nothing after that first arrival mistakes itself for a load.
        /// </summary>
        public const string LOADED_FROM_SAVE = "LoadedFromSave";

        /// <summary>
        /// Whether the player can save from the party menu right now. Its default is the game's policy: false to save
        /// only where a script allows it, such as at a save point, true to save anywhere a script has not forbidden.
        /// A module resets it to that default on entering a place.
        /// </summary>
        public const string SAVE_ENABLED = "SaveEnabled";

        /// <summary>
        /// Whether the party menu offers party select right now. Its default is the game's policy: false to change the
        /// party only where a script allows it, such as at a save point, true to change it anywhere a script has not
        /// forbidden. A module resets it to that default on entering a place.
        /// </summary>
        public const string PARTY_SELECT_ENABLED = "PartySelectEnabled";

        /// <summary>
        /// How many autosaves the game keeps, the oldest written over once there are that many. Only its default is used:
        /// the game's own number, zero for none.
        /// </summary>
        public const string AUTOSAVE_SLOTS = "AutosaveSlots";

        /// <summary>
        /// Whether party select may be left with a slot empty that a member out of the party could fill: the game's
        /// policy. Only its default is used, so every new game and load takes the current build's.
        /// </summary>
        public const string PARTY_MAY_BE_SHORT = "PartyMayBeShort";

        /// <summary>
        /// How long the playthrough has been played, in whole seconds, counted by the framework in every module.
        /// </summary>
        public const string PLAY_TIME = "PlayTime";

        /// <summary>
        /// The countdown's seconds left, counted down beside the play time whenever it is above zero, shown or not.
        /// </summary>
        public const string COUNTDOWN = "Countdown";

        /// <summary>
        /// Whether the countdown is on screen: the field shows it, the menu's clock shows it in place of the play time,
        /// and at zero it ends the game unless the battle mode lets it run out.
        /// </summary>
        public const string COUNTDOWN_SHOWN = "CountdownShown";

        /// <summary>Where the countdown is shown, across, in every module that shows it, in UI units.</summary>
        public const string COUNTDOWN_X = "CountdownX";

        /// <summary>Where the countdown is shown, down, in every module that shows it, in UI units.</summary>
        public const string COUNTDOWN_Y = "CountdownY";

        /// <summary>
        /// The place the player is in, as the hash of its localisation key, shown in the party menu and in each save's
        /// slot. Written by the module the player is in.
        /// </summary>
        public const string LOCATION_NAME = "LocationName";

        /// <summary>
        /// The track every battle plays, as its music asset's name hash, until a script sets another. Its default is a
        /// new game's; zero plays none.
        /// </summary>
        public const string BATTLE_MUSIC = "BattleMusic";

        /// <summary>
        /// The volume the playthrough's songs play at, 0 to 1, as the scripts last set it, kept across modules,
        /// battles and saves. A module's music plays at it, and a song a battle paused fades back in to it, under the
        /// player's own <see cref="MUSIC_VOLUME" />.
        /// </summary>
        public const string SONG_VOLUME = "SongVolume";

        /// <summary>
        /// The party's money, a whole number. Its default is what a new game starts with; what it is called is the
        /// game's text, so one game's gold is another's dollars.
        /// </summary>
        public const string MONEY = "Money";

        /// <summary>
        /// The most money the party can hold, the game's own limit, zero for none. Only its default is used.
        /// </summary>
        public const string MONEY_MAXIMUM = "MoneyMaximum";

        /// <summary>
        /// Every playable character the game has, a record each from a new game on: who the record is
        /// (<see cref="ROSTER_CHARACTER" />), whether they have joined (<see cref="ROSTER_JOINED" />), whether party select
        /// keeps them where they are (<see cref="ROSTER_LOCKED" />), their HP
        /// (<see cref="ROSTER_HP" />) and its maximum (<see cref="ROSTER_MAX_HP" />), what they wear
        /// (<see cref="ROSTER_EQUIPMENT" />), the statuses they have (<see cref="ROSTER_STATUSES" />), their experience
        /// (<see cref="ROSTER_EXPERIENCE" />) and level (<see cref="ROSTER_LEVEL" />), and the game's own fields beside
        /// them — MP, strength, whatever its menus and battles show. Its count is the game's.
        /// </summary>
        public const string ROSTER = "Roster";

        /// <summary>A <see cref="ROSTER" /> record's character, as its name's hash; zero for a record no one wears.</summary>
        public const string ROSTER_CHARACTER = "Character";

        /// <summary>Whether a <see cref="ROSTER" /> record's character is with the party now, and so may be put in it.</summary>
        public const string ROSTER_JOINED = "Joined";

        /// <summary>
        /// Whether party select keeps a <see cref="ROSTER" /> record's character where they are: in the party, in their
        /// own slot, or out of it. Scripts still move them.
        /// </summary>
        public const string ROSTER_LOCKED = "Locked";

        /// <summary>A <see cref="ROSTER" /> record's HP now; at 0 they are knocked out.</summary>
        public const string ROSTER_HP = "Hp";

        /// <summary>
        /// The most HP a <see cref="ROSTER" /> record's character can have, kept current by the game whether it is saved
        /// as it is or worked out from a level, equipment or anything else.
        /// </summary>
        public const string ROSTER_MAX_HP = "MaxHp";

        /// <summary>
        /// What a <see cref="ROSTER" /> record's character wears, an element per equipment slot in the equipment database's
        /// order: the piece's name hash, zero for nothing. Its count is the game's slots.
        /// </summary>
        public const string ROSTER_EQUIPMENT = "Equipment";

        /// <summary>
        /// The statuses a <see cref="ROSTER" /> record's character has, each slot a status's name hash, zero for none. Its
        /// count is the game's, at least as many as its statuses that outlast a battle.
        /// </summary>
        public const string ROSTER_STATUSES = "Statuses";

        /// <summary>
        /// All the experience a <see cref="ROSTER" /> record's character has been given. A game without levels leaves it at 0.
        /// </summary>
        public const string ROSTER_EXPERIENCE = "Experience";

        /// <summary>
        /// The level a <see cref="ROSTER" /> record's character is at, raised as their experience reaches the next. Kept
        /// rather than worked out, so what a level raised is never raised twice.
        /// </summary>
        public const string ROSTER_LEVEL = "Level";

        /// <summary>
        /// Who is in the party, in order: each element a <see cref="ROSTER" /> record's index, 255 for an empty slot. Its
        /// count is the game's party size.
        /// </summary>
        public const string PARTY = "Party";

        /// <summary>What a <see cref="PARTY" /> slot holds while it is empty, in place of a record's index.</summary>
        public const byte EMPTY_PARTY_SLOT = 255;

        /// <summary>
        /// The parties the game can have at once, a record each by number, counted from 0. Its count is how many, 1 for a
        /// game with one party. The party being played is in <see cref="PARTY" />, and its record here is not read.
        /// </summary>
        public const string PARTIES = "Parties";

        /// <summary>
        /// A <see cref="PARTIES" /> record's members, in order, as <see cref="PARTY" /> holds them. Its count is the
        /// game's party size, the same as <see cref="PARTY" />'s.
        /// </summary>
        public const string PARTY_MEMBERS = "Members";

        /// <summary>The number of the party being played.</summary>
        public const string ACTIVE_PARTY = "ActiveParty";

        /// <summary>
        /// Who leads, as their name's hash, whatever place they are in, in whichever party has them. Zero for nobody: whoever
        /// is first then leads, as in a party without the one named.
        /// </summary>
        public const string LEADER = "Leader";

        /// <summary>
        /// Whether the player may switch to another party with a button, in a game that maps one. A script allows it as the
        /// party splits, and joining the parties again ends it.
        /// </summary>
        public const string PARTY_SWITCH_ENABLED = "PartySwitchEnabled";

        /// <summary>
        /// The names the player chose, a record each: whose (<see cref="CHOSEN_NAME_CHARACTER" />) and the name
        /// (<see cref="CHOSEN_NAME" />). By character rather than on the <see cref="ROSTER" />, so a record another
        /// character wears never shows the wrong name, and a pet or a summon no record holds can be named. A character
        /// with none goes by their own key. Its count is the game's.
        /// </summary>
        public const string CHOSEN_NAMES = "ChosenNames";

        /// <summary>Whose name a <see cref="CHOSEN_NAMES" /> record holds, as their name's hash; zero for a free record.</summary>
        public const string CHOSEN_NAME_CHARACTER = "Character";

        /// <summary>
        /// A <see cref="CHOSEN_NAMES" /> record's name, as UTF-8 text, zero after it. Its count, the most bytes a name can
        /// take, is the game's.
        /// </summary>
        public const string CHOSEN_NAME = "Name";

        /// <summary>
        /// The party's items, a slot each in the player's order: the item (<see cref="INVENTORY_ITEM" />), how many
        /// (<see cref="INVENTORY_COUNT" />), and the game's own fields beside them. Its count is the game's.
        /// </summary>
        public const string INVENTORY = "Inventory";

        /// <summary>An <see cref="INVENTORY" /> slot's item, as its name's hash; zero for an empty slot.</summary>
        public const string INVENTORY_ITEM = "Item";

        /// <summary>How many of its item an <see cref="INVENTORY" /> slot holds.</summary>
        public const string INVENTORY_COUNT = "Count";

        /// <summary>
        /// The party's equipment not worn, a slot each as <see cref="INVENTORY" /> holds items, with the same fields: the
        /// piece (<see cref="INVENTORY_ITEM" />), how many (<see cref="INVENTORY_COUNT" />), and the game's own fields
        /// beside them. Its count is the game's.
        /// </summary>
        public const string EQUIPMENT_INVENTORY = "EquipmentInventory";

        /// <summary>
        /// The most of one item an <see cref="INVENTORY" /> slot, or of one piece an <see cref="EQUIPMENT_INVENTORY" />
        /// slot, holds: the game's own limit, zero for none but the count's width. Only its default is used.
        /// </summary>
        public const string ITEM_COUNT_MAXIMUM = "ItemCountMaximum";

        /// <summary>
        /// The language the player chose, as its name's hash; zero until they choose one, which a first launch asks for.
        /// </summary>
        public const string LANGUAGE = "Language";

        /// <summary>
        /// The player's music volume, 0 to 1, under which every song plays at the volume the scripts set,
        /// <see cref="SONG_VOLUME" />.
        /// </summary>
        public const string MUSIC_VOLUME = "MusicVolume";

        /// <summary>The player's sound effects' volume, 0 to 1.</summary>
        public const string SFX_VOLUME = "SfxVolume";

        /// <summary>How fast battle messages appear, 0 the slowest to 1 the fastest, as the player set it.</summary>
        public const string BATTLE_MESSAGE_SPEED = "BattleMessageSpeed";

        /// <summary>
        /// How fast the field's dialogue types, as the player set it: 0 at <see cref="MESSAGE_SPEED_SLOWEST" />, 1 at
        /// <see cref="MESSAGE_SPEED_FASTEST" />, and in a straight line between them.
        /// </summary>
        public const string FIELD_MESSAGE_SPEED = "FieldMessageSpeed";

        /// <summary>
        /// The most frames a second the player has the game drawn at: 0 follows the display, vsync, and 65,535 is no limit.
        /// Read only where the game has a window; elsewhere its quality level decides.
        /// </summary>
        public const string FRAME_RATE = "FrameRate";

        /// <summary>
        /// The characters a second dialogue types at with the player's message speed at 0, the slowest of the game's
        /// range. Only its default is used, so every new game and load takes the current build's.
        /// </summary>
        public const string MESSAGE_SPEED_SLOWEST = "MessageSpeedSlowest";

        /// <summary>
        /// The characters a second dialogue types at with the player's message speed at 1, the fastest of the game's
        /// range. Only its default is used, so every new game and load takes the current build's.
        /// </summary>
        public const string MESSAGE_SPEED_FASTEST = "MessageSpeedFastest";

        /// <summary>
        /// Whether a press finishes a message's typing early, up to its next wait, where nothing has said otherwise: the
        /// game's policy. Only its default is used, so every new game and load takes the current build's.
        /// </summary>
        public const string PRESS_FINISHES_TYPING = "PressFinishesTyping";

        /// <summary>
        /// The seconds a dialogue window takes to open, and to close, zero for at once: the game's own. Only its default
        /// is used, so every new game and load takes the current build's.
        /// </summary>
        public const string MESSAGE_WINDOW_SECONDS = "MessageWindowSeconds";

        /// <summary>
        /// The seconds a paused module's word stays lit, and then out, as it blinks: the game's own. Only its default is
        /// used, so every new game and load takes the current build's.
        /// </summary>
        public const string PAUSE_BLINK_SECONDS = "PauseBlinkSeconds";

        /// <summary>
        /// The seconds a line over the screen stays, one that waits for no one: the game's own. Only its default is used, so
        /// every new game and load takes the current build's.
        /// </summary>
        public const string NOTICE_SECONDS = "NoticeSeconds";

        /// <summary>
        /// The player's own bindings, as the Input System's overrides: each record a binding's id and the control it is
        /// bound to instead, an empty id an unused record. Written by <c>IInputRebindingService</c>.
        /// </summary>
        public const string INPUT_BINDINGS = "InputBindings";

        /// <summary>An <see cref="INPUT_BINDINGS" /> record's binding id, the Input System's 16-byte GUID.</summary>
        public const string INPUT_BINDING = "Binding";

        /// <summary>An <see cref="INPUT_BINDINGS" /> record's control path, as UTF-8 text, zero after it.</summary>
        public const string INPUT_BINDING_PATH = "Path";

        internal const int INPUT_BINDING_BYTES      = 16;
        internal const int INPUT_BINDING_PATH_BYTES = 64;

#if UNITY_EDITOR
        private const int INPUT_BINDING_COUNT = 32;
        private const int ROSTER_COUNT        = 8;
        private const int INVENTORY_SLOTS     = 100;
        private const int ITEMS_IN_A_SLOT     = 100;
        private const int AUTOSAVES           = 3;
        private const int EQUIPMENT_SLOTS     = 3;
        private const int STATUS_SLOTS        = 8;
        private const int CHOSEN_NAME_COUNT   = 8;

        // Nine letters of three bytes each, a kana's size and nearly every Chinese character's.
        private const int CHOSEN_NAME_BYTES = 27;

        /// <summary>The party's size in a new map, which a game's map sets for itself; a package's record a slot is made at it.</summary>
        public const int PARTY_COUNT = 3;

        private static readonly RequiredVariable[] m_Variables =
        {
            new RequiredVariable(CURRENT_MODULE,        MemoryBank.Persistent, VariableWidth.Byte,  "The module the playthrough is in. Its default is the module a new game begins in"),
            new RequiredVariable(LOADED_FROM_SAVE,      MemoryBank.Session,    VariableWidth.Bool,  "Set when a save is loaded, and cleared once the player is back where it was made. Its default is not used"),
            new RequiredVariable(SAVE_ENABLED,          MemoryBank.Session,    VariableWidth.Bool,  "Whether the player can save from the party menu. Its default is the game's policy: false to save only where a script allows it, true to save anywhere"),
            new RequiredVariable(PARTY_SELECT_ENABLED,  MemoryBank.Session,    VariableWidth.Bool,  "Whether the party menu offers party select. Its default is the game's policy: false to change the party only where a script allows it, true to change it anywhere"),
            new RequiredVariable(AUTOSAVE_SLOTS,        MemoryBank.Session,    VariableWidth.Byte,  "How many autosaves the game keeps, the oldest written over once there are that many. Only its default is used: the game's own number, zero for none", AUTOSAVES),
            new RequiredVariable(PARTY_MAY_BE_SHORT,    MemoryBank.Session,    VariableWidth.Bool,  "Whether party select may be left with a slot empty that a member out of the party could fill. Only its default is used: the game's policy, false to fill the party as far as its members allow"),
            new RequiredVariable(PLAY_TIME,             MemoryBank.Persistent, VariableWidth.UInt,  "How long the playthrough has been played, in whole seconds. Counted by the framework"),
            new RequiredVariable(COUNTDOWN,             MemoryBank.Persistent, VariableWidth.UInt,  "The countdown's seconds left, counted down whenever it is above zero. Set by scripts; its default is a new game's"),
            new RequiredVariable(COUNTDOWN_SHOWN,       MemoryBank.Persistent, VariableWidth.Bool,  "Whether the countdown is on screen. Set by scripts; its default is a new game's"),
            new RequiredVariable(COUNTDOWN_X,           MemoryBank.Persistent, VariableWidth.Int,   "Where the countdown is shown, across, as a script last put it. Its default is not used"),
            new RequiredVariable(COUNTDOWN_Y,           MemoryBank.Persistent, VariableWidth.Int,   "Where the countdown is shown, down, as a script last put it. Its default is not used"),
            new RequiredVariable(LOCATION_NAME,         MemoryBank.Persistent, VariableWidth.ULong, "The place the player is in, as the hash of its localisation key. Written by the module the player is in"),
            new RequiredVariable(BATTLE_MUSIC,          MemoryBank.Persistent, VariableWidth.ULong, "The track every battle plays, as its music asset's name hash, until a script sets another. Its default is a new game's; zero plays none"),
            new RequiredVariable(SONG_VOLUME,           MemoryBank.Persistent, VariableWidth.Float, "The volume the songs play at, 0 to 1, as the scripts last set it, under the player's music volume. Its default is a new game's", VariableDefaults.FromFloat(1f)),
            new RequiredVariable(MONEY,                 MemoryBank.Persistent, VariableWidth.UInt,  "The party's money. Its default is what a new game starts with"),
            new RequiredVariable(MONEY_MAXIMUM,         MemoryBank.Session,    VariableWidth.UInt,  "The most money the party can hold. Only its default is used: the game's own limit, zero for none"),
            new RequiredVariable(PARTY,                 MemoryBank.Persistent, VariableWidth.Byte,  PARTY_COUNT, "Who is in the party, in order: each a Roster record's index, 255 for an empty slot. The first leads unless Leader names somebody in it. Its count is the game's party size, and its defaults a new game's party", EMPTY_PARTY_SLOT),
            new RequiredVariable(PARTIES, MemoryBank.Persistent, new[]
                                                                 {
                                                                     new VariableRecordField(PARTY_MEMBERS, VariableWidth.Byte, PARTY_COUNT, EMPTY_PARTY_SLOT)
                                                                 },
                                 new[] { PARTY_MEMBERS },
                                 1,
                                 true,
                                 "The parties the game can have at once, a record each by number from 0, each holding who is in it as Party does. Its count is how many, 1 for a game with one party, and its members' count is Party's. The party being played is in Party, and its record here is not read"),
            new RequiredVariable(ACTIVE_PARTY,          MemoryBank.Persistent, VariableWidth.Byte,  "The number of the party being played, 0 for a game with one. Set by scripts and the player switching; leave its default at 0"),
            new RequiredVariable(LEADER,                MemoryBank.Persistent, VariableWidth.ULong, "Who leads, as their name's hash: the one the player walks as in the field, whatever place in the party they are in. None, and whoever is first leads, as they do in a party without the one named. Set by scripts; its default is a new game's"),
            new RequiredVariable(PARTY_SWITCH_ENABLED,  MemoryBank.Persistent, VariableWidth.Bool,  "Whether the player may switch to another party with the button a game maps for it. Set by scripts as the party splits, and cleared as the parties join again"),
            new RequiredVariable(ROSTER, MemoryBank.Persistent, new[]
                                                                {
                                                                    new VariableRecordField(ROSTER_CHARACTER,  VariableWidth.ULong,  1,               0),
                                                                    new VariableRecordField(ROSTER_JOINED,     VariableWidth.Bool,   1,               0),
                                                                    new VariableRecordField(ROSTER_LOCKED,     VariableWidth.Bool,   1,               0),
                                                                    new VariableRecordField(ROSTER_HP,         VariableWidth.UInt,   1,               0),
                                                                    new VariableRecordField(ROSTER_MAX_HP,     VariableWidth.UInt,   1,               0),
                                                                    new VariableRecordField(ROSTER_EQUIPMENT,  VariableWidth.ULong,  EQUIPMENT_SLOTS, 0),
                                                                    new VariableRecordField(ROSTER_STATUSES,   VariableWidth.ULong,  STATUS_SLOTS,    0),
                                                                    new VariableRecordField(ROSTER_EXPERIENCE, VariableWidth.UInt,   1,               0),
                                                                    new VariableRecordField(ROSTER_LEVEL,      VariableWidth.UShort, 1,               1)
                                                                },
                                 new[] { ROSTER_EQUIPMENT, ROSTER_STATUSES },
                                 ROSTER_COUNT,
                                 true,
                                 "Every playable character, a record each: who it is, whether they have joined, whether party select keeps them where they are, their HP, 0 when knocked out, and its maximum, which the game keeps current, what they wear, a piece's name hash per equipment slot, the statuses they have, a status's name hash each, their experience and level, and the game's own fields beside them. Its count, its equipment's and its statuses' are the game's, and its defaults a new game's"),
            new RequiredVariable(CHOSEN_NAMES, MemoryBank.Persistent, new[]
                                                                      {
                                                                          new VariableRecordField(CHOSEN_NAME_CHARACTER, VariableWidth.ULong, 1,                 0),
                                                                          new VariableRecordField(CHOSEN_NAME,           VariableWidth.Byte,  CHOSEN_NAME_BYTES, 0)
                                                                      },
                                 new[] { CHOSEN_NAME },
                                 CHOSEN_NAME_COUNT,
                                 true,
                                 "The names the player chose, a record each: whose, as their name's hash, zero for a free record, and the name, as UTF-8 text. Its count is how many the game lets the player name, and its name's count the most bytes one can take. Its defaults are not used"),
            new RequiredVariable(INVENTORY, MemoryBank.Persistent, new[]
                                                                   {
                                                                       new VariableRecordField(INVENTORY_ITEM,  VariableWidth.ULong,  1, 0),
                                                                       new VariableRecordField(INVENTORY_COUNT, VariableWidth.UShort, 1, 0)
                                                                   },
                                 INVENTORY_SLOTS,
                                 true,
                                 "The party's items, a slot each in the player's order: the item, as its name's hash, zero for an empty slot, and how many. Its count is the game's, and its defaults a new game's items"),
            new RequiredVariable(EQUIPMENT_INVENTORY, MemoryBank.Persistent, new[]
                                                                             {
                                                                                 new VariableRecordField(INVENTORY_ITEM,  VariableWidth.ULong,  1, 0),
                                                                                 new VariableRecordField(INVENTORY_COUNT, VariableWidth.UShort, 1, 0)
                                                                             },
                                 INVENTORY_SLOTS,
                                 true,
                                 "The party's equipment not worn, a slot each: the piece, as its name's hash, zero for an empty slot, and how many. Its count is the game's, and its defaults a new game's equipment"),
            new RequiredVariable(ITEM_COUNT_MAXIMUM,    MemoryBank.Session,    VariableWidth.UShort, "The most of one item, or one piece of equipment, an inventory slot holds. Only its default is used: the game's own limit, zero for none", ITEMS_IN_A_SLOT),
            new RequiredVariable(MESSAGE_SPEED_SLOWEST, MemoryBank.Session,    VariableWidth.Float, "The characters a second dialogue types at with the player's message speed at its slowest. Only its default is used: the game's own, above zero",                 VariableDefaults.FromFloat(22.5f)),
            new RequiredVariable(MESSAGE_SPEED_FASTEST, MemoryBank.Session,    VariableWidth.Float, "The characters a second dialogue types at with the player's message speed at its fastest. Only its default is used: the game's own, no slower than the slowest", VariableDefaults.FromFloat(52.5f)),
            new RequiredVariable(PRESS_FINISHES_TYPING, MemoryBank.Session,    VariableWidth.Bool,  "Whether a press finishes a message's typing early, up to its next wait, where a script has not said otherwise. Only its default is used: the game's policy, false to leave the typing to its speed"),
            new RequiredVariable(MESSAGE_WINDOW_SECONDS, MemoryBank.Session,   VariableWidth.Float, "The seconds a dialogue window takes to open, and to close. Only its default is used: the game's own, zero for at once",                                          VariableDefaults.FromFloat(0.25f)),
            new RequiredVariable(PAUSE_BLINK_SECONDS,   MemoryBank.Session,    VariableWidth.Float, "The seconds a paused module's word stays lit, and then out, as it blinks. Only its default is used: the game's own, above zero",                                 VariableDefaults.FromFloat(0.3f)),
            new RequiredVariable(NOTICE_SECONDS,        MemoryBank.Session,    VariableWidth.Float, "The seconds a line over the screen stays, one that waits for no one: an item received, a page added. Only its default is used: the game's own, above zero",     VariableDefaults.FromFloat(3f)),
            new RequiredVariable(LANGUAGE,              MemoryBank.Settings,   VariableWidth.ULong, "The language the player chose, as its name's hash. Leave its default at zero, which asks the player on a first launch"),
            new RequiredVariable(MUSIC_VOLUME,          MemoryBank.Settings,   VariableWidth.Float, "The player's music volume, 0 to 1. Its default is a first launch's",                                                        VariableDefaults.FromFloat(1f)),
            new RequiredVariable(SFX_VOLUME,            MemoryBank.Settings,   VariableWidth.Float, "The player's sound effects' volume, 0 to 1. Its default is a first launch's",                                               VariableDefaults.FromFloat(1f)),
            new RequiredVariable(BATTLE_MESSAGE_SPEED,  MemoryBank.Settings,   VariableWidth.Float, "How fast battle messages appear, 0 the slowest to 1 the fastest. Its default is a first launch's",                          VariableDefaults.FromFloat(0.5f)),
            new RequiredVariable(FIELD_MESSAGE_SPEED,   MemoryBank.Settings,   VariableWidth.Float, "How fast the field's dialogue types, 0 the game's slowest message speed to 1 its fastest. Its default is a first launch's", VariableDefaults.FromFloat(0.5f)),
            new RequiredVariable(FRAME_RATE,            MemoryBank.Settings,   VariableWidth.UShort, "The most frames a second the player has the game drawn at, on a computer: 0 to follow the display, vsync, or 65535 for no limit. Its default is a first launch's"),
            new RequiredVariable(INPUT_BINDINGS, MemoryBank.Settings, new[]
                                                                      {
                                                                          new VariableRecordField(INPUT_BINDING,      VariableWidth.Byte, INPUT_BINDING_BYTES,      0),
                                                                          new VariableRecordField(INPUT_BINDING_PATH, VariableWidth.Byte, INPUT_BINDING_PATH_BYTES, 0)
                                                                      },
                                 INPUT_BINDING_COUNT,
                                 false,
                                 "The player's own bindings, set on the Controls page: a binding's id and the control it is bound to instead. Its defaults are none")
        };

        IReadOnlyList<RequiredVariable> IRequiredVariables.Variables => m_Variables;
#endif
    }
}
