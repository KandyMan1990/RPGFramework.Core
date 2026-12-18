using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Tooling
{
    /// <summary>Sheets holding every key, for a test whose keys are not what it checks.</summary>
    internal sealed class EveryKey : ISheetKeys
    {
        bool ISheetKeys.Holds(string key) => true;
    }
}
