using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Every icon from one source, its pixels the PNG of the icon's own texture, read on the CPU.</summary>
    internal sealed class FakeIconEncoder : IIconEncoder
    {
        private readonly ulong m_Source;

        internal FakeIconEncoder(ulong source)
        {
            m_Source = source;
        }

        ulong IIconEncoder.SourceOf(Sprite icon)
        {
            return m_Source;
        }

        byte[] IIconEncoder.EncodeToPng(Sprite icon)
        {
            return icon.texture.EncodeToPNG();
        }
    }
}
