using System;
using System.Runtime.CompilerServices;
using R3;
using TankGame.Combat;
using TankGame.Data;
using TankGame.Game;
using TankGame.Input;
using TankGame.Stage;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.Tanks
{
    /// <summary>
    /// プレイヤーの入力と戦車の移動・照準を接続する。
    /// </summary>
    public sealed class PlayerTankController : IStartable, IDisposable
    {
        /// <summary>
        /// ゲーム進行の管理。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// プレイヤーの入力。
        /// </summary>
        private readonly GameInputReader _input;

        /// <summary>
        /// 戦車の設定を取得する入口。
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// 自機と地面の参照。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 移動方向と照準計算に使用するカメラ。
        /// </summary>
        private readonly Camera _camera;

        /// <summary>
        /// プレイヤーの破壊通知の購読。
        /// </summary>
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        /// <summary>
        /// 操作する戦車。
        /// </summary>
        private TankView _view;

        /// <summary>
        /// 自機の生存状態。
        /// </summary>
        private Damageable _damageable;

        /// <summary>
        /// 移動と回転の実行担当。
        /// </summary>
        private TankMotor _motor;

        /// <summary>
        /// 初期化と購読を開始済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 現在、有効な照準位置があるか。
        /// </summary>
        public bool HasAimPoint { get; private set; }

        /// <summary>
        /// 地面上の照準位置。
        /// </summary>
        public Vector3 AimPoint { get; private set; }

        /// <summary>
        /// 入力・ゲーム進行・設定・配置を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行。</param>
        /// <param name="input">プレイヤー入力。</param>
        /// <param name="settings">ゲーム設定。</param>
        /// <param name="stage">ステージの参照。</param>
        /// <param name="camera">ゲームを映すカメラ。</param>
        [Inject]
        public PlayerTankController (
            GameFlowController gameFlow,
            GameInputReader input,
            GameSettings settings,
            CombatStageView stage,
            Camera camera)
        {
            _gameFlow = gameFlow;
            _input = input;
            _settings = settings;
            _stage = stage;
            _camera = camera;
        }

        /// <summary>
        /// 戦車を準備し、ゲーム進行と破壊通知を購読する。
        /// </summary>
        public void Start()
        {
            if (_isDisposed || _isStarted)
            {
                return;
            }

            if (_gameFlow == null || _input == null || _settings == null || _stage == null || _camera == null)
            {
                return;
            }

            _view = _stage.PlayerTank;
            if (_view?.Rigidbody == null || _view.BodyPivot == null || _view.TurretPivot == null || _settings.PlayerTank == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "自機のTankViewと移動に必要な参照を確認してください。");
#endif
                return;
            }

            _damageable = _view.GetComponent<Damageable>();
            if (_damageable == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "自機のルートにDamageableを追加してください。");
#endif
                return;
            }

            _motor = new TankMotor(_view, _settings.PlayerTank);

            _isStarted = true;

            _gameFlow.GameStarted += HandleGameStarted;
            _gameFlow.ScreenChanged += HandleScreenChanged;

            _damageable.Destroyed.Subscribe(HandleDestroyed).AddTo(_subscriptions);

            HandleScreenChanged(_gameFlow.CurrentScreen);
        }

        /// <summary>
        /// 入力方向へ移動し、車体を回転させる。
        /// </summary>
        /// <param name="deltaTime">今回の物理更新時間。</param>
        public void UpdateMovement(float deltaTime)
        {
            if (!CanOperate() || deltaTime <= 0)
            {
                _motor?.Stop();
                return;
            }

            // TODO[12/19 1.5] カメラ基準の計算を使い、車体の回転までつなぐ。
            Vector2 move = _input.MoveInput;
            _motor.Move(new Vector3(move.x, 0f, move.y));
        }

        /// <summary>
        /// マウス位置を地面上へ変換し、砲塔を回転させる。
        /// </summary>
        /// <param name="deltaTime">今回の物理更新時間。</param>
        public void UpdateAim(float deltaTime)
        {
            HasAimPoint = false;

            if (!CanOperate() || deltaTime <= 0)
            {
                return;
            }

            // TODO[12/19 2.3] 地面Colliderによる照準を、水平面を使う計算に切り替える。
            Vector2 screenPosition = _input.AimScreenPosition;
            if (!_camera.pixelRect.Contains(screenPosition) ||
                !Physics.Raycast(
                    _camera.ScreenPointToRay(screenPosition),
                    out RaycastHit groundHit,
                    _camera.farClipPlane,
                    LayerMask.GetMask("Ground"),
                    QueryTriggerInteraction.Ignore))
            {
                return;
            }

            AimPoint = groundHit.point;
            HasAimPoint = true;
            _motor.AimAt(AimPoint, deltaTime);
        }

        /// <summary>
        /// 現在プレイヤーが戦車を操作できるか調べる。
        /// </summary>
        /// <returns>操作できる場合はtrue。</returns>
        private bool CanOperate()
        {
            return !_isDisposed &&
                _isStarted &&
                _gameFlow != null &&
                _gameFlow.isActiveAndEnabled &&
                _gameFlow.CurrentScreen == GameScreenState.Playing &&
                _input != null &&
                _input.GameplayEnabled &&
                _camera != null &&
                _view != null &&
                _view.isActiveAndEnabled &&
                _damageable != null &&
                _damageable.IsAlive;
        }

        /// <summary>
        /// ゲーム開始・リトライで位置と向きを復元する。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            HasAimPoint = false;
            AimPoint = Vector3.zero;

            _motor.ResetPose();
        }

        /// <summary>
        /// プレイ画面以外では移動を停止する。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            if (screen == GameScreenState.Playing &&
                _gameFlow.isActiveAndEnabled)
            {
                return;
            }

            HasAimPoint = false;
            _motor.Stop();
        }

        /// <summary>
        /// 自機の破壊時に移動を停止する。
        /// </summary>
        /// <param name="target">破壊された自機。</param>
        private void HandleDestroyed (Damageable target)
        {
            HasAimPoint = false;
            _motor.Stop();
        }

        /// <summary>
        /// 購読を解除し、移動を停止する。
        /// </summary>
        public void Dispose ()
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
            _motor?.Stop();

            HasAimPoint = false;
            _isStarted = false;
        }
    }
}
