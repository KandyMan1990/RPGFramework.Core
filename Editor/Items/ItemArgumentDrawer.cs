using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// One of an item's arguments, drawn as its effect declares it: a number, a name, or a yes or no, labelled with what
    /// the effect calls it; hidden where the item has no effect or its effect reads nothing there. Drawn again as the item's effect,
    /// or the database's effects, change.
    /// </summary>
    [CustomPropertyDrawer(typeof(ItemArgumentAttribute))]
    internal sealed class ItemArgumentDrawer : PropertyDrawer
    {
        public override VisualElement CreatePropertyGUI(SerializedProperty property)
        {
            SerializedObject   asset   = property.serializedObject;
            SerializedProperty effects = asset.FindProperty(ItemDatabaseAsset.EFFECTS);
            string             item    = property.propertyPath.Substring(0, property.propertyPath.LastIndexOf('.'));
            SerializedProperty effect  = asset.FindProperty($"{item}.{ItemEntry.EFFECT}");
            int                place   = ((ItemArgumentAttribute)attribute).Place;
            ArgumentView       view    = new ArgumentView(property, effects, effect, place);

            view.Show();

            view.Root.TrackPropertyValue(effect, _ => view.Show());
            view.Root.TrackPropertyValue(effects, _ => view.Show());

            return view.Root;
        }

        private sealed class ArgumentView
        {
            private readonly SerializedProperty m_Argument;
            private readonly SerializedProperty m_Effects;
            private readonly SerializedProperty m_Effect;
            private readonly int                m_Place;
            private readonly VisualElement      m_Root;

            private bool             m_Shown;
            private string           m_ShownLabel;
            private ItemArgumentKind m_ShownKind;

            internal ArgumentView(SerializedProperty argument, SerializedProperty effects, SerializedProperty effect, int place)
            {
                m_Argument   = argument;
                m_Effects    = effects;
                m_Effect     = effect;
                m_Place      = place;
                m_Root       = new VisualElement();
                m_Shown      = false;
                m_ShownLabel = null;
                m_ShownKind  = ItemArgumentKind.None;
            }

            internal VisualElement Root => m_Root;

            // Built again only when what the effect declares changes, so typing into the field keeps its focus.
            internal void Show()
            {
                SerializedProperty declaration = FindDeclaration();
                ItemArgumentKind   kind        = declaration == null ? ItemArgumentKind.None : (ItemArgumentKind)declaration.FindPropertyRelative(ItemArgumentDeclaration.KIND).intValue;
                string             label       = declaration == null ? string.Empty : declaration.FindPropertyRelative(ItemArgumentDeclaration.LABEL).stringValue;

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
                m_Root.style.display = kind == ItemArgumentKind.None ? DisplayStyle.None : DisplayStyle.Flex;

                if (kind == ItemArgumentKind.Number)
                {
                    LongField number = new LongField(label) { tooltip = "A number the effect reads" };

                    number.AddToClassList(BaseField<long>.alignedFieldUssClassName);
                    number.BindProperty(m_Argument.FindPropertyRelative(ItemArgument.NUMBER));
                    m_Root.Add(number);
                }
                else if (kind == ItemArgumentKind.Name)
                {
                    TextField name = new TextField(label) { tooltip = "A name the effect reads, written as its hash" };

                    name.AddToClassList(BaseField<string>.alignedFieldUssClassName);
                    name.BindProperty(m_Argument.FindPropertyRelative(ItemArgument.NAME));
                    m_Root.Add(name);
                }
                else if (kind == ItemArgumentKind.Toggle)
                {
                    m_Root.Add(YesOrNo(label, m_Argument.FindPropertyRelative(ItemArgument.NUMBER)));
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

                    if (entry.FindPropertyRelative(ItemEffectEntry.NAME).stringValue == effect)
                    {
                        return entry.FindPropertyRelative(m_Place == 0 ? ItemEffectEntry.FIRST : ItemEffectEntry.SECOND);
                    }
                }

                return null;
            }
        }
    }
}
