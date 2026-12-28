namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What an effect reads from one of an entry's arguments: nothing, a number, a name, written as its hash, a yes or
    /// no, written as 1 or 0, or one of the project's statuses, written as its name's hash, 0 for every one of them.
    /// </summary>
    internal enum EffectArgumentKind
    {
        None   = 0,
        Number = 1,
        Name   = 2,
        Toggle = 3,
        Status = 4
    }
}
