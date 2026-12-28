namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The framework's tabs in the Game Data window, by the name an <see cref="IGameDataSection" /> gives as its
    /// <see cref="IGameDataSection.Tab" />, and the order each tab's first section takes among that tab's sections.
    /// The orders are a hundred apart, so a package's or a game's section can go before or after another on its tab.
    /// The tabs are listed by name.
    /// </summary>
    public static class GameDataTabs
    {
        /// <summary>The fields: their prefabs, text, scripts and encounters.</summary>
        public const string FIELDS = "Fields";

        /// <summary>The order of the Fields tab's first section.</summary>
        public const int FIELDS_ORDER = 100;

        /// <summary>The variable map.</summary>
        public const string VARIABLES = "Variables";

        /// <summary>The order of the Variables tab's first section.</summary>
        public const int VARIABLES_ORDER = 200;

        /// <summary>The character database.</summary>
        public const string CHARACTERS = "Characters";

        /// <summary>The order of the Characters tab's first section.</summary>
        public const int CHARACTERS_ORDER = 300;

        /// <summary>The item database.</summary>
        public const string ITEMS = "Items";

        /// <summary>The order of the Items tab's first section.</summary>
        public const int ITEMS_ORDER = 400;

        /// <summary>The spell database.</summary>
        public const string SPELLS = "Spells";

        /// <summary>The order of the Spells tab's first section.</summary>
        public const int SPELLS_ORDER = 500;

        /// <summary>The equipment database.</summary>
        public const string EQUIPMENT = "Equipment";

        /// <summary>The order of the Equipment tab's first section.</summary>
        public const int EQUIPMENT_ORDER = 600;

        /// <summary>The enemies a battle can hold.</summary>
        public const string ENEMIES = "Enemies";

        /// <summary>The order of the Enemies tab's first section.</summary>
        public const int ENEMIES_ORDER = 700;

        /// <summary>The groups of enemies a battle is fought against.</summary>
        public const string ENEMY_GROUPS = "Enemy Groups";

        /// <summary>The order of the Enemy Groups tab's first section.</summary>
        public const int ENEMY_GROUPS_ORDER = 800;

        /// <summary>The encounters a field or script starts, and how a field's random ones fall.</summary>
        public const string ENCOUNTERS = "Encounters";

        /// <summary>The order of the Encounters tab's first section.</summary>
        public const int ENCOUNTERS_ORDER = 900;

        /// <summary>The arenas battles are fought in.</summary>
        public const string BATTLE_ARENAS = "Battle Arenas";

        /// <summary>The order of the Battle Arenas tab's first section.</summary>
        public const int BATTLE_ARENAS_ORDER = 1000;

        /// <summary>The songs.</summary>
        public const string MUSIC = "Music";

        /// <summary>The order of the Music tab's first section.</summary>
        public const int MUSIC_ORDER = 1100;

        /// <summary>The sound effects.</summary>
        public const string SOUND_EFFECTS = "Sound Effects";

        /// <summary>The order of the Sound Effects tab's first section.</summary>
        public const int SOUND_EFFECTS_ORDER = 1200;

        /// <summary>The localised text.</summary>
        public const string TEXT = "Text";

        /// <summary>The order of the Text tab's first section.</summary>
        public const int TEXT_ORDER = 1300;

        /// <summary>What is the game's as a whole: the configs bound once.</summary>
        public const string SYSTEM = "System";

        /// <summary>The order of the System tab's first section.</summary>
        public const int SYSTEM_ORDER = 1400;

        /// <summary>The debug room's scenarios, there only under its define.</summary>
        public const string DEBUG_ROOM = "Debug Room";

        /// <summary>The order of the Debug Room tab's first section.</summary>
        public const int DEBUG_ROOM_ORDER = 1500;

        /// <summary>The shops and what each sells.</summary>
        public const string SHOPS = "Shops";

        /// <summary>The order of the Shops tab's first section.</summary>
        public const int SHOPS_ORDER = 1600;

        /// <summary>The codex: its categories and entries, a journal, a quest log, a bestiary.</summary>
        public const string CODEX = "Codex";

        /// <summary>The order of the Codex tab's first section.</summary>
        public const int CODEX_ORDER = 1700;

        /// <summary>The tutorials that play the menus by themselves.</summary>
        public const string TUTORIALS = "Tutorials";

        /// <summary>The order of the Tutorials tab's first section.</summary>
        public const int TUTORIALS_ORDER = 1800;

        /// <summary>The statuses a member can have: poisoned, silenced.</summary>
        public const string STATUSES = "Statuses";

        /// <summary>The order of the Statuses tab's first section.</summary>
        public const int STATUSES_ORDER = 1900;

        /// <summary>The classes characters are in, and what each of their levels takes.</summary>
        public const string CLASSES = "Classes";

        /// <summary>The order of the Classes tab's first section.</summary>
        public const int CLASSES_ORDER = 2000;
    }
}
