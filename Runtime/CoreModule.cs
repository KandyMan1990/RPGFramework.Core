using System;
using System.Threading.Tasks;
using RPGFramework.Core.Databases;
using RPGFramework.Core.Dialogue;
using RPGFramework.Core.Equipment;
using RPGFramework.Core.Input;
using RPGFramework.Core.Items;
using RPGFramework.Core.PlayerLoop;
using RPGFramework.Core.SaveData;
using RPGFramework.Core.Settings;
using RPGFramework.Core.SharedTypes;
using RPGFramework.Core.Shops;
using RPGFramework.Core.Spells;
using RPGFramework.Core.Store;
using RPGFramework.Core.StreamingAssets;
using RPGFramework.Core.Transitions;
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
        private readonly byte                 m_InitialModuleId;
        private readonly AudioListenerHandOff m_AudioListeners;

        private ISceneDatabase     m_SceneDatabase;
        private IModuleDatabase    m_ModuleDatabase;
        private IModuleRouter      m_Router;
        private ITransitionService m_Transitions;
        private Task               m_Changing;

        private CoreModule(byte initialModuleId)
        {
            DIContainer diContainer = new DIContainer();

            m_GlobalContainer = diContainer;
            m_GlobalResolver  = diContainer;
            m_Modules         = new ModuleStack(this);
            m_InitialModuleId = initialModuleId;
            m_AudioListeners  = new AudioListenerHandOff();
            m_Changing        = Task.CompletedTask;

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
            core.m_GlobalResolver.Resolve<IInputBindingsLoader>().Load();

            await globalInstaller.Bootstrap(core.m_GlobalResolver);

            core.m_SceneDatabase  = core.m_GlobalResolver.Resolve<ISceneDatabase>();
            core.m_ModuleDatabase = core.m_GlobalResolver.Resolve<IModuleDatabase>();
            core.m_Router         = core.m_GlobalResolver.Resolve<IModuleRouter>();
            core.m_Transitions    = core.m_GlobalResolver.Resolve<ITransitionService>();

            return core;
        }

        Task ICoreModule.StartAsync()
        {
            Task started = m_Modules.ApplyAsync(ModuleChange.Clear(m_InitialModuleId));

            m_Changing = started;

            return started;
        }

        Task ICoreModule.RequestModuleChangeAsync(byte outcome)
        {
            Task change = ChangeAfterAsync(m_Changing, outcome);

            m_Changing = change;

            return change;
        }

        private async Task ChangeAfterAsync(Task previous, byte outcome)
        {
            await Task.WhenAny(previous);

            ModuleChange change = m_Router.Route(m_Modules.TopModuleId, outcome);

            await m_Modules.ApplyAsync(change);
        }

        async Task<StackedModule> IModuleHost.LoadAsync(byte moduleId, bool alone)
        {
            Type   moduleType = m_ModuleDatabase.GetModuleType(moduleId);
            string sceneName  = m_SceneDatabase.GetSceneNameForModule(moduleType);

            if (alone)
            {
                m_AudioListeners.ForgetAll();

                await SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            }
            else
            {
                await m_AudioListeners.LoadOverAsync(sceneName);
            }

            Scene        scene          = SceneManager.GetSceneByName(sceneName);
            DIContainer  diContainer    = new DIContainer();
            IDIContainer sceneContainer = diContainer;
            IDIResolver  sceneResolver  = diContainer;

            sceneContainer.SetFallback(m_GlobalContainer);
            sceneContainer.BindSingletonFromInstance<IModuleScene>(new ModuleScene(scene));
            FindSceneInstaller(scene).InstallBindings(sceneContainer);
            FindModuleBindings(scene).Bind(sceneContainer);
            sceneContainer.BuildNonLazy();

            IModule       module  = (IModule)sceneResolver.Resolve(moduleType);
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
            GameObject[] roots = scene.GetRootGameObjects();

            for (int i = 0; i < roots.Length; i++)
            {
                SceneInstallerMonoBehaviour installer = roots[i].GetComponentInChildren<SceneInstallerMonoBehaviour>();

                if (installer != null)
                {
                    return installer.SceneInstaller;
                }
            }

            throw new InvalidOperationException($"{nameof(CoreModule)}::{nameof(FindSceneInstaller)} Scene [{scene.name}] has no {nameof(SceneInstallerMonoBehaviour)}");
        }

        private static IModuleBindings FindModuleBindings(Scene scene)
        {
            GameObject[] roots = scene.GetRootGameObjects();

            for (int i = 0; i < roots.Length; i++)
            {
                IModuleBindings bindings = roots[i].GetComponentInChildren<IModuleBindings>();

                if (bindings != null)
                {
                    return bindings;
                }
            }

            throw new InvalidOperationException($"{nameof(CoreModule)}::{nameof(FindModuleBindings)} Scene [{scene.name}] has no component implementing {nameof(IModuleBindings)}");
        }

        private void OnApplicationQuit()
        {
            Application.quitting -= OnApplicationQuit;

            foreach (StackedModule module in m_Modules.Modules)
            {
                module.Container.Dispose();
            }

            m_GlobalContainer.Dispose();
        }

        private static void InstallCoreBindings(ICoreModule core, IDIContainer container)
        {
            container.BindSingletonFromInstance<ICoreModule>(core);

            container.BindInterfacesToSelfSingletonIfNotRegistered<InputRouter>();
            container.BindSingletonIfNotRegistered<ITransitionService, TransitionService>();

            container.BindSingletonFromInstanceIfNotRegistered<ISaveStorage>(new FileSaveStorage(Application.persistentDataPath));
            container.BindInterfacesToSelfSingletonIfNotRegistered<SaveDataService>();
            container.BindInterfacesToSelfSingletonIfNotRegistered<SettingsService>();
            container.BindInterfacesToSelfSingletonIfNotRegistered<MemoryService>();
            container.BindSingletonIfNotRegistered<IInputActionsProvider, ProjectInputActionsProvider>();
            container.BindInterfacesToSelfSingletonIfNotRegistered<InputRebindingService>();

            container.BindTransientIfNotRegistered<IDialogueWindow, DialogueWindow>();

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
            container.BindSingletonIfNotRegistered<IInventoryStore, InventoryStore>();
            container.BindSingletonIfNotRegistered<IEquipmentStore, EquipmentStore>();
            container.BindSingletonIfNotRegistered<IEquipmentInventoryStore, EquipmentInventoryStore>();
            container.BindSingletonIfNotRegistered<IItemSortOrder, ItemSortOrder>();
            container.BindSingletonIfNotRegistered<IMessageSpeedStore, MessageSpeedStore>();
            container.BindSingletonIfNotRegistered<IPausedMusicStore, PausedMusicStore>();
            container.BindSingletonIfNotRegistered<IFrameClock, UnityFrameClock>();
            container.BindSingletonIfNotRegistered<ICountdownStore, CountdownStore>();
            container.BindSingletonIfNotRegistered<IPlayTimeStore, PlayTimeCounter>();
            container.BindSingletonIfNotRegistered<IGamepadMotors, InputSystemGamepadMotors>();
            container.BindSingletonIfNotRegistered<IVibrationService, VibrationService>();
            container.BindSingletonIfNotRegistered<ISettingsStore, SettingsStore>();

            container.BindSingletonFromInstanceIfNotRegistered<IItemDatabaseLoader>(new ItemDatabaseLoader(PlatformStreamingAssets(), ItemFile.Location));
            container.BindSingletonIfNotRegistered<IItemEffectDatabase, NullItemEffectDatabase>();
            container.BindSingletonIfNotRegistered<IItemUseService, ItemUseService>();
            container.BindSingletonFromInstanceIfNotRegistered<ISpellDatabaseLoader>(new SpellDatabaseLoader(PlatformStreamingAssets(), SpellFile.Location));
            container.BindSingletonIfNotRegistered<ISpellProvider, NullSpellProvider>();
            container.BindSingletonIfNotRegistered<ISpellEffectDatabase, NullSpellEffectDatabase>();
            container.BindSingletonIfNotRegistered<ISpellCastService, SpellCastService>();
            container.BindSingletonFromInstanceIfNotRegistered<IEquipmentDatabaseLoader>(new EquipmentDatabaseLoader(PlatformStreamingAssets(), EquipmentFile.Location));
            container.BindSingletonIfNotRegistered<IEquipmentProvider, NullEquipmentProvider>();
            container.BindSingletonIfNotRegistered<IEquipService, EquipService>();
            container.BindSingletonIfNotRegistered<IEquipmentOptimiser, EquipmentOptimiser>();
            container.BindSingletonFromInstanceIfNotRegistered<IShopDatabaseLoader>(new ShopDatabaseLoader(PlatformStreamingAssets(), ShopFile.Location));
            container.BindSingletonIfNotRegistered<IGoodsProviderDatabase, NullGoodsProviderDatabase>();
            container.BindSingletonIfNotRegistered<IShopProvider, NullShopProvider>();
            container.BindSingletonIfNotRegistered<IShopService, ShopService>();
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
