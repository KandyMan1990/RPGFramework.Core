using RPGFramework.Core.Databases;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Store;
using RPGFramework.Hashing;
using RPGFramework.Localisation;

namespace RPGFramework.Core.Dialogue
{
    /// <summary>
    /// The words as the game has them now: the names the player chose or else the Character Database's, who is in the
    /// party, the text of the sheets loaded, what its variables hold, and its own commands.
    /// </summary>
    internal sealed class DialogueWords : IDialogueWords
    {
        private readonly ICharacterDatabase       m_Characters;
        private readonly IPartyStore              m_Party;
        private readonly IChosenNameStore         m_ChosenNames;
        private readonly ILocalisationService     m_Localisation;
        private readonly IDialogueCommandDatabase m_Commands;
        private readonly IVariableMap             m_VariableMap;
        private readonly IMemoryService           m_Memory;

        public DialogueWords(ICharacterDatabase       characters,
                             IPartyStore              party,
                             IChosenNameStore         chosenNames,
                             ILocalisationService     localisation,
                             IDialogueCommandDatabase commands,
                             IVariableMap             variableMap,
                             IMemoryService           memory)
        {
            m_Characters   = characters;
            m_Party        = party;
            m_ChosenNames  = chosenNames;
            m_Localisation = localisation;
            m_Commands     = commands;
            m_VariableMap  = variableMap;
            m_Memory       = memory;
        }

        string IDialogueWords.Language => m_Localisation.CurrentLanguage;

        bool IDialogueWords.TryGetCharacter(string character, out string name)
        {
            return TryGetName(Fnv1a64.Hash(character), out name);
        }

        bool IDialogueWords.TryGetMember(int slot, out string name)
        {
            name = null;

            if (slot < 0 || slot >= m_Party.PartySize)
            {
                return false;
            }

            int record = m_Party.GetRecordInLine(m_Party.ActiveParty, slot);

            if (record < 0 || !TryGetName(m_Party.GetCharacter(record), out name))
            {
                name = string.Empty;
            }

            return true;
        }

        // A key no loaded sheet has shows the marker naming it, as a whole line's does.
        bool IDialogueWords.TryGetText(string key, out string text)
        {
            text = m_Localisation.Get(key);

            return true;
        }

        bool IDialogueWords.TryGetNumber(string variable, out long number)
        {
            bool found = ListedNumber.TryFind(m_VariableMap, variable, out ListedNumber listed);

            number = found ? listed.Read(m_Memory) : 0;

            return found;
        }

        bool IDialogueWords.TryGetCommand(string command, string argument, out string text)
        {
            bool found = m_Commands.Commands.TryGetValue(command, out IDialogueCommand code);

            text = found ? code.GetText(argument) : null;

            return found;
        }

        private bool TryGetName(ulong character, out string name)
        {
            name = null;

            if (!m_Characters.TryGetDefinition(character, out CharacterDefinition definition))
            {
                return false;
            }

            if (!m_ChosenNames.TryGetName(character, out name))
            {
                name = definition.NameKey == 0 ? string.Empty : m_Localisation.Get(definition.NameKey);
            }

            return true;
        }
    }
}
