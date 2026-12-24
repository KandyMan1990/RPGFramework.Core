using System;
using System.Collections.Generic;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Memory;
using RPGFramework.Localisation.Editor;
using UnityEditor;

namespace RPGFramework.Core.Editor.Dialogue
{
    /// <summary>
    /// What a line's commands stand for in the editor, where no game runs: the character databases' names, the text last
    /// generated, 0 for each of the variable map's numbers, and the words each of the game's own commands gives for a sample.
    /// </summary>
    internal sealed class ProjectDialogueWords : IDialogueWords
    {
        private readonly CharacterDefinition[]      m_Characters;
        private readonly int                        m_PartySize;
        private readonly DialogueCommandAttribute[] m_Commands;
        private readonly IVariableMap               m_VariableMap;
        private readonly ILocalisationFiles         m_Files;
        private readonly List<string>               m_KeysShown;

        /// <param name="characters">Those with a name for the player to read.</param>
        /// <param name="partySize">How many places the party has.</param>
        /// <param name="commands">The game's own.</param>
        /// <param name="variableMap">The map a line's numbers are named in; null for none.</param>
        /// <param name="files">
        /// The text last generated; null to take every key as there and show the key itself, as while text arrives, since
        /// what a line names may be arriving with it.
        /// </param>
        internal ProjectDialogueWords(CharacterDefinition[] characters, int partySize, DialogueCommandAttribute[] commands, IVariableMap variableMap, ILocalisationFiles files)
        {
            m_Characters  = characters;
            m_PartySize   = partySize;
            m_Commands    = commands;
            m_VariableMap = variableMap;
            m_Files       = files;
            m_KeysShown   = new List<string>();
            Language      = string.Empty;
        }

        /// <summary>The words of the open project.</summary>
        internal static ProjectDialogueWords Find(ILocalisationFiles files)
        {
            IVariableMap map = ProjectMap();

            return new ProjectDialogueWords(NamedCharacters(), PartySize(map), DialogueCommandDatabaseCheck.FindDeclared(), map, files);
        }

        /// <summary>The language the words are read in.</summary>
        internal string Language { get; set; }

        string IDialogueWords.Language => Language;

        /// <summary>The keys whose text the lines read since <see cref="ForgetKeys" /> show, each once.</summary>
        internal string[] KeysShown => m_KeysShown.ToArray();

        internal void ForgetKeys()
        {
            m_KeysShown.Clear();
        }

        bool IDialogueWords.TryGetCharacter(string character, out string name)
        {
            int index = Array.FindIndex(m_Characters, definition => definition.Name == character);

            name = index < 0 ? null : NameOf(m_Characters[index]);

            return index >= 0;
        }

        // Anyone may be in any place, so the line shows all their names.
        bool IDialogueWords.TryGetMember(int slot, out string name)
        {
            name = null;

            if (slot < 0 || slot >= m_PartySize)
            {
                return false;
            }

            name = string.Empty;

            for (int i = 0; i < m_Characters.Length; i++)
            {
                string characterName = NameOf(m_Characters[i]);

                if (i == slot)
                {
                    name = characterName;
                }
            }

            return true;
        }

        bool IDialogueWords.TryGetText(string key, out string text)
        {
            RecordKey(key);

            if (m_Files != null)
            {
                return m_Files.TryGetText(key, Language, out text);
            }

            text = key;

            return true;
        }

        bool IDialogueWords.TryGetNumber(string variable, out long number)
        {
            number = 0;

            return m_VariableMap != null && ListedNumber.TryFind(m_VariableMap, variable, out ListedNumber _);
        }

        bool IDialogueWords.TryGetCommand(string command, string argument, out string text)
        {
            DialogueCommandAttribute declared = Array.Find(m_Commands, candidate => candidate.Name == command);

            text = declared == null ? null : declared.Sample ?? string.Empty;

            return declared != null;
        }

        private string NameOf(CharacterDefinition character)
        {
            RecordKey(character.NameKey);

            return m_Files != null && m_Files.TryGetText(character.NameKey, Language, out string name) ? name : character.NameKey;
        }

        private void RecordKey(string key)
        {
            if (!m_KeysShown.Contains(key))
            {
                m_KeysShown.Add(key);
            }
        }

        private static CharacterDefinition[] NamedCharacters()
        {
            List<CharacterDefinition> named = new List<CharacterDefinition>();
            string[]                  guids = AssetDatabase.FindAssets("t:" + nameof(CharacterDatabase));

            for (int i = 0; i < guids.Length; i++)
            {
                CharacterDatabase database = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(AssetDatabase.GUIDToAssetPath(guids[i]));

                for (int j = 0; j < database.Characters.Count; j++)
                {
                    if (!string.IsNullOrEmpty(database.Characters[j].NameKey))
                    {
                        named.Add(database.Characters[j]);
                    }
                }
            }

            return named.ToArray();
        }

        // The first map's, as a project holds one.
        private static IVariableMap ProjectMap()
        {
            string[] guids = AssetDatabase.FindAssets("t:" + nameof(VariableMapAsset));

            return guids.Length == 0 ? null : AssetDatabase.LoadAssetAtPath<VariableMapAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        // As many places as the variable map gives the party, or as many as the framework asks for without one.
        private static int PartySize(IVariableMap map)
        {
            return map != null && map.TryGetVariable(CoreVariables.PARTY, out VariableDefinition party) ? party.Count : CoreVariables.PARTY_COUNT;
        }
    }
}
