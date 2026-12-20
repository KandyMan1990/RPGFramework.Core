using NUnit.Framework;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.Modules.Build
{
    internal sealed class WhenADatabaseIsAskedForEveryModule
    {
        private DatabaseModule[] m_Modules;

        [SetUp]
        public void SetUp()
        {
            m_Modules = ModuleDatabaseScenes.Find(new TwoModuleDatabase());
        }

        [Test]
        public void ThenEachModuleItNamesIsFound()
        {
            Assert.AreEqual(2, m_Modules.Length);
        }

        [Test]
        public void ThenEachIsFoundUnderItsId()
        {
            Assert.AreEqual(TwoModuleDatabase.FIELD, m_Modules[0].Id);
            Assert.AreEqual(TwoModuleDatabase.MENU, m_Modules[1].Id);
        }

        [Test]
        public void ThenEachKeepsItsScene()
        {
            Assert.AreEqual("FieldModule", m_Modules[0].Definition.Scene);
            Assert.AreEqual("MenuModule", m_Modules[1].Definition.Scene);
        }
    }
}
