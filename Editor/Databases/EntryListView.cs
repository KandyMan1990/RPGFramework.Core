using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    /// <summary>
    /// A list master–detail: a searchable list of its entries by name, several chosen at once, with Add, Duplicate,
    /// Delete or Remove, Copy and Paste on a toolbar and each row's context menu, and the chosen entry beside it. What
    /// the list holds and how it changes are the <see cref="IEntryList" />'s; Delete and Remove always ask first. An
    /// <see cref="IEntryFilter" /> can narrow it beside the search. In the Game Data window it takes the height its page
    /// has left.
    /// </summary>
    internal sealed class EntryListView : VisualElement
    {
        private const float HEIGHT         = 420f;
        private const float LEAST_HEIGHT   = 280f;
        private const float LIST_WIDTH     = 240f;
        private const float ROW_HEIGHT     = 20f;
        private const float DETAIL_PADDING = 4f;

        // Unity's name for the element a field's label takes its share of the width of; it has no public constant.
        private const string LABEL_WIDTH_CONTEXT = "unity-inspector-main-container";

        private const string NONE    = "Choose an entry, or Add one.";
        private const string SEVERAL = " entries chosen: Duplicate, {0} and Copy take them all.";

        private const string ADD       = "Add";
        private const string DUPLICATE = "Duplicate";
        private const string COPY      = "Copy";
        private const string PASTE     = "Paste";
        private const string KIND      = "Add/";

        private readonly IEntryList         m_Entries;
        private readonly IClipboard         m_Clipboard;
        private readonly IConfirmDialog     m_Dialog;
        private readonly List<int>          m_Shown;
        private readonly List<RowButton>    m_RowButtons;
        private readonly Toolbar            m_Toolbar;
        private readonly ToolbarSearchField m_Search;
        private readonly ListView           m_List;
        private readonly ScrollView         m_Detail;
        private readonly ToolbarButton      m_Duplicate;
        private readonly ToolbarButton      m_Remove;
        private readonly ToolbarButton      m_Copy;

        private string       m_SearchText;
        private IEntryFilter m_Filter;
        private ToolbarMenu  m_FilterMenu;
        private int          m_FilterChoice;
        private int[]        m_Chosen;
        private int          m_Size;

        internal EntryListView(IEntryList entries, IClipboard clipboard, IConfirmDialog dialog)
        {
            m_Entries    = entries;
            m_Clipboard  = clipboard;
            m_Dialog     = dialog;
            m_Shown      = new List<int>();
            m_RowButtons = new List<RowButton>();
            m_Toolbar    = new Toolbar();
            m_Search     = new ToolbarSearchField();
            m_List       = new ListView(m_Shown, ROW_HEIGHT, MakeRow, BindRow);
            m_Detail     = new ScrollView();
            m_Duplicate  = new ToolbarButton(Duplicate) { text = DUPLICATE, tooltip = "Copy the chosen entries in place, each given a free name" };
            m_Remove     = new ToolbarButton(Remove) { text = entries.Removal, tooltip = "Take the chosen entries off the list, asking first" };
            m_Copy       = new ToolbarButton(Copy) { text = COPY, tooltip = "Put the chosen entries on the clipboard, to paste into a database of the same type, in this project or another" };
            m_SearchText = string.Empty;
            m_Chosen     = Array.Empty<int>();

            m_Search.style.flexGrow = 1;
            m_Search.style.width    = StyleKeyword.Auto;
            m_Search.RegisterValueChangedCallback(changed => Search(changed.newValue));

            m_List.selectionType          =  SelectionType.Multiple;
            m_List.reorderMode            =  ListViewReorderMode.Simple;
            m_List.style.flexGrow         =  1;
            m_List.selectedIndicesChanged += OnChosen;
            m_List.itemIndexChanged       += OnMoved;
            m_List.AddManipulator(new ContextualMenuManipulator(OnListMenu));

            // Laid out as an inspector of its own, or its labels are sized by the width of the one the whole list is in.
            m_Detail.AddToClassList(InspectorElement.ussClassName);
            m_Detail.AddToClassList(LABEL_WIDTH_CONTEXT);

            // Inside what scrolls: an inspector's fields run past their own edge, which would bring up a scrollbar.
            m_Detail.contentContainer.style.paddingLeft  = DETAIL_PADDING;
            m_Detail.contentContainer.style.paddingRight = DETAIL_PADDING;

            m_Toolbar.Add(m_Search);
            m_Toolbar.Add(new ToolbarButton(OnAddClicked) { text = ADD, tooltip = "Add an entry after the chosen ones, given a free name" });
            m_Toolbar.Add(m_Duplicate);
            m_Toolbar.Add(m_Remove);

            if (entries.Copies)
            {
                m_Toolbar.Add(m_Copy);
                m_Toolbar.Add(new ToolbarButton(Paste) { text = PASTE, tooltip = "Add the entries on the clipboard after the chosen ones, a taken name made free" });
            }

            TwoPaneSplitView split = new TwoPaneSplitView(0, LIST_WIDTH, TwoPaneSplitViewOrientation.Horizontal);

            // Its height is what is left to it, never what it holds, which each side scrolls.
            split.style.flexGrow  = 1;
            split.style.flexBasis = 0;
            split.Add(m_List);
            split.Add(m_Detail);

            style.height = HEIGHT;

            Add(m_Toolbar);
            Add(split);

            this.TrackSerializedObjectValue(entries.SerializedObject, _ => OnChanged());

            RegisterCallback<AttachToPanelEvent>(_ => FillPage());

            // An asset renamed in the project renames its row.
            RegisterCallback<AttachToPanelEvent>(_ => EditorApplication.projectChanged += OnProjectChanged);
            RegisterCallback<DetachFromPanelEvent>(_ => EditorApplication.projectChanged -= OnProjectChanged);

            Refresh();
            ShowDetail();
        }

        internal string EntriesPath => m_Entries.Path;

        /// <summary>A button on each row, given the entry's place in the array: a song's Play.</summary>
        internal void AddRowButton(string text, string tooltip, Action<int> clicked)
        {
            m_RowButtons.Add(new RowButton(text, tooltip, clicked));
            m_List.Rebuild();
        }

        /// <summary>A button on the toolbar, after the list's own: Stop.</summary>
        internal void AddToolbarButton(string text, string tooltip, Action clicked)
        {
            m_Toolbar.Add(new ToolbarButton(clicked) { text = text, tooltip = tooltip });
        }

        /// <summary>A choice beside the search, its first chosen, narrowing what shows to what it shows.</summary>
        internal void AddFilter(IEntryFilter filter)
        {
            m_Filter     = filter;
            m_FilterMenu = new ToolbarMenu();

            string[] choices = filter.Choices;

            for (int i = 0; i < choices.Length; i++)
            {
                int choice = i;

                m_FilterMenu.menu.AppendAction(choices[i], _ => Filter(choice), _ => m_FilterChoice == choice ? DropdownMenuAction.Status.Checked : DropdownMenuAction.Status.Normal);
            }

            m_Toolbar.Insert(m_Toolbar.IndexOf(m_Search) + 1, m_FilterMenu);

            SetFilter(0);
            Refresh();
        }

        /// <summary>Shows only the entries the filter shows under <paramref name="choice" />, as choosing it beside the search would.</summary>
        internal void Filter(int choice)
        {
            SetFilter(choice);
            Refresh();
            Choose(ShownOf(m_Chosen));
        }

        /// <summary>Shows only the entries whose names hold <paramref name="text" />, in any case.</summary>
        internal void Search(string text)
        {
            m_SearchText = text ?? string.Empty;

            Refresh();
            Choose(ShownOf(m_Chosen));
        }

        /// <summary>Chooses these entries, by their places in the array, as choosing them in the list would.</summary>
        internal void Choose(params int[] entries)
        {
            int[] chosen = (int[])entries.Clone();

            Array.Sort(chosen);

            m_Chosen = chosen;

            List<int> positions = new List<int>();

            for (int i = 0; i < chosen.Length; i++)
            {
                int position = m_Shown.IndexOf(chosen[i]);

                if (position >= 0)
                {
                    positions.Add(position);
                }
            }

            m_List.SetSelectionWithoutNotify(positions);

            if (positions.Count > 0 && m_List.panel != null)
            {
                m_List.ScrollToItem(positions[positions.Count - 1]);
            }

            ShowDetail();
        }

        /// <summary>Adds an entry of the first kind, or the only one.</summary>
        internal void Add() => Add(0);

        internal void Add(int kind)
        {
            ClearSearch();
            ApplyAdded(m_Entries.Add(kind, After()));
        }

        internal void Duplicate()
        {
            if (m_Chosen.Length == 0)
            {
                return;
            }

            ClearSearch();
            ApplyAdded(m_Entries.Duplicate(m_Chosen, After()));
        }

        /// <summary>Delete, or Remove where the list keeps assets, once the author agrees.</summary>
        internal void Remove()
        {
            if (m_Chosen.Length == 0 || !m_Dialog.Confirm(m_Entries.Removal, m_Entries.RemovalQuestion(m_Chosen), m_Entries.Removal))
            {
                return;
            }

            int first = m_Chosen[0];

            m_Entries.Remove(m_Chosen);

            int count = m_Entries.Count;
            int next  = first < count ? first : count - 1;

            m_Entries.SerializedObject.ApplyModifiedProperties();
            Refresh();
            Choose(ShownOf(next >= 0 ? new[] { next } : Array.Empty<int>()));
        }

        internal void Copy()
        {
            if (m_Chosen.Length > 0 && m_Entries.Copies)
            {
                m_Clipboard.Text = m_Entries.Copy(m_Chosen);
            }
        }

        internal void Paste()
        {
            string text = m_Clipboard.Text;

            if (!m_Entries.Holds(text))
            {
                return;
            }

            ClearSearch();
            ApplyAdded(m_Entries.Paste(text, After()));
        }

        private int After() => m_Chosen.Length > 0 ? m_Chosen[m_Chosen.Length - 1] + 1 : m_Entries.Count;

        private void Refresh()
        {
            m_Size = m_Entries.Count;
            m_Shown.Clear();

            for (int i = 0; i < m_Size; i++)
            {
                if ((m_Filter == null || m_Filter.Shows(m_FilterChoice, i)) && Matches(m_Entries.NameAt(i)))
                {
                    m_Shown.Add(i);
                }
            }

            m_List.reorderable = m_SearchText.Length == 0 && m_FilterChoice == 0;
            m_List.RefreshItems();
        }

        private bool Matches(string name) => m_SearchText.Length == 0 || (name != null && name.IndexOf(m_SearchText, StringComparison.OrdinalIgnoreCase) >= 0);

        private void ClearSearch()
        {
            if (m_SearchText.Length == 0)
            {
                return;
            }

            m_Search.SetValueWithoutNotify(string.Empty);
            m_SearchText = string.Empty;

            Refresh();
        }

        private void SetFilter(int choice)
        {
            m_FilterChoice    = choice;
            m_FilterMenu.text = m_Filter.Choices[choice];

            m_Filter.Choose(choice);
        }

        private int[] ShownOf(int[] entries)
        {
            int count = 0;

            for (int i = 0; i < entries.Length; i++)
            {
                if (m_Shown.Contains(entries[i]))
                {
                    count++;
                }
            }

            int[] shown = new int[count];
            int   next  = 0;

            for (int i = 0; i < entries.Length; i++)
            {
                if (m_Shown.Contains(entries[i]))
                {
                    shown[next++] = entries[i];
                }
            }

            return shown;
        }

        private void ShowDetail()
        {
            m_Detail.Clear();
            m_Duplicate.SetEnabled(m_Chosen.Length > 0);
            m_Remove.SetEnabled(m_Chosen.Length > 0);
            m_Copy.SetEnabled(m_Chosen.Length > 0);

            if (m_Chosen.Length == 1)
            {
                m_Detail.Add(m_Entries.Detail(m_Chosen[0]));

                return;
            }

            m_Detail.Add(new Label(m_Chosen.Length == 0 ? NONE : m_Chosen.Length + string.Format(SEVERAL, m_Entries.Removal)));
        }

        private void Apply(params int[] chosen)
        {
            m_Entries.SerializedObject.ApplyModifiedProperties();

            Refresh();
            Choose(chosen);
        }

        // What was just added always shows: one the filter hides, a variable pasted from another bank, turns it back to its first choice.
        private void ApplyAdded(int[] added)
        {
            m_Entries.SerializedObject.ApplyModifiedProperties();

            Refresh();

            if (m_FilterChoice != 0 && ShownOf(added).Length < added.Length)
            {
                SetFilter(0);
                Refresh();
            }

            Choose(added);
        }

        private VisualElement MakeRow()
        {
            VisualElement row  = new VisualElement();
            Label         name = new Label();

            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems    = Align.Center;

            name.style.flexGrow       = 1;
            name.style.unityTextAlign = TextAnchor.MiddleLeft;
            name.style.paddingLeft    = 4;

            row.Add(name);

            for (int i = 0; i < m_RowButtons.Count; i++)
            {
                RowButton button = m_RowButtons[i];

                row.Add(new Button(() => button.Clicked(m_Shown[(int)row.userData])) { text = button.Text, tooltip = button.Tooltip });
            }

            row.AddManipulator(new ContextualMenuManipulator(populate => OnRowMenu(populate, row)));

            return row;
        }

        private void BindRow(VisualElement row, int position)
        {
            row.Q<Label>().text = m_Entries.NameAt(m_Shown[position]);
            row.userData        = position;
        }

        private void OnAddClicked()
        {
            string[] kinds = m_Entries.Kinds;

            if (kinds.Length == 1)
            {
                Add(0);

                return;
            }

            GenericMenu menu = new GenericMenu();

            for (int i = 0; i < kinds.Length; i++)
            {
                int kind = i;

                menu.AddItem(new GUIContent(kinds[i]), false, () => Add(kind));
            }

            menu.ShowAsContext();
        }

        private void OnRowMenu(ContextualMenuPopulateEvent populate, VisualElement row)
        {
            int entry = m_Shown[(int)row.userData];

            if (Array.IndexOf(m_Chosen, entry) < 0)
            {
                Choose(entry);
            }

            AddMenu(populate.menu);
        }

        private void OnListMenu(ContextualMenuPopulateEvent populate)
        {
            // A row's own menu has been filled already, as the event bubbles up from it.
            if (populate.menu.MenuItems().Count == 0)
            {
                AddMenu(populate.menu);
            }
        }

        private void AddMenu(DropdownMenu menu)
        {
            DropdownMenuAction.Status chosen = m_Chosen.Length > 0 ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;
            string[]                  kinds  = m_Entries.Kinds;

            if (kinds.Length == 1)
            {
                menu.AppendAction(ADD, _ => Add(0));
            }
            else
            {
                for (int i = 0; i < kinds.Length; i++)
                {
                    int kind = i;

                    menu.AppendAction(KIND + kinds[i], _ => Add(kind));
                }
            }

            menu.AppendAction(DUPLICATE, _ => Duplicate(), chosen);
            menu.AppendAction(m_Entries.Removal, _ => Remove(), chosen);

            if (!m_Entries.Copies)
            {
                return;
            }

            DropdownMenuAction.Status paste = m_Entries.Holds(m_Clipboard.Text) ? DropdownMenuAction.Status.Normal : DropdownMenuAction.Status.Disabled;

            menu.AppendSeparator();
            menu.AppendAction(COPY, _ => Copy(), chosen);
            menu.AppendAction(PASTE, _ => Paste(), paste);
        }

        private void OnChosen(IEnumerable<int> positions)
        {
            List<int> chosen = new List<int>();

            foreach (int position in positions)
            {
                chosen.Add(m_Shown[position]);
            }

            int[] entries = chosen.ToArray();

            Array.Sort(entries);

            m_Chosen = entries;

            ShowDetail();
        }

        private void OnMoved(int from, int to)
        {
            // Moving is offered only while nothing is searched for, so a place in the list is a place in the array.
            m_Entries.Move(from, to);

            Apply(to);
        }

        private void OnChanged()
        {
            int size = m_Size;

            m_Entries.SerializedObject.Update();
            Refresh();

            // An undo that added or removed entries leaves the chosen places naming others.
            if (m_Size != size)
            {
                Choose();
            }
        }

        private void OnProjectChanged() => m_List.RefreshItems();

        private void FillPage()
        {
            GameDataPage page = GetFirstAncestorOfType<GameDataPage>();

            if (page == null)
            {
                return;
            }

            style.height    = StyleKeyword.Auto;
            style.minHeight = LEAST_HEIGHT;

            page.Fill(this);
        }

        private sealed class RowButton
        {
            internal RowButton(string text, string tooltip, Action<int> clicked)
            {
                Text    = text;
                Tooltip = tooltip;
                Clicked = clicked;
            }

            internal string      Text    { get; }
            internal string      Tooltip { get; }
            internal Action<int> Clicked { get; }
        }
    }
}
