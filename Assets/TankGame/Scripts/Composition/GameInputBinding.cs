using R3;
using TankGame.Game;
using TankGame.Input;
using UnityEngine;

namespace TankGame.Composition
{
    /// <summary>
    /// 画面の状態と入力受付を接続する。
    /// </summary>
    public sealed class GameInputBinding : MonoBehaviour
    {
        /// <summary>
        /// 画面遷移を管理する担当。
        /// </summary>
        [SerializeField] private GameFlowController _gameFlow;

        /// <summary>
        /// ゲーム操作を読み取る担当。
        /// </summary>
        [SerializeField] private GameInputReader _input;

        /// <summary>
        /// 有効期間中のR3の購読。
        /// </summary>
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        /// <summary>
        /// 操作の接続が完了したか。
        /// </summary>
        private bool _isConnected;

        /// <summary>
        /// 画面と入力を接続する。
        /// </summary>
        private void OnEnable()
        {
            if (_gameFlow == null || _input == null)
            {
                return;
            }

            _gameFlow.ScreenChanged += HandleScreenChanged;
            _gameFlow.GameStarted += HandleGameStarted;

            _input.PauseRequested.Subscribe(HandlePauseRequested).AddTo(_subscriptions);

            _isConnected = true;
            HandleScreenChanged(_gameFlow.CurrentScreen);
        }

        /// <summary>
        /// 購読と画面の接続を外し、ゲーム入力を停止する。
        /// </summary>
        private void OnDisable()
        {
            _subscriptions.Clear();

            if (!_isConnected)
            {
                return;
            }

            if (_gameFlow != null)
            {
                _gameFlow.ScreenChanged -= HandleScreenChanged;
                _gameFlow.GameStarted -= HandleGameStarted;
            }

            if (_input != null)
            {
                _input.SetGameplayEnabled(false);
            }

            _isConnected = false;
        }

        /// <summary>
        /// コンポーネントの破棄時に購読の管理先を終了する。
        /// </summary>
        private void OnDestroy ()
        {
            _subscriptions.Dispose();
        }

        /// <summary>
        /// プレイ中だけゲーム入力を受け付ける。
        /// </summary>
        /// <param name="screen">現在の画面</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            _input.SetGameplayEnabled(_gameFlow.isActiveAndEnabled
                && screen == GameScreenState.Playing);
        }

        /// <summary>
        /// 新しいゲームでは弾の選択を初期化する。
        /// </summary>
        /// <param name="difficulty">今回の難易度</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            _input.ResetForNewGame();
        }

        /// <summary>
        /// Escでポーズの開始・解除を依頼する。
        /// </summary>
        /// <param name="value">値を持たないポーズ要求の通知</param>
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
