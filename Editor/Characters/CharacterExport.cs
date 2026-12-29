using System;
using System.Collections.Generic;
using System.IO;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor.Dialogue;
using RPGFramework.Hashing;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Writes the project's character database to the file a player reads (<see cref="CharacterFile" />), and tells whether
    /// the file on disk holds the database as it is now, which the build check refuses it for not doing.
    /// </summary>
    internal static class CharacterExport
    {
        internal const string FILE_PATH = "Assets/StreamingAssets/" + CharacterFile.FILE_NAME;
        internal const string TITLE     = "Character Database";

        /// <summary>The paths of the project's character databases, of which there should be one or none.</summary>
        internal static string[] ProjectDatabasePaths()
        {
            return DatabaseExport.ProjectDatabasePaths<CharacterDatabaseAsset>();
        }

        /// <summary>Every character of the project's character databases.</summary>
        internal static IReadOnlyList<CharacterEntry> ProjectCharacters()
        {
            List<CharacterEntry> characters = new List<CharacterEntry>();
            string[]             paths      = ProjectDatabasePaths();

            for (int i = 0; i < paths.Length; i++)
            {
                characters.AddRange(AssetDatabase.LoadAssetAtPath<CharacterDatabaseAsset>(paths[i]).Characters);
            }

            return characters;
        }

        /// <summary>What stops the database being exported in this project, checked against its classes and its text.</summary>
        internal static string[] ProjectProblems(CharacterDatabaseAsset database)
        {
            return Problems(database, ClassExport.ProjectClassNames(), new MenuTextValidator());
        }

        /// <summary>What stops the database being exported, a character in a class the game lacks among it; empty when nothing does.</summary>
        internal static string[] Problems(CharacterDatabaseAsset database, IReadOnlyList<string> classes, ISheetTexts texts)
        {
            List<string>                  problems   = new List<string>();
            IReadOnlyList<CharacterEntry> characters = database.Characters;

            for (int i = 0; i < characters.Count; i++)
            {
                CharacterEntry character = characters[i];

                if (!DatabaseExport.AddNameProblem(problems, "Character", character.Name, i, IndexOf(characters, character.Name)))
                {
                    continue;
                }

                DatabaseExport.AddKeyProblem(problems, character.Name, "name key", character.NameKey, texts);

                if (!string.IsNullOrEmpty(character.Class) && !DatabaseExport.Holds(classes, character.Class))
                {
                    problems.Add($"{character.Name} is in the class {character.Class}, which the {ClassExport.TITLE} lacks");
                }
            }

            return problems.ToArray();
        }

        /// <summary>
        /// Everything the file holds but the portraits' pixels: each character's name with where their portrait came from,
        /// then the characters. Two files with the same description were written from the same database and portraits.
        /// </summary>
        internal static byte[] Describe(CharacterDatabaseAsset database, IIconEncoder portraits)
        {
            return Describe(database.Characters, portraits);
        }

        /// <summary>The file a player reads: the description, then each character's portrait.</summary>
        internal static byte[] Write(CharacterDatabaseAsset database, IIconEncoder portraits)
        {
            return Write(database.Characters, portraits);
        }

        /// <summary>Whether a file was written from the database and its portraits as they are now, by this version.</summary>
        internal static bool IsCurrent(byte[] file, CharacterDatabaseAsset database, IIconEncoder portraits)
        {
            return DatabaseExport.IsCurrent(file, CharacterFile.VERSION, Describe(database, portraits));
        }

        /// <summary>Whether the project's file holds the database as it is now; no file holds one with problems.</summary>
        internal static bool IsExported(CharacterDatabaseAsset database)
        {
            return File.Exists(FILE_PATH) && ProjectProblems(database).Length == 0 && IsCurrent(File.ReadAllBytes(FILE_PATH), database, new IconEncoder());
        }

        /// <summary>Writes the project's file, only when what it holds would change; true when it was written.</summary>
        internal static bool Export(CharacterDatabaseAsset database)
        {
            return DatabaseExport.WriteIfChanged(FILE_PATH, Write(database, new IconEncoder()));
        }

        /// <summary>Whether the project's file holds no characters, as a project with no Character Database ships.</summary>
        internal static bool IsEmptyExported()
        {
            byte[] empty = Describe(Array.Empty<CharacterEntry>(), new IconEncoder());

            return File.Exists(FILE_PATH) && DatabaseExport.IsCurrent(File.ReadAllBytes(FILE_PATH), CharacterFile.VERSION, empty);
        }

        /// <summary>Writes a file of no characters, only where it holds something else; true when it was written.</summary>
        internal static bool ExportEmpty()
        {
            return DatabaseExport.WriteIfChanged(FILE_PATH, Write(Array.Empty<CharacterEntry>(), new IconEncoder()));
        }

        private static byte[] Describe(IReadOnlyList<CharacterEntry> characters, IIconEncoder portraits)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteIcons(writer, Names(characters), Portraits(characters), portraits);

            for (int i = 0; i < characters.Count; i++)
            {
                CharacterEntry character = characters[i];

                writer.Write(Fnv1a64.Hash(character.Name));
                writer.Write(DatabaseExport.HashOrNone(character.NameKey));
                writer.Write(DatabaseExport.SheetHashOrNone(character.NameKey));
                writer.Write(DatabaseExport.HashOrNone(character.Class));
            }

            writer.Flush();

            return stream.ToArray();
        }

        private static byte[] Write(IReadOnlyList<CharacterEntry> characters, IIconEncoder portraits)
        {
            byte[] description = Describe(characters, portraits);

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            DatabaseExport.WriteHeader(writer, CharacterFile.VERSION, description);
            DatabaseExport.WriteIconImages(writer, Portraits(characters), portraits);

            writer.Flush();

            return stream.ToArray();
        }

        private static ulong[] Names(IReadOnlyList<CharacterEntry> characters)
        {
            ulong[] names = new ulong[characters.Count];

            for (int i = 0; i < characters.Count; i++)
            {
                names[i] = Fnv1a64.Hash(characters[i].Name);
            }

            return names;
        }

        private static Sprite[] Portraits(IReadOnlyList<CharacterEntry> characters)
        {
            Sprite[] portraits = new Sprite[characters.Count];

            for (int i = 0; i < characters.Count; i++)
            {
                portraits[i] = characters[i].Portrait;
            }

            return portraits;
        }

        private static int IndexOf(IReadOnlyList<CharacterEntry> characters, string name)
        {
            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i].Name == name)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
