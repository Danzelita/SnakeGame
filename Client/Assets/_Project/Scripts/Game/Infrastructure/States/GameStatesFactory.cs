using Reflex.Core;
using Reflex.Injectors;

namespace _Project.Scripts.Game.Infrastructure.States
{
    public class GameStatesFactory
    {
        public TState Create<TState>() where TState : class, IExitableState => 
            (TState) ConstructorInjector.Construct(typeof(TState), Container.RootContainer);
    }
}