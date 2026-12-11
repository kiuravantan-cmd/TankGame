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
            _input.PauseRequested += HandlePauseRequested;
            _isConnected = true;
            HandleScreenChanged(_gameFlow.CurrentScreen);
        }

        /// <summary>
        /// 接続を外し、ゲーム入力を停止する。
        /// </summary>
        private void OnDisable()
        {
            if (!_isConnected)
            {
                return;
            }

            _gameFlow.ScreenChanged -= HandleScreenChanged;
            _gameFlow.GameStarted -= HandleGameStarted;
            _input.PauseRequested -= HandlePauseRequested;
            _input.SetGameplayEnabled(false);
            _isConnected = false;
        }

        /// <summary>
        /// プレイ中だけ移動・照準・発射・弾の選択を受け付ける。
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
        private void HandlePauseRequested()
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
