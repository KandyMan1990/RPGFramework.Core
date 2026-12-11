using System;
using RPGFramework.Core.Editor;
using RPGFramework.Core.Memory;

namespace RPGFramework.Core.Tests.Databases
{
    /// <summary>One thing reading one variable, by name. Made with arguments, so the map's inspector never finds it.</summary>
    internal sealed class FakeVariableReaders : IVariableReaders
    {
        private readonly string m_Variable;
        private readonly string m_Reader;

        internal FakeVariableReaders(string variable, string reader)
        {
            m_Variable = variable;
            m_Reader   = reader;
        }

        string[] IVariableReaders.ReadersOf(VariableMapAsset map, string variableName, uint variableId) => variableName == m_Variable ? new[] { m_Reader } : Array.Empty<string>();
    }
}
