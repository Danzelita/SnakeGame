using System;
using _Project.Scripts.Game.Infrastructure.Services.Update;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.Services.Input
{
    public class MobileInputService : IInputService, IUpdatable, IDisposable
    {
        public event Action ClickDown;
        public event Action ClickUp;
        public event Action ClickHold;

        private readonly IUpdateService _updateService;

        public MobileInputService(IUpdateService updateService)
        {
            _updateService = updateService;
        }

        public void Update()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
                ClickDown?.Invoke();

            if (UnityEngine.Input.GetMouseButtonUp(0))
                ClickUp?.Invoke();

            if (UnityEngine.Input.GetMouseButton(0))
                ClickHold?.Invoke();
        }

        public void Dispose()
        {
            Debug.Log("Dispose");
        }
    }
}