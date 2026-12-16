using System;
using System.Collections.Generic;
using TankGame.Combat;
using TankGame.Data;
using TankGame.Game;
using TankGame.Input;
using TankGame.Stage;
using TankGame.Tanks;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using static UnityEditor.Rendering.CameraUI;

namespace TankGame.Projectiles.Prediction
{
    /// <summary>
    /// 自機の照準と兵装設定から予測線を更新する。
    /// </summary>
    public sealed class ProjectilePreviewController : IStartable, IDisposable
    {
        /// <summary>
        /// ゲーム進行。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// 選択中の弾と操作受付。
        /// </summary>
        private readonly GameInputReader _input;

        /// <summary>
        /// 弾種ごとの兵装設定。
        /// </summary>
        private readonly GameSettings _settings;

        /// <summary>
        /// 自機の配置。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 自機の照準状態。
        /// </summary>
        private readonly PlayerTankController _playerTank;

        /// <summary>
        /// 予測線の表示。
        /// </summary>
        private readonly ProjectilePreviewView _view;

        /// <summary>
        /// 計算結果を再利用する一覧。
        /// </summary>
        private readonly List<Vector3> _positions =
            new List<Vector3>(8);

        /// <summary>
        /// 自機の銃口と砲塔。
        /// </summary>
        private TankView _tankView;

        /// <summary>
        /// 自機の生存状態と発射元。
        /// </summary>
        private Damageable _owner;

        /// <summary>
        /// 初期化済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 予測に使用する担当と表示を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行。</param>
        /// <param name="input">入力状態。</param>
        /// <param name="settings">兵装設定。</param>
        /// <param name="stage">自機の配置。</param>
        /// <param name="playerTank">照準状態。</param>
        /// <param name="view">予測線の表示。</param>
        [Inject]
        public ProjectilePreviewController(
            GameFlowController gameFlow,
            GameInputReader input,
            GameSettings settings,
            CombatStageView stage,
            PlayerTankController playerTank,
            ProjectilePreviewView view)
        {
            _gameFlow = gameFlow;
            _input = input;
            _settings = settings;
            _stage = stage;
            _playerTank = playerTank;
            _view = view;
        }

        /// <summary>
        /// 自機を取得し、画面変更とゲーム開始を購読する。
        /// </summary>
        public void Start()
        {
            if (_isDisposed || _isStarted)
            {
                return;
            }

            if (_stage == null || _stage.PlayerTank == null
                || _view == null || !_view.IsConfigured)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "予測線の自機・LineRenderer・マテリアルを割り当ててください。");
#endif
                return;
            }

            _tankView = _stage.PlayerTank;
            _owner = _tankView.GetComponent<Damageable>();
            if (_owner == null || _tankView.Muzzle == null || _tankView.TurretPivot == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "自機のDamageable・Muzzle・Turret Pivotを確認してください。");
#endif
                return;
            }

            _isStarted = true;

            _gameFlow.ScreenChanged += HandleScreenChanged;
            _gameFlow.GameStarted += HandleGameStarted;

            _view.Hide();
        }

        /// <summary>
        /// 現在の銃口方向から予測線を更新する。
        /// </summary>
        public void Tick()
        {
            if (_isDisposed || !_isStarted)
            {
                return;
            }

            if (!CanShow())
            {
                _view.Hide();
                return;
            }

            ProjectileType projectileType = _input.SelectedProjectile;
            if (!_settings.TryGetWeapon(projectileType, out WeaponSettings weapon))
            {
                _view.Hide();
                return;
            }

            switch (projectileType)
            {
                case ProjectileType.Area:
                    UpdateAreaPreview(weapon);
                    break;

                case ProjectileType.Normal:
                case ProjectileType.Ricochet:
                    StraightProjectilePrediction.Calculate(
                            _owner,
                            _tankView.TurretPivot.position,
                            _tankView.Muzzle.position,
                            _tankView.Muzzle.forward,
                            weapon,
                            _positions);

                    _view.Show(_positions, projectileType);
                    break;

                default:
                    _view.Hide();
                    break;
            }
        }

        /// <summary>
        /// 範囲弾の放物線と着弾範囲を更新する。
        /// </summary>
        /// <param name="weapon">範囲弾の設定。</param>
        private void UpdateAreaPreview(WeaponSettings weapon)
        {
            if (!_view.IsAreaConfigured)
            {
                _view.Hide();
                return;
            }

            if (!AreaProjectilePrediction.TryCalculate(
                _owner,
                _tankView.TurretPivot.position,
                _tankView.Muzzle.position,
                _playerTank.AimPoint,
                _stage.GroundHeight,
                weapon,
                Time.fixedDeltaTime,
                _positions,
                out Vector3 impactPosition))
            {
                _view.Hide();
                return;
            }

            _view.ShowArea(
                _positions,
                impactPosition,
                weapon.ExplosionRadius,
                _stage.GroundHeight);
        }

        /// <summary>
        /// プレイ中で、自機の照準が有効か調べる。
        /// </summary>
        /// <returns>予測線を表示できる場合はtrue。</returns>
        private bool CanShow()
        {
            return _gameFlow != null &&
                _gameFlow.isActiveAndEnabled &&
                _gameFlow.CurrentScreen == GameScreenState.Playing &&
                _input.GameplayEnabled &&
                _playerTank.HasAimPoint &&
                _tankView != null &&
                _tankView.isActiveAndEnabled &&
                _owner != null &&
                _owner.IsAlive &&
                _view != null;
        }

        /// <summary>
        /// ポーズ以外の画面変更では前の予測線を消す。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            if (screen == GameScreenState.Paused || _view == null)
            {
                return;
            }

            _view.Hide();
        }

        /// <summary>
        /// 開始・リトライ時に前の経路を消す。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            _positions.Clear();

            if (_view != null)
            {
                _view.Hide();
            }
        }

        /// <summary>
        /// 購読を終了し、予測線を消す。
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
                _gameFlow.ScreenChanged -= HandleScreenChanged;
                _gameFlow.GameStarted -= HandleGameStarted;
            }

            if (_view != null)
            {
                _view.Hide();
            }

            _positions.Clear();
            _isStarted = false;
        }
    }
}
