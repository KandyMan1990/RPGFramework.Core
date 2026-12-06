using System.Collections.Generic;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>The characters a test's project would hold, in place of reading its character databases.</summary>
    internal sealed class FakeCharacterNames : ICharacterNames
    {
        private readonly string[] m_Names;

        internal FakeCharacterNames(string[] names)
        {
            m_Names = names;
        }

        IReadOnlyList<string> ICharacterNames.Names => m_Names;
    }
}
