namespace RPGFramework.Core.Editor
{
    /// <summary>The Game Data window's sections that can hold unsaved changes, asked and told together.</summary>
    internal sealed class GameDataChanges
    {
        private readonly IGameDataSectionChanges[] m_Sections;

        internal GameDataChanges(GameDataTab[] tabs)
        {
            int count = 0;

            for (int i = 0; i < tabs.Length; i++)
            {
                IGameDataSection[] sections = tabs[i].Sections;

                for (int j = 0; j < sections.Length; j++)
                {
                    if (sections[j] as IGameDataSectionChanges != null)
                    {
                        count++;
                    }
                }
            }

            m_Sections = new IGameDataSectionChanges[count];

            int next = 0;

            for (int i = 0; i < tabs.Length; i++)
            {
                IGameDataSection[] sections = tabs[i].Sections;

                for (int j = 0; j < sections.Length; j++)
                {
                    IGameDataSectionChanges changes = sections[j] as IGameDataSectionChanges;

                    if (changes != null)
                    {
                        m_Sections[next++] = changes;
                    }
                }
            }
        }

        internal bool HasUnsavedChanges
        {
            get
            {
                for (int i = 0; i < m_Sections.Length; i++)
                {
                    if (m_Sections[i].HasUnsavedChanges)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        internal void SaveChanges()
        {
            for (int i = 0; i < m_Sections.Length; i++)
            {
                if (m_Sections[i].HasUnsavedChanges)
                {
                    m_Sections[i].SaveChanges();
                }
            }
        }

        internal void DiscardChanges()
        {
            for (int i = 0; i < m_Sections.Length; i++)
            {
                m_Sections[i].DiscardChanges();
            }
        }
    }
}
