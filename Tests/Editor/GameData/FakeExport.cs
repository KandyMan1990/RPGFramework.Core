using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// An export that writes its tab's name to a shared log when it runs, made with its tab so the Game Data window never
    /// finds it by type.
    /// </summary>
    internal sealed class FakeExport : IGameDataExport
    {
        private readonly string       m_Tab;
        private readonly int          m_Order;
        private readonly List<string> m_Log;
        private readonly string[]     m_Problems;
        private readonly bool         m_WritesScript;
        private readonly string       m_Throws;

        internal FakeExport(string tab, int order, List<string> log, string[] problems, bool writesScript, string throws)
        {
            m_Tab          = tab;
            m_Order        = order;
            m_Log          = log;
            m_Problems     = problems;
            m_WritesScript = writesScript;
            m_Throws       = throws;
        }

        string IGameDataExport.Tab => m_Tab;

        int IGameDataExport.Order => m_Order;

        string[] IGameDataExport.Problems => m_Problems;

        bool IGameDataExport.IsExported => true;

        bool IGameDataExport.Export()
        {
            if (m_Throws != null)
            {
                throw new InvalidOperationException(m_Throws);
            }

            m_Log.Add(m_Tab);

            return m_WritesScript;
        }
    }
}
