namespace _Project.Scripts.Game.Infrastructure.Services.Update
{
    public interface IUpdateService
    {
        public void Register(IUpdatable updatable);
        public void Unregister(IUpdatable updatable);
    }
}