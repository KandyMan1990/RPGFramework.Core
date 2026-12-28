using System.Diagnostics;
using UnityEngine;

namespace RPGFramework.Core.Databases
{
    /// <summary>
    /// Marks a <c>string</c> as a class's name, which the inspector offers as a list of the project's classes, empty for
    /// none. Left out of a player build: only the editor reads it.
    /// </summary>
    [Conditional("UNITY_EDITOR")]
    internal sealed class ClassNameAttribute : PropertyAttribute
    {
    }
}
