using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Input
{
    /// <summary>A screen drawn with Core's own Panel Settings, or with a game's, which are the same but for its icons.</summary>
    internal sealed class DrawnPanel
    {
        private const string CORES  = "Packages/com.rpgframework.core/Runtime/UI Toolkit/PanelSettings.asset";
        private const int    FRAMES = 10;

        private readonly GameObject        m_Screen;
        private readonly PanelSettings     m_Settings;
        private readonly PanelTextSettings m_Text;

        private IPanel        m_Panel;
        private VisualElement m_Root;
        private RenderTexture m_Texture;

        internal DrawnPanel()
        {
            m_Settings = Object.Instantiate(AssetDatabase.LoadAssetAtPath<PanelSettings>(CORES));
            m_Screen   = new GameObject("Screen");

            PanelRenderer screen = m_Screen.AddComponent<PanelRenderer>();

            screen.panelSettings = m_Settings;
            screen.RegisterUIReloadCallback((_, root, _) =>
            {
                m_Root  = root;
                m_Panel = root.panel;
            });
        }

        internal DrawnPanel(ButtonSprites icons) : this()
        {
            m_Text = ScriptableObject.CreateInstance<PanelTextSettings>();

            m_Text.defaultSpriteAsset = icons.Asset;
            m_Settings.textSettings   = m_Text;
        }

        /// <summary>The screen's panel, there once it has been <see cref="WaitUntilBuilt">waited for</see>.</summary>
        internal IPanel Panel => m_Panel;

        /// <summary>The root of the screen's own UI, as a module is given its.</summary>
        internal VisualElement Root => m_Root;

        internal PanelSettings Settings => m_Settings;

        /// <summary>Waits for Unity to build the screen, which it does in the player loop.</summary>
        internal IEnumerator WaitUntilBuilt()
        {
            for (int frame = 0; frame < FRAMES && m_Panel == null; frame++)
            {
                yield return null;
            }

            Assert.IsNotNull(m_Panel, $"the screen built within {FRAMES} frames");
        }

        /// <summary>Draws the screen at a size of its own, whatever the size of the window the tests run in.</summary>
        internal IEnumerator DrawAt(int width, int height)
        {
            m_Texture = new RenderTexture(width, height, 24);

            m_Texture.Create();
            m_Settings.targetTexture = m_Texture;

            for (int frame = 0; frame < FRAMES; frame++)
            {
                yield return null;
            }
        }

        internal void Destroy()
        {
            Object.DestroyImmediate(m_Screen);
            Object.DestroyImmediate(m_Settings);

            if (m_Texture != null)
            {
                Object.DestroyImmediate(m_Texture);
            }

            if (m_Text != null)
            {
                Object.DestroyImmediate(m_Text);
            }
        }
    }
}
