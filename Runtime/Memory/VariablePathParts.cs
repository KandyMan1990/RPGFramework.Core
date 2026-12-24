using System;
using System.Globalization;
using Unity.Mathematics;

namespace RPGFramework.Core.Memory
{
    /// <summary>
    /// A variable's path, as <see cref="VariablePath" /> writes one, taken apart to find the value it names: a variable or
    /// an element of it, and perhaps a field of that, or an element of the field.
    /// </summary>
    internal readonly struct VariablePathParts
    {
        /// <summary>For an index the path does not give, which is the first element's where one is needed.</summary>
        internal const int NO_INDEX = -1;

        private const char FIELD = '.';
        private const char OPEN  = '[';
        private const char CLOSE = ']';

        internal readonly string Name;
        internal readonly int    Index;

        /// <summary>The field's name; null for a path naming none.</summary>
        internal readonly string Field;
        internal readonly int    FieldIndex;

        private VariablePathParts(string name, int index, string field, int fieldIndex)
        {
            Name       = name;
            Index      = index;
            Field      = field;
            FieldIndex = fieldIndex;
        }

        /// <returns>False where an index is not a whole number in brackets, as in <c>Items[3]</c>.</returns>
        internal static bool TryParse(string path, out VariablePathParts parts)
        {
            int    dot        = path.IndexOf(FIELD);
            string field      = null;
            int    fieldIndex = NO_INDEX;
            bool   isPath     = TrySplitIndex(dot < 0 ? path : path.Substring(0, dot), out string name, out int index);

            if (dot >= 0)
            {
                isPath &= TrySplitIndex(path.Substring(dot + 1), out field, out fieldIndex);
            }

            parts = new VariablePathParts(name, index, field, fieldIndex);

            return isPath;
        }

        /// <summary>Where the value is in the variable's bank, and its width; the variable has what the path names.</summary>
        internal int OffsetIn(VariableDefinition variable, out VariableWidth width)
        {
            int offset = variable.GetElementOffset(math.max(Index, 0));

            if (Field == null)
            {
                width = variable.Width;

                return offset;
            }

            int next = 0;

            while (variable.Fields[next].Name != Field)
            {
                offset += variable.Fields[next].ByteCount;
                next++;
            }

            width = variable.Fields[next].Width;

            return offset + math.max(FieldIndex, 0) * width.GetByteCount();
        }

        private static bool TrySplitIndex(string part, out string name, out int index)
        {
            int open = part.IndexOf(OPEN);

            name  = open < 0 ? part : part.Substring(0, open);
            index = NO_INDEX;

            if (open < 0)
            {
                return true;
            }

            return part[part.Length - 1] == CLOSE &&
                   int.TryParse(part.AsSpan(open + 1, part.Length - open - 2), NumberStyles.None, CultureInfo.InvariantCulture, out index);
        }
    }
}
