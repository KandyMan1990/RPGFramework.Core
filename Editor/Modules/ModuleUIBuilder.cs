using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>Finishes the UI of a module's object for each module's create menu.</summary>
    public sealed class ModuleUIBuilder : IModuleUIBuilder
    {
        private const string PANEL_SETTINGS = "Packages/com.rpgframework.core/Runtime/UI Toolkit/PanelSettings.asset";

        void IModuleUIBuilder.Build(GameObject module, string layoutPath)
        {
            PanelRenderer ui = module.GetComponent<PanelRenderer>();

            ui.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PANEL_SETTINGS);

            if (layoutPath != null)
            {
                ui.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(layoutPath);
            }
        }
    }
}
