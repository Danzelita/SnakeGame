using _Project.Scripts.Game.Infrastructure.Services.PrefabFactory;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Root
{
    public class UIRootProxy : IUIRoot
    {
        private readonly IPrefabByKeyFactory _prefabByKeyFactory;
        private IUIRoot _origin;

        public UIRootProxy(IPrefabByKeyFactory prefabByKeyFactory)
        {
            _prefabByKeyFactory = prefabByKeyFactory;
        }

        public Transform ScreensContainer =>  _origin.ScreensContainer;

        public Transform PopupsContainer =>  _origin.PopupsContainer;

        public Transform LoadingScreenContainer => _origin.LoadingScreenContainer;

        public async UniTask InitializeAsync() =>
            _origin = await _prefabByKeyFactory.InstantiateByKey<IUIRoot>("Infrastructure/UIRoot.prefab", Vector3.zero,
                Quaternion.identity, null);
    }
}