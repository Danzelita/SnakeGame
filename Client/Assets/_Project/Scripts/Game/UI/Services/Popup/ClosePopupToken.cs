using System;
using _Project.Scripts.Game.UI.Popups.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.UI.Services.Popup
{
    public struct ClosePopupToken
    {
        private readonly PopupBase _popup;
        private readonly Func<PopupBase, UniTask> _onClosePopup;

        public ClosePopupToken(PopupBase popup, Func<PopupBase, UniTask> onClosePopup)
        {
            _popup = popup;
            _onClosePopup = onClosePopup;
        }

        public UniTask Close() => 
            _onClosePopup(_popup);
    }
}