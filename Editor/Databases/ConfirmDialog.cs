using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The editor's own dialog, its second button Cancel.</summary>
    internal sealed class ConfirmDialog : IConfirmDialog
    {
        private const string CANCEL = "Cancel";

        bool IConfirmDialog.Confirm(string title, string message, string ok) => EditorUtility.DisplayDialog(title, message, ok, CANCEL);
    }
}
