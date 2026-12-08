using System.Collections.Generic;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>The editor's compile, writing to the exports' shared log when asked for, so its place among them shows.</summary>
    internal sealed class FakeScriptCompilation : IScriptCompilation
    {
        internal const string REQUESTED = "Compile";

        private readonly List<string> m_Log;

        internal FakeScriptCompilation(List<string> log)
        {
            m_Log = log;
        }

        void IScriptCompilation.Request()
        {
            m_Log.Add(REQUESTED);
        }
    }
}
