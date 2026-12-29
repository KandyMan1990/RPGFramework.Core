using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Every type a project's asset bundles hold, read from the manifest Unity leaves beside each: the scripts, the classes
    /// only their data names, as a SerializeReference field does, and the engine's own.
    /// </summary>
    internal static class BundledTypes
    {
        private const string ENGINE_CLASS = "- Class: ";
        private const string SCRIPT       = "  Script: {fileID: ";
        private const string GUID         = ", guid: ";
        private const string ASSEMBLY     = "- AssemblyName: ";
        private const string CLASS        = "  ClassName: ";

        /// <summary>The types as Unity's linker is told to keep them, each once and in order, so what is unchanged links nothing again.</summary>
        /// <param name="manifests">The text of each bundle's manifest.</param>
        /// <param name="unity">What the manifests' numbers and GUIDs are.</param>
        /// <returns>A link.xml's text, which names nothing where there are no manifests.</returns>
        internal static string LinkXml(string[] manifests, IUnityTypes unity)
        {
            SortedDictionary<string, SortedSet<string>> kept = new SortedDictionary<string, SortedSet<string>>(StringComparer.Ordinal);
            HashSet<string>                             read = new HashSet<string>();

            for (int i = 0; i < manifests.Length; i++)
            {
                string[] lines    = manifests[i].Split('\n');
                string   assembly = null;

                for (int j = 0; j < lines.Length; j++)
                {
                    string line = lines[j].TrimEnd('\r');

                    if (line.StartsWith(ASSEMBLY, StringComparison.Ordinal))
                    {
                        assembly = line.Substring(ASSEMBLY.Length);
                    }
                    else if (line.StartsWith(CLASS, StringComparison.Ordinal))
                    {
                        Keep(kept, assembly, line.Substring(CLASS.Length));
                    }
                    else if (line.StartsWith(ENGINE_CLASS, StringComparison.Ordinal) && read.Add(line))
                    {
                        Keep(kept, unity.OfClass(int.Parse(line.Substring(ENGINE_CLASS.Length))));
                    }
                    else if (line.StartsWith(SCRIPT, StringComparison.Ordinal) && read.Add(line))
                    {
                        Keep(kept, Script(line, unity));
                    }
                }
            }

            return Written(kept);
        }

        private static Type Script(string line, IUnityTypes unity)
        {
            int guid  = line.IndexOf(GUID, StringComparison.Ordinal);
            int start = guid + GUID.Length;
            int end   = line.IndexOf(',', start);

            return unity.OfScript(line.Substring(start, end - start), long.Parse(line.Substring(SCRIPT.Length, guid - SCRIPT.Length)));
        }

        private static void Keep(SortedDictionary<string, SortedSet<string>> kept, Type type)
        {
            if (type != null)
            {
                Keep(kept, type.Assembly.GetName().Name, type.FullName);
            }
        }

        private static void Keep(SortedDictionary<string, SortedSet<string>> kept, string assembly, string type)
        {
            if (!kept.TryGetValue(assembly, out SortedSet<string> types))
            {
                types = new SortedSet<string>(StringComparer.Ordinal);
                kept.Add(assembly, types);
            }

            // The linker names a nested type Outer/Inner, as a manifest does, where C# has Outer+Inner.
            types.Add(type.Replace('+', '/'));
        }

        private static string Written(SortedDictionary<string, SortedSet<string>> kept)
        {
            XElement linker = new XElement("linker");

            foreach (KeyValuePair<string, SortedSet<string>> pair in kept)
            {
                // A bundle can outlive the package its types came from, and the linker stops the build for an assembly it lacks.
                XElement assembly = new XElement("assembly", new XAttribute("fullname", pair.Key), new XAttribute("ignoreIfMissing", "1"));

                foreach (string type in pair.Value)
                {
                    assembly.Add(new XElement("type", new XAttribute("fullname", type), new XAttribute("preserve", "all")));
                }

                linker.Add(assembly);
            }

            return linker.ToString();
        }
    }
}
