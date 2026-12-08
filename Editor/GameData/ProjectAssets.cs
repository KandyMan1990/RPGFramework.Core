using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Editor
{
    /// <summary>The project's assets through the asset database.</summary>
    internal sealed class ProjectAssets : IProjectAssets
    {
        private const string FOLDER = "Assets";

        private const string FRAMEWORK_FOLDER_NAME = "RPG Framework";
        private const string EDITOR_FOLDER_NAME    = "Editor";

        /// <summary>Where a new asset a player can load goes, so every project finds its game data in one place.</summary>
        private const string FRAMEWORK_FOLDER = FOLDER + "/" + FRAMEWORK_FOLDER_NAME;

        /// <summary>Where a new asset only the editor reads goes, its type in an editor assembly.</summary>
        private const string EDITOR_FOLDER = FRAMEWORK_FOLDER + "/" + EDITOR_FOLDER_NAME;

        string[] IProjectAssets.PathsOf(Type type)
        {
            // A search by type name also finds a type of that name in another namespace.
            string[] guids = AssetDatabase.FindAssets("t:" + type.Name, new[] { FOLDER });

            int count = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                if (IsOfType(guids[i], type))
                {
                    count++;
                }
            }

            string[] paths = new string[count];
            int      next  = 0;

            for (int i = 0; i < guids.Length; i++)
            {
                if (IsOfType(guids[i], type))
                {
                    paths[next++] = AssetDatabase.GUIDToAssetPath(guids[i]);
                }
            }

            Array.Sort(paths, string.CompareOrdinal);

            return paths;
        }

        Object IProjectAssets.Load(string path, Type type) => AssetDatabase.LoadAssetAtPath(path, type);

        void IProjectAssets.Create(Type type, string title) => CreateNew(type, title);

        /// <summary>
        /// Creates an asset of the type in <see cref="FRAMEWORK_FOLDER" />, or <see cref="EDITOR_FOLDER" /> where a player
        /// could not load it, named as its create menu names it, or by its title where it has none; a name already taken
        /// is given a number.
        /// </summary>
        internal static void CreateNew(Type type, string title)
        {
            bool   shipped = PlayerAssemblies.Include(type);
            string folder  = shipped ? FRAMEWORK_FOLDER : EDITOR_FOLDER;

            AddFolder(FOLDER, FRAMEWORK_FOLDER_NAME);

            if (!shipped)
            {
                AddFolder(FRAMEWORK_FOLDER, EDITOR_FOLDER_NAME);
            }

            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{FileName(type, title)}.asset");

            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance(type), path);
            AssetDatabase.SaveAssets();
        }

        private static void AddFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name))
            {
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static string FileName(Type type, string title)
        {
            CreateAssetMenuAttribute menu = type.GetCustomAttribute<CreateAssetMenuAttribute>();

            return string.IsNullOrEmpty(menu?.fileName) ? title : menu.fileName;
        }

        private static bool IsOfType(string guid, Type type) => AssetDatabase.GetMainAssetTypeAtPath(AssetDatabase.GUIDToAssetPath(guid)) == type;
    }
}
