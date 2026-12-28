using RPGFramework.Audio.Music;
using RPGFramework.Audio.Sfx;
using RPGFramework.Core.Audio;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Dialogue.UI;
using RPGFramework.Core.Memory;
using RPGFramework.Core.Transitions;
using RPGFramework.Localisation.Editor;
using UnityEngine.UIElements;

namespace RPGFramework.Core.Editor
{
    internal sealed class VariableMapSection : IGameDataSection
    {
        private const string TITLE = "Variable Map";

        string IGameDataSection.Tab => GameDataTabs.VARIABLES;

        int IGameDataSection.Order => GameDataTabs.VARIABLES_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(VariableMapAsset), TITLE);
    }

    internal sealed class CharacterDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Character Database";

        string IGameDataSection.Tab => GameDataTabs.CHARACTERS;

        int IGameDataSection.Order => GameDataTabs.CHARACTERS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(CharacterDatabase), TITLE);
    }

    internal sealed class StatusDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Status Database";

        string IGameDataSection.Tab => GameDataTabs.STATUSES;

        int IGameDataSection.Order => GameDataTabs.STATUSES_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(StatusDatabaseAsset), TITLE);
    }

    internal sealed class ClassDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Class Database";

        string IGameDataSection.Tab => GameDataTabs.CLASSES;

        int IGameDataSection.Order => GameDataTabs.CLASSES_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(ClassDatabaseAsset), TITLE);
    }

    internal sealed class ItemDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Item Database";

        string IGameDataSection.Tab => GameDataTabs.ITEMS;

        int IGameDataSection.Order => GameDataTabs.ITEMS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(ItemDatabaseAsset), TITLE);
    }

    internal sealed class SpellDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Spell Database";

        string IGameDataSection.Tab => GameDataTabs.SPELLS;

        int IGameDataSection.Order => GameDataTabs.SPELLS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(SpellDatabaseAsset), TITLE);
    }

    internal sealed class EquipmentDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Equipment Database";

        string IGameDataSection.Tab => GameDataTabs.EQUIPMENT;

        int IGameDataSection.Order => GameDataTabs.EQUIPMENT_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(EquipmentDatabaseAsset), TITLE);
    }

    internal sealed class ShopDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Shop Database";

        string IGameDataSection.Tab => GameDataTabs.SHOPS;

        int IGameDataSection.Order => GameDataTabs.SHOPS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(ShopDatabaseAsset), TITLE);
    }

    internal sealed class CodexDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Codex Database";

        string IGameDataSection.Tab => GameDataTabs.CODEX;

        int IGameDataSection.Order => GameDataTabs.CODEX_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(CodexDatabaseAsset), TITLE);
    }

    internal sealed class MusicSection : IGameDataSection
    {
        private const string TITLE = "Music Asset Provider";

        string IGameDataSection.Tab => GameDataTabs.MUSIC;

        int IGameDataSection.Order => GameDataTabs.MUSIC_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(MusicAssetProvider), TITLE, AudioListInspector.Create);
    }

    internal sealed class SoundEffectsSection : IGameDataSection
    {
        private const string TITLE = "SFX Asset Provider";

        string IGameDataSection.Tab => GameDataTabs.SOUND_EFFECTS;

        int IGameDataSection.Order => GameDataTabs.SOUND_EFFECTS_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(SfxAssetProvider), TITLE, AudioListInspector.Create);
    }

    internal sealed class TextSection : IGameDataSection
    {
        private const string TITLE = "Localisation Master";

        string IGameDataSection.Tab => GameDataTabs.TEXT;

        int IGameDataSection.Order => GameDataTabs.TEXT_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create()
        {
            ILocalisationFiles files = new LocalisationFiles();

            return new ProjectAssetInspector(files.MasterType, TITLE);
        }
    }

    internal sealed class SystemSoundsSection : IGameDataSection
    {
        private const string TITLE = "System Sound Config";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(SystemSoundConfig), TITLE);
    }

    internal sealed class TransitionsSection : IGameDataSection
    {
        private const string TITLE = "Transition Config";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 10;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(TransitionConfig), TITLE);
    }

    internal sealed class TransitionDatabaseSection : IGameDataSection
    {
        private const string TITLE = "Transition Database";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 20;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(TransitionDatabase), TITLE);
    }

    internal sealed class DialogueWindowSection : IGameDataSection
    {
        private const string TITLE = "Dialogue Window UI Provider";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 30;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(DialogueWindowUIProvider), TITLE);
    }

    internal sealed class DialogueTextStylesSection : IGameDataSection
    {
        private const string TITLE = "Dialogue Text Styles";

        string IGameDataSection.Tab => GameDataTabs.SYSTEM;

        int IGameDataSection.Order => GameDataTabs.SYSTEM_ORDER + 40;

        string IGameDataSection.Title => TITLE;

        VisualElement IGameDataSection.Create() => new ProjectAssetInspector(typeof(DialogueTextStyles), TITLE);
    }
}
