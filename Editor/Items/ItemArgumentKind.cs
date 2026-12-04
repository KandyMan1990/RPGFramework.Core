namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What an effect reads from one of an item's arguments: nothing, a number, a name, written as its hash, or a yes or
    /// no, written as 1 or 0.
    /// </summary>
    internal enum ItemArgumentKind
    {
        None   = 0,
        Number = 1,
        Name   = 2,
        Toggle = 3
    }
}
