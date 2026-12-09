using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>Makes what an asset's inspector shows of its tab's export.</summary>
    public sealed class ExportPanelFactory : IExportPanelFactory
    {
        VisualElement IExportPanelFactory.Create(SerializedObject serializedObject, IGameDataExport export, string exported, string stale, string tooltip)
            => new ExportPanel(serializedObject, export, exported, stale, tooltip, new ScriptCompilation());
    }
}
