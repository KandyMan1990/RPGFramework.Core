namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The framework's tabs in the Game Data window, by the name an <see cref="IGameDataSection" /> gives as its
    /// <see cref="IGameDataSection.Tab" />, and the order each tab's first section takes. The orders are a hundred
    /// apart, so a package's or a game's section can sit between two.
    /// </summary>
    public static class GameDataTabs
    {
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
    }
}
