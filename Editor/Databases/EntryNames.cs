using System;
using System.Collections.Generic;

namespace RPGFramework.Core.Editor
{
    /// <summary>Names as identities: whether one is taken, in any case, and a free one.</summary>
    internal static class EntryNames
    {
        /// <summary>
        /// The name wanted, or <paramref name="fallback" /> where it is empty, a number in place of any it ends in while
        /// it is taken: a copy of IronSword is IronSword2, and a copy of that IronSword3.
        /// </summary>
        internal static string Free(string wanted, string fallback, Func<string, bool> taken)
        {
            string name = string.IsNullOrEmpty(wanted) ? fallback : wanted;

            if (!taken(name))
            {
                return name;
            }

            int end = name.Length;

            while (end > 0 && char.IsDigit(name[end - 1]))
            {
                end--;
            }

            string stem = name.Substring(0, end);

            for (int number = 2;; number++)
            {
                string numbered = stem + number;

                if (!taken(numbered))
                {
                    return numbered;
                }
            }
        }

        internal static bool Holds(IReadOnlyList<string> names, string name)
        {
            for (int i = 0; i < names.Count; i++)
            {
                if (string.Equals(names[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
