using System;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace RPGFramework.Core.Display
{
    internal sealed class DisplayService : IDisplayService
    {
        // The share of a display's height kept for a window's title bar.
        private const int TITLE_BAR_SHARE = 20;

        // How long a change is waited for: one the machine never makes, or undoes, is not claimed for good.
        private const double SECONDS_TO_LAND = 1d;

        private readonly IGameWindow             m_Window;
        private readonly IGameQuality            m_Quality;
        private readonly Dictionary<string, int> m_LevelVSyncCounts;

        private ushort     m_FrameRate;
        private Vector2Int m_ChosenFullScreenSize;

        // A change lands a frame or more after it is asked for, so until the window is no longer as it was, what was asked
        // for is what a second step goes on from.
        private bool       m_IsOnItsWay;
        private bool       m_WasFullScreen;
        private bool       m_AskedFullScreen;
        private Vector2Int m_WasSize;
        private Vector2Int m_AskedSize;
        private double     m_AskedAt;

        public DisplayService(IGameWindow window, IGameQuality quality)
        {
            m_Window               = window;
            m_Quality              = quality;
            m_LevelVSyncCounts     = new Dictionary<string, int>();
            m_FrameRate            = FrameRates.VSYNC;
            m_ChosenFullScreenSize = Vector2Int.zero;
            m_IsOnItsWay           = false;
            m_WasFullScreen        = false;
            m_AskedFullScreen      = false;
            m_WasSize              = Vector2Int.zero;
            m_AskedSize            = Vector2Int.zero;
            m_AskedAt              = 0d;
        }

        void IDisplayService.Start(ushort frameRate)
        {
            SetFrameRate(frameRate);

            if (m_Window.Exists)
            {
                PutWindowRight();
            }
        }

        bool IDisplayService.HasWindow => m_Window.Exists;

        bool IDisplayService.IsFullScreen => IsOnItsWay() ? m_AskedFullScreen : m_Window.IsFullScreen;

        Vector2Int IDisplayService.Size => IsOnItsWay() ? m_AskedSize : m_Window.Size;

        Vector2Int[] IDisplayService.GetFullScreenSizes() => GetFullScreenSizes();

        void IDisplayService.SetFullScreen() => SetFullScreen();

        void IDisplayService.SetFullScreen(Vector2Int size)
        {
            KeepFullScreenSize(size);
            FillScreen(size);
        }

        void IDisplayService.SetWindow(Vector2Int size)
        {
            Ask(false, size);

            m_Window.SetWindow(size);
        }

        bool IDisplayService.Fits(Vector2Int size)
        {
            Vector2Int room = m_Window.WorkArea;

            return size.x <= room.x && size.y <= room.y - room.y / TITLE_BAR_SHARE;
        }

        ushort IDisplayService.DisplayRate
        {
            get
            {
                double rate = math.round(m_Window.DisplayRate);

                return rate > 0d && rate < FrameRates.UNLIMITED ? (ushort)rate : (ushort)0;
            }
        }

        void IDisplayService.SetFrameRate(ushort rate) => SetFrameRate(rate);

        string[] IDisplayService.GetLevels() => m_Quality.GetLevels();

        string IDisplayService.Level => m_Quality.Level;

        void IDisplayService.SetLevel(string level)
        {
            m_Quality.SetLevel(level);

            SetFrameRate(m_FrameRate);
        }

        private void PutWindowRight()
        {
            Vector2Int size = m_Window.Size;

            if (!m_Window.IsFullScreen)
            {
                Vector2Int display = m_Window.DisplaySize;

                if (size.x > display.x || size.y > display.y)
                {
                    SetFullScreen();
                }

                return;
            }

            if (Array.IndexOf(GetFullScreenSizes(), size) < 0)
            {
                SetFullScreen();
                return;
            }

            KeepFullScreenSize(size);
        }

        // Zero for the display's own, so that it follows the window to another display.
        private void KeepFullScreenSize(Vector2Int size)
        {
            m_ChosenFullScreenSize = size == m_Window.DisplaySize ? Vector2Int.zero : size;
        }

        private void SetFullScreen()
        {
            bool isListed = Array.IndexOf(GetFullScreenSizes(), m_ChosenFullScreenSize) >= 0;

            FillScreen(isListed ? m_ChosenFullScreenSize : m_Window.DisplaySize);
        }

        private void FillScreen(Vector2Int size)
        {
            Ask(true, size);

            m_Window.SetFullScreen(size);
        }

        private void Ask(bool fullScreen, Vector2Int size)
        {
            m_WasFullScreen   = m_Window.IsFullScreen;
            m_WasSize         = m_Window.Size;
            m_AskedFullScreen = fullScreen;
            m_AskedSize       = size;
            m_AskedAt         = m_Window.Seconds;
            m_IsOnItsWay      = m_WasFullScreen != fullScreen || m_WasSize != size;
        }

        private bool IsOnItsWay()
        {
            if (m_IsOnItsWay)
            {
                bool isAsItWas = m_Window.IsFullScreen == m_WasFullScreen && m_Window.Size == m_WasSize;

                m_IsOnItsWay = isAsItWas && m_Window.Seconds - m_AskedAt < SECONDS_TO_LAND;
            }

            return m_IsOnItsWay;
        }

        private Vector2Int[] GetFullScreenSizes()
        {
            Vector2Int[]     listed = m_Window.GetListedSizes();
            List<Vector2Int> sizes  = new List<Vector2Int>(listed.Length + 1) { m_Window.DisplaySize };

            for (int i = 0; i < listed.Length; i++)
            {
                if (!sizes.Contains(listed[i]))
                {
                    sizes.Add(listed[i]);
                }
            }

            sizes.Sort(CompareSizes);

            return sizes.ToArray();
        }

        private static int CompareSizes(Vector2Int first, Vector2Int second)
        {
            return first.x != second.x ? first.x.CompareTo(second.x) : first.y.CompareTo(second.y);
        }

        private void SetFrameRate(ushort rate)
        {
            m_FrameRate = rate;

            // Without a window the level's own count stands, so nothing is written over it.
            if (!m_Window.Exists)
            {
                return;
            }

            int ownCount = KeepLevelVSyncCount();

            if (rate == FrameRates.VSYNC)
            {
                m_Quality.SetVSyncCount(math.max(ownCount, 1));
                m_Quality.SetCap(IGameQuality.NO_CAP);
                return;
            }

            m_Quality.SetVSyncCount(0);
            m_Quality.SetCap(rate == FrameRates.UNLIMITED ? IGameQuality.NO_CAP : rate);
        }

        // The level's own count, read the first time the level is in use: setting one writes over it until the game closes.
        private int KeepLevelVSyncCount()
        {
            string level = m_Quality.Level;

            if (!m_LevelVSyncCounts.TryGetValue(level, out int count))
            {
                count = m_Quality.VSyncCount;
                m_LevelVSyncCounts.Add(level, count);
            }

            return count;
        }
    }
}
