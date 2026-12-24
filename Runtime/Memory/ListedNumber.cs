using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Memory
{
    /// <summary>
    /// One of the variable map's whole numbers, found by the name the map lists it by, for a text that shows it:
    /// <c>Money</c>, <c>Roster[0].Level</c>. A Float is none, nor is a ULong, which is how the map keeps a hash, nor
    /// anything in Temp, which only the script running has.
    /// </summary>
    internal readonly struct ListedNumber
    {
        private readonly MemoryBank    m_Bank;
        private readonly VariableWidth m_Width;
        private readonly ushort        m_Address;

        private ListedNumber(MemoryBank bank, VariableWidth width, ushort address)
        {
            m_Bank    = bank;
            m_Width   = width;
            m_Address = address;
        }

        internal static bool TryFind(IVariableMap map, string name, out ListedNumber number)
        {
            number = default;

            if (!VariablePathParts.TryParse(name, out VariablePathParts parts) || !map.TryGetVariable(parts.Name, out VariableDefinition variable))
            {
                return false;
            }

            bool isField  = parts.Field != null;
            bool isListed = IsListed(parts.Index, variable.Count) && (!isField || IsListed(parts.FieldIndex, variable.GetFieldCount(parts.Field)));

            if (!isListed || isField != variable.IsRecord || variable.Bank == MemoryBank.Temp)
            {
                return false;
            }

            int offset = parts.OffsetIn(variable, out VariableWidth width);

            number = new ListedNumber(variable.Bank, width, (ushort)offset);

            return width != VariableWidth.Float && width != VariableWidth.ULong;
        }

        internal long Read(IMemoryService memory)
        {
            return m_Width switch
                   {
                       VariableWidth.Bool   => memory.ReadBool(m_Bank, m_Address) ? 1 : 0,
                       VariableWidth.SByte  => (sbyte)memory.ReadByte(m_Bank, m_Address),
                       VariableWidth.Byte   => memory.ReadByte(m_Bank, m_Address),
                       VariableWidth.Short  => (short)memory.ReadUshort(m_Bank, m_Address),
                       VariableWidth.UShort => memory.ReadUshort(m_Bank, m_Address),
                       VariableWidth.Int    => memory.ReadInt(m_Bank, m_Address),
                       VariableWidth.UInt   => memory.ReadUint(m_Bank, m_Address),
                       _                    => (long)memory.ReadUlong(m_Bank, m_Address)
                   };
        }

        // The map lists the one element of something by its name alone, and one of several with its index; a field the record
        // does not have has none.
        private static bool IsListed(int index, int count)
        {
            return count == 1 ? index == VariablePathParts.NO_INDEX : index >= 0 && index < count;
        }
    }
}
