using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class WhenTwoModulesRunInAMissingScene
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            string[] built = { "Assets/Scenes/Entry Point.unity" };

            DatabaseModule[] modules =
            {
                new DatabaseModule(1, new ModuleDefinition(typeof(IModuleBindings), "SplashScreenModule")),
                new DatabaseModule(2, new ModuleDefinition(typeof(IModuleBindings), "SplashScreenModule"))
            };

            m_Problems = new List<string>();

            ModuleScenesCheck.CheckBuild(modules, built, m_Problems);
        }

        [Test]
        public void ThenTheSceneIsReportedOnce()
        {
            Assert.AreEqual(1, m_Problems.Count);
        }
    }
}
