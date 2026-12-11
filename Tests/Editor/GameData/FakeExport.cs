using System;
using System.Collections.Generic;
using RPGFramework.Core.Editor;
using UnityEditor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>
    /// An export that writes its tab's name to a shared log when it runs, made with its tab so the Game Data window never
    /// finds it by type. In a player build, as a real one does, its problems refuse the build before it runs, and a script
    /// it would write refuses it after.
    /// </summary>
    internal sealed class FakeExport : IGameDataExport
    {
        internal const string SCRIPT_WOULD_CHANGE = "Its script would change";

        private readonly string       m_Tab;
        private readonly int          m_Order;
        private readonly List<string> m_Log;
        private readonly string[]     m_Problems;
        private readonly bool         m_WritesScript;
        private readonly string       m_Throws;
        private BuildTarget           m_Platform;
        private bool                  m_Rebuilt;

        internal FakeExport(string tab, int order, List<string> log, string[] problems, bool writesScript, string throws)
        {
            m_Tab          = tab;
            m_Order        = order;
            m_Log          = log;
            m_Problems     = problems;
            m_WritesScript = writesScript;
            m_Throws       = throws;
            m_Platform     = BuildTarget.NoTarget;
            m_Rebuilt      = false;
        }

        /// <summary>The platform its build half was last given; none until it runs.</summary>
        internal BuildTarget Platform => m_Platform;

        /// <summary>Whether it was last asked to build afresh what an earlier run left; not until it runs.</summary>
        internal bool Rebuilt => m_Rebuilt;

        string IGameDataExport.Tab => m_Tab;

        int IGameDataExport.Order => m_Order;

        string[] IGameDataExport.Problems => m_Problems;

        bool IGameDataExport.IsExported => true;

        bool IGameDataExport.Export(bool rebuild)
        {
            if (m_Throws != null)
            {
                throw new InvalidOperationException(m_Throws);
            }

            m_Log.Add(m_Tab);

            m_Rebuilt = rebuild;

            return m_WritesScript;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild)
        {
            if (m_Throws != null)
            {
                throw new InvalidOperationException(m_Throws);
            }

            if (m_Problems.Length > 0)
            {
                return m_Problems;
            }

            m_Log.Add(m_Tab);

            m_Platform = platform;
            m_Rebuilt  = rebuild;

            return m_WritesScript ? new[] { SCRIPT_WOULD_CHANGE } : Array.Empty<string>();
        }
    }
}
