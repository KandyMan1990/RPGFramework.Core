using System;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Input
{
    /// <summary>
    /// The icons a panel's text can draw for a button: the sprites of the Default Sprite Asset in its text settings, each
    /// named for a device and the control on it as the Input System names them, <c>Gamepad/buttonSouth</c>.
    /// </summary>
    internal static class ButtonIcons
    {
        /// <summary>The sprites a panel's text is drawn with, or null where it has none, as the editor's own have not.</summary>
        internal static SpriteAsset On(IPanel panel)
        {
            IRuntimePanel     runtimePanel = panel as IRuntimePanel;
            PanelTextSettings text         = runtimePanel?.panelSettings.textSettings;

            return text != null ? text.defaultSpriteAsset : null;
        }

        /// <summary>
        /// The icon drawn for a control: its own device's where there is one, or else that of a device its layout is based
        /// on, so one sprite serves every pad and a family's own is drawn before it.
        /// </summary>
        internal static bool TryFind(SpriteAsset icons, InputControl control, out string icon)
        {
            string path = control.path.Substring(control.device.path.Length + 1);

            return TryFind(icons, control.device.layout, path, out icon);
        }

        /// <summary>The icon drawn for what <paramref name="binding" /> is on, <c>&lt;Gamepad&gt;/buttonSouth</c>, with no such device connected.</summary>
        internal static bool TryFind(SpriteAsset icons, InputBinding binding, out string icon)
        {
            string path  = binding.effectivePath ?? string.Empty;
            int    slash = path.IndexOf(InputControlPath.Separator);

            icon = null;

            return slash > 0 && TryFind(icons, InputControlPath.TryGetDeviceLayout(path), path.Substring(slash + 1), out icon);
        }

        /// <summary>The sprite of this name, <c>Star</c> or <c>Gamepad/buttonSouth</c>.</summary>
        internal static bool TryFind(SpriteAsset icons, string name, out string icon)
        {
            icon = icons == null ? null : NameIn(icons.spriteCharacterTable, name);

            return icon != null;
        }

        /// <summary>The rich text that draws it.</summary>
        internal static string Tag(string icon)
        {
            return $"<sprite name=\"{icon}\">";
        }

        private static bool TryFind(SpriteAsset icons, string layout, string path, out string icon)
        {
            icon = null;

            for (string family = layout; icons != null && icon == null && !string.IsNullOrEmpty(family); family = InputSystem.GetNameOfBaseLayout(family))
            {
                icon = NameIn(icons.spriteCharacterTable, family + InputControlPath.Separator + path);
            }

            return icon != null;
        }

        // The name as the sprite has it, as the text that draws it may tell capitals apart. Unity's own search by name throws
        // on a Sprite Asset with no texture.
        private static string NameIn(List<SpriteCharacter> sprites, string wanted)
        {
            for (int i = 0; i < sprites.Count; i++)
            {
                if (string.Equals(sprites[i].name, wanted, StringComparison.OrdinalIgnoreCase))
                {
                    return sprites[i].name;
                }
            }

            return null;
        }
    }
}
