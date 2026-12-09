using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>The system clipboard, through the editor.</summary>
    internal sealed class SystemClipboard : IClipboard
    {
        string IClipboard.Text
        {
            get => EditorGUIUtility.systemCopyBuffer;
            set => EditorGUIUtility.systemCopyBuffer = value;
        }
    }
}
