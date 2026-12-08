using System;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>Makes the project's asset of a type through its own inspector, for another package's section.</summary>
    public sealed class ProjectAssetInspectorFactory : IProjectAssetInspectorFactory
    {
        VisualElement IProjectAssetInspectorFactory.Create(Type assetType, string title) => new ProjectAssetInspector(assetType, title);
    }
}
