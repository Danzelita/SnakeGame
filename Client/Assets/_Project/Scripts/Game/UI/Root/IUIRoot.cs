using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Root
{
    public interface IUIRoot
    {
        Transform ScreensContainer { get; }
        Transform PopupsContainer { get; }
        Transform LoadingScreenContainer { get; }
        UniTask InitializeAsync();
    }
}