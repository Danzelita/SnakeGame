using System;

namespace _Project.Scripts.Game.Infrastructure.Services.Input
{
    public interface IInputService
    {
        event Action ClickDown;
        event Action ClickUp;
        event Action ClickHold;
    }
}