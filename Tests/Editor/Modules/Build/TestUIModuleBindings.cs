using RPGFramework.DI;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Modules.Build
{
    [RequireComponent(typeof(PanelRenderer))]
    internal sealed class TestUIModuleBindings : IModuleBindings
    {
        void IModuleBindings.Bind(IDIContainer sceneContainer)
        {
        }
    }
}
