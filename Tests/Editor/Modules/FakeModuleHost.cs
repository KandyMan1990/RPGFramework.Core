using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RPGFramework.Core.SharedTypes;

namespace RPGFramework.Core.Tests.Modules
{
    /// <summary>A host whose loads and unloads complete at once, writing what it is asked to do, and its modules', to a log.</summary>
    internal sealed class FakeModuleHost : IModuleHost
    {
        private readonly List<string> m_Log;

        private bool   m_RevealsOvertaken;
        private Action m_OnExit;

        internal FakeModuleHost()
        {
            m_Log              = new List<string>();
            m_RevealsOvertaken = false;
            m_OnExit           = null;
        }

        internal IReadOnlyList<string> Log => m_Log;

        /// <summary>Every reveal from now on ends with a module's own cover taking over, as a field jumping does.</summary>
        internal void OvertakeReveals()
        {
            m_RevealsOvertaken = true;
        }

        /// <summary>What every module does as it exits, from now on.</summary>
        internal void AsModulesExit(Action action)
        {
            m_OnExit = action;
        }

        internal void ClearLog()
        {
            m_Log.Clear();
        }

        Task<StackedModule> IModuleHost.LoadAsync(byte moduleId, bool alone)
        {
            m_Log.Add($"load {moduleId} {(alone ? "alone" : "beside")}");

            StackedModule stacked = new StackedModule(moduleId, new FakeModule(moduleId, this), default, null);

            return Task.FromResult(stacked);
        }

        Task IModuleHost.UnloadAsync(StackedModule module, bool unloadScene)
        {
            m_Log.Add($"unload {module.ModuleId} {(unloadScene ? "scene" : "container")}");

            return Task.CompletedTask;
        }

        Task IModuleHost.CoverAsync(ModuleChange change)
        {
            m_Log.Add("cover");

            return Task.CompletedTask;
        }

        Task<bool> IModuleHost.RevealAsync(ModuleChange change)
        {
            m_Log.Add(m_RevealsOvertaken ? "reveal overtaken" : "reveal");

            return Task.FromResult(!m_RevealsOvertaken);
        }

        private sealed class FakeModule : IModule
        {
            private readonly byte           m_ModuleId;
            private readonly FakeModuleHost m_Host;

            internal FakeModule(byte moduleId, FakeModuleHost host)
            {
                m_ModuleId = moduleId;
                m_Host     = host;
            }

            Task IModule.OnEnterAsync(byte entry)
            {
                return Record($"enter {entry}");
            }

            Task IModule.OnExitAsync()
            {
                Task recorded = Record("exit");

                m_Host.m_OnExit?.Invoke();

                return recorded;
            }

            Task IModule.OnSuspendAsync()
            {
                return Record("suspend");
            }

            Task IModule.OnResumeAsync()
            {
                return Record("resume");
            }

            void IModule.OnRevealed()
            {
                Record("revealed");
            }

            private Task Record(string call)
            {
                m_Host.m_Log.Add($"{m_ModuleId} {call}");

                return Task.CompletedTask;
            }
        }
    }
}
