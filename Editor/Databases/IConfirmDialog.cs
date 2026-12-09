namespace RPGFramework.Core.Editor
{
    /// <summary>A question the author answers before something is done, as Delete asks of an entry something names.</summary>
    internal interface IConfirmDialog
    {
        /// <summary>Whether the author chose <paramref name="ok" /> over Cancel.</summary>
        bool Confirm(string title, string message, string ok);
    }
}
