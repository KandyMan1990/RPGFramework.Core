using System.Collections.Generic;
using RPGFramework.Core.Databases;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="ClassDatabaseAsset" />: its classes master–detail, Delete's question listing each character
    /// in one, and its export through the Game Data window's own.
    /// </summary>
    [CustomEditor(typeof(ClassDatabaseAsset))]
    internal sealed class ClassDatabaseAssetEditor : UnityEditor.Editor
    {
        private const string NEW_NAME = "NewClass";

        private const string EXPORTED = "The file holds these classes as they are.";
        private const string STALE    = "The file is out of date: play mode reads it as it was last exported, and a build refuses it.";

        public override VisualElement CreateInspectorGUI()
        {
            VisualElement root = DatabaseInspector.Create(serializedObject, ClassDatabaseAsset.CLASSES, ClassEntry.NAME, NEW_NAME, CharactersIn);

            root.Add(new ExportPanel(serializedObject, new ClassFileExport(), EXPORTED, STALE,
                                     $"Write the classes and what each of their levels takes to {ClassExport.FILE_PATH}, which play mode and a build read", new ScriptCompilation()));

            return root;
        }

        private static string[] CharactersIn(string className)
        {
            IReadOnlyList<CharacterDefinition> characters = ClassExport.ProjectCharacters();
            List<string>                       names      = new List<string>();

            for (int i = 0; i < characters.Count; i++)
            {
                if (characters[i].Class == className)
                {
                    names.Add("the character " + characters[i].Name);
                }
            }

            return names.ToArray();
        }
    }
}
