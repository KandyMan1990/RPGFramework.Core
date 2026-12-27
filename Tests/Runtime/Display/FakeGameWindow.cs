using RPGFramework.Core.Display;
using UnityEngine;

namespace RPGFramework.Core.Tests.Display
{
    /// <summary>A window on a 2560 by 1440 display of 60 Hz, whose task bar takes 40 pixels. A change lands when told to.</summary>
    internal sealed class FakeGameWindow : IGameWindow
    {
        private bool       m_AskedFullScreen;
        private Vector2Int m_AskedSize;

        internal FakeGameWindow()
        {
            Exists       = true;
            IsFullScreen = true;
            Size         = new Vector2Int(2560, 1440);
            DisplaySize  = new Vector2Int(2560, 1440);
            WorkArea     = new Vector2Int(2560, 1400);
            SafeArea     = new Rect(0f, 0f, 1f, 1f);
            DisplayRate  = 60d;
            ListedSizes  = new[] { new Vector2Int(1920, 1080), new Vector2Int(2560, 1440), new Vector2Int(1280, 720) };
            Seconds      = 0d;
            Asked        = 0;
        }

        internal bool         Exists       { get; set; }
        internal bool         IsFullScreen { get; set; }
        internal Vector2Int   Size         { get; set; }
        internal Vector2Int   DisplaySize  { get; set; }
        internal Vector2Int   WorkArea     { get; set; }
        internal Rect         SafeArea     { get; set; }
        internal double       DisplayRate  { get; set; }
        internal double       Seconds      { get; set; }
        internal Vector2Int[] ListedSizes  { get; set; }

        /// <summary>How many changes were asked for.</summary>
        internal int Asked { get; private set; }

        internal void Land()
        {
            IsFullScreen = m_AskedFullScreen;
            Size         = m_AskedSize;
        }

        bool IGameWindow.Exists => Exists;

        bool IGameWindow.IsFullScreen => IsFullScreen;

        Vector2Int IGameWindow.Size => Size;

        Vector2Int IGameWindow.DisplaySize => DisplaySize;

        Vector2Int IGameWindow.WorkArea => WorkArea;

        Rect IGameWindow.SafeArea => SafeArea;

        double IGameWindow.DisplayRate => DisplayRate;

        double IGameWindow.Seconds => Seconds;

        Vector2Int[] IGameWindow.GetListedSizes() => ListedSizes;

        void IGameWindow.SetFullScreen(Vector2Int size) => Ask(true, size);

        void IGameWindow.SetWindow(Vector2Int size) => Ask(false, size);

        private void Ask(bool fullScreen, Vector2Int size)
        {
            m_AskedFullScreen = fullScreen;
            m_AskedSize       = size;
            Asked++;
        }
    }
}
