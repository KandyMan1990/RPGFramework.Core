namespace RPGFramework.Core.Databases
{
    /// <summary>Whom an item or a spell is used on: no one, as an item that starts a battle is; one member; or every member at once.</summary>
    public enum ItemTarget : byte
    {
        None = 0,
        One  = 1,
        All  = 2
    }
}
