using System;
using System.Collections;
using System.Collections.Generic;
using _Project.Scripts.Game.Gameplay.Controller;
using _Project.Scripts.Game.Gameplay.Foods.Services;
using _Project.Scripts.Game.Gameplay.Snakes.Core;
using _Project.Scripts.Game.Gameplay.Snakes.Services;
using _Project.Scripts.Game.Logic;
using _Project.Scripts.Game.Multiplayer.Generated;
using _Project.Scripts.Game.Settings.Root;
using _Project.Scripts.Game.UI.Screens.Gameplay.LeaderBoard.Services;
using Colyseus;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Scripts.Game.Multiplayer
{
    public class MultiplayerManager : ColyseusManager<MultiplayerManager>
    {
        public float Ping { get; set; }
        public Action<float> OnPingChange;
        public string SessionId => _room.SessionId;
        public SnakeService SnakeService => _snakeService;
        public LeaderBoardService LeaderBoardService => _leaderBoardService;
        
        [SerializeField] private CameraManager _cameraManager;
        [SerializeField] private Snake _snakePrefab;
        [SerializeField] private PlayerController _playerControllerPrefab;
        [SerializeField] private PlayerAim _playerAimPrefab;

        private const string GameRoomName = "state_handler";

        private ColyseusRoom<State> _room;
        private SnakeService _snakeService;
        private FoodService _foodService;
        private LeaderBoardService _leaderBoardService;

        private float _lastPingSendTime;
        private GameSettings _gameSettings;

        public void Initialize(GameSettings gameSettings) => _gameSettings = gameSettings;
        
        //void Construct(SnakeService snakeService, FoodService foodService)
        //{
        //    _snakeService = snakeService;
        //    _foodService = foodService;
        //}


        public async UniTask Connect()
        {
            InitializeClient();
            
            int skinCount = _gameSettings.SkinsSettings.Skins.Length;

            Dictionary<string, object> data = new()
            {
                ["skins"] = skinCount,
            };

            _room = await client.JoinOrCreate<State>(GameRoomName, data);

            _room.OnStateChange += RoomOnStateChange;
            
            //_uiRoot.HideLoadingScreen();
            //_uiRoot.OpenStarterPopup();
        }

        private void Update()
        {
            if (_room == null) 
                return;
            if(Time.time - _lastPingSendTime < 1f)
                return;

            _lastPingSendTime = Time.time;

            float localTime = Time.realtimeSinceStartup;
            SendToServer("ping", localTime.ToString());
        }

        private void RoomOnStateChange(State state, bool isFirstState)
        {
            if (isFirstState == false) return;

            SnakeFactory snakeFactory = new SnakeFactory(
                _cameraManager,
                _snakePrefab,
                _playerControllerPrefab,
                _playerAimPrefab,
                _gameSettings
            );

            _snakeService = new SnakeService(this, snakeFactory);
            _snakeService.Init(state.players);

            _foodService = new FoodService(this, _gameSettings.FoodsSettings);
            _foodService.Init(state.foods);

            _leaderBoardService = new LeaderBoardService();
            _leaderBoardService.Init(state.players);
            
            
            _room.OnMessage<string>("pong", (data) =>
            {
                float time = float.Parse(data);
                Ping = Time.realtimeSinceStartup - time;
                OnPingChange?.Invoke(Ping);
            });

            _room.OnStateChange -= RoomOnStateChange;
        }

        public void SendToServer(string key, Dictionary<string, object> data) =>
            _room.Send(key, data);

        public void SendToServer(string key, string data) =>
            _room.Send(key, data);

        protected override void OnApplicationQuit()
        {
            base.OnApplicationQuit();

            LeaveRoom();
        }

        public void LeaveRoom()
        {
            if (_room == null)
                return;

            _room.Leave();
            _snakeService.Dispose();
            _foodService.Dispose();
        }

        public void Join(string inputName)
        {
            SendToServer("join", inputName);
//            _uiRoot.OpenGameplayScreen();
        }

        public void Join(string playerName, float delay) => 
            StartCoroutine(DelayJoin(playerName, delay));

        private IEnumerator DelayJoin(string playerName, float delay)
        {
            yield return new WaitForSeconds(delay);
            Join(playerName);
        }
    }
}