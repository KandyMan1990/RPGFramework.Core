using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of an entry's arguments, drawn as its effect declares it: a number, a name, a yes or no, or a status, labelled with what
    /// the effect calls it; hidden where the entry has no effect or its effect reads nothing there. Drawn again as the
    /// entry's effect, or the database's effects, change.
    /// </summary>
    [CustomPropertyDrawer(typeof(EffectArgumentAttribute))]
    internal sealed class EffectArgumentDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            EffectArgumentAttribute argument = (EffectArgumentAttribute)attribute;
            SerializedObject        asset    = property.serializedObject;
            SerializedProperty      effects  = asset.FindProperty(argument.Effects);
            string                  entry    = property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.'));
            SerializedProperty      effect   = asset.FindProperty($"{entry}.{argument.Effect}");
            ArgumentView            view     = new ArgumentView(property, effects, effect, argument.Place);

            view.Show();

            view.Root.TrackPropertyValue(effect, _ => view.Show());
            view.Root.TrackPropertyValue(effects, _ => view.Show());

            return view.Root;
        }

        private sealed class ArgumentView
        {
            private const string EVERY_STATUS   = "Every status";
            private const string STATUS_TOOLTIP = "One of the project's statuses, or every one of them, which the effect reads";

            private readonly SerializedProperty m_Argument;
            private readonly SerializedProperty m_Effects;
            private readonly SerializedProperty m_Effect;
            private readonly int                m_Place;
            private readonly VisualElement      m_Root;

            private bool               m_Shown;
            private string             m_ShownLabel;
            private EffectArgumentKind m_ShownKind;

            internal ArgumentView(SerializedProperty argument, SerializedProperty effects, SerializedProperty effect, int place)
            {
                m_Argument   = argument;
                m_Effects    = effects;
                m_Effect     = effect;
                m_Place      = place;
                m_Root       = new VisualElement();
                m_Shown      = false;
                m_ShownLabel = null;
                m_ShownKind  = EffectArgumentKind.None;
            }

            internal VisualElement Root => m_Root;

            // Built again only when what the effect declares changes, so typing into the field keeps its focus.
            internal void Show()
            {
                SerializedProperty declaration = FindDeclaration();
                EffectArgumentKind kind        = declaration == null ? EffectArgumentKind.None : (EffectArgumentKind)declaration.FindPropertyRelative(EffectArgumentDeclaration.KIND).intValue;
                string             label       = declaration == null ? string.Empty : declaration.FindPropertyRelative(EffectArgumentDeclaration.LABEL).stringValue;

                if (string.IsNullOrEmpty(label))
                {
                    label = m_Argument.displayName;
                }

                if (m_Shown && kind == m_ShownKind && label == m_ShownLabel)
                {
                    return;
                }

                m_Shown      = true;
                m_ShownKind  = kind;
                m_ShownLabel = label;

                m_Root.Clear();
                m_Root.style.display = kind == EffectArgumentKind.None ? DisplayStyle.None : DisplayStyle.Flex;

                if (kind == EffectArgumentKind.Number)
                {
                    LongField number = new LongField(label) { tooltip = "A number the effect reads" };

                    number.AddToClassList(BaseField<long>.alignedFieldUssClassName);
                    number.BindProperty(m_Argument.FindPropertyRelative(EffectArgument.NUMBER));
                    m_Root.Add(number);
                }
                else if (kind == EffectArgumentKind.Name)
                {
                    TextField name = new TextField(label) { tooltip = "A name the effect reads, written as its hash" };

                    name.AddToClassList(BaseField<string>.alignedFieldUssClassName);
                    name.BindProperty(m_Argument.FindPropertyRelative(EffectArgument.NAME));
                    m_Root.Add(name);
                }
                else if (kind == EffectArgumentKind.Toggle)
                {
                    m_Root.Add(YesOrNo(label, m_Argument.FindPropertyRelative(EffectArgument.NUMBER)));
                }
                else if (kind == EffectArgumentKind.Status)
                {
                    IStatusNames statuses = new StatusNames();

                    m_Root.Add(NameDropdown.Create(m_Argument.FindPropertyRelative(EffectArgument.NAME), label, STATUS_TOOLTIP, EVERY_STATUS, statuses.Names));
                }
            }

            // A toggle cannot bind to a long, so it writes the number itself, 1 or 0.
            private static Toggle YesOrNo(string label, SerializedProperty number)
            {
                Toggle toggle = new Toggle(label) { tooltip = "A yes or no the effect reads", value = number.longValue != 0 };

                toggle.AddToClassList(BaseField<bool>.alignedFieldUssClassName);
                toggle.RegisterValueChangedCallback(changed =>
                {
                    number.longValue = changed.newValue ? 1L : 0L;
                    number.serializedObject.ApplyModifiedProperties();
                });
                toggle.TrackPropertyValue(number, changed => toggle.SetValueWithoutNotify(changed.longValue != 0));

                return toggle;
            }

            private SerializedProperty FindDeclaration()
            {
                string effect = m_Effect.stringValue;

                if (string.IsNullOrEmpty(effect))
                {
                    return null;
                }

                for (int i = 0; i < m_Effects.arraySize; i++)
                {
                    SerializedProperty entry = m_Effects.GetArrayElementAtIndex(i);

                    if (entry.FindPropertyRelative(EffectEntry.NAME).stringValue == effect)
                    {
                        return entry.FindPropertyRelative(m_Place == 0 ? EffectEntry.FIRST : EffectEntry.SECOND);
                    }
                }

                return null;
            }
        }
    }
}
