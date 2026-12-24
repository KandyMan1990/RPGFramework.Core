using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Makes the export of another package's database, or a game's, as Core's own are exported: the project's one asset of a
    /// type, written to a file in <c>Assets/StreamingAssets</c>.
    /// </summary>
    public interface IDatabaseFileExportFactory
    {
        /// <summary>The export of the project's one <typeparamref name="T" />.</summary>
        /// <param name="title">What the database is called where a project has several, such as Tutorial Database.</param>
        /// <param name="fileName">The file's name, such as <c>Tutorials.bin</c>.</param>
        /// <param name="findProblems">What stops a database being exported.</param>
        /// <param name="write">The file a database makes, the same each time while nothing changes.</param>
        IDatabaseFileExport Create<T>(string title, string fileName, Func<T, string[]> findProblems, Func<T, byte[]> write) where T : ScriptableObject;
    }
}
