using System;
using _Project.Scripts.Game.Settings.Root;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Services.Popup
{
    public interface IPopupFactory
    {
        void Initialize(GameSettings gameSettings);
        UniTask<TPopup> Create<TPopup>(Transform parent, Action<object> callback) where TPopup : Component;
        void Release<TPopup>(TPopup popup) where TPopup : Component;
    }
}