using System;
using System.IO;
using RPGFramework.Core.Editor;

namespace RPGFramework.Core.Tests.GameData
{
    /// <summary>A temporary folder of bundles, each a file and its manifest as Unity writes them, with a <c>.meta</c> beside both.</summary>
    internal sealed class TestBundleFolder
    {
        private readonly string             m_Path;
        private readonly IAssetBundleFolder m_Folder;

        internal TestBundleFolder()
        {
            m_Path   = Path.Combine(Path.GetTempPath(), "RPGFramework.Core.Tests." + Guid.NewGuid().ToString("N"));
            m_Folder = new AssetBundleFolder();

            Directory.CreateDirectory(m_Path);
        }

        internal string[] Files
        {
            get
            {
                string[] files = Directory.GetFiles(m_Path);

                for (int i = 0; i < files.Length; i++)
                {
                    files[i] = Path.GetFileName(files[i]);
                }

                Array.Sort(files, StringComparer.Ordinal);

                return files;
            }
        }

        internal void Add(string bundle, string manifest)
        {
            Write(bundle, string.Empty);
            Write(bundle + ".meta", string.Empty);
            Write(bundle + ".manifest", manifest);
            Write(bundle + ".manifest.meta", string.Empty);
        }

        internal string Manifest(string bundle) => File.ReadAllText(Path.Combine(m_Path, bundle + ".manifest"));

        internal bool Tidy(params string[] bundles) => m_Folder.Tidy(m_Path, bundles);

        internal void Delete()
        {
            Directory.Delete(m_Path, true);
        }

        private void Write(string name, string text)
        {
            File.WriteAllText(Path.Combine(m_Path, name), text);
        }
    }
}
