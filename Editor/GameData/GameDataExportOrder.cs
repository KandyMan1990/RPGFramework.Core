namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The framework's exports' places in Export All, as an <see cref="IGameDataExport" /> gives its
    /// <see cref="IGameDataExport.Order" />. The text comes first and the fields last, as their checks read every other
    /// tab's names. They are a hundred apart, so a game's export can sit between two.
    /// </summary>
    public static class GameDataExportOrder
    {
        /// <summary>The text's files and keys classes.</summary>
        public const int TEXT = 100;

        /// <summary>The status database's file, before the items' and the spells', which can cure one.</summary>
        public const int STATUSES = 150;

        /// <summary>The class database's file.</summary>
        public const int CLASSES = 175;

        /// <summary>The character database's file, after the classes its characters are in.</summary>
        public const int CHARACTERS = 180;

        /// <summary>The item database's file.</summary>
        public const int ITEMS = 200;

        /// <summary>The spell database's file.</summary>
        public const int SPELLS = 300;

        /// <summary>The equipment database's file.</summary>
        public const int EQUIPMENT = 400;

        /// <summary>The shop database's file, its checks reading the items', the spells' and the equipment's.</summary>
        public const int SHOPS = 500;

        /// <summary>The codex database's file.</summary>
        public const int CODEX = 600;

        /// <summary>The tutorials' file, its checks reading every other database's.</summary>
        public const int TUTORIALS = 650;

        /// <summary>The songs' bundles.</summary>
        public const int MUSIC = 700;

        /// <summary>The sound effects' bundles.</summary>
        public const int SOUND_EFFECTS = 800;

        /// <summary>The arenas' file and bundles.</summary>
        public const int ARENAS = 900;

        /// <summary>The fields' file and bundles.</summary>
        public const int FIELDS = 1000;
    }
}
