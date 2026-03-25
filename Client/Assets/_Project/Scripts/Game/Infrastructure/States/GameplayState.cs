using _Project.Scripts.Game.Gameplay.Root;
using _Project.Scripts.Game.Infrastructure.SceneManagement;
using _Project.Scripts.Game.UI.Screens;
using _Project.Scripts.Game.UI.Screens.Gameplay;
using _Project.Scripts.Game.UI.Services.LoadingScreen;
using _Project.Scripts.Game.UI.Services.Screen;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.States
{
    public class GameplayState : IPayloadedState<GameplayEnterParams>
    {
        private readonly ISceneSwitcher _sceneSwitcher;
        private readonly IScreenService _screenService;
        private readonly ILoadingScreenService _loadingScreenService;

        public GameplayState(ISceneSwitcher sceneSwitcher, IScreenService screenService, ILoadingScreenService loadingScreenService)
        {
            _sceneSwitcher = sceneSwitcher;
            _screenService = screenService;
            _loadingScreenService = loadingScreenService;
        }

        public void Enter(GameplayEnterParams enterParams) =>
            LoadAsync(enterParams);

        public void Exit()
        {
        }

        private async void LoadAsync(GameplayEnterParams enterParams)
        {
            await _sceneSwitcher.Switch(sceneName: Scenes.Gameplay);

            Object.FindObjectOfType<GameplayEnterPoint>().Enter(enterParams);

            //await _screenService.SetScreen<GameplayScreen>();
            //
            //_loadingScreenService.Hide();
        }
    }
}