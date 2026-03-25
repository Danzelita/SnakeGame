using _Project.Scripts.Game.UI.Root;
using _Project.Scripts.Game.UI.Screens.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Services.Screen
{
    public class ScreenService : IScreenService
    {
        private readonly IScreenFactory _factory;
        private readonly IUIRoot _uiRoot;
        private ScreenBase _currentScreen;

        public ScreenService(IScreenFactory factory, IUIRoot uiRoot)
        {
            _factory = factory;
            _uiRoot = uiRoot;
        }
        
        public async UniTask SetScreen<TScreen>() where TScreen : ScreenBase
        {
            ScreenBase newScreen = await _factory.Create<TScreen>(_uiRoot.ScreensContainer);
            
            if (_currentScreen == newScreen)
                return;

            if (_currentScreen != null)
            {
                _currentScreen.OnClose();
                _factory.Release(_currentScreen);
            }
            _currentScreen = newScreen;            
            Debug.unityLogger.Log("SetScreen", $"{typeof(TScreen).Name}");
            _currentScreen.OnOpen();
        }
    }
}