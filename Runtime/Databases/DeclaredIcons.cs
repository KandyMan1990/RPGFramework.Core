using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// The icons a file holds, in its order, each by the hash of the name it belongs to — an item or equipment file's
    /// kinds, a codex file's entries — and each a PNG made into a sprite the first time it is asked for.
    /// </summary>
    internal sealed class DeclaredIcons
    {
        private readonly ulong[]      m_Names;
        private readonly float[]      m_PixelsPerUnit;
        private readonly FilterMode[] m_FilterModes;
        private readonly byte[][]     m_Images;
        private readonly Sprite[]     m_Icons;

        internal DeclaredIcons(ulong[] names, float[] pixelsPerUnit, FilterMode[] filterModes)
        {
            m_Names         = names;
            m_PixelsPerUnit = pixelsPerUnit;
            m_FilterModes   = filterModes;
            m_Images        = new byte[names.Length][];
            m_Icons         = new Sprite[names.Length];
        }

        internal int Count => m_Names.Length;

        /// <summary>Where the name comes in the file's order; -1 for one it does not declare.</summary>
        internal int IndexOf(ulong name)
        {
            return Array.IndexOf(m_Names, name);
        }

        /// <summary>The PNG of the icon at this place, which the file holds after everything else.</summary>
        internal void SetImage(int index, byte[] image)
        {
            m_Images[index] = image;
        }

        /// <summary>The name's icon, made the first time it is asked for; null for a name with none, or one not declared.</summary>
        internal Sprite GetIcon(ulong name)
        {
            int index = IndexOf(name);

            if (index < 0)
            {
                return null;
            }

            byte[] image = m_Images[index];

            if (m_Icons[index] == null && image != null && image.Length > 0)
            {
                m_Icons[index] = MakeIcon(image, m_PixelsPerUnit[index], m_FilterModes[index]);
            }

            return m_Icons[index];
        }

        /// <summary>Destroys every icon made, which the database's own disposal asks for.</summary>
        internal void DestroyIcons()
        {
            for (int i = 0; i < m_Icons.Length; i++)
            {
                Sprite icon = m_Icons[i];

                if (icon == null)
                {
                    continue;
                }

                Texture2D texture = icon.texture;

                // Destroy refuses edit mode, where the editor's tools and tests dispose of a database too; these are the
                // database's own objects, never assets, so destroying them at once is safe in play mode as well.
                Object.DestroyImmediate(icon);
                Object.DestroyImmediate(texture);

                m_Icons[i] = null;
            }
        }

        private static Sprite MakeIcon(byte[] image, float pixelsPerUnit, FilterMode filterMode)
        {
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

            texture.LoadImage(image, true);
            texture.filterMode = filterMode;
            texture.wrapMode   = TextureWrapMode.Clamp;

            Rect    whole  = new Rect(0f, 0f, texture.width, texture.height);
            Vector2 centre = new Vector2(0.5f, 0.5f);

            return Sprite.Create(texture, whole, centre, pixelsPerUnit);
        }
    }
}
