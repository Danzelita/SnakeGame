using _Project.Scripts.Game.Infrastructure.AssetManagement;
using _Project.Scripts.Game.Settings.Root;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.Settings.Services
{
    public class SettingsProvider : ISettingsProvider
    {
        private readonly IAssetProvider _assetProvider;
        public GameSettings GameSettings { get; private set; }

        public SettingsProvider(IAssetProvider assetProvider)
        {
            _assetProvider = assetProvider;
        }

        public async UniTask InitializeAsync() => 
            GameSettings = await _assetProvider.LoadAsync<GameSettings>("GameSettings");
    }
}