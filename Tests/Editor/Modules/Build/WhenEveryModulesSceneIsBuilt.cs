using System.Collections.Generic;
using NUnit.Framework;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class WhenEveryModulesSceneIsBuilt
    {
        private List<string> m_Problems;

        [SetUp]
        public void SetUp()
        {
            string[] built = { "Assets/Scenes/Entry Point.unity", "Assets/Modules/FieldModule.unity", "Assets/Modules/Menu/MenuModule.unity" };

            DatabaseModule[] modules =
            {
                new DatabaseModule(1, new ModuleDefinition(typeof(IModuleBindings), "FieldModule")),
                new DatabaseModule(2, new ModuleDefinition(typeof(IModuleBindings), "Assets/Modules/Menu/MenuModule"))
            };

            m_Problems = new List<string>();

            ModuleScenesCheck.CheckBuild(modules, built, m_Problems);
        }

        [Test]
        public void ThenNothingIsReported()
        {
            CollectionAssert.IsEmpty(m_Problems);
        }
    }
}
