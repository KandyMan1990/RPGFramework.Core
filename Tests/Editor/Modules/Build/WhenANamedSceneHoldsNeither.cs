using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class WhenANamedSceneHoldsNeither
    {
        private ModuleSceneParts m_Scene;
        private List<string>     m_Problems;

        [SetUp]
        public void SetUp()
        {
            m_Scene    = new ModuleSceneParts();
            m_Problems = new List<string>();

            ModuleScenesCheck.CheckScene("FieldModule", m_Scene.Bindings, m_Scene.Installer, m_Scene.UI, ModuleSceneParts.Named("Assets/Scenes/FieldModule.unity"), m_Problems);
        }

        [TearDown]
        public void TearDown()
        {
            m_Scene.Destroy();
        }

        [Test]
        public void ThenBothAreReported()
        {
            Assert.AreEqual(2, m_Problems.Count);
        }
    }
}
