using System;
using System.IO;

namespace RPGFramework.Core.Editor
{
    /// <summary>Makes the export of another package's database.</summary>
    public sealed class DatabaseFileExportFactory : IDatabaseFileExportFactory
    {
        private const string FOLDER = "Assets/StreamingAssets/";

        IDatabaseFileExport IDatabaseFileExportFactory.Create<T>(string title, string fileName, Func<T, string[]> findProblems, Func<T, byte[]> write)
        {
            string path = FOLDER + fileName;

            return new DatabaseFileExport<T>(title,
                                             path,
                                             findProblems,
                                             database => File.Exists(path) && File.ReadAllBytes(path).AsSpan().SequenceEqual(write(database)),
                                             database => DatabaseExport.WriteIfChanged(path, write(database)));
        }
    }
}
