using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A ware's picker over everything the project's goods put a price on. The Game Data window keeps a tab as it was while
    /// another is worked in, so what it offers is read again as the pointer or the focus comes to it: something just given
    /// a price is there.
    /// </summary>
    internal sealed class WareField : DropdownField
    {
        private const string WARE = "Ware";

        private readonly SerializedProperty m_Source;
        private readonly SerializedProperty m_Name;

        private WareChoices m_Choices;

        internal WareField(SerializedProperty ware)
            : base(WARE)
        {
            m_Source = ware.FindPropertyRelative(ShopWareEntry.SOURCE);
            m_Name   = ware.FindPropertyRelative(ShopWareEntry.NAME);
            tooltip  = m_Source.tooltip;

            AddToClassList(alignedFieldUssClassName);
            ReadChoices();
            Show();

            RegisterCallback<PointerEnterEvent>(_ => ReadChoices());
            RegisterCallback<FocusInEvent>(_ => ReadChoices());
            this.RegisterValueChangedCallback(_ => Choose());
            this.TrackPropertyValue(ware, _ => Show());
        }

        private void ReadChoices()
        {
            m_Choices = new WareChoices(ProjectGoods.Find());
            choices   = m_Choices.Labels;
        }

        private void Choose()
        {
            int chosen = m_Choices.Labels.IndexOf(value);

            m_Source.stringValue = m_Choices.SourceOf(chosen);
            m_Name.stringValue   = m_Choices.NameOf(chosen);
            m_Source.serializedObject.ApplyModifiedProperties();
        }

        // One no longer there, or no longer priced, shows as written.
        private void Show()
        {
            string label = ShopWareEntry.LabelOf(m_Source.stringValue, m_Name.stringValue);

            SetValueWithoutNotify(string.IsNullOrEmpty(m_Name.stringValue) ? string.Empty : label);
        }
    }
}
