namespace RPGFramework.Core.Editor
{
    /// <summary>The editor's compile of the project's scripts, which the exports ask for once every one has run.</summary>
    internal interface IScriptCompilation
    {
        /// <summary>Asks the editor to compile the scripts once the current call returns.</summary>
        void Request();
    }
}
