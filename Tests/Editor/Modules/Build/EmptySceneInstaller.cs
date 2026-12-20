using RPGFramework.DI;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class EmptySceneInstaller : SceneInstallerBase
    {
        public override void InstallBindings(IDIContainer container)
        {
        }
    }
}
