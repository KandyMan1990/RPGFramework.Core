using RPGFramework.Core.Transitions;
using UnityEditor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// Inspector for <see cref="TransitionDatabase" />: its transitions master–detail, Add making one of any type the
    /// project has, and the chosen transition's own inspector beside the list.
    /// </summary>
    [CustomEditor(typeof(TransitionDatabase))]
    internal sealed class TransitionDatabaseEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
            => DatabaseInspector.CreateForAssets(serializedObject, TransitionDatabase.TRANSITIONS, string.Empty, new TransitionAssetFactory());
    }
}
