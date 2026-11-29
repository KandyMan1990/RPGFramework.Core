using RPGFramework.Core.Editor;
using UnityEngine;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>Every icon from one source, its pixels the PNG of the icon's own texture, read on the CPU.</summary>
    internal sealed class FakeItemIconEncoder : IItemIconEncoder
    {
        private readonly ulong m_Source;

        internal FakeItemIconEncoder(ulong source)
        {
            m_Source = source;
        }

        ulong IItemIconEncoder.SourceOf(Sprite icon)
        {
            return m_Source;
        }

        byte[] IItemIconEncoder.EncodeToPng(Sprite icon)
        {
            return icon.texture.EncodeToPNG();
        }
    }
}
