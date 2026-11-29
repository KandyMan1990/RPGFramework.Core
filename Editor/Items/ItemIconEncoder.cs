using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// An icon's pixels as the project imports them, read back from the GPU so its texture need be neither readable nor
    /// uncompressed, and its source from its texture's dependency hash, which the file and its import settings change.
    /// </summary>
    internal sealed class ItemIconEncoder : IItemIconEncoder
    {
        ulong IItemIconEncoder.SourceOf(Sprite icon)
        {
            return Fnv1a64.Hash(IconSource(icon));
        }

        byte[] IItemIconEncoder.EncodeToPng(Sprite icon)
        {
            Texture2D     source = icon.texture;
            Rect          rect   = icon.rect;
            RenderTexture active = RenderTexture.active;
            RenderTexture target = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            Texture2D     pixels = new Texture2D((int)rect.width, (int)rect.height, TextureFormat.RGBA32, false);

            try
            {
                Graphics.Blit(source, target);
                RenderTexture.active = target;
                pixels.ReadPixels(rect, 0, 0);
                pixels.Apply();

                return pixels.EncodeToPNG();
            }
            finally
            {
                RenderTexture.active = active;
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(pixels);
            }
        }

        private static string IconSource(Sprite icon)
        {
            string  path         = AssetDatabase.GetAssetPath(icon);
            Hash128 dependencies = AssetDatabase.GetAssetDependencyHash(path);
            Rect    rect         = icon.rect;

            return $"{path}/{dependencies}/{icon.name}/{(int)rect.x},{(int)rect.y},{(int)rect.width},{(int)rect.height}";
        }
    }
}
