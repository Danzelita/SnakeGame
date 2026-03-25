using _Project.Scripts.Game.UI.Root;

namespace _Project.Scripts.Game.UI.Services.LoadingScreen
{
    public class LoadingScreenService : ILoadingScreenService
    {
        private readonly IUIRoot _uiRoot;

        public LoadingScreenService(IUIRoot uiRoot)
        {
            _uiRoot = uiRoot;
        }
        
        public void Show()
        {
            _uiRoot.LoadingScreenContainer.gameObject.SetActive(true);
        }

        public void Hide() => 
            _uiRoot.LoadingScreenContainer.gameObject.SetActive(false);
    }
}