#if UNITY_EDITOR
using System;
#endif
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Display;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Input;
using RPGFramework.Core.Items;
using RPGFramework.Core.Levels;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Settings;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Statuses;
using RPGFramework.Core.Store;
using RPGFramework.Core.StreamingAssets;
using RPGFramework.Core.Transitions;
using RPGFramework.Core.UI;
using RPGFramework.DI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPGFramework.Core
{
    public static class CoreModuleFactory
    {
        public static Task<ICoreModule> Create(GlobalInstallerBase globalInstaller, byte initialModuleId)
        {
            return CoreModule.Create(globalInstaller, initialModuleId);
        }
    }

    internal sealed class CoreModule : ICoreModule, IModuleHost
    {
        private readonly IDIContainer         m_GlobalContainer;
        private readonly IDIResolver          m_GlobalResolver;
        private readonly ModuleStack          m_Modules;
        private readonly ModuleChangeQueue    m_Changes;
        private readonly byte                 m_InitialModuleId;
        private readonly AudioListenerHandOff m_AudioListeners;

        private IModuleDatabase    m_ModuleDatabase;
        private IModuleRouter      m_Router;
        private ITransitionService m_Transitions;
        private SafeArea           m_SafeArea;
        private ISettingsService   m_Settings;

        private CoreModule(byte initialModuleId)
        {
            DIContainer diContainer = new DIContainer();

            m_GlobalContainer = diContainer;
            m_GlobalResolver  = diContainer;
            m_Modules         = new ModuleStack(this);
            m_Changes         = new ModuleChangeQueue();
            m_InitialModuleId = initialModuleId;
            m_AudioListeners  = new AudioListenerHandOff();

            Application.quitting += OnApplicationQuit;
        }

        internal static async Task<ICoreModule> Create(GlobalInstallerBase globalInstaller, byte initialModuleId)
        {
            CoreModule core = new CoreModule(initialModuleId);

            globalInstaller.InstallBindings(core.m_GlobalContainer);

            InstallCoreBindings(core, core.m_GlobalContainer);

            core.m_GlobalContainer.BuildNonLazy();

            // Before the game's own start-up, which may read a setting.
            core.m_GlobalResolver.Resolve<ISettingsLoader>().Load();
            core.m_Settings = core.m_GlobalResolver.Resolve<ISettingsService>();
            core.m_GlobalResolver.Resolve<IInputBindingsLoader>().Load();
            core.m_GlobalResolver.Resolve<IDisplayService>().Start(core.m_GlobalResolver.Resolve<ISettingsStore>().FrameRate);

            await core.m_GlobalResolver.Resolve<IStatusDatabaseLoader>().LoadAsync();
            await core.m_GlobalResolver.Resolve<IClassDatabaseLoader>().LoadAsync();
            await core.m_GlobalResolver.Resolve<ICharacterDatabaseLoader>().LoadAsync();
            await globalInstaller.Bootstrap(core.m_GlobalResolver);

            core.m_ModuleDatabase = core.m_GlobalResolver.Resolve<IModuleDatabase>();
            core.m_Router         = core.m_GlobalResolver.Resolve<IModuleRouter>();
            core.m_Transitions    = core.m_GlobalResolver.Resolve<ITransitionService>();
            core.m_SafeArea       = new SafeArea(core.m_GlobalResolver.Resolve<IGameWindow>());

#if UNITY_EDITOR
            DialogueCommandDatabaseCheck.Log(core.m_GlobalResolver.Resolve<IDialogueCommandDatabase>());
#endif

            return core;
        }

        Task ICoreModule.StartAsync()
        {
            return m_Changes.RunAsync(EnterFirstAsync);
        }

        Task ICoreModule.RequestModuleChangeAsync(byte outcome)
        {
            return m_Changes.RunAsync(() => ChangeAsync(outcome));
        }

        private Task EnterFirstAsync()
        {
            return m_Modules.ApplyAsync(ModuleChange.Clear(m_InitialModuleId));
        }

        private Task ChangeAsync(byte outcome)
        {
            ModuleChange change = m_Router.Route(m_Modules.TopModuleId, outcome);

            return m_Modules.ApplyAsync(change);
        }

        async Task<StackedModule> IModuleHost.LoadAsync(byte moduleId, bool alone)
        {
            ModuleDefinition definition = m_ModuleDatabase.GetModule(moduleId);

            if (alone)
            {
                m_AudioListeners.ForgetAll();

                await SceneManager.LoadSceneAsync(definition.Scene, LoadSceneMode.Single);
            }
            else
            {
                await m_AudioListeners.LoadOverAsync(definition.Scene);
            }

            Scene        scene          = SceneManager.GetSceneByName(definition.Scene);
            DIContainer  diContainer    = new DIContainer();
            IDIContainer sceneContainer = diContainer;
            IDIResolver  sceneResolver  = diContainer;

            sceneContainer.SetFallback(m_GlobalContainer);
            sceneContainer.BindSingletonFromInstance<IModuleScene>(new ModuleScene(scene, m_SafeArea));
            FindSceneInstaller(scene).InstallBindings(sceneContainer);
            FindModuleBindings(scene).Bind(sceneContainer);
            sceneContainer.BuildNonLazy();

            IModule       module  = (IModule)sceneResolver.Resolve(definition.ModuleType);
            StackedModule stacked = new StackedModule(moduleId, module, scene, sceneContainer);

            return stacked;
        }

        async Task IModuleHost.UnloadAsync(StackedModule module, bool unloadScene)
        {
            if (unloadScene)
            {
                m_AudioListeners.HandBack(module.Scene);

                await SceneManager.UnloadSceneAsync(module.Scene);
            }

            module.Container.Dispose();
        }

        Task IModuleHost.CoverAsync(ModuleChange change)
        {
            return m_Transitions.CoverAsync(change.Cover);
        }

        Task<bool> IModuleHost.RevealAsync(ModuleChange change)
        {
            return m_Transitions.RevealAsync(change.Reveal);
        }


        private static SceneInstallerBase FindSceneInstaller(Scene scene)
        {
            SceneInstallerMonoBehaviour holder = ModuleSceneContents.FindInstaller(scene.GetRootGameObjects());

#if UNITY_EDITOR
            if (holder == null || holder.SceneInstaller == null)
            {
                throw new InvalidOperationException($"{nameof(CoreModule)}::{nameof(FindSceneInstaller)} Scene [{scene.name}] needs an active {nameof(SceneInstallerMonoBehaviour)} with a scene installer assigned");
            }
#endif

            return holder.SceneInstaller;
        }

        private static IModuleBindings FindModuleBindings(Scene scene)
        {
            IModuleBindings bindings = ModuleSceneContents.FindBindings(scene.GetRootGameObjects());

#if UNITY_EDITOR
            if (bindings == null)
            {
                throw new InvalidOperationException($"{nameof(CoreModule)}::{nameof(FindModuleBindings)} Scene [{scene.name}] has no active component implementing {nameof(IModuleBindings)}");
            }
#endif

            return bindings;
        }

        private void OnApplicationQuit()
        {
            Application.quitting -= OnApplicationQuit;

            // A menu writes the settings as it closes, which it does not do when the window is closed over it.
            m_Settings?.Commit();

            foreach (StackedModule module in m_Modules.Modules)
            {
                module.Container.Dispose();
            }

            m_GlobalContainer.Dispose();

#if UNITY_EDITOR
            m_SafeArea?.Restore();
#endif
        }

        private static void InstallCoreBindings(ICoreModule core, IDIContainer container)
        {
            IStreamingAssetLoader streamingAssets = PlatformStreamingAssets();
            StatusDatabase        statuses        = new StatusDatabase(streamingAssets, StatusFile.Location);
            ClassDatabase         classes         = new ClassDatabase(streamingAssets, ClassFile.Location);
            CharacterPortraits    portraits       = new CharacterPortraits(streamingAssets, CharacterFile.Location);
            CharacterDatabase     characters      = new CharacterDatabase(streamingAssets, CharacterFile.Location, portraits);

            container.BindSingletonFromInstance<ICoreModule>(core);

            container.BindInterfacesToSelfSingletonIfNotRegistered<InputRouter>();
            container.BindSingletonIfNotRegistered<ITransitionService, TransitionService>();

            container.BindSingletonFromInstanceIfNotRegistered<ISaveStorage>(new FileSaveStorage(Application.persistentDataPath));
            container.BindInterfacesToSelfSingletonIfNotRegistered<SaveDataService>();
            container.BindInterfacesToSelfSingletonIfNotRegistered<SettingsService>();
            container.BindInterfacesToSelfSingletonIfNotRegistered<MemoryService>();
            container.BindSingletonIfNotRegistered<IInputActionsProvider, ProjectInputActionsProvider>();
            container.BindSingletonIfNotRegistered<IButtonPromptService, ButtonPromptService>().AsNonLazy();

            container.BindInterfacesToSelfSingletonIfNotRegistered<InputRebindingService>();

            container.BindTransientIfNotRegistered<IDialogueWindow, DialogueWindow>();
            container.BindSingletonIfNotRegistered<IDialogueCommandDatabase, NullDialogueCommandDatabase>();
            container.BindSingletonIfNotRegistered<IDialogueWords, DialogueWords>();
            container.BindSingletonIfNotRegistered<IMarkupService, MarkupService>();

            container.BindSingletonIfNotRegistered<ICurrentModuleStore, CurrentModuleStore>();
            container.BindSingletonIfNotRegistered<ISaveEnabledStore, SaveEnabledStore>();
            container.BindSingletonIfNotRegistered<IPartySelectStore, PartySelectStore>();
            container.BindSingletonIfNotRegistered<ILocationNameStore, LocationNameStore>();
            container.BindSingletonIfNotRegistered<IBattleMusicStore, BattleMusicStore>();
            container.BindSingletonIfNotRegistered<ISongVolumeStore, SongVolumeStore>();
            container.BindSingletonIfNotRegistered<IMoneyStore, MoneyStore>();
            container.BindSingletonIfNotRegistered<IPartyStore, PartyStore>();
            container.BindSingletonIfNotRegistered<IChosenNameStore, ChosenNameStore>();
            container.BindSingletonIfNotRegistered<IHitPointStore, HitPointStore>();
            container.BindSingletonIfNotRegistered<IStatusStore, StatusStore>();
            container.BindSingletonIfNotRegistered<ILevelStore, LevelStore>();
            container.BindSingletonIfNotRegistered<IInventoryStore, InventoryStore>();
            container.BindSingletonIfNotRegistered<IEquipmentStore, EquipmentStore>();
            container.BindSingletonIfNotRegistered<IEquipmentInventoryStore, EquipmentInventoryStore>();
            container.BindSingletonIfNotRegistered<IItemSortOrder, ItemSortOrder>();
            container.BindSingletonIfNotRegistered<IMessageSpeedStore, MessageSpeedStore>();
            container.BindSingletonIfNotRegistered<IPauseStore, PauseStore>();
            container.BindSingletonIfNotRegistered<INoticeStore, NoticeStore>();
            container.BindSingletonIfNotRegistered<IPausedMusicStore, PausedMusicStore>();
            container.BindSingletonIfNotRegistered<IFrameClock, UnityFrameClock>();
            container.BindSingletonIfNotRegistered<ICountdownStore, CountdownStore>();
            container.BindSingletonIfNotRegistered<IPlayTimeStore, PlayTimeCounter>();
            container.BindSingletonIfNotRegistered<IGamepadMotors, InputSystemGamepadMotors>();
            container.BindSingletonIfNotRegistered<IVibrationService, VibrationService>();
            container.BindSingletonIfNotRegistered<ISettingsStore, SettingsStore>();

#if UNITY_EDITOR
            container.BindSingletonIfNotRegistered<IGameWindow, EditorGameWindow>();
#else
            container.BindSingletonIfNotRegistered<IGameWindow, UnityGameWindow>();
#endif
            container.BindSingletonIfNotRegistered<IGameQuality, UnityGameQuality>();
            container.BindSingletonIfNotRegistered<IDisplayService, DisplayService>();

            container.BindSingletonFromInstanceIfNotRegistered<IStreamingAssetLoader>(streamingAssets);
            container.BindSingletonFromInstanceIfNotRegistered<IStatusDatabase>(statuses);
            container.BindSingletonFromInstanceIfNotRegistered<IStatusDatabaseLoader>(statuses);
            container.BindSingletonIfNotRegistered<IStatusWalkService, StatusWalkService>();
            container.BindSingletonFromInstanceIfNotRegistered<IClassDatabase>(classes);
            container.BindSingletonFromInstanceIfNotRegistered<IClassDatabaseLoader>(classes);
            container.BindSingletonFromInstanceIfNotRegistered<ICharacterDatabase>(characters);
            container.BindSingletonFromInstanceIfNotRegistered<ICharacterDatabaseLoader>(characters);
            container.BindSingletonFromInstanceIfNotRegistered<ICharacterPortraitLoader>(portraits);
            container.BindSingletonIfNotRegistered<ILevelProvider, ClassLevelProvider>();
            container.BindSingletonIfNotRegistered<IGrowthProvider, NullGrowthProvider>();
            container.BindSingletonIfNotRegistered<IExperienceService, ExperienceService>();
            container.BindSingletonFromInstanceIfNotRegistered<IItemDatabaseLoader>(new ItemDatabaseLoader(streamingAssets, ItemFile.Location));
            container.BindSingletonIfNotRegistered<IItemEffectDatabase, NullItemEffectDatabase>();
            container.BindSingletonIfNotRegistered<IItemUseService, ItemUseService>();
            container.BindSingletonFromInstanceIfNotRegistered<ISpellDatabaseLoader>(new SpellDatabaseLoader(streamingAssets, SpellFile.Location));
            container.BindSingletonIfNotRegistered<ISpellProvider, NullSpellProvider>();
            container.BindSingletonIfNotRegistered<ISpellEffectDatabase, NullSpellEffectDatabase>();
            container.BindSingletonIfNotRegistered<ISpellCastService, SpellCastService>();
            container.BindSingletonFromInstanceIfNotRegistered<IEquipmentDatabaseLoader>(new EquipmentDatabaseLoader(streamingAssets, EquipmentFile.Location));
            container.BindSingletonIfNotRegistered<IEquipmentProvider, NullEquipmentProvider>();
            container.BindSingletonIfNotRegistered<IEquipService, EquipService>();
            container.BindSingletonIfNotRegistered<IEquipmentOptimiser, EquipmentOptimiser>();
            container.BindSingletonFromInstanceIfNotRegistered<IShopDatabaseLoader>(new ShopDatabaseLoader(streamingAssets, ShopFile.Location));
            container.BindSingletonIfNotRegistered<IGoodsProviderDatabase, NullGoodsProviderDatabase>();
            container.BindSingletonIfNotRegistered<IShopProvider, NullShopProvider>();
            container.BindSingletonIfNotRegistered<IShopService, ShopService>();
            container.BindSingletonFromInstanceIfNotRegistered<ICodexDatabaseLoader>(new CodexDatabaseLoader(streamingAssets, CodexFile.Location));
            container.BindSingletonIfNotRegistered<ICodexStateStore, CodexStateStore>();
        }

        private static IStreamingAssetLoader PlatformStreamingAssets()
        {
#if (UNITY_ANDROID || UNITY_WEBGL) && !UNITY_EDITOR
            return new WebStreamingAssetLoader();
#else
            return new FileStreamingAssetLoader();
#endif
        }
    }
}
