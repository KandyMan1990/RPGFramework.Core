using System;
using UnityEngine;

namespace RPGFramework.Core.Display
{
    /// <summary>The game's window and the display it is on, so that what decides about them can be tested with neither.</summary>
    internal interface IGameWindow
    {
        /// <summary>Whether the platform gives the game a window it may set.</summary>
        bool Exists { get; }

        bool IsFullScreen { get; }

        /// <summary>The size of what is drawn, in pixels.</summary>
        Vector2Int Size { get; }

        Vector2Int DisplaySize { get; }

        /// <summary>The size of what the display leaves a window, beside a menu bar or a task bar.</summary>
        Vector2Int WorkArea { get; }

        /// <summary>The part of what is drawn that is sure to be seen, as shares of it from its top left: all of it on a computer.</summary>
        Rect SafeArea { get; }

        /// <summary>The frames a second the display shows; zero where it cannot be told.</summary>
        double DisplayRate { get; }

        /// <summary>The real time since the game was started.</summary>
        double Seconds { get; }

        /// <summary>The sizes the display lists, in no order, one listed once for each rate it has.</summary>
        Vector2Int[] GetListedSizes();

        void SetFullScreen(Vector2Int size);

        /// <summary>Puts the game in a window, in the middle of its display.</summary>
        void SetWindow(Vector2Int size);
    }

    /// <summary>The player's own, in a build; the editor binds the one below.</summary>
    internal sealed class UnityGameWindow : IGameWindow
    {
#if UNITY_STANDALONE
        bool IGameWindow.Exists => true;
#else
        bool IGameWindow.Exists => false;
#endif

        bool IGameWindow.IsFullScreen => Screen.fullScreen;

        Vector2Int IGameWindow.Size => new Vector2Int(Screen.width, Screen.height);

        Vector2Int IGameWindow.DisplaySize => DisplayFacts.Size;

        Vector2Int IGameWindow.WorkArea => DisplayFacts.WorkArea;

        Rect IGameWindow.SafeArea => DisplayFacts.SafeArea;

        double IGameWindow.DisplayRate => DisplayFacts.Rate;

        double IGameWindow.Seconds => Time.realtimeSinceStartupAsDouble;

        Vector2Int[] IGameWindow.GetListedSizes() => DisplayFacts.GetListedSizes();

        void IGameWindow.SetFullScreen(Vector2Int size)
        {
            Screen.SetResolution(size.x, size.y, FullScreenMode.FullScreenWindow);
        }

        void IGameWindow.SetWindow(Vector2Int size)
        {
            DisplayInfo display = Screen.mainWindowDisplayInfo;
            Vector2Int  room    = display.workArea.size - size;

            Screen.SetResolution(size.x, size.y, FullScreenMode.Windowed);
            Screen.MoveMainWindowTo(display, display.workArea.position + room / 2);
        }
    }

#if UNITY_EDITOR
    /// <summary>
    /// A window only pretended, on the display the editor is on, so the menu's rows can be seen and stepped without touching
    /// the Game view.
    /// </summary>
    internal sealed class EditorGameWindow : IGameWindow
    {
        private bool       m_IsFullScreen;
        private Vector2Int m_Size;

        public EditorGameWindow()
        {
            m_IsFullScreen = true;
            m_Size         = DisplayFacts.Size;
        }

        // The build target's, so that the rows are the ones its players see.
#if UNITY_STANDALONE
        bool IGameWindow.Exists => true;
#else
        bool IGameWindow.Exists => false;
#endif

        bool IGameWindow.IsFullScreen => m_IsFullScreen;

        Vector2Int IGameWindow.Size => m_Size;

        Vector2Int IGameWindow.DisplaySize => DisplayFacts.Size;

        Vector2Int IGameWindow.WorkArea => DisplayFacts.WorkArea;

        Rect IGameWindow.SafeArea => DisplayFacts.SafeArea;

        double IGameWindow.DisplayRate => DisplayFacts.Rate;

        double IGameWindow.Seconds => Time.realtimeSinceStartupAsDouble;

        Vector2Int[] IGameWindow.GetListedSizes() => DisplayFacts.GetListedSizes();

        void IGameWindow.SetFullScreen(Vector2Int size)
        {
            m_IsFullScreen = true;
            m_Size         = size;
        }

        void IGameWindow.SetWindow(Vector2Int size)
        {
            m_IsFullScreen = false;
            m_Size         = size;
        }
    }
#endif

    /// <summary>What Unity says of the display the game's window is on.</summary>
    internal static class DisplayFacts
    {
        internal static Vector2Int Size
        {
            get
            {
                DisplayInfo display = Screen.mainWindowDisplayInfo;

                return new Vector2Int(display.width, display.height);
            }
        }

        internal static Vector2Int WorkArea => Screen.mainWindowDisplayInfo.workArea.size;

        internal static double Rate => Screen.mainWindowDisplayInfo.refreshRate.value;

        // Through Unity's Device namespace, so that the editor's Device Simulator gives the device's; Unity measures it up from
        // the bottom, and a UI down from the top.
        internal static Rect SafeArea
        {
            get
            {
                Rect  area   = UnityEngine.Device.Screen.safeArea;
                float width  = UnityEngine.Device.Screen.width;
                float height = UnityEngine.Device.Screen.height;

                return new Rect(area.xMin / width, 1f - area.yMax / height, area.width / width, area.height / height);
            }
        }

        internal static Vector2Int[] GetListedSizes()
        {
            Resolution[] listed = Screen.resolutions;

            return Array.ConvertAll(listed, resolution => new Vector2Int(resolution.width, resolution.height));
        }
    }
}
