using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class WhenAModuleScenesUIHasNoPanelSettings
    {
        private ModuleSceneParts m_Scene;
        private List<string>     m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Scene    = new ModuleSceneParts();
            m_Problems = new List<string>();

            m_Scene.AddBindingsNeedingUI();
            m_Scene.AddUI(true, false);
            m_Scene.AddInstaller(true);

            ModuleScenesCheck.CheckScene("MenuModule", m_Scene.Bindings, m_Scene.Installer, m_Scene.UI, ModuleSceneParts.Named("MenuModule"), m_Problems);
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
        public void ThenItSaysWhatIsMissing()
        {
            StringAssert.Contains("no Panel Settings", m_Problems[0]);
        }
    }
}
