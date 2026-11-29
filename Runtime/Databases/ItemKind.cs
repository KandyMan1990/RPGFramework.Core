using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>One of the kinds an item database declares, as its file holds it: its name's hash and its icon, a PNG.</summary>
    internal sealed class ItemKind
    {
        internal readonly ulong      Kind;
        internal readonly byte[]     Image;
        internal readonly float      PixelsPerUnit;
        internal readonly FilterMode FilterMode;

        internal ItemKind(ulong kind, byte[] image, float pixelsPerUnit, FilterMode filterMode)
        {
            Kind          = kind;
            Image         = image;
            PixelsPerUnit = pixelsPerUnit;
            FilterMode    = filterMode;
        }
    }
}
