using R3;
using System;
using TankGame.Game;
using TankGame.Input;
using VContainer;
using VContainer.Unity;

namespace TankGame.Composition
{
    /// <summary>
    /// 入力通知と画面遷移を接続する。
    /// </summary>
    public sealed class GameInputBinding : IStartable, IDisposable
    {
        /// <summary>
        /// 画面とゲーム進行を管理する。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// プレイヤーの入力を受け取る。
        /// </summary>
        private readonly GameInputReader _input;

        /// <summary>
        /// 有効期間中のR3の購読。
        /// </summary>
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        /// <summary>
        /// 通知の購読を開始したか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を行ったか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 接続に必要な参照を受け取る。
        /// </summary>
        /// <param name="gameFlow">画面とゲーム進行の管理。</param>
        /// <param name="input">入力の受け取り。</param>
        [Inject]
        public GameInputBinding(GameFlowController gameFlow, GameInputReader input)
        {
            _gameFlow = gameFlow;
            _input = input;
        }

        /// <summary>
        /// 通知を購読し、現在の画面に入力状態を合わせる。
        /// </summary>
        public void Start()
        {
            if (_isDisposed || _isStarted)
            {
                return;
            }

            if (_gameFlow == null || _input == null)
            {
                return;
            }

            _isStarted = true;

            _gameFlow.ScreenChanged += HandleScreenChanged;
            _gameFlow.GameStarted += HandleGameStarted;

            _input.PauseRequested.Subscribe(HandlePauseRequested).AddTo(_subscriptions);

            HandleScreenChanged(_gameFlow.CurrentScreen);
        }

        /// <summary>
        /// 通知の購読を終了し、ゲーム操作を無効にする。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;


            _subscriptions.Dispose();


            if (_isStarted && _gameFlow != null)
            {
                _gameFlow.ScreenChanged -= HandleScreenChanged;
                _gameFlow.GameStarted -= HandleGameStarted;
            }

            if (_input != null)
            {
                _input.SetGameplayEnabled(false);
            }

            _isStarted = false;
        }

        /// <summary>
        /// プレイ画面でゲーム操作を有効にする。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            _input.SetGameplayEnabled(_gameFlow.isActiveAndEnabled
                && screen == GameScreenState.Playing);
        }

        /// <summary>
        /// ゲーム開始時に弾の選択を初期化する。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            _input.ResetForNewGame();
        }

        /// <summary>
        /// ポーズとゲーム再開を切り替える。
        /// </summary>
        /// <param name="value">ポーズ入力の通知。</param>
        private void HandlePauseRequested(Unit value)
        {
            if (!_gameFlow.isActiveAndEnabled)
            {
                return;
            }

            if (_gameFlow.CurrentScreen == GameScreenState.Playing)
            {
                _gameFlow.PauseGame();
            }
            else if (_gameFlow.CurrentScreen == GameScreenState.Paused)
            {
                _gameFlow.ResumeGame();
            }
        }
    }
}
