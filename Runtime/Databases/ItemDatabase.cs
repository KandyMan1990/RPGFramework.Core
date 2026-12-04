using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Databases
{
    /// <summary>The items and kinds an item file holds, each kind's icon made from its PNG the first time it is asked for.</summary>
    internal sealed class ItemDatabase : IItemDatabase
    {
        private readonly string[]         m_SheetNames;
        private readonly ItemDefinition[] m_Items;
        private readonly ItemKind[]       m_Kinds;
        private readonly Sprite[]         m_Icons;
        private readonly ulong[]          m_Effects;
        private readonly ulong[]          m_EffectSounds;

        internal ItemDatabase(string[] sheetNames, ItemDefinition[] items, ItemKind[] kinds, ulong[] effects, ulong[] effectSounds)
        {
            m_SheetNames   = sheetNames;
            m_Items        = items;
            m_Kinds        = kinds;
            m_Icons        = new Sprite[kinds.Length];
            m_Effects      = effects;
            m_EffectSounds = effectSounds;
        }

        string[] IItemDatabase.SheetNames => m_SheetNames;

        bool IItemDatabase.TryGetDefinition(ulong item, out ItemDefinition definition)
        {
            for (int i = 0; i < m_Items.Length; i++)
            {
                if (m_Items[i].Item == item)
                {
                    definition = m_Items[i];
                    return true;
                }
            }

            definition = null;
            return false;
        }

        Sprite IItemDatabase.GetKindIcon(ulong kind)
        {
            for (int i = 0; i < m_Kinds.Length; i++)
            {
                if (m_Kinds[i].Kind != kind)
                {
                    continue;
                }

                if (m_Icons[i] == null && m_Kinds[i].Image.Length > 0)
                {
                    m_Icons[i] = MakeIcon(m_Kinds[i]);
                }

                return m_Icons[i];
            }

            return null;
        }

        ulong IItemDatabase.GetEffectSound(ulong effect)
        {
            int index = Array.IndexOf(m_Effects, effect);

            return index < 0 ? 0UL : m_EffectSounds[index];
        }

        void IDisposable.Dispose()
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

        private static Sprite MakeIcon(ItemKind kind)
        {
            Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);

            texture.LoadImage(kind.Image, true);
            texture.filterMode = kind.FilterMode;
            texture.wrapMode   = TextureWrapMode.Clamp;

            Rect    whole  = new Rect(0f, 0f, texture.width, texture.height);
            Vector2 centre = new Vector2(0.5f, 0.5f);

            return Sprite.Create(texture, whole, centre, kind.PixelsPerUnit);
        }
    }
}
