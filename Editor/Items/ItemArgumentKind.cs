namespace RPGFramework.Core.Editor
{
    /// <summary>What an effect reads from one of an item's arguments: nothing, a number, or a name, written as its hash.</summary>
    internal enum ItemArgumentKind
    {
        None   = 0,
        Number = 1,
        Name   = 2
    }
}
