using System;
using R3;
using TankGame.Data;
using TankGame.Game;
using TankGame.Stage;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.Combat
{
    /// <summary>
    /// 制限時間を進め、弾の更新後に勝敗を判定する。
    /// </summary>
    public sealed class CombatRules : IStartable, IDisposable
    {
        /// <summary>
        /// 結果を表示するゲーム進行。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// 難易度ごとの制限時間。
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// 自機の配置。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 現在の残敵数。
        /// </summary>
        private readonly CombatSession _session;

        /// <summary>
        /// 残り時間とその通知。
        /// </summary>
        private readonly ReactiveProperty<float> _remainingTime = new ReactiveProperty<float>(0f);

        /// <summary>
        /// 今回の自機。
        /// </summary>
        private Damageable _player;

        /// <summary>
        /// ゲームを開始済みか。
        /// </summary>
        private bool _roundActive;

        /// <summary>
        /// ゲーム進行を購読済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 今回のゲームに制限時間があるか。
        /// </summary>
        public bool HasTimeLimit { get; private set; }

        /// <summary>
        /// 残り秒数。時間制限なしの場合は0。
        /// </summary>
        public float RemainingTime => _remainingTime.Value;

        /// <summary>
        /// HUDへ公開する残り時間の通知。
        /// </summary>
        public ReadOnlyReactiveProperty<float> RemainingTimeChanged => _remainingTime;

        /// <summary>
        /// 判定に使う進行・設定・戦闘状態を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行。</param>
        /// <param name="settings">難易度設定。</param>
        /// <param name="stage">ステージの配置。</param>
        /// <param name="session">残敵数の管理。</param>
        [Inject]
        public CombatRules(GameFlowController gameFlow, GameSettings settings,
            CombatStageView stage, CombatSession session)
        {
            _gameFlow = gameFlow;
            _settings = settings;
            _stage = stage;
            _session = session;
        }

        /// <summary>
        /// 開始と画面変更を購読する。
        /// </summary>
        public void Start()
        {
            if (_isDisposed || _isStarted)
            {
                return;
            }

            _isStarted = true;
            _gameFlow.GameStarted += HandleGameStarted;
            _gameFlow.ScreenChanged += HandleScreenChanged;
            if (_gameFlow.CurrentScreen == GameScreenState.Playing ||
                _gameFlow.CurrentScreen == GameScreenState.Paused)
            {
                HandleGameStarted(_gameFlow.SelectedDifficulty);
            }
        }

        /// <summary>
        /// 開始時の時間と自機の参照を取得する。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            _roundActive = false;
            HasTimeLimit = false;
            _remainingTime.Value = 0f;
            _player = _stage != null && _stage.PlayerTank != null
                ? _stage.PlayerTank.GetComponent<Damageable>() : null;

            if (!_settings.TryGetDifficulty(difficulty, out DifficultySettings settings) || _player == null)
            {
                return;
            }

            HasTimeLimit = settings.HasTimeLimit;
            _remainingTime.Value = settings.TimeLimitSeconds;
            _roundActive = true;
        }

        /// <summary>
        /// 時間を進め、自機破壊・全滅・時間切れの順に判定する。
        /// </summary>
        /// <param name="deltaTime">今回の物理更新時間。</param>
        public void Tick(float deltaTime)
        {
            if (_isDisposed || !_roundActive || _gameFlow == null ||
                !_gameFlow.isActiveAndEnabled ||
                _gameFlow.CurrentScreen != GameScreenState.Playing || deltaTime <= 0f)
            {
                return;
            }

            if (HasTimeLimit)
            {
                _remainingTime.Value = Mathf.Max(0f, RemainingTime - deltaTime);
            }

            // 範囲攻撃の途中では結果を確定せず、全対象の処理が終わってから調べる。
            if (_player == null || !_player.IsAlive)
            {
                _gameFlow.FinishGame(GameOutcome.PlayerDestroyed);
            }
            else if (_session.EnemyCount == 0)
            {
                _gameFlow.FinishGame(GameOutcome.Victory);
            }
            else if (HasTimeLimit && RemainingTime <= 0f)
            {
                _gameFlow.FinishGame(GameOutcome.TimeExpired);
            }
        }

        /// <summary>
        /// タイトルで時間をクリアし、結果では判定を終了する。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            if (screen == GameScreenState.Title || screen == GameScreenState.Result)
            {
                _roundActive = false;
            }

            if (!_isDisposed && screen == GameScreenState.Title)
            {
                HasTimeLimit = false;
                _remainingTime.Value = 0f;
            }
        }

        /// <summary>
        /// ゲーム進行の購読と時間の通知を終了する。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            _roundActive = false;
            if (_isStarted && _gameFlow != null)
            {
                _gameFlow.GameStarted -= HandleGameStarted;
                _gameFlow.ScreenChanged -= HandleScreenChanged;
            }

            _remainingTime.Dispose();
        }
    }
}
