using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// What <see cref="EntryListView" /> lists: a serialized array of named entries, or of assets named by their files,
    /// each change made through the serialized object, so it undoes.
    /// </summary>
    internal interface IEntryList
    {
        SerializedObject SerializedObject { get; }

        /// <summary>The array, a field of the serialized object.</summary>
        string Path { get; }

        int Count { get; }

        string NameAt(int index);

        /// <summary>What Add makes, by name, one each; with one, Add makes it at once.</summary>
        string[] Kinds { get; }

        /// <summary>Whether Copy and Paste are offered: entries are, assets are not.</summary>
        bool Copies { get; }

        /// <summary>What taking entries off the list is called: Delete, or Remove where an asset is kept.</summary>
        string Removal { get; }

        /// <summary>What Delete or Remove asks before taking these entries off, by their places.</summary>
        string RemovalQuestion(int[] chosen);

        /// <returns>The places of the entries added.</returns>
        int[] Add(int kind, int at);

        /// <returns>The places of the copies.</returns>
        int[] Duplicate(int[] chosen, int at);

        void Remove(int[] chosen);

        string Copy(int[] chosen);

        /// <summary>Whether <paramref name="text" /> holds entries of this list's type, as Copy writes them.</summary>
        bool Holds(string text);

        /// <returns>The places of the entries pasted.</returns>
        int[] Paste(string text, int at);

        void Move(int from, int to);

        /// <summary>The entry's fields, or its asset, bound to what it shows.</summary>
        VisualElement Detail(int index);
    }
}
