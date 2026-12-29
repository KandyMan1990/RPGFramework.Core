using System;
using System.IO;

namespace RPGFramework.Core.Editor
{
    /// <summary>A folder Unity builds asset bundles into, tidied through the file system.</summary>
    public sealed class AssetBundleFolder : IAssetBundleFolder
    {
        private const string MANIFEST = ".manifest";
        private const string META     = ".meta";
        private const string USES     = "\nDependencies:";
        private const string USED     = "- ";

        private static readonly char[] m_Slashes = { '/', '\\' };

        bool IAssetBundleFolder.Tidy(string folder, string[] bundleNames)
        {
            if (!Directory.Exists(folder))
            {
                return false;
            }

            string[] kept = new string[bundleNames.Length];

            for (int i = 0; i < kept.Length; i++)
            {
                kept[i] = bundleNames[i].ToLowerInvariant();
            }

            string[] files   = Directory.GetFiles(folder);
            string   own     = Path.GetFileName(folder);
            bool     changed = false;

            for (int i = 0; i < files.Length; i++)
            {
                string file = files[i];
                string name = Path.GetFileName(file);

                if (name.EndsWith(META, StringComparison.Ordinal))
                {
                    continue;
                }

                bool   isManifest = name.EndsWith(MANIFEST, StringComparison.Ordinal);
                string bundle     = isManifest ? name.Substring(0, name.Length - MANIFEST.Length) : name;

                if (bundle == own || Array.IndexOf(kept, bundle) >= 0)
                {
                    changed |= isManifest && RemoveFolders(file);

                    continue;
                }

                File.Delete(file);
                File.Delete(file + META);

                changed = true;
            }

            return changed;
        }

        private static bool RemoveFolders(string file)
        {
            string manifest = File.ReadAllText(file);
            string without  = WithoutFolders(manifest);

            if (without == manifest)
            {
                return false;
            }

            File.WriteAllText(file, without);

            return true;
        }

        // The bundles one uses end its manifest, a line each: a dash and its path, in quotes where a character in it needs them.
        private static string WithoutFolders(string manifest)
        {
            int uses = manifest.IndexOf(USES, StringComparison.Ordinal);

            if (uses < 0)
            {
                return manifest;
            }

            string[] lines = manifest.Substring(uses).Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                int    name = line.LastIndexOfAny(m_Slashes) + 1;

                if (name == 0 || !line.StartsWith(USED, StringComparison.Ordinal))
                {
                    continue;
                }

                char first = line[USED.Length];
                int  path  = first == '\'' || first == '"' ? USED.Length + 1 : USED.Length;

                lines[i] = line.Substring(0, path) + line.Substring(name);
            }

            return manifest.Substring(0, uses) + string.Join("\n", lines);
        }
    }
}
