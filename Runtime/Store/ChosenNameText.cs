using System;
using System.Text;

namespace RPGFramework.Core.Store
{
    /// <summary>A chosen name as its record's bytes hold it: UTF-8, ended by a zero where it leaves any over.</summary>
    internal static class ChosenNameText
    {
        /// <returns>The name, or null where the bytes hold none.</returns>
        internal static string Read(ReadOnlySpan<byte> bytes)
        {
            int                end        = bytes.IndexOf((byte)0);
            ReadOnlySpan<byte> text       = end < 0 ? bytes : bytes.Slice(0, end);
            char[]             characters = new char[text.Length];

            // Not flushed, the decoder leaves out a last letter cut short, as a field made smaller since the save cuts it.
            int length = Encoding.UTF8.GetDecoder().GetChars(text, characters, false);

            return length == 0 ? null : new string(characters, 0, length);
        }
    }
}
