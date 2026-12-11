using System;
using System.IO;

namespace RPGFramework.Core.Editor
{
    /// <summary>A folder Unity builds asset bundles into, cleared of what is no longer listed.</summary>
    public sealed class AssetBundleFolder : IAssetBundleFolder
    {
        private const string MANIFEST = ".manifest";
        private const string META     = ".meta";

        bool IAssetBundleFolder.DeleteAllBut(string folder, string[] bundleNames)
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
            bool     deleted = false;

            for (int i = 0; i < files.Length; i++)
            {
                string file = files[i];
                string name = Path.GetFileName(file);

                if (name.EndsWith(META, StringComparison.Ordinal))
                {
                    continue;
                }

                string bundle = name.EndsWith(MANIFEST, StringComparison.Ordinal) ? name.Substring(0, name.Length - MANIFEST.Length) : name;

                if (bundle == own || Array.IndexOf(kept, bundle) >= 0)
                {
                    continue;
                }

                File.Delete(file);
                File.Delete(file + META);

                deleted = true;
            }

            return deleted;
        }
    }
}
