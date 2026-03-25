using System;
using _Project.Scripts.Game.UI.Popups.Core;
using Cysharp.Threading.Tasks;

namespace _Project.Scripts.Game.UI.Services.Popup
{
    public interface IPopupService
    {
        UniTask<ClosePopupToken> ShowPopup<TPopup>(Action<object> callback, PopupPolicy policy = PopupPolicy.Single) where TPopup : PopupBase;
    }
}