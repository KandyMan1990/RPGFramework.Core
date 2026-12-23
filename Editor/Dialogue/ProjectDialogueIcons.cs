using UnityEditor;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor.Dialogue
{
    internal static class ProjectDialogueIcons
    {
        private const string CORE_PANEL_SETTINGS = "Packages/com.rpgframework.core/Runtime/UI Toolkit/PanelSettings.asset";

        /// <summary>
        /// The sprites dialogue is drawn with in play: the Default Sprite Asset of the first Panel Settings of the
        /// project's own to have one, or failing that of Core's.
        /// </summary>
        internal static SpriteAsset Find()
        {
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(PanelSettings)}", new[] { "Assets" });

            for (int i = 0; i < guids.Length; i++)
            {
                SpriteAsset icons = IconsOf(AssetDatabase.GUIDToAssetPath(guids[i]));

                if (icons != null)
                {
                    return icons;
                }
            }

            return IconsOf(CORE_PANEL_SETTINGS);
        }

        private static SpriteAsset IconsOf(string path)
        {
            PanelSettings settings = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);

            return settings != null && settings.textSettings != null ? settings.textSettings.defaultSpriteAsset : null;
        }
    }
}
