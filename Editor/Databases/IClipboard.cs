namespace RPGFramework.Core.Editor
{
    /// <summary>The system clipboard's text, where a database list's Copy puts entries and its Paste reads them.</summary>
    internal interface IClipboard
    {
        string Text { get; set; }
    }
}
