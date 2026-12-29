using System;
using RPGFramework.Audio.Music;
using RPGFramework.Audio.Sfx;
using RPGFramework.Localisation.Editor;
using UnityEditor;
using UnityEngine;

namespace RPGFramework.Core.Editor
{
    internal sealed class TextFilesExport : IGameDataExport
    {
        private const string TITLE = "Localisation Master";

        private readonly ILocalisationFiles m_Files;
        private readonly IProjectAssets     m_Assets;

        public TextFilesExport()
        {
            m_Files  = new LocalisationFiles();
            m_Assets = new ProjectAssets();
        }

        string IGameDataExport.Tab => GameDataTabs.TEXT;

        int IGameDataExport.Order => GameDataExportOrder.TEXT;

        string[] IGameDataExport.Problems
        {
            get
            {
                string[] paths = m_Assets.PathsOf(m_Files.MasterType);

                if (paths.Length == 0)
                {
                    return Array.Empty<string>();
                }

                if (paths.Length > 1)
                {
                    return Several(paths);
                }

                return m_Files.GenerateProblems(Master(paths[0]));
            }
        }

        bool IGameDataExport.IsExported
        {
            get
            {
                string[] paths = m_Assets.PathsOf(m_Files.MasterType);

                if (paths.Length == 0)
                {
                    return true;
                }

                return paths.Length == 1 && m_Files.IsGenerated(Master(paths[0]));
            }
        }

        bool IGameDataExport.Export(bool rebuild)
        {
            string[] paths = m_Assets.PathsOf(m_Files.MasterType);

            return paths.Length == 1 && m_Files.Generate(Master(paths[0]));
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild)
        {
            string[] paths = m_Assets.PathsOf(m_Files.MasterType);

            if (paths.Length == 0)
            {
                return Array.Empty<string>();
            }

            return paths.Length > 1 ? Several(paths) : m_Files.GenerateForBuild(Master(paths[0]));
        }

        private static string[] Several(string[] paths)
        {
            return new[] { $"{paths.Length} {TITLE}s in the project ({string.Join(", ", paths)}), where a game has one" };
        }

        private ScriptableObject Master(string path) => (ScriptableObject)m_Assets.Load(path, m_Files.MasterType);
    }

    internal sealed class StatusFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        // A project with no Status Database still writes a file, of no statuses, as every game reads it as it starts.
        public StatusFileExport()
        {
            m_File = new DatabaseFileExport<StatusDatabaseAsset>(StatusExport.TITLE, StatusExport.FILE_PATH, StatusExport.ProjectProblems, StatusExport.IsExported, StatusExport.Export,
                                                                 StatusExport.IsEmptyExported, StatusExport.ExportEmpty);
        }

        string IGameDataExport.Tab => GameDataTabs.STATUSES;

        int IGameDataExport.Order => GameDataExportOrder.STATUSES;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class ClassFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        // A project with no Class Database still writes a file, of no classes, as every game reads it as it starts.
        public ClassFileExport()
        {
            m_File = new DatabaseFileExport<ClassDatabaseAsset>(ClassExport.TITLE, ClassExport.FILE_PATH, ClassExport.Problems, ClassExport.IsExported, ClassExport.Export,
                                                                ClassExport.IsEmptyExported, ClassExport.ExportEmpty);
        }

        string IGameDataExport.Tab => GameDataTabs.CLASSES;

        int IGameDataExport.Order => GameDataExportOrder.CLASSES;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class CharacterFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        // A project with no Character Database still writes a file, of no characters, as every game reads it as it starts.
        public CharacterFileExport()
        {
            m_File = new DatabaseFileExport<CharacterDatabaseAsset>(CharacterExport.TITLE, CharacterExport.FILE_PATH, CharacterExport.ProjectProblems, CharacterExport.IsExported, CharacterExport.Export,
                                                                    CharacterExport.IsEmptyExported, CharacterExport.ExportEmpty);
        }

        string IGameDataExport.Tab => GameDataTabs.CHARACTERS;

        int IGameDataExport.Order => GameDataExportOrder.CHARACTERS;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class ItemFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        public ItemFileExport()
        {
            m_File = new DatabaseFileExport<ItemDatabaseAsset>(ItemExport.TITLE, ItemExport.FILE_PATH, ItemExport.ProjectProblems, ItemExport.IsExported, ItemExport.Export);
        }

        string IGameDataExport.Tab => GameDataTabs.ITEMS;

        int IGameDataExport.Order => GameDataExportOrder.ITEMS;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class SpellFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        public SpellFileExport()
        {
            m_File = new DatabaseFileExport<SpellDatabaseAsset>(SpellExport.TITLE, SpellExport.FILE_PATH, SpellExport.ProjectProblems, SpellExport.IsExported, SpellExport.Export);
        }

        string IGameDataExport.Tab => GameDataTabs.SPELLS;

        int IGameDataExport.Order => GameDataExportOrder.SPELLS;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class EquipmentFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        public EquipmentFileExport()
        {
            m_File = new DatabaseFileExport<EquipmentDatabaseAsset>(EquipmentExport.TITLE, EquipmentExport.FILE_PATH, EquipmentExport.ProjectProblems, EquipmentExport.IsExported, EquipmentExport.Export);
        }

        string IGameDataExport.Tab => GameDataTabs.EQUIPMENT;

        int IGameDataExport.Order => GameDataExportOrder.EQUIPMENT;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class ShopFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        public ShopFileExport()
        {
            m_File = new DatabaseFileExport<ShopDatabaseAsset>(ShopExport.TITLE, ShopExport.FILE_PATH, ShopExport.ProjectProblems, ShopExport.IsExported, ShopExport.Export);
        }

        string IGameDataExport.Tab => GameDataTabs.SHOPS;

        int IGameDataExport.Order => GameDataExportOrder.SHOPS;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class CodexFileExport : IGameDataExport
    {
        private readonly IDatabaseFileExport m_File;

        // A project with no Codex Database still writes a codex, an empty one, as every battle reads it.
        public CodexFileExport()
        {
            m_File = new DatabaseFileExport<CodexDatabaseAsset>(CodexExport.TITLE, CodexExport.FILE_PATH, CodexExport.ProjectProblems, CodexExport.IsExported, CodexExport.Export,
                                                                CodexExport.IsEmptyExported, CodexExport.ExportEmpty);
        }

        string IGameDataExport.Tab => GameDataTabs.CODEX;

        int IGameDataExport.Order => GameDataExportOrder.CODEX;

        string[] IGameDataExport.Problems => m_File.Problems;

        bool IGameDataExport.IsExported => m_File.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_File.Export();

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_File.BuildForPlayer();
    }

    internal sealed class MusicBundlesExport : IGameDataExport
    {
        private readonly AudioBundleExport m_Bundles;

        public MusicBundlesExport()
        {
            m_Bundles = new AudioBundleExport(typeof(MusicAssetProvider), "Music Asset Provider");
        }

        string IGameDataExport.Tab => GameDataTabs.MUSIC;

        int IGameDataExport.Order => GameDataExportOrder.MUSIC;

        string[] IGameDataExport.Problems => m_Bundles.Problems;

        bool IGameDataExport.IsExported => m_Bundles.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_Bundles.Export(rebuild);

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_Bundles.BuildForPlayer(platform, rebuild);
    }

    internal sealed class SoundEffectBundlesExport : IGameDataExport
    {
        private readonly AudioBundleExport m_Bundles;

        public SoundEffectBundlesExport()
        {
            m_Bundles = new AudioBundleExport(typeof(SfxAssetProvider), "SFX Asset Provider");
        }

        string IGameDataExport.Tab => GameDataTabs.SOUND_EFFECTS;

        int IGameDataExport.Order => GameDataExportOrder.SOUND_EFFECTS;

        string[] IGameDataExport.Problems => m_Bundles.Problems;

        bool IGameDataExport.IsExported => m_Bundles.IsExported;

        bool IGameDataExport.Export(bool rebuild)
        {
            m_Bundles.Export(rebuild);

            return false;
        }

        string[] IGameDataExport.BuildForPlayer(BuildTarget platform, bool rebuild) => m_Bundles.BuildForPlayer(platform, rebuild);
    }
}
