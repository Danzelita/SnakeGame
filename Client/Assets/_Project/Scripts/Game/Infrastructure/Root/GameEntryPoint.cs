using _Project.Scripts.Game.Infrastructure.States;
using Reflex.Attributes;
using UnityEngine;

namespace _Project.Scripts.Game.Infrastructure.Root
{
    public class GameEntryPoint : MonoBehaviour
    {
        private GameStateMachine _gameStateMachine;
        private GameStatesFactory _gameStatesFactory;

        [Inject]
        void Construct(GameStateMachine gameStateMachine, GameStatesFactory gameStatesFactory)
        {
            _gameStateMachine = gameStateMachine;
            _gameStatesFactory = gameStatesFactory;
        }

        private void Awake()
        {
            _gameStateMachine.RegisterState(_gameStatesFactory.Create<BootstrapState>());
            _gameStateMachine.RegisterState(_gameStatesFactory.Create<GameplayState>());
            
            _gameStateMachine.Enter<BootstrapState>();
        }
    }
}