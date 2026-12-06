using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A kind's icon for the item or equipment file: its pixels, and where they came from, so a build can tell a changed
    /// icon without encoding it again.
    /// </summary>
    internal interface IIconEncoder
    {
        /// <summary>
        /// Where the icon's pixels come from — its texture's file and import settings, and its rectangle — as a hash
        /// that changes whenever they do.
        /// </summary>
        ulong SourceOf(Sprite icon);

        /// <summary>The icon's pixels, cropped to its rectangle, as a PNG.</summary>
        byte[] EncodeToPng(Sprite icon);
    }
}
