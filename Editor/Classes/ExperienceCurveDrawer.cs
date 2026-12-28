using System;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A class's experience: the fields of the way it is written in, and below them what each level takes, worked out again
    /// as any of it, or the class's last level, changes, or what stops it being worked out.
    /// </summary>
    [CustomPropertyDrawer(typeof(ExperienceCurve))]
    internal sealed class ExperienceCurveDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            string             entry     = property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.'));
            SerializedProperty lastLevel = property.serializedObject.FindProperty($"{entry}.{ClassEntry.LAST_LEVEL}");
            CurveView          view      = new CurveView(property, lastLevel);

            view.Show();

            view.Root.TrackPropertyValue(property, _ => view.Show());
            view.Root.TrackPropertyValue(lastLevel, _ => view.Show());

            return view.Root;
        }

        private sealed class CurveView
        {
            private const float ROW_HEIGHT     = 18f;
            private const float TABLE_HEIGHT   = 200f;
            private const float NUMBERS_HEIGHT = 120f;

            private readonly SerializedProperty m_Curve;
            private readonly SerializedProperty m_LastLevel;
            private readonly VisualElement      m_Root;
            private readonly PropertyField      m_First;
            private readonly PropertyField      m_More;
            private readonly PropertyField      m_Drawn;
            private readonly PropertyField      m_Total;
            private readonly TextField          m_Numbers;
            private readonly HelpBox            m_Problem;
            private readonly ListView           m_Table;

            private uint[] m_Totals;

            internal CurveView(SerializedProperty curve, SerializedProperty lastLevel)
            {
                SerializedProperty numbers = curve.FindPropertyRelative(ExperienceCurve.NUMBERS);

                m_Curve     = curve;
                m_LastLevel = lastLevel;
                m_Root      = new VisualElement();
                m_First     = new PropertyField(curve.FindPropertyRelative(ExperienceCurve.FIRST));
                m_More      = new PropertyField(curve.FindPropertyRelative(ExperienceCurve.MORE));
                m_Drawn     = new PropertyField(curve.FindPropertyRelative(ExperienceCurve.CURVE));
                m_Total     = new PropertyField(curve.FindPropertyRelative(ExperienceCurve.TOTAL));
                m_Numbers   = new TextField(numbers.displayName) { multiline = true, tooltip = numbers.tooltip, verticalScrollerVisibility = ScrollerVisibility.Auto };
                m_Problem   = new HelpBox(string.Empty, HelpBoxMessageType.Error);
                m_Totals    = Array.Empty<uint>();
                m_Table     = new ListView(m_Totals, ROW_HEIGHT, () => new Label(), ShowLevel) { selectionType = SelectionType.None };

                m_Numbers.AddToClassList(BaseField<string>.alignedFieldUssClassName);
                m_Numbers.BindProperty(numbers);
                m_Numbers.style.height  = NUMBERS_HEIGHT;
                m_Table.style.maxHeight = TABLE_HEIGHT;

                m_Root.Add(new PropertyField(curve.FindPropertyRelative(ExperienceCurve.WAY), curve.displayName));
                m_Root.Add(m_First);
                m_Root.Add(m_More);
                m_Root.Add(m_Drawn);
                m_Root.Add(m_Total);
                m_Root.Add(m_Numbers);
                m_Root.Add(m_Problem);
                m_Root.Add(m_Table);
            }

            internal VisualElement Root => m_Root;

            internal void Show()
            {
                ExperienceCurve curve  = (ExperienceCurve)m_Curve.boxedValue;
                uint[]          totals = ExperienceTable.Make(curve, m_LastLevel.intValue, out string problem);

                SetShown(m_First, curve.Way == ExperienceWay.Formula);
                SetShown(m_More, curve.Way == ExperienceWay.Formula);
                SetShown(m_Drawn, curve.Way == ExperienceWay.Drawn);
                SetShown(m_Total, curve.Way == ExperienceWay.Drawn);
                SetShown(m_Numbers, curve.Way == ExperienceWay.Typed);
                SetShown(m_Problem, problem != null);
                SetShown(m_Table, problem == null);

                m_Problem.text      = problem;
                m_Totals            = totals ?? Array.Empty<uint>();
                m_Table.itemsSource = m_Totals;
                m_Table.RefreshItems();
            }

            private void ShowLevel(VisualElement row, int index)
            {
                uint before = index == 0 ? 0 : m_Totals[index - 1];
                uint takes  = m_Totals[index] - before;

                ((Label)row).text = $"Level {index + 2}: {takes:N0}, {m_Totals[index]:N0} in all";
            }

            private static void SetShown(VisualElement element, bool shown)
            {
                element.style.display = shown ? DisplayStyle.Flex : DisplayStyle.None;
            }
        }
    }
}
