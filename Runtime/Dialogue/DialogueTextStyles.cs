using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// The named styles dialogue can use, such as <c>{Location}secret cave{/Location}</c>.<br /><br />
    /// A writer names what a thing is; this asset decides how that looks, so changing how every location is
    /// shown is one edit here rather than one per line of dialogue.
    /// </summary>
    [CreateAssetMenu(menuName = "RPG Framework/Dialogue/Dialogue Text Styles", fileName = "Dialogue Text Styles")]
    public sealed class DialogueTextStyles : ScriptableObject, IDialogueTextStyles
    {
        [SerializeField] private DialogueTextStyle[] m_Styles = Array.Empty<DialogueTextStyle>();

#if UNITY_EDITOR
        internal const string STYLES = nameof(m_Styles);

        internal IReadOnlyList<DialogueTextStyle> Styles => m_Styles;
#endif

        bool IDialogueTextStyles.TryGet(string name, out DialogueTextStyle style)
        {
            for (int i = 0; i < m_Styles.Length; i++)
            {
                DialogueTextStyle candidate = m_Styles[i];

                if (candidate.Name == name)
                {
                    style = candidate;
                    return true;
                }
            }

            style = null;
            return false;
        }
    }

    /// <summary>
    /// Looks a style up by the name a writer typed. The parser takes this rather than the asset, so it does
    /// not depend on how Unity compares an asset with null.
    /// </summary>
    public interface IDialogueTextStyles
    {
        /// <summary>The style with this name; false when there is none.</summary>
        bool TryGet(string name, out DialogueTextStyle style);
    }

    [Serializable]
    public sealed class DialogueTextStyle
    {
        [Tooltip("What writers type, as {Name}text{/Name}. Case matters.")]
        [SerializeField] private string m_Name;

        [SerializeField] private Color m_Colour = Color.white;

        [Tooltip("Flash the text, to draw the eye to something such as a new objective.")]
        [SerializeField] private bool m_Blink;

#if UNITY_EDITOR
        internal const string NAME = nameof(m_Name);

#endif
        internal string Name   => m_Name;
        internal Color  Colour => m_Colour;
        internal bool   Blink  => m_Blink;

        // Unity makes these from the styles asset; nothing else does.
        private DialogueTextStyle()
        {
        }
    }
}
