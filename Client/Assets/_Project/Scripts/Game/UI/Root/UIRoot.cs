using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Root
{
    public class UIRoot : MonoBehaviour, IUIRoot
    {
        public UniTask InitializeAsync() => 
            UniTask.CompletedTask;

        public Transform ScreensContainer => _screensContainer;
        public Transform PopupsContainer => _popupsContainer;
        public Transform LoadingScreenContainer => _loadingScreenContainer;
        
        [SerializeField] private Transform _screensContainer;
        [SerializeField] private Transform _popupsContainer;
        [SerializeField] private Transform _loadingScreenContainer;

        private void Awake() => 
            DontDestroyOnLoad(gameObject);
    }
}