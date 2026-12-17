using System.Threading.Tasks;
using NUnit.Framework;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Modules
{
    internal sealed class WhenAModuleAsksAsItIsLeft
    {
        private FakeModuleHost    m_Host;
        private ModuleStack       m_Stack;
        private ModuleChangeQueue m_Changes;
        private byte              m_TopAsTheSecondBegan;

        // The host covers at once, so the module is left before the request for it has returned.
        [SetUp]
        public void SetUp()
        {
            m_Host                = new FakeModuleHost();
            m_Stack               = Stacks.WithTwo(m_Host);
            m_Changes             = new ModuleChangeQueue();
            m_TopAsTheSecondBegan = byte.MaxValue;

            m_Host.AsModulesExit(() => m_Changes.RunAsync(OpenAnotherAsync));

            m_Changes.RunAsync(() => m_Stack.ApplyAsync(ModuleChange.Close())).GetAwaiter().GetResult();
        }

        [Test]
        public void ThenItsChangeWaitsForTheOneUnderWay()
        {
            Assert.AreEqual("cover, 1 exit, unload 1 scene, 0 resume, reveal, 0 revealed, "
                            + "cover, 0 suspend, load 2 beside, 2 enter 0, reveal, 2 revealed", Stacks.Steps(m_Host));
        }

        [Test]
        public void ThenItsChangeBeginsFromTheModuleOnTopByThen()
        {
            Assert.AreEqual(0, m_TopAsTheSecondBegan);
        }

        private Task OpenAnotherAsync()
        {
            m_TopAsTheSecondBegan = m_Stack.TopModuleId;

            return m_Stack.ApplyAsync(ModuleChange.Over(2));
        }
    }
}
