using _Project.Scripts.Game.Multiplayer;
using _Project.Scripts.Game.UI.Screens.Core;
using _Project.Scripts.Game.UI.Screens.Gameplay.LeaderBoard;
using _Project.Scripts.Game.UI.Screens.Gameplay.Minimap;
using UnityEngine;

namespace _Project.Scripts.Game.UI.Screens.Gameplay
{
    public class GameplayScreen : ScreenBase
    {
        [SerializeField] private LeaderBoardView _leaderBoardView;
        [SerializeField] private MinimapView _minimapView;
        [SerializeField] private PingDisplay _pingDisplay;

        public override void OnOpen()
        {
            base.OnOpen();
            
            //_leaderBoardView.Init(MultiplayerManager.Instance.LeaderBoardService);
            //_minimapView.Init(MultiplayerManager.Instance.SnakeService);
            //_pingDisplay.Init(MultiplayerManager.Instance);
        }
    }
}