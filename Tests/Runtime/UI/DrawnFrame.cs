using System.Collections;
using RPGFramework.Core.Display;
using RPGFramework.Core.Tests.Input;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.UI
{
    /// <summary>
    /// The frame a field's windows are placed in, and an element beside it that fills what it can, as a fade does, on a screen of
    /// a size of its own.
    /// </summary>
    internal sealed class DrawnFrame
    {
        private const string ROOT   = "Packages/com.rpgframework.core/Runtime/Dialogue/UXML/Root.uxml";
        private const int    FRAMES = 10;

        private readonly DrawnPanel m_Panel;

        private VisualElement m_Frame;
        private VisualElement m_Backdrop;

        internal DrawnFrame()
        {
            m_Panel = new DrawnPanel();
        }

        internal Rect Frame    => m_Frame.worldBound;
        internal Rect Backdrop => m_Backdrop.worldBound;
        internal Rect Screen   => m_Panel.Panel.visualTree.worldBound;

        internal VisualElement Root => m_Panel.Root;

        internal PanelSettings Settings => m_Panel.Settings;

        internal IEnumerator DrawAt(int width, int height)
        {
            yield return m_Panel.WaitUntilBuilt();

            TemplateContainer layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(ROOT).Instantiate();

            layout.style.flexGrow = 1f;
            m_Panel.Root.Add(layout);
            m_Frame = layout.Q("Root");

            m_Backdrop = new VisualElement();

            m_Backdrop.style.position = Position.Absolute;
            m_Backdrop.style.left     = 0f;
            m_Backdrop.style.top      = 0f;
            m_Backdrop.style.right    = 0f;
            m_Backdrop.style.bottom   = 0f;

            m_Panel.Root.Add(m_Backdrop);

            yield return m_Panel.DrawAt(width, height);
        }

        /// <summary>Keeps the UI inside a window's safe area, as a module's is.</summary>
        internal IEnumerator KeepInside(IGameWindow window)
        {
            SafeArea safeArea = new SafeArea(window);

            safeArea.Keep(m_Panel.Settings, m_Panel.Root);

            for (int frame = 0; frame < FRAMES; frame++)
            {
                yield return null;
            }
        }

        internal void Destroy()
        {
            m_Panel.Destroy();
        }
    }
}
