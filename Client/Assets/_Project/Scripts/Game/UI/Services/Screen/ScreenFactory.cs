using System.Collections.Generic;
using _Project.Scripts.Game.Infrastructure.Services.ObjectPool;
using _Project.Scripts.Game.Settings.Root;
using _Project.Scripts.Game.Settings.Root.Screens;
using _Project.Scripts.Game.UI.Screens.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Services.Screen
{
    public class ScreenFactory : IScreenFactory
    {
        private readonly IObjectPoolService _objectPoolService;

        private readonly Dictionary<string, ScreenSettings> _screensSettings = new();

        public ScreenFactory(
            IObjectPoolService objectPoolService
            )
        {
            _objectPoolService = objectPoolService;
        }

        public void Initialize(GameSettings gameSettings)
        {
            foreach (ScreenSettings screenSetting in gameSettings.ScreensSettings.ScreenSettings)
                _screensSettings.Add(screenSetting.Type, screenSetting);
        }

        public async UniTask<TScreen> Create<TScreen>(Transform parent) where TScreen : ScreenBase
        {
            ScreenSettings screenSettings = _screensSettings[typeof(TScreen).Name];

            TScreen screen = await _objectPoolService.Get<TScreen>(screenSettings.PrefabSettings, parent);
            
            return screen;
        }

        public void Release<TScreen>(TScreen screen) where TScreen : ScreenBase
        {
            _objectPoolService.Release(screen.gameObject);
        }
    }
}