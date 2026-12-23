using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;
using RPGFramework.DI;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class WhenAModuleSceneHasNoInstaller
    {
        private ModuleSceneParts m_Scene;
        private List<string>     m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Scene    = new ModuleSceneParts();
            m_Problems = new List<string>();

            m_Scene.AddBindings();

            ModuleScenesCheck.CheckScene("FieldModule", m_Scene.Bindings, m_Scene.Installer, m_Scene.UI, ModuleSceneParts.Named("FieldModule"), m_Problems);
        }

        [TearDown]
        public void TearDown()
        {
            m_Scene.Destroy();
        }

        [Test]
        public void ThenOneProblemIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
        }

        [Test]
        public void ThenItNamesTheMissingInstaller()
        {
            StringAssert.Contains(nameof(SceneInstallerMonoBehaviour), m_Problems[0]);
        }
    }
}
