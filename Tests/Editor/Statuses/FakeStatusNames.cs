using System.Collections.Generic;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Statuses
{
    /// <summary>A project with three statuses to name, Berserk, which ends with the battle, Poison and Silence, which has no icon.</summary>
    internal sealed class FakeStatusNames : IStatusNames
    {
        internal const string BERSERK = "Berserk";
        internal const string POISON  = "Poison";
        internal const string SILENCE = "Silence";

        private readonly string[] m_Names;
        private readonly string[] m_Lasting;
        private readonly string[] m_LastingWithoutIcon;

        internal FakeStatusNames()
        {
            m_Names              = new[] { BERSERK, POISON, SILENCE };
            m_Lasting            = new[] { POISON, SILENCE };
            m_LastingWithoutIcon = new[] { SILENCE };
        }

        IReadOnlyList<string> IStatusNames.Names => m_Names;

        IReadOnlyList<string> IStatusNames.Lasting => m_Lasting;

        IReadOnlyList<string> IStatusNames.LastingWithoutIcon => m_LastingWithoutIcon;
    }
}
