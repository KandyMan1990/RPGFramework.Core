using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// The project's asset of a type through its own inspector, as most of the Game Data window's sections show one:
    /// Create where the project has none, and a picker above the inspector where it has several.
    /// </summary>
    internal sealed class ProjectAssetInspector : VisualElement
    {
        private const string FOLDER_SEPARATOR = "/";
        private const string SHOWN_SEPARATOR  = " › ";

        private readonly Type                                    m_Type;
        private readonly string                                  m_Title;
        private readonly IProjectAssets                          m_Assets;
        private readonly Func<UnityEngine.Object, VisualElement> m_Content;
        private readonly VisualElement                           m_Inspector;

        private string[] m_Paths;
        private string   m_Chosen;

        /// <param name="type">The asset's type, internal or not.</param>
        /// <param name="title">What the author calls it: Item Database.</param>
        internal ProjectAssetInspector(Type type, string title) : this(type, title, new ProjectAssets(), null)
        {
        }

        /// <param name="type">The asset's type, internal or not.</param>
        /// <param name="title">What the author calls it: Music Asset Provider.</param>
        /// <param name="content">What the asset shows in place of its own inspector.</param>
        internal ProjectAssetInspector(Type type, string title, Func<UnityEngine.Object, VisualElement> content) : this(type, title, new ProjectAssets(), content)
        {
        }

        internal ProjectAssetInspector(Type type, string title, IProjectAssets assets) : this(type, title, assets, null)
        {
        }

        private ProjectAssetInspector(Type type, string title, IProjectAssets assets, Func<UnityEngine.Object, VisualElement> content)
        {
            m_Type      = type;
            m_Title     = title;
            m_Assets    = assets;
            m_Content   = content ?? (asset => new InspectorElement(asset));
            m_Inspector = new VisualElement();
            m_Paths     = assets.PathsOf(type);
            m_Chosen    = null;

            Show();

            RegisterCallback<AttachToPanelEvent>(_ => EditorApplication.projectChanged += Refresh);
            RegisterCallback<DetachFromPanelEvent>(_ => EditorApplication.projectChanged -= Refresh);
        }

        private void Show()
        {
            Clear();
            m_Inspector.Clear();

            if (m_Paths.Length == 0)
            {
                m_Chosen = null;

                Add(new HelpBox($"The project has no {m_Title}.", HelpBoxMessageType.Info));
                Add(new Button(Create) { text = "Create " + m_Title });
                return;
            }

            if (Array.IndexOf(m_Paths, m_Chosen) < 0)
            {
                m_Chosen = m_Paths[0];
            }

            if (m_Paths.Length > 1)
            {
                DropdownField picker = new DropdownField("Asset", new List<string>(m_Paths), m_Chosen, ShownPath, ShownPath);

                picker.RegisterValueChangedCallback(e => Choose(e.newValue));
                Add(picker);
            }

            Add(m_Inspector);
            ShowChosen();
        }

        private void ShowChosen()
        {
            m_Inspector.Clear();
            m_Inspector.Add(m_Content(m_Assets.Load(m_Chosen, m_Type)));
        }

        private void Choose(string path)
        {
            m_Chosen = path;
            ShowChosen();
        }

        private void Create()
        {
            m_Assets.Create(m_Type, m_Title);

            Refresh();
        }

        private void Refresh()
        {
            string[] paths = m_Assets.PathsOf(m_Type);

            if (SamePaths(paths, m_Paths))
            {
                return;
            }

            m_Paths = paths;
            Show();
        }

        // A menu takes a slash as a submenu.
        private static string ShownPath(string path) => path.Replace(FOLDER_SEPARATOR, SHOWN_SEPARATOR);

        private static bool SamePaths(string[] a, string[] b)
        {
            if (a.Length != b.Length)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
