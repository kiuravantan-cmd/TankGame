using System;
using System.Collections.Generic;
using TankGame.Combat;
using TankGame.Data;
using TankGame.Game;
using TankGame.Stage;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 弾の生成・更新・ゲーム終了時の片付けを管理する。
    /// </summary>
    public sealed class ProjectileSystem : IStartable, IDisposable
    {
        /// <summary>
        /// ゲーム進行の管理。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// 弾を配置するステージ。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// ダメージの適用担当。
        /// </summary>
        private readonly DamageService _damageService;

        /// <summary>
        /// 現在更新している弾と着弾演出。
        /// </summary>
        private readonly List<IProjectile> _projectiles = new List<IProjectile>();

        /// <summary>
        /// 更新中に一覧が初期化されたことを識別する番号。
        /// </summary>
        private int _clearVersion;

        /// <summary>
        /// ゲーム進行を購読済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 管理中の弾と着弾演出の数。
        /// </summary>
        public int ActiveCount => _projectiles.Count;

        /// <summary>
        /// ゲーム進行・配置・ダメージ担当を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行。</param>
        /// <param name="stage">弾の配置先。</param>
        /// <param name="damageService">ダメージの適用担当。</param>
        [Inject]
        public ProjectileSystem (
            GameFlowController gameFlow,
            CombatStageView stage,
            DamageService damageService)
        {
            _gameFlow = gameFlow;
            _stage = stage;
            _damageService = damageService;
        }

        /// <summary>
        /// ゲーム開始と画面変更を購読する。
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
        }


        /// <summary>
        /// 通常弾または跳弾を発射する。砲身が遮られている場合は即座に命中する。
        /// </summary>
        /// <param name="owner">発射した対象。</param>
        /// <param name="barrelStart">砲塔側の判定開始位置。</param>
        /// <param name="muzzlePosition">弾の生成位置。</param>
        /// <param name="direction">発射方向。</param>
        /// <param name="settings">通常弾または跳弾の設定。</param>
        /// <returns>発射を受け付けた場合はtrue。</returns>
        public bool TryFire (
            Damageable owner,
            Vector3 barrelStart,
            Vector3 muzzlePosition,
            Vector3 direction,
            WeaponSettings settings)
        {
            if (_isDisposed || !_isStarted ||
                !_gameFlow.isActiveAndEnabled ||
                _gameFlow.CurrentScreen != GameScreenState.Playing)
            {
                return false;
            }

            if (owner == null || !owner.IsAlive ||
                settings == null || settings.ProjectilePrefab == null ||
                (settings.ProjectileType != ProjectileType.Normal && settings.ProjectileType != ProjectileType.Ricochet) ||
                settings.HitMask.value == 0 ||
                direction.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            if (ProjectileCollision.TryFindHit(owner, barrelStart, muzzlePosition - barrelStart, settings, out ProjectileHit hit))
            {
                _damageService.TryApplyDamage(owner, hit.Collider.GetComponentInParent<Damageable>(), settings.Damage);
                return true;
            }

            direction.Normalize();

            GameObject view = UnityEngine.Object.Instantiate(settings.ProjectilePrefab, muzzlePosition,
                Quaternion.LookRotation(direction, Vector3.up), _stage.transform);

            var projectile = new StraightProjectile(view, owner, direction, settings, _damageService);
            _projectiles.Add(projectile);

            return true;
        }

        /// <summary>
        /// 指定した地面上の位置へ範囲弾を発射する。
        /// </summary>
        /// <param name="owner">発射した対象。</param>
        /// <param name="barrelStart">砲塔側の判定開始位置。</param>
        /// <param name="muzzlePosition">弾の生成位置。</param>
        /// <param name="requestedTarget">指定された地面上の位置。</param>
        /// <param name="settings">範囲弾の設定。</param>
        /// <returns>発射した場合はtrue。</returns>
        public bool TryFireArea (
            Damageable owner,
            Vector3 barrelStart,
            Vector3 muzzlePosition,
            Vector3 requestedTarget,
            WeaponSettings settings)
        {
            if (_isDisposed || !_isStarted ||
                !_gameFlow.isActiveAndEnabled ||
                _gameFlow.CurrentScreen != GameScreenState.Playing)
            {
                return false;
            }

            if (owner == null || !owner.IsAlive ||
                settings == null ||
                settings.ProjectileType != ProjectileType.Area ||
                settings.ProjectilePrefab == null ||
                settings.ExplosionPrefab == null ||
                settings.HitMask.value == 0 ||
                settings.LifetimeSeconds < settings.FlightTime)
            {
                return false;
            }

            if (settings.ExplosionPrefab.GetComponent<LineRenderer>() == null)
            {
                return false;
            }

            if (ProjectileCollision.TryFindHit(
                owner,
                barrelStart,
                muzzlePosition - barrelStart,
                settings,
                out ProjectileHit blockedHit))
            {
                return false;
            }

            Vector3 target = BallisticMath.ClampTarget(
                owner.transform.position,
                requestedTarget,
                settings.MaxRange,
                _stage.GroundHeight);

            target.y += settings.CollisionRadius;

            if (!BallisticMath.TryCalculateInitialVelocity(
                    muzzlePosition,
                    target,
                    settings.FlightTime,
                    settings.Gravity,
                    out Vector3 initialVelocity))
            {
                return false;
            }

            GameObject view = UnityEngine.Object.Instantiate(
                settings.ProjectilePrefab,
                muzzlePosition,
                Quaternion.identity,
                _stage.transform);

            var projectile = new AreaProjectile(
                view,
                owner,
                initialVelocity,
                settings,
                _damageService,
                _stage);

            _projectiles.Add(projectile);

            return true;
        }

        /// <summary>
        /// プレイ中の弾を更新し、終了した弾を取り除く。
        /// </summary>
        /// <param name="deltaTime">今回の物理更新時間。</param>
        public void Tick(float deltaTime)
        {
            if (_isDisposed || deltaTime <= 0f || !_gameFlow.isActiveAndEnabled ||
                _gameFlow.CurrentScreen != GameScreenState.Playing)
            {
                return;
            }

            int version = _clearVersion;

            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                IProjectile projectile = _projectiles[i];
                bool alive = projectile.Tick(deltaTime);

                if (version != _clearVersion)
                {
                    return;
                }

                if (!alive)
                {
                    projectile.Dispose();
                    _projectiles.RemoveAt(i);
                }
            }
        }

        /// <summary>
        /// 新しいゲームでは残っている弾を片付ける。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            Clear();
        }

        /// <summary>
        /// タイトルと結果画面で弾を片付ける。
        /// </summary>
        /// <param name="screen">切り替え後の画面。</param>
        private void HandleScreenChanged(GameScreenState screen)
        {
            switch (screen)
            {
                case GameScreenState.Title:
                case GameScreenState.Result:
                    Clear();
                    break;

                default:
                    break;
            }
        }

        /// <summary>
        /// 管理中の弾をすべて終了する。
        /// </summary>
        private void Clear()
        {
            _clearVersion++;

            for (int i = 0; i < _projectiles.Count; i++)
            {
                _projectiles[i].Dispose();
            }

            _projectiles.Clear();
        }

        /// <summary>
        /// 購読を解除し、すべての弾を片付ける。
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

            Clear();
            _isStarted = false;
        }
    }
}
