using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor.Dialogue
{
    internal static class ProjectDialogueWindow
    {
        /// <summary>
        /// Whether the window layout on the project's dialogue window UI provider has an element to show that another page
        /// follows. False when there is no provider, or none with a layout.
        /// </summary>
        internal static bool HasNextPageMarker()
        {
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(DialogueWindowUIProvider)}");

            for (int i = 0; i < guids.Length; i++)
            {
                IDialogueWindowUIProvider provider = AssetDatabase.LoadAssetAtPath<DialogueWindowUIProvider>(AssetDatabase.GUIDToAssetPath(guids[i]));
                VisualTreeAsset           layout   = provider?.Get<IDialogueWindow>();

                if (layout != null)
                {
                    return layout.CloneTree().Q<VisualElement>(DialogueWindow.NEXT_PAGE) != null;
                }
            }

            return false;
        }
    }
}
