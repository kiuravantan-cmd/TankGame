using System;
using System.Collections.Generic;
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
    /// ゲーム進行とHP初期化・破壊通知を接続する。
    /// </summary>
    public sealed class CombatSession : IStartable, IDisposable
    {
        /// <summary>
        /// 画面とゲーム進行の管理。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// 最大HPなどの設定。
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// ステージに配置した対象の参照。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 今回のゲームで登録した対象。
        /// </summary>
        private readonly HashSet<Damageable> _registeredTargets = new HashSet<Damageable>();

        /// <summary>
        /// まだ破壊されていない敵。
        /// </summary>
        private readonly HashSet<Damageable> _remainingEnemies = new HashSet<Damageable>();

        /// <summary>
        /// 今回のゲームの破壊通知の購読。
        /// </summary>
        private readonly CompositeDisposable _targetSubscriptions = new CompositeDisposable();

        /// <summary>
        /// 残りの敵数。
        /// </summary>
        private readonly ReactiveProperty<int> _enemyCount = new ReactiveProperty<int>(0);

        /// <summary>
        /// ゲーム進行の購読を開始済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を行ったか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 現在の残敵数。
        /// </summary>
        public int EnemyCount => _enemyCount.Value;

        /// <summary>
        /// 残敵数と、その変化を公開する。
        /// </summary>
        public ReadOnlyReactiveProperty<int> EnemyCountChanged => _enemyCount;

        /// <summary>
        /// ゲーム進行と設定・配置を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行の管理。</param>
        /// <param name="settings">ゲーム設定。</param>
        /// <param name="stage">ステージの参照。</param>
        [Inject]
        public CombatSession (GameFlowController gameFlow, GameSettings settings, CombatStageView stage)
        {
            _gameFlow = gameFlow;
            _settings = settings;
            _stage = stage;
        }

        public void Start()
        {
            if (_isDisposed || _isStarted)
            {
                return;
            }

            if (_gameFlow == null || _settings == null || _stage == null)
            {
                return;
            }

            _isStarted = true;

            _gameFlow.GameStarted += HandleGameStarted;
            _gameFlow.ScreenChanged += HandleScreenChanged;

            switch (_gameFlow.CurrentScreen)
            {
                case GameScreenState.Title:
                    HandleScreenChanged(_gameFlow.CurrentScreen);
                    break;

                case GameScreenState.Playing:
                case GameScreenState.Paused:
                    HandleGameStarted(_gameFlow.SelectedDifficulty);
                    break;
            }
        }

        /// <summary>
        /// 各対象のHPと破壊状態を初期化する。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            ClearTargets();
            _stage.SetVisible(false);

            if (_settings.PlayerTank == null || _settings.EnemyTank == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "GameSettingsのPlayer TankとEnemy Tankを割り当ててください。");
#endif
                return;
            }

            IReadOnlyList<Damageable> targets = _stage.Targets;
            for (int i = 0; i < targets.Count; i++)
            {
                var target = targets[i];
                if (target == null || !_registeredTargets.Add(target))
                {
                    continue;
                }

                int maxHp = GetMaxHp(target.TargetType);
                if (!target.Initialize(maxHp))
                {
                    _registeredTargets.Remove(target);
                    continue;
                }

                target.Destroyed.Subscribe(HandleTargetDestroyed).AddTo(_targetSubscriptions);

                if (target.TargetType == DamageTargetType.Enemy)
                {
                    _remainingEnemies.Add(target);
                }
            }

            _enemyCount.Value = _remainingEnemies.Count;

            HandleScreenChanged(_gameFlow.CurrentScreen);
        }

        /// <summary>
        /// 対象の種類から最大HPを取得する。
        /// </summary>
        /// <param name="targetType">初期化する対象の種類。</param>
        /// <returns>最大HP。対応しない種類の場合は0。</returns>
        private int GetMaxHp(DamageTargetType targetType)
        {
            return targetType switch
            {
                DamageTargetType.Player => _settings.PlayerTank.MaxHp,
                DamageTargetType.Enemy => _settings.EnemyTank.MaxHp,
                DamageTargetType.DestructibleObstacle => _settings.DestructibleObstacleMaxHp,
                _ => 0,
            };
        }

        /// <summary>
        /// 画面に合わせてステージと被弾受付を切り替える。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            if (_isDisposed || _stage == null)
            {
                return;
            }

            if (screen == GameScreenState.Title)
            {
                ClearTargets();
                _stage.SetVisible(false);
                return;
            }

            _stage.SetVisible(true);

            bool enabled = _gameFlow.isActiveAndEnabled && screen == GameScreenState.Playing;
            foreach (var target in _registeredTargets)
            {
                if (target == null)
                {
                    continue;
                }

                target.SetDamageEnabled(enabled);
            }
        }

        /// <summary>
        /// 破壊された敵を残敵数から除く。
        /// </summary>
        /// <param name="target">破壊された対象。</param>
        private void HandleTargetDestroyed(Damageable target)
        {
            if (target == null || !_remainingEnemies.Remove(target))
            {
                return;
            }

            _enemyCount.Value = _remainingEnemies.Count;
        }

        /// <summary>
        /// 被弾を止め、今回のゲームの購読と登録を解除する。
        /// </summary>
        private void ClearTargets()
        {
            foreach (var target in _registeredTargets)
            {
                if (target == null)
                {
                    continue;
                }

                target.SetDamageEnabled(false);
            }

            _targetSubscriptions.Clear();
            _registeredTargets.Clear();
            _remainingEnemies.Clear();

            _enemyCount.Value = 0;
        }

        /// <summary>
        /// ゲーム進行と対象の購読を終了する。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (_isStarted && _gameFlow != null)
            {
                _gameFlow.GameStarted -= HandleGameStarted;
                _gameFlow.ScreenChanged -= HandleScreenChanged;
            }

            ClearTargets();

            if (_stage != null)
            {
                _stage.SetVisible(false);
            }

            _targetSubscriptions.Dispose();
            _enemyCount.Dispose();

            _isStarted = false;
        }
    }
}
