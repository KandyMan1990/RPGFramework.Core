using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class WhenAModulesSceneIsNotBuilt
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            string[] built = { "Assets/Scenes/Entry Point.unity", "Assets/Scenes/MenuModule.unity" };

            m_Problems = new List<string>();

            ModuleScenesCheck.CheckBuild(ModuleSceneParts.Named("FieldModule"), built, m_Problems);
        }

        [Test]
        public void ThenOneProblemIsReported()
        {
            Assert.AreEqual(1, m_Problems.Count);
        }

        [Test]
        public void ThenItNamesTheScene()
        {
            StringAssert.Contains("[FieldModule]", m_Problems[0]);
        }
    }
}
