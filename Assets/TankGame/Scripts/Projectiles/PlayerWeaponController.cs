using System;
using R3;
using TankGame.Combat;
using TankGame.Data;
using TankGame.Game;
using TankGame.Input;
using TankGame.Stage;
using TankGame.Tanks;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 自機の発射入力と弾種ごとの発射間隔を管理する。
    /// </summary>
    public sealed class PlayerWeaponController : IStartable, IDisposable
    {
        /// <summary>
        /// ゲーム進行。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// 発射入力と弾の選択。
        /// </summary>
        private readonly GameInputReader _input;

        /// <summary>
        /// 兵装設定。
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// 自機の参照。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 照準の状態。
        /// </summary>
        private readonly PlayerTankController _playerTank;

        /// <summary>
        /// 弾の生成担当。
        /// </summary>
        private readonly ProjectileSystem _projectiles;

        /// <summary>
        /// 発射通知の購読。
        /// </summary>
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        /// <summary>
        /// 自機の発射位置。
        /// </summary>
        private TankView _view;

        /// <summary>
        /// 弾の発射元と生存状態。
        /// </summary>
        private Damageable _owner;

        /// <summary>
        /// 次の更新で処理する発射要求。
        /// </summary>
        private bool _firePending;

        /// <summary>
        /// 弾種ごとの残り発射待ち時間。
        /// </summary>
        private readonly float[] _remainingCooldowns =
            new float[Enum.GetValues(typeof(ProjectileType)).Length];

        /// <summary>
        /// 選択中の弾の発射待ち時間を通知する。
        /// </summary>
        private readonly ReactiveProperty<float> _selectedCooldown =
            new ReactiveProperty<float>(0f);

        /// <summary>
        /// 発射要求を受け取った時点の弾種。
        /// </summary>
        private ProjectileType _requestedProjectile;

        /// <summary>
        /// 初期化と購読を開始済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 現在選択している弾の残り発射待ち時間。
        /// </summary>
        public float RemainingCooldown => GetRemainingCooldown(_input.SelectedProjectile);

        /// <summary>
        /// 選択中の弾の残り発射待ち時間と、その変化。
        /// </summary>
        public ReadOnlyReactiveProperty<float> RemainingCooldownChanged => _selectedCooldown;

        /// <summary>
        /// 発射に必要な担当を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行。</param>
        /// <param name="input">入力。</param>
        /// <param name="settings">兵装設定。</param>
        /// <param name="stage">自機の配置。</param>
        /// <param name="playerTank">自機の照準担当。</param>
        /// <param name="projectiles">弾の生成担当。</param>
        [Inject]
        public PlayerWeaponController(
            GameFlowController gameFlow,
            GameInputReader input,
            GameSettings settings,
            CombatStageView stage,
            PlayerTankController playerTank,
            ProjectileSystem projectiles)
        {
            _gameFlow = gameFlow;
            _input = input;
            _settings = settings;
            _stage = stage;
            _playerTank = playerTank;
            _projectiles = projectiles;
        }

        /// <summary>
        /// 自機の参照を取得し、入力とゲーム進行を購読する。
        /// </summary>
        public void Start()
        {
            if (_isDisposed || _isStarted)
            {
                return;
            }

            _view = _stage.PlayerTank;

            if (_view?.Muzzle == null || _view.TurretPivot == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "自機のMuzzleとTurret Pivotを割り当ててください。");
#endif
                return;
            }

            _owner = _view.GetComponent<Damageable>();

            if (_owner == null)
            {
                return;
            }

            _isStarted = true;

            _gameFlow.GameStarted += HandleGameStarted;
            _gameFlow.ScreenChanged += HandleScreenChanged;

            _input.FireRequested.Subscribe(HandleFireRequested).AddTo(_subscriptions);
            _input.ProjectileChanged.Subscribe(HandleProjectileChanged).AddTo(_subscriptions);
        }


        /// <summary>
        /// 弾種ごとの発射待ち時間を進め、記録した要求を処理する。
        /// </summary>
        /// <param name="deltaTime">今回の物理更新時間。</param>
        public void UpdateShooting(float deltaTime)
        {
            if (_isDisposed || !_isStarted)
            {
                return;
            }

            if (!CanOperate())
            {
                _firePending = false;
                return;
            }

            float elapsed = Mathf.Max(0f, deltaTime);
            for (int i = 0; i < _remainingCooldowns.Length; i++)
            {
                _remainingCooldowns[i] = Mathf.Max(0f, _remainingCooldowns[i] - elapsed);
            }

            _selectedCooldown.Value = RemainingCooldown;

            bool requested = _firePending;
            ProjectileType projectileType = _requestedProjectile;
            _firePending = false;

            if (!requested || GetRemainingCooldown(projectileType) > 0f || !_playerTank.HasAimPoint)
            {
                return;
            }

            if (!_settings.TryGetWeapon(projectileType, out WeaponSettings weapon))
            {
                return;
            }

            bool fired = projectileType switch
            {
                ProjectileType.Area =>
                    _projectiles.TryFireArea(_owner, _view.TurretPivot.position, _view.Muzzle.position, _playerTank.AimPoint, weapon),
                _ => fired = _projectiles.TryFire(_owner, _view.TurretPivot.position, _view.Muzzle.position, _view.Muzzle.forward, weapon),
            };

            if (fired)
            {
                _remainingCooldowns[(int)projectileType] = weapon.FireInterval;
                _selectedCooldown.Value = RemainingCooldown;
            }
        }

        /// <summary>
        /// 選択中の通常弾・跳弾の発射要求を記録する。
        /// </summary>
        /// <param name="value">発射入力の通知。</param>
        private void HandleFireRequested(Unit value)
        {
            ProjectileType projectileType = _input.SelectedProjectile;
            bool supported = projectileType switch
            {
                ProjectileType.Normal or ProjectileType.Ricochet or ProjectileType.Area => true,
                _ => false,
            };

            if (!CanOperate() || !supported || GetRemainingCooldown(projectileType) > 0f)
            {
                return;
            }

            _requestedProjectile = projectileType;
            _firePending = true;
        }

        /// <summary>
        /// 指定した弾の残り発射待ち時間を取得する。
        /// </summary>
        /// <param name="projectileType">取得する弾種。</param>
        /// <returns>残り時間。対応する添字がない場合は0。</returns>
        public float GetRemainingCooldown(ProjectileType projectileType)
        {
            int index = (int)projectileType;
            if (index < 0 || index >= _remainingCooldowns.Length)
            {
                return 0f;
            }

            return _remainingCooldowns[index];
        }

        /// <summary>
        /// 現在、自機の発射操作が可能か調べる。
        /// </summary>
        /// <returns>操作できる場合はtrue。</returns>
        private bool CanOperate()
        {
            return _gameFlow.isActiveAndEnabled &&
                _gameFlow.CurrentScreen == GameScreenState.Playing &&
                _input.GameplayEnabled &&
                _view != null &&
                _view.isActiveAndEnabled &&
                _owner != null &&
                _owner.IsAlive;
        }

        /// <summary>
        /// ゲーム開始・リトライで全弾種の発射状態を初期化する。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            _firePending = false;
            Array.Clear(_remainingCooldowns, 0, _remainingCooldowns.Length);
            _requestedProjectile = ProjectileType.Normal;
            _selectedCooldown.Value = RemainingCooldown;
        }

        /// <summary>
        /// 画面を切り替えた際に発射要求を取り消す。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            _firePending = false;
        }

        /// <summary>
        /// 選択した弾の残り発射待ち時間を通知する。
        /// </summary>
        /// <param name="projectileType">選択した弾種。</param>
        private void HandleProjectileChanged(ProjectileType projectileType)
        {
            _selectedCooldown.Value =
                GetRemainingCooldown(projectileType);
        }

        /// <summary>
        /// 購読を解除し、未処理の要求を取り消す。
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

            _subscriptions.Dispose();
            _selectedCooldown.Dispose();

            _firePending = false;
            _isStarted = false;
        }
    }
}
