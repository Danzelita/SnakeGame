using System;
using System.Collections.Generic;
using _Project.Scripts.Game.Infrastructure.Services.ObjectPool;
using _Project.Scripts.Game.Settings.Root;
using _Project.Scripts.Game.Settings.Root.Popups;
using _Project.Scripts.Game.UI.Popups.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Services.Popup
{
    public class PopupFactory : IPopupFactory
    {
        private readonly IObjectPoolService _objectPoolService;
        private readonly Dictionary<string, PopupSettings> _popupSettings = new();

        public PopupFactory(IObjectPoolService objectPoolService)
        {
            _objectPoolService = objectPoolService;
        }
        
        public void Initialize(GameSettings gameSettings)
        {
            foreach (PopupSettings popupSettings in gameSettings.PopupsSettings.PopupSettings)
                _popupSettings.Add(popupSettings.Type, popupSettings);
        }

        public async UniTask<TPopup> Create<TPopup>(Transform parent, Action<object> callback) where TPopup : Component
        {
            Debug.Log(typeof(TPopup).Name);
            PopupSettings screenSettings = _popupSettings[typeof(TPopup).Name];
            TPopup popup = await _objectPoolService.Get<TPopup>(screenSettings.PrefabSettings, parent);

            popup.GetComponent<PopupBase>().Init(callback);
            
            return popup;
        }

        public void Release<TPopup>(TPopup popup) where TPopup : Component => 
            _objectPoolService.Release(popup.gameObject);
    }
}