using UnityEngine;

namespace RPGFramework.Core.Display
{
    /// <summary>
    /// How the game is shown: its window and its frame rate where the player's machine lets the game choose them, and its
    /// graphics quality levels everywhere. The machine remembers the window and the level by itself; the frame rate is a
    /// setting, <see cref="Store.ISettingsStore.FrameRate" />, which whoever changes it records.
    /// </summary>
    public interface IDisplayService
    {
        /// <summary>
        /// Called once by Core as the game starts, the settings read: puts right a window the machine remembered that its
        /// display cannot show, and sets the player's frame rate.
        /// </summary>
        void Start(ushort frameRate);

        /// <summary>
        /// Whether the game has a window of its own, whose size, full screen and frame rate it may set: on a desktop, and
        /// not on a console, on a phone or in a browser.
        /// </summary>
        bool HasWindow { get; }

        /// <summary>Whether the game fills the screen, or was last asked to while the change is on its way.</summary>
        bool IsFullScreen { get; }

        /// <summary>The size the game is drawn at, or was last asked for while the change is on its way.</summary>
        Vector2Int Size { get; }

        /// <summary>The sizes the display takes in full screen, the smallest first and its own among them.</summary>
        Vector2Int[] GetFullScreenSizes();

        /// <summary>
        /// Fills the screen, at the size last chosen for it since the game was started, or else the display's own.
        /// </summary>
        void SetFullScreen();

        /// <summary>Fills the screen at <paramref name="size" />, stretched to it where it is not the display's own.</summary>
        void SetFullScreen(Vector2Int size);

        /// <summary>Plays in a window whose picture is <paramref name="size" />, in the middle of its display.</summary>
        void SetWindow(Vector2Int size);

        /// <summary>Whether a window whose picture is <paramref name="size" /> fits its display, title bar and all.</summary>
        bool Fits(Vector2Int size);

        /// <summary>
        /// How many frames a second the display shows, to the nearest whole number; zero where it cannot be told.
        /// </summary>
        ushort DisplayRate { get; }

        /// <summary>
        /// Draws at <paramref name="rate" /> frames a second at most, <see cref="FrameRates.VSYNC" /> to follow the display
        /// or <see cref="FrameRates.UNLIMITED" /> for as many as the machine can. Where the game has no window this does
        /// nothing, its quality level deciding.
        /// </summary>
        void SetFrameRate(ushort rate);

        /// <summary>The quality levels the project gives this platform, by name, in its order.</summary>
        string[] GetLevels();

        /// <summary>The quality level the game is drawn at, by name.</summary>
        string Level { get; }

        /// <summary>
        /// Draws at the quality level named <paramref name="level" />, one of <see cref="GetLevels" />, keeping the player's
        /// frame rate.
        /// </summary>
        void SetLevel(string level);
    }
}
