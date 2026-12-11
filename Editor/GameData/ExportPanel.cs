using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What an inspector shows of its tab's export: what stops it, whether what it last wrote is current, and Export,
    /// running the same <see cref="IGameDataExport" /> the Game Data window runs and asking for a compile when it wrote
    /// a script. It looks again a moment after the asset changes.
    /// </summary>
    internal sealed class ExportPanel : VisualElement
    {
        private const string EXPORT   = "Export";
        private const long   DELAY_MS = 250;

        private readonly IGameDataExport    m_Export;
        private readonly IScriptCompilation m_Compilation;
        private readonly string             m_Exported;
        private readonly string             m_Stale;
        private readonly HelpBox            m_Problems;
        private readonly Label              m_State;
        private readonly Button             m_Button;

        private IVisualElementScheduledItem m_Pending;

        /// <param name="serializedObject">The asset's, looked at again when it changes; null to look only on Export.</param>
        /// <param name="export">The tab's export.</param>
        /// <param name="exported">What it says when the export is current.</param>
        /// <param name="stale">What it says when it is not.</param>
        /// <param name="tooltip">What Export writes.</param>
        /// <param name="compilation">Asked for when Export writes a script.</param>
        internal ExportPanel(SerializedObject serializedObject, IGameDataExport export, string exported, string stale, string tooltip, IScriptCompilation compilation)
        {
            m_Export      = export;
            m_Compilation = compilation;
            m_Exported    = exported;
            m_Stale       = stale;
            m_Problems    = new HelpBox(string.Empty, HelpBoxMessageType.Error);
            m_State       = new Label();
            m_Button      = new Button(OnExportClicked) { text = EXPORT, tooltip = tooltip };
            m_Pending     = null;

            Add(m_Problems);
            Add(m_State);
            Add(m_Button);

            Refresh();

            if (serializedObject != null)
            {
                this.TrackSerializedObjectValue(serializedObject, _ => RefreshSoon());
            }
        }

        internal bool CanExport => m_Button.enabledSelf;

        internal void Refresh()
        {
            string[] problems = m_Export.Problems;

            m_Problems.text          = string.Join("\n", problems);
            m_Problems.style.display = problems.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            m_State.text             = m_Export.IsExported ? m_Exported : m_Stale;

            m_Button.SetEnabled(problems.Length == 0);
        }

        private void RefreshSoon()
        {
            m_Pending?.Pause();
            m_Pending = schedule.Execute(Refresh).StartingIn(DELAY_MS);
        }

        private void OnExportClicked()
        {
            if (m_Export.Export(false))
            {
                m_Compilation.Request();
            }

            Refresh();
        }
    }
}
