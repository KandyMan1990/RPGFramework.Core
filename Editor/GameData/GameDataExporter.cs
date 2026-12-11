using System;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Runs exports in the order given. One with problems, or one that throws, is refused, and the rest still run, as each
    /// checks what it reads. A script any of them wrote is compiled once all have run, as a bundle built after it would
    /// drop the compile its write started.
    /// </summary>
    internal sealed class GameDataExporter
    {
        private readonly IScriptCompilation m_Compilation;

        internal GameDataExporter(IScriptCompilation compilation)
        {
            m_Compilation = compilation;
        }

        /// <param name="exports">The exports to run, in order.</param>
        /// <param name="rebuild">Whether each builds afresh what an earlier export left to be reused, as Rebuild All asks.</param>
        internal GameDataExportReport Run(IGameDataExport[] exports, bool rebuild)
        {
            GameDataExportResult[] results     = new GameDataExportResult[exports.Length];
            bool                   wroteScript = false;

            for (int i = 0; i < exports.Length; i++)
            {
                IGameDataExport export   = exports[i];
                string[]        problems = export.Problems;

                if (problems.Length == 0)
                {
                    try
                    {
                        wroteScript |= export.Export(rebuild);
                    }
                    catch (Exception exception)
                    {
                        Debug.LogException(exception);

                        problems = new[] { exception.Message };
                    }
                }

                results[i] = new GameDataExportResult(export.Tab, problems);
            }

            if (wroteScript)
            {
                m_Compilation.Request();
            }

            return new GameDataExportReport(results);
        }
    }
}
