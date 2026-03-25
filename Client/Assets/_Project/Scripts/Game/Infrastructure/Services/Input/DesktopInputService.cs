using System;
using _Project.Scripts.Game.Infrastructure.Services.Update;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.Services.Input
{
    public class DesktopInputService : IInputService, IUpdatable, IDisposable
    {
        public event Action ClickDown;
        public event Action ClickUp;
        public event Action ClickHold;

        private readonly IUpdateService _updateService;

        public DesktopInputService(IUpdateService updateService)
        {
            _updateService = updateService;
        }

        public void Dispose()
        {
            Debug.Log("Dispose");
        }

        public void Update()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0) || UnityEngine.Input.GetKeyDown(KeyCode.Space))
                ClickDown?.Invoke();

            if (UnityEngine.Input.GetMouseButtonUp(0) || UnityEngine.Input.GetKeyUp(KeyCode.Space))
                ClickUp?.Invoke();

            if (UnityEngine.Input.GetMouseButton(0) || UnityEngine.Input.GetKey(KeyCode.Space))
                ClickHold?.Invoke();
        }
    }
}