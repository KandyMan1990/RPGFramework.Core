using System;
using System.Collections.Generic;
using RPGFramework.Core.Memory;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of a shop's wares as an author writes it: an item, a piece of equipment, a spell or one of a game's own goods,
    /// by the name of the goods it is one of and its own there, and the variables that must hold for it to be on sale.
    /// </summary>
    [Serializable]
    internal sealed class ShopWareEntry
    {
        internal const string SOURCE     = nameof(m_Source);
        internal const string NAME       = nameof(m_Name);
        internal const string SHOWN_WHEN = nameof(m_ShownWhen);

        [SerializeField, Tooltip("What the shop sells, at its own price. Only what has a price is offered: one at 0 is sold by no shop")]
        private string m_Source;

        [SerializeField]
        private string m_Name;

        [SerializeField, VariableName(VariableWidth.Bool), Tooltip("Bool variables that must all hold for this to be on sale; none for always. Until they do the shop leaves it out of its list")]
        private string[] m_ShownWhen = Array.Empty<string>();

        internal string Source => m_Source;

        internal string Name => m_Name;

        internal IReadOnlyList<string> ShownWhen => m_ShownWhen;

        /// <summary>The ware as the picker and the export's problems write it: <c>Items/Potion</c>.</summary>
        internal string Label => LabelOf(m_Source, m_Name);

        internal static string LabelOf(string source, string name) => $"{source}/{name}";
    }
}
