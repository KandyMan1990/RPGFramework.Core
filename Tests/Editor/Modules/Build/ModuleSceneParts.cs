using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Editor;
using RPGFramework.DI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Tests.Modules.Build
{
    /// <summary>What a scene holds for the check to judge, each object destroyed with <see cref="Destroy" />.</summary>
    internal sealed class ModuleSceneParts
    {
        private const string PANEL_SETTINGS = "Packages/com.rpgframework.core/Runtime/UI Toolkit/PanelSettings.asset";

        private readonly List<Object> m_Made;

        internal ModuleSceneParts()
        {
            m_Made = new List<Object>();
        }

        internal IModuleBindings             Bindings  { get; private set; }
        internal SceneInstallerMonoBehaviour Installer { get; private set; }
        internal PanelRenderer               UI        { get; private set; }

        internal void AddBindings()
        {
            Bindings = new TestModuleBindings();
        }

        internal void AddBindingsNeedingUI()
        {
            Bindings = new TestUIModuleBindings();
        }

        internal void AddUI(bool on, bool hasPanelSettings)
        {
            GameObject holder = new GameObject("UI");

            m_Made.Add(holder);
            UI         = holder.AddComponent<PanelRenderer>();
            UI.enabled = on;

            if (hasPanelSettings)
            {
                UI.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>(PANEL_SETTINGS);
            }
        }

        internal void AddInstaller(bool assigned)
        {
            GameObject holder = new GameObject("Installer");

            m_Made.Add(holder);
            Installer = holder.AddComponent<SceneInstallerMonoBehaviour>();

            if (!assigned)
            {
                return;
            }

            EmptySceneInstaller installer  = ScriptableObject.CreateInstance<EmptySceneInstaller>();
            SerializedObject    serialized = new SerializedObject(Installer);

            m_Made.Add(installer);
            serialized.FindProperty("m_SceneInstaller").objectReferenceValue = installer;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        internal static DatabaseModule[] Named(string scene)
        {
            return new[] { new DatabaseModule(1, new ModuleDefinition(typeof(IModuleBindings), scene)) };
        }

        internal void Destroy()
        {
            for (int i = 0; i < m_Made.Count; i++)
            {
                Object.DestroyImmediate(m_Made[i]);
            }
        }
    }
}
