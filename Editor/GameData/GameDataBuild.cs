using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Runs every <see cref="IGameDataExport" />'s build half before a player build starts, for the build's platform, in
    /// Export All's order: what is data rewritten where it would change, what is code compared. Anything one refuses
    /// refuses the build, once every one has run. Unity's Clean Build builds afresh what an earlier build left to be
    /// reused, bundles too. It is not a preprocess step, as Unity builds no bundle once a player build has begun.
    /// </summary>
    internal sealed class GameDataBuild : BuildPlayerProcessor
    {
        public override void PrepareForBuild(BuildPlayerContext buildPlayerContext)
        {
            BuildPlayerOptions options  = buildPlayerContext.BuildPlayerOptions;
            IGameDataExport[]  exports  = GameDataExports.Find();
            bool               rebuild  = (options.options & BuildOptions.CleanBuildCache) != 0;
            string[]           refusals = Refusals(exports, options.target, rebuild);

            if (refusals.Length > 0)
            {
                throw new BuildFailedException($"The Game Data window's exports refuse the build ({refusals.Length}):\n  {string.Join("\n  ", refusals)}");
            }
        }

        /// <summary>Runs each export's build half in turn, every one even after another has refused or thrown.</summary>
        /// <returns>What refused, each after its tab's name; empty when nothing did.</returns>
        internal static string[] Refusals(IGameDataExport[] exports, BuildTarget platform, bool rebuild)
        {
            List<string> refusals = new List<string>();

            for (int i = 0; i < exports.Length; i++)
            {
                IGameDataExport export = exports[i];
                string[]        refused;

                try
                {
                    refused = export.BuildForPlayer(platform, rebuild);
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);

                    refused = new[] { exception.Message };
                }

                for (int j = 0; j < refused.Length; j++)
                {
                    refusals.Add($"{export.Tab}: {refused[j]}");
                }
            }

            return refusals.ToArray();
        }
    }
}
