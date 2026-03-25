using _Project.Scripts.Game.Settings.Root;
using _Project.Scripts.Game.UI.Screens.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Services.Screen
{
    public interface IScreenFactory
    {
        void Initialize(GameSettings gameSettings);
        UniTask<TScreen> Create<TScreen>(Transform parent) where TScreen : ScreenBase;
        void Release<TScreen>(TScreen screen) where TScreen : ScreenBase;
    }
}