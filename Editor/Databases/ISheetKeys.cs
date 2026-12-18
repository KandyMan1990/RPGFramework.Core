namespace RPGFramework.Core.Editor
{
    /// <summary>Whether a localisation sheet holds a key, written <c>Sheet/Key</c>, as a database's keys are checked.</summary>
    internal interface ISheetKeys
    {
        bool Holds(string key);
    }
}
