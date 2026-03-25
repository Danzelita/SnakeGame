using _Project.Scripts.Game.Settings.Root;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.Settings.Services
{
    public interface ISettingsProvider
    {
        GameSettings GameSettings { get; }
        UniTask InitializeAsync();
    }
}