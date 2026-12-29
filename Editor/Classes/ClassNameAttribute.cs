using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Marks a <c>string</c> as a class's name, which the inspector offers as a list of the project's classes, empty for
    /// none.
    /// </summary>
    internal sealed class ClassNameAttribute : PropertyAttribute
    {
    }
}
