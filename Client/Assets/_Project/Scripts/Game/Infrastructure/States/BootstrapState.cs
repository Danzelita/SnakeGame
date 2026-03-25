using System.Collections.Generic;
using _Project.Scripts.Game.Gameplay.Root;
using _Project.Scripts.Game.Infrastructure.AssetManagement;
using _Project.Scripts.Game.Infrastructure.Services.Sdk;
using _Project.Scripts.Game.Settings;
using _Project.Scripts.Game.Settings.Root;
using _Project.Scripts.Game.Settings.Services;
using _Project.Scripts.Game.UI.Root;
using _Project.Scripts.Game.UI.Services.LoadingScreen;
using _Project.Scripts.Game.UI.Services.Popup;
using _Project.Scripts.Game.UI.Services.Screen;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.States
{
    public class BootstrapState : IState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly ISdkService _sdkService;
        private readonly IAssetProvider _assetProvider;
        private readonly ISettingsProvider _settingsProvider;
        private readonly IUIRoot _uiRoot;
        private readonly ILoadingScreenService _loadingScreenService;
        private readonly IScreenFactory _screenFactory;
        private readonly IPopupFactory _popupFactory;

        public BootstrapState(GameStateMachine gameStateMachine, ISdkService sdkService,
            IAssetProvider assetProvider, ISettingsProvider settingsProvider, IUIRoot uiRoot,
            ILoadingScreenService loadingScreenService, IScreenFactory screenFactory, IPopupFactory popupFactory)
        {
            _gameStateMachine = gameStateMachine;
            _sdkService = sdkService;
            _assetProvider = assetProvider;
            _settingsProvider = settingsProvider;
            _uiRoot = uiRoot;
            _loadingScreenService = loadingScreenService;
            _screenFactory = screenFactory;
            _popupFactory = popupFactory;
        }

        public void Enter() =>
            BootstrapAsync();

        public void Exit()
        {
        }

        private async void BootstrapAsync()
        {
            await _assetProvider.InitializeAsync();
            await _uiRoot.InitializeAsync();

            _loadingScreenService.Show();

            await InitializeAsyncServices();

            GameSettings gameSettings = _settingsProvider.GameSettings;
            _screenFactory.Initialize(gameSettings);
            _popupFactory.Initialize(gameSettings);
            
            Debug.Log("Initialized");

            _gameStateMachine.Enter<GameplayState, GameplayEnterParams>(new GameplayEnterParams());
        }

        private UniTask InitializeAsyncServices()
        {
            List<UniTask> tasks = new();

            tasks.Add(_sdkService.InitializeAsync());
            tasks.Add(_settingsProvider.InitializeAsync());

            return UniTask.WhenAll(tasks);
        }
    }
}