using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>Sheets holding every key but one.</summary>
    internal sealed class EveryKeyBut : ISheetKeys
    {
        private readonly string m_Missing;

        internal EveryKeyBut(string missing)
        {
            m_Missing = missing;
        }

        bool ISheetKeys.Holds(string key) => key != m_Missing;
    }
}
