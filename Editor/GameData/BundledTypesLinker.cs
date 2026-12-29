using System;
using System.IO;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.UnityLinker;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Keeps in a player what only its asset bundles use. Unity strips from a player whatever nothing in the build names, and
    /// looks in no bundle, so a component only a field or a song's bundle holds could be missing there and never in the
    /// editor. Unity asks this as the player is stripped, after the exports have written every bundle; one that strips
    /// nothing, as Mono's by default, never asks.
    /// </summary>
    internal sealed class BundledTypesLinker : IUnityLinkerProcessor
    {
        private const string MANIFESTS = "*.manifest";
        private const string FOLDER    = "Library/RPGFramework";
        private const string FILE      = "BundledTypes.xml";

        int IOrderedCallback.callbackOrder => 0;

        string IUnityLinkerProcessor.GenerateAdditionalLinkXmlFile(BuildReport report, UnityLinkerBuildPipelineData data)
        {
            string path = Path.GetFullPath(Path.Combine(FOLDER, FILE));

            Directory.CreateDirectory(FOLDER);
            File.WriteAllText(path, BundledTypes.LinkXml(Manifests(Application.streamingAssetsPath), new UnityTypes()));

            return path;
        }

        private static string[] Manifests(string folder)
        {
            if (!Directory.Exists(folder))
            {
                return Array.Empty<string>();
            }

            string[] files     = Directory.GetFiles(folder, MANIFESTS, SearchOption.AllDirectories);
            string[] manifests = new string[files.Length];

            for (int i = 0; i < manifests.Length; i++)
            {
                manifests[i] = File.ReadAllText(files[i]);
            }

            return manifests;
        }
    }
}
