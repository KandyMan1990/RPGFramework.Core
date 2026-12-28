using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of an item's or a spell's two arguments as an author writes it: a number, or a name, whichever its effect
    /// declares the argument to hold; the export writes that one and ignores the other. A yes or no is kept in the number, a status in the name.
    /// </summary>
    [Serializable]
    internal sealed class EffectArgument
    {
        internal const string NUMBER = nameof(m_Number);
        internal const string NAME   = nameof(m_Name);

        [SerializeField]
        private long m_Number;

        [SerializeField]
        private string m_Name;

        internal long Number => m_Number;

        internal string Name => m_Name;
    }
}
