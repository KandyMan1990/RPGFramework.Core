using System;
using System.IO;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A list of assets in a serialized array, each named by its file: Add makes one through the factory beside the
    /// asset before it, Duplicate copies the file under a free name, and Remove takes it off the list, keeping the file.
    /// The chosen asset's own inspector shows beside the list, or for a prefab, Open Prefab.
    /// </summary>
    internal sealed class ListedAssets : IEntryList
    {
        private const string NONE           = "(none)";
        private const string REMOVE         = "Remove";
        private const string REMOVE_ONE     = "Remove ";
        private const string REMOVE_SEVERAL = "Remove these ";
        private const string FROM_LIST      = " from the list?";
        private const string KEPT_ONE       = "\n\nIts asset is kept; whatever names it will find nothing.";
        private const string KEPT_SEVERAL   = " assets from the list?\n\nTheir files are kept; whatever names them will find nothing.";
        private const string OPEN_PREFAB    = "Open Prefab";
        private const string ROOT           = "Assets";

        private readonly SerializedObject    m_SerializedObject;
        private readonly string              m_Path;
        private readonly string              m_Reference;
        private readonly IListedAssetFactory m_Factory;

        /// <param name="serializedObject">The list's owner's.</param>
        /// <param name="path">The array, a field of the owner.</param>
        /// <param name="reference">The asset within each element, relative to it; empty where the element is the asset.</param>
        /// <param name="factory">What Add makes.</param>
        internal ListedAssets(SerializedObject serializedObject, string path, string reference, IListedAssetFactory factory)
        {
            m_SerializedObject = serializedObject;
            m_Path             = path;
            m_Reference        = reference;
            m_Factory          = factory;
        }

        SerializedObject IEntryList.SerializedObject => m_SerializedObject;

        string IEntryList.Path => m_Path;

        int IEntryList.Count => Entries().arraySize;

        string[] IEntryList.Kinds => m_Factory.Kinds;

        bool IEntryList.Copies => false;

        string IEntryList.Removal => REMOVE;

        string IEntryList.NameAt(int index) => NameOf(AssetAt(index));

        /// <summary>The asset at a place in the list; null for an empty slot.</summary>
        internal Object AssetAt(int index) => Reference(Entries().GetArrayElementAtIndex(index)).objectReferenceValue;

        string IEntryList.RemovalQuestion(int[] chosen)
        {
            return chosen.Length == 1
                       ? REMOVE_ONE + NameOf(AssetAt(chosen[0])) + FROM_LIST + KEPT_ONE
                       : REMOVE_SEVERAL + chosen.Length + KEPT_SEVERAL;
        }

        int[] IEntryList.Add(int kind, int at)
        {
            Object before = at > 0 ? AssetAt(at - 1) : null;
            string folder = FolderBeside(before);
            string name   = EntryNames.Free(m_Factory.NewName(kind), m_Factory.NewName(kind), candidate => IsTaken(candidate, folder, m_Factory.Extension(kind)));

            Object asset = m_Factory.Create(kind, $"{folder}/{name}{m_Factory.Extension(kind)}");

            Insert(asset, at);

            return new[] { at };
        }

        int[] IEntryList.Duplicate(int[] chosen, int at)
        {
            Object[] originals = new Object[chosen.Length];

            for (int i = 0; i < chosen.Length; i++)
            {
                originals[i] = AssetAt(chosen[i]);
            }

            int[] copies = new int[originals.Length];
            int   count  = 0;

            for (int i = 0; i < originals.Length; i++)
            {
                string from = originals[i] == null ? null : AssetDatabase.GetAssetPath(originals[i]);

                if (string.IsNullOrEmpty(from))
                {
                    continue;
                }

                string folder    = Path.GetDirectoryName(from).Replace('\\', '/');
                string extension = Path.GetExtension(from);
                string name      = EntryNames.Free(originals[i].name, originals[i].name, candidate => IsTaken(candidate, folder, extension));
                string to        = $"{folder}/{name}{extension}";

                AssetDatabase.CopyAsset(from, to);

                Insert(AssetDatabase.LoadMainAssetAtPath(to), at + count);

                copies[count] = at + count;
                count++;
            }

            Array.Resize(ref copies, count);

            return copies;
        }

        void IEntryList.Remove(int[] chosen)
        {
            SerializedProperty entries = Entries();

            for (int i = chosen.Length - 1; i >= 0; i--)
            {
                int size = entries.arraySize;

                entries.DeleteArrayElementAtIndex(chosen[i]);

                // An object reference is first cleared, then removed.
                if (entries.arraySize == size)
                {
                    entries.DeleteArrayElementAtIndex(chosen[i]);
                }
            }
        }

        string IEntryList.Copy(int[] chosen) => string.Empty;

        bool IEntryList.Holds(string text) => false;

        int[] IEntryList.Paste(string text, int at) => Array.Empty<int>();

        void IEntryList.Move(int from, int to) => Entries().MoveArrayElement(from, to);

        VisualElement IEntryList.Detail(int index)
        {
            VisualElement      detail    = new VisualElement();
            SerializedProperty reference = Reference(Entries().GetArrayElementAtIndex(index));
            PropertyField      field     = new PropertyField(reference.Copy());
            Object             asset     = reference.objectReferenceValue;

            field.BindProperty(reference);
            detail.Add(field);

            if (asset == null)
            {
                return detail;
            }

            if (asset as GameObject != null)
            {
                detail.Add(new Button(() => AssetDatabase.OpenAsset(asset)) { text = OPEN_PREFAB });

                return detail;
            }

            detail.Add(new InspectorElement(asset));

            return detail;
        }

        private SerializedProperty Entries() => m_SerializedObject.FindProperty(m_Path);

        private SerializedProperty Reference(SerializedProperty element) => m_Reference.Length == 0 ? element : element.FindPropertyRelative(m_Reference);

        private void Insert(Object asset, int at)
        {
            SerializedProperty entries = Entries();

            entries.InsertArrayElementAtIndex(at);

            Reference(entries.GetArrayElementAtIndex(at)).objectReferenceValue = asset;
        }

        private bool IsTaken(string name, string folder, string extension)
        {
            SerializedProperty entries = Entries();

            for (int i = 0; i < entries.arraySize; i++)
            {
                Object asset = Reference(entries.GetArrayElementAtIndex(i)).objectReferenceValue;

                if (asset != null && string.Equals(asset.name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return File.Exists($"{folder}/{name}{extension}");
        }

        private string FolderBeside(Object asset)
        {
            string path = asset == null ? null : AssetDatabase.GetAssetPath(asset);

            if (!string.IsNullOrEmpty(path))
            {
                return Path.GetDirectoryName(path).Replace('\\', '/');
            }

            AddFolder(m_Factory.Folder);

            return m_Factory.Folder;
        }

        private static string NameOf(Object asset) => asset == null ? NONE : asset.name;

        private static void AddFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
            {
                return;
            }

            string[] parts  = folder.Split('/');
            string   parent = ROOT;

            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{parent}/{parts[i]}";

                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(parent, parts[i]);
                }

                parent = next;
            }
        }
    }
}
