namespace _Project.Scripts.Game.Infrastructure.States
{
    public interface IPayloadedState<TPayload> : IExitableState
    {
        void Enter(TPayload enterParams);
    }
}