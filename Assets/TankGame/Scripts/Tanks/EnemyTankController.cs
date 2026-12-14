using System;
using System.Collections.Generic;
using TankGame.Combat;
using TankGame.Data;
using TankGame.Game;
using TankGame.Projectiles;
using TankGame.Stage;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.Tanks
{
    /// <summary>
    /// 配置された敵の初期化と難易度別の更新をまとめる。
    /// </summary>
    public sealed class EnemyTankController : IStartable, IDisposable
    {
        /// <summary>
        /// ゲーム進行。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// 難易度と兵装の設定。
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// 敵と自機の配置。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 弾の生成担当。
        /// </summary>
        private readonly ProjectileSystem _projectiles;

        /// <summary>
        /// 配置ごとの敵の操作担当。
        /// </summary>
        private readonly List<EnemyTankAgent> _enemies = new List<EnemyTankAgent>();

        /// <summary>
        /// 今回の難易度設定。
        /// </summary>
        private DifficultySettings _difficulty;

        /// <summary>
        /// 自機のHP。
        /// </summary>
        private Damageable _player;

        /// <summary>
        /// 使用する通常弾の設定。
        /// </summary>
        private WeaponSettings _weapon;

        /// <summary>
        /// 購読を開始済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// ゲーム進行と敵の操作に必要な参照を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行。</param>
        /// <param name="settings">ゲーム設定。</param>
        /// <param name="stage">ステージ。</param>
        /// <param name="projectiles">弾の生成担当。</param>
        [Inject]
        public EnemyTankController(GameFlowController gameFlow, GameSettings settings,
            CombatStageView stage, ProjectileSystem projectiles)
        {
            _gameFlow = gameFlow;
            _settings = settings;
            _stage = stage;
            _projectiles = projectiles;
        }

        /// <summary>
        /// 敵の操作担当を用意し、開始と画面変更を購読する。
        /// </summary>
        public void Start()
        {
            if (_isStarted || _isDisposed || _stage == null || _settings.EnemyTank == null)
            {
                return;
            }

            _isStarted = true;
            _player = _stage.PlayerTank != null
                ? _stage.PlayerTank.GetComponent<Damageable>() : null;
            var registered = new HashSet<Damageable>();
            foreach (Damageable target in _stage.Targets)
            {
                if (target == null || target.TargetType != DamageTargetType.Enemy || !registered.Add(target))
                {
                    continue;
                }

                TankView view = target.GetComponent<TankView>();
                EnemyPatrolRoute route = target.GetComponent<EnemyPatrolRoute>();
                if (view == null || view.Rigidbody == null || view.BodyPivot == null ||
                    view.TurretPivot == null || view.Muzzle == null || route == null)
                {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                    Debug.LogError("敵にTankViewの参照とEnemyPatrolRouteを設定してください。", target);
#endif
                    continue;
                }

                _enemies.Add(new EnemyTankAgent(view, target, route, _settings.EnemyTank, _projectiles));
            }

            _gameFlow.GameStarted += HandleGameStarted;
            _gameFlow.ScreenChanged += HandleScreenChanged;
            if (_gameFlow.CurrentScreen == GameScreenState.Playing ||
                _gameFlow.CurrentScreen == GameScreenState.Paused)
            {
                HandleGameStarted(_gameFlow.SelectedDifficulty);
            }
        }

        /// <summary>
        /// プレイ中だけ全ての敵を更新する。
        /// </summary>
        /// <param name="deltaTime">今回の物理更新時間。</param>
        public void Tick(float deltaTime)
        {
            if (_isDisposed || !_isStarted || _gameFlow == null ||
                !_gameFlow.isActiveAndEnabled ||
                _gameFlow.CurrentScreen != GameScreenState.Playing || deltaTime <= 0f)
            {
                return;
            }

            foreach (EnemyTankAgent enemy in _enemies)
            {
                enemy.Tick(deltaTime, _difficulty, _weapon, _player);
            }
        }

        /// <summary>
        /// 難易度を取得し、敵の姿勢・待ち時間を復元する。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            _settings.TryGetDifficulty(difficulty, out _difficulty);
            _settings.TryGetWeapon(ProjectileType.Normal, out _weapon);
            foreach (EnemyTankAgent enemy in _enemies)
            {
                enemy.Reset(_difficulty);
            }

            HandleScreenChanged(_gameFlow.CurrentScreen);
        }

        /// <summary>
        /// ポーズ・結果・タイトルでは敵を物理的に固定する。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            bool canMove = _gameFlow != null && _gameFlow.isActiveAndEnabled &&
                screen == GameScreenState.Playing && _difficulty != null && _difficulty.EnemyCanMove;
            foreach (EnemyTankAgent enemy in _enemies)
            {
                enemy.SetMovementEnabled(canMove);
            }
        }

        /// <summary>
        /// 購読を終了して敵を停止する。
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

            foreach (EnemyTankAgent enemy in _enemies)
            {
                enemy.SetMovementEnabled(false);
            }

            _enemies.Clear();
        }
    }
}
