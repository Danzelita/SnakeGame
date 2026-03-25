using _Project.Scripts.Multiplayer;
using _Project.Scripts.UI.Screens.Gameplay.LeaderBoard;
using _Project.Scripts.UI.Screens.Gameplay.Minimap;
using UnityEngine;

namespace _Project.Scripts.UI.Screens.Gameplay
{
    public class GameplayScreen : Screen
    {
        [SerializeField] private LeaderBoardView _leaderBoardView;
        [SerializeField] private MinimapView _minimapView;
        [SerializeField] private PingDisplay _pingDisplay;

        protected override void OnOpen()
        {
            base.OnOpen();

            _leaderBoardView.Init(MultiplayerManager.Instance.LeaderBoardService);
            _minimapView.Init(MultiplayerManager.Instance.SnakeService);
            _pingDisplay.Init(MultiplayerManager.Instance);
        }
    }
}