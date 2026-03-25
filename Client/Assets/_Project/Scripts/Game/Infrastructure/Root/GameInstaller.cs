using System;
using _Project.Scripts.Game.Infrastructure.AssetManagement;
using _Project.Scripts.Game.Infrastructure.SceneManagement;
using _Project.Scripts.Game.Infrastructure.Services.Input;
using _Project.Scripts.Game.Infrastructure.Services.ObjectPool;
using _Project.Scripts.Game.Infrastructure.Services.PrefabFactory;
using _Project.Scripts.Game.Infrastructure.Services.Sdk;
using _Project.Scripts.Game.Infrastructure.Services.Update;
using _Project.Scripts.Game.Infrastructure.States;
using _Project.Scripts.Game.Settings;
using _Project.Scripts.Game.Settings.Services;
using _Project.Scripts.Game.UI.Root;
using _Project.Scripts.Game.UI.Services.LoadingScreen;
using _Project.Scripts.Game.UI.Services.Popup;
using _Project.Scripts.Game.UI.Services.Screen;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using Resolution = Reflex.Enums.Resolution;

namespace _Project.Scripts.Game.Infrastructure.Root
{
    public class GameInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private UpdateService _updateService;

        public void InstallBindings(ContainerBuilder builder)
        {
            BindAssetProvider(builder);
            BindSettingsProvider(builder);
            BindMonoService(builder);
            BindInputService(builder);
            BindSdkService(builder);
            BindSceneSwitcher(builder);
            BindPrefabByKeyFactory(builder);
            BindGameStateMachine(builder);
            BindGameStateFactory(builder);
            BindObjectPoolService(builder);
            BindUI(builder);
        }

        private void BindAssetProvider(ContainerBuilder builder) => 
            builder.RegisterType(typeof(AssetProvider), new[] { typeof(IAssetProvider) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindSettingsProvider(ContainerBuilder builder) => 
            builder.RegisterType(typeof(SettingsProvider), new[] { typeof(ISettingsProvider) }, Lifetime.Singleton, Resolution.Lazy);

        private static void BindInputService(ContainerBuilder builder) =>
            builder.RegisterType(
                Application.isMobilePlatform
                    ? typeof(MobileInputService)
                    : typeof(DesktopInputService),
                new[] { typeof(IInputService) },
                Lifetime.Singleton,
                Resolution.Lazy);

        private void BindMonoService(ContainerBuilder builder) =>
            builder.RegisterValue(_updateService, new[] { typeof(IUpdateService) });

        private void BindSdkService(ContainerBuilder builder) => 
            builder.RegisterType(typeof(GamePushService), new[] { typeof(ISdkService) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindSceneSwitcher(ContainerBuilder builder) => 
            builder.RegisterType(typeof(SceneSwitcher), new[] { typeof(ISceneSwitcher) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindPrefabByKeyFactory(ContainerBuilder builder) => 
            builder.RegisterType(typeof(PrefabByKeyFactory), new[] { typeof(IPrefabByKeyFactory) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindGameStateMachine(ContainerBuilder builder) => 
            builder.RegisterType(typeof(GameStateMachine), new[] { typeof(GameStateMachine) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindGameStateFactory(ContainerBuilder builder) => 
            builder.RegisterType(typeof(GameStatesFactory), new[] { typeof(GameStatesFactory) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindUI(ContainerBuilder builder)
        {
            BindUIRoot(builder);
            
            BindScreenService(builder);
            BindScreenFactory(builder);
            
            BindPopupService(builder);
            BindPopupFactory(builder);
            
            BindLoadingScreenService(builder);
        }

        private void BindPopupFactory(ContainerBuilder builder) => 
            builder.RegisterType(typeof(PopupFactory), new[] { typeof(IPopupFactory) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindPopupService(ContainerBuilder builder) => 
            builder.RegisterType(typeof(PopupService), new[] { typeof(IPopupService) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindUIRoot(ContainerBuilder builder) => 
            builder.RegisterType(typeof(UIRootProxy), new[] { typeof(IUIRoot) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindScreenFactory(ContainerBuilder builder) => 
            builder.RegisterType(typeof(ScreenFactory), new[] { typeof(IScreenFactory) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindLoadingScreenService(ContainerBuilder builder) => 
            builder.RegisterType(typeof(LoadingScreenService), new[] { typeof(ILoadingScreenService) }, Lifetime.Singleton, Resolution.Lazy);

        private void BindScreenService(ContainerBuilder builder) => 
            builder.RegisterType(typeof(ScreenService), new[] { typeof(IScreenService) }, Lifetime.Singleton, Resolution.Lazy);
        
        private void BindObjectPoolService(ContainerBuilder builder) => 
            builder.RegisterType(typeof(NightPoolService), new[] { typeof(IObjectPoolService) }, Lifetime.Singleton, Resolution.Lazy);
    }
}