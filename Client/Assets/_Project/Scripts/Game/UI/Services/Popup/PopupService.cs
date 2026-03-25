using System;
using System.Collections.Generic;
using _Project.Scripts.Game.UI.Popups.Core;
using _Project.Scripts.Game.UI.Root;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.UI.Services.Popup
{
    public class PopupService : IPopupService
    {
        private readonly IPopupFactory _popupFactory;
        private readonly IUIRoot _uiRoot;

        private readonly List<PopupBase> _openedPopups = new();
        private readonly List<UniTask> _closePopups = new();

        public PopupService(IPopupFactory popupFactory, IUIRoot uiRoot)
        {
            _popupFactory = popupFactory;
            _uiRoot = uiRoot;
        }
        

        public async UniTask<ClosePopupToken> ShowPopup<TPopup>(Action<object> callback,
            PopupPolicy policy = PopupPolicy.Single) where TPopup : PopupBase
        {
            if (policy == PopupPolicy.Single)
            {
                for (int i = 0; i < _openedPopups.Count; i++) 
                    _closePopups.Add(ClosePopup(_openedPopups[i]));
                
                await UniTask.WhenAll(_closePopups);
                _closePopups.Clear();
            }
            
            TPopup popup = await _popupFactory.Create<TPopup>(_uiRoot.PopupsContainer, callback);
            
            _openedPopups.Add(popup);
            
            return new ClosePopupToken(popup, ClosePopup);
        }

        private async UniTask ClosePopup(PopupBase popup)
        {
            await popup.Close();
            
            _openedPopups.Remove(popup);
            _popupFactory.Release(popup);
        }
    }
}