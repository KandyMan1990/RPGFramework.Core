using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Makes what an asset's inspector shows of its tab's export, as Core's databases show theirs: what stops it, whether
    /// what it last wrote is current, and an Export running the same <see cref="IGameDataExport" /> the Game Data window
    /// runs, asking for a compile when it wrote a script.
    /// </summary>
    public interface IExportPanelFactory
    {
        /// <param name="serializedObject">The asset's, looked at again a moment after it changes.</param>
        /// <param name="export">The tab's export, such as <c>new ArenaDatabaseExport()</c>.</param>
        /// <param name="exported">What it says when the export is current.</param>
        /// <param name="stale">What it says when it is not.</param>
        /// <param name="tooltip">What Export writes.</param>
        VisualElement Create(SerializedObject serializedObject, IGameDataExport export, string exported, string stale, string tooltip);
    }
}
