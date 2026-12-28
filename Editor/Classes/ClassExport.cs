using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Hashing;
using UnityEditor;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's class database to the file a player reads (<see cref="ClassFile" />), and tells whether the file
    /// on disk holds the database as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class ClassExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + ClassFile.FILE_NAME;
        internal const string TITLE     = "Class Database";

        /// <summary>The paths of the project's class databases, of which there should be one or none.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<ClassDatabaseAsset>();
        }

        /// <summary>Every character of the project's character databases, whose entries name the classes.</summary>
        internal static IReadOnlyList<CharacterDefinition> ProjectCharacters()
        {
            List<CharacterDefinition> characters = new List<CharacterDefinition>();
            string[]                  paths      = DatabaseExport.ProjectDatabasePaths<CharacterDatabase>();

            for (int i = 0; i < paths.Length; i++)
            {
                CharacterDatabase database = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(paths[i]);

                characters.AddRange(database.Characters);
            }

            return characters;
        }

        /// <summary>What stops the database being exported in this project, checked against its characters.</summary>
        internal static string[] ProjectProblems(ClassDatabaseAsset database)
        {
            return Problems(database, ProjectCharacters());
        }

        /// <summary>What stops the database being exported, a character in a class it lacks among it; empty when nothing does.</summary>
        internal static string[] Problems(ClassDatabaseAsset database, IReadOnlyList<CharacterDefinition> characters)
        {
            List<string>              problems = new List<string>();
            IReadOnlyList<ClassEntry> classes  = database.Classes;

            for (int i = 0; i < classes.Count; i++)
            {
                ClassEntry entry = classes[i];

                if (!DatabaseExport.AddNameProblem(problems, "Class", "Classes", entry.Name, i, IndexOf(classes, entry.Name)))
                {
                    continue;
                }

                ExperienceTable.Make(entry.Experience, entry.LastLevel, out string problem);

                if (problem != null)
                {
                    problems.Add($"{entry.Name}'s levels: {problem}");
                }
            }

            for (int i = 0; i < characters.Count; i++)
            {
                string name = characters[i].Class;

                if (!string.IsNullOrEmpty(name) && IndexOf(classes, name) < 0)
                {
                    problems.Add($"{characters[i].Name} is in the class {name}, which the Class Database lacks");
                }
            }

            return problems.ToArray();
        }

        /// <summary>Everything the file holds after its header. Two files with the same description hold the same classes.</summary>
        internal static byte[] Describe(ClassDatabaseAsset database) => Describe(database.Classes);

        /// <summary>The file a player reads.</summary>
        internal static byte[] Write(ClassDatabaseAsset database) => Write(database.Classes);

        /// <summary>Whether a file was written from the database as it is now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, ClassDatabaseAsset database)
        {
            return DatabaseExport.IsCurrent(file, ClassFile.VERSION, Describe(database));
        }

        /// <summary>Whether the project's file holds the database as it is now; no file holds one with problems.</summary>
        internal static bool IsExported(ClassDatabaseAsset database)
        {
            return File.Exists(FILE_PATH) && ProjectProblems(database).Length == 0 && IsCurrent(File.ReadAllBytes(FILE_PATH), database);
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(ClassDatabaseAsset database)
        {
            return DatabaseExport.WriteIfChanged(FILE_PATH, Write(database));
        }

        /// <summary>Whether the project's file holds no classes, as a project with no Class Database ships.</summary>
        internal static bool IsEmptyExported()
        {
            byte[] empty = Describe(Array.Empty<ClassEntry>());

            return File.Exists(FILE_PATH) && DatabaseExport.IsCurrent(File.ReadAllBytes(FILE_PATH), ClassFile.VERSION, empty);
        }

        /// <summary>Writes a file of no classes, only where it holds something else; true when it was written.</summary>
        internal static bool ExportEmpty()
        {
            return DatabaseExport.WriteIfChanged(FILE_PATH, Write(Array.Empty<ClassEntry>()));
        }

        private static byte[] Describe(IReadOnlyList<ClassEntry> classes)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write((ushort)classes.Count);

            for (int i = 0; i < classes.Count; i++)
            {
                uint[] totals = ExperienceTable.Make(classes[i].Experience, classes[i].LastLevel, out string _);

                writer.Write(Fnv1a64.Hash(classes[i].Name));
                writer.Write((ushort)(totals.Length + 1));

                for (int level = 0; level < totals.Length; level++)
                {
                    writer.Write(totals[level]);
                }
            }

            writer.Flush();

            return stream.ToArray();
        }

        private static byte[] Write(IReadOnlyList<ClassEntry> classes)
        {
            byte[] description = Describe(classes);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, ClassFile.VERSION, description);

            writer.Flush();

            return stream.ToArray();
        }

        private static int IndexOf(IReadOnlyList<ClassEntry> classes, string name)
        {
            for (int i = 0; i < classes.Count; i++)
            {
                if (classes[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
