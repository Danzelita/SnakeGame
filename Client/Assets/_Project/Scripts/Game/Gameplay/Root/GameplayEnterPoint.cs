using _Project.Scripts.Game.Multiplayer;
using _Project.Scripts.Game.Settings.Services;
using _Project.Scripts.Game.UI.Popups;
using _Project.Scripts.Game.UI.Services.LoadingScreen;
using _Project.Scripts.Game.UI.Services.Popup;
using Cysharp.Threading.Tasks;
using Reflex.Attributes;
using UnityEngine;

namespace _Project.Scripts.Game.Gameplay.Root
{
    public class GameplayEnterPoint : MonoBehaviour
    {
        [SerializeField] private MultiplayerManager _multiplayerManager;
        private ISettingsProvider _settingsProvider;
        private ILoadingScreenService _loadingScreenService;
        private IPopupService _popupService;

        private ClosePopupToken _token;

        [Inject]
        void Construct(ISettingsProvider settingsProvider, IPopupService popupService, ILoadingScreenService loadingScreenService)
        {
            _popupService = popupService;
            _loadingScreenService = loadingScreenService;
            _settingsProvider = settingsProvider;
        }
        public async void Enter(GameplayEnterParams enterParams)
        {
            _multiplayerManager.Initialize(_settingsProvider.GameSettings);
            
            await _multiplayerManager.Connect();
            
            _loadingScreenService.Hide();

            _token = await _popupService.ShowPopup<StarterPopup>(Callback);


            //_multiplayerManager.Join("TEST");
        }

        private void Callback(object obj)
        {
            _multiplayerManager.Join(obj.ToString());
            _token.Close();
        }
    }
}