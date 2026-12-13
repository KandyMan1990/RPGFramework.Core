using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>One kind of goods a test's project would hold: their names, and what each costs.</summary>
    internal sealed class FakeGoodsNames : IGoodsNames
    {
        private readonly string   m_Source;
        private readonly string[] m_Names;
        private readonly uint[]   m_Prices;

        internal FakeGoodsNames(string source, string[] names, uint[] prices)
        {
            m_Source = source;
            m_Names  = names;
            m_Prices = prices;
        }

        string IGoodsNames.Source => m_Source;

        IReadOnlyList<string> IGoodsNames.Names => m_Names;

        uint IGoodsNames.GetPrice(string name) => m_Prices[Array.IndexOf(m_Names, name)];
    }
}
