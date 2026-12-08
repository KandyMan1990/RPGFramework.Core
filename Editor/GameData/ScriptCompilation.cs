using UnityEditor.Compilation;

namespace RPGFramework.Core.Editor
{
    /// <summary>The editor's compile, through its compilation pipeline.</summary>
    internal sealed class ScriptCompilation : IScriptCompilation
    {
        void IScriptCompilation.Request()
        {
            CompilationPipeline.RequestScriptCompilation();
        }
    }
}
