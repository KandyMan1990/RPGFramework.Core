using System;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Makes what most of the Game Data window's sections show: the project's asset of a type through its own
    /// inspector, Create where the project has none, and a picker above the inspector where it has several.
    /// </summary>
    public interface IProjectAssetInspectorFactory
    {
        /// <param name="assetType">The asset's type, internal or not.</param>
        /// <param name="title">What the author calls it, such as Enemy Database.</param>
        VisualElement Create(Type assetType, string title);
    }
}
