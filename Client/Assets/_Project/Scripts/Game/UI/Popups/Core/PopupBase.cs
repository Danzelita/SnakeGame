using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Popups.Core
{
    public class PopupBase : MonoBehaviour
    {
        protected Action<object> Callback;
        public virtual UniTask Open()
        {
            return UniTask.CompletedTask;
        }

        public virtual UniTask Close()
        {
            return UniTask.CompletedTask;
        }

        public void Init(Action<object> callback) => Callback = callback;
    }
}