using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Input
{
    /// <summary>A screen drawn with Core's own Panel Settings, or with a game's, which are the same but for its icons.</summary>
    internal sealed class DrawnPanel
    {
        private const string CORES = "Packages/com.rpgframework.core/Runtime/UI Toolkit/PanelSettings.asset";

        private readonly GameObject        m_Screen;
        private readonly PanelSettings     m_Settings;
        private readonly PanelTextSettings m_Text;

        internal DrawnPanel()
        {
            m_Settings = Object.Instantiate(AssetDatabase.LoadAssetAtPath<PanelSettings>(CORES));
            m_Screen   = new GameObject("Screen");

            UIDocument document = m_Screen.AddComponent<UIDocument>();

            document.panelSettings = m_Settings;
            Panel                  = document.rootVisualElement.panel;
        }

        internal DrawnPanel(ButtonSprites icons) : this()
        {
            m_Text = ScriptableObject.CreateInstance<PanelTextSettings>();

            m_Text.defaultSpriteAsset = icons.Asset;
            m_Settings.textSettings   = m_Text;
        }

        internal IPanel Panel { get; }

        internal void Destroy()
        {
            Object.DestroyImmediate(m_Screen);
            Object.DestroyImmediate(m_Settings);

            if (m_Text != null)
            {
                Object.DestroyImmediate(m_Text);
            }
        }
    }
}
