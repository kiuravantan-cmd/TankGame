using System;
using TankGame.Combat;
using TankGame.Data;
using TankGame.Stage;
using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 通常弾・跳弾の直進、命中、反射、寿命を管理する。
    /// </summary>
    public sealed class StraightProjectile : IDisposable
    {
        /// <summary>
        /// 反射直後に壁の外側へ離す微小距離。
        /// </summary>
        private const float SurfaceOffset = 0.001f;

        /// <summary>
        /// 方向を計算できる長さか判断する基準。
        /// </summary>
        private const float DirectionEpsilon = 0.0001f;

        /// <summary>
        /// 弾の見た目。
        /// </summary>
        private readonly GameObject _view;

        /// <summary>
        /// 弾を発射した対象。
        /// </summary>
        private readonly Damageable _owner;

        /// <summary>
        /// 弾の速度・威力・当たり判定。
        /// </summary>
        private readonly WeaponSettings _settings;

        /// <summary>
        /// ダメージの適用担当。
        /// </summary>
        private readonly DamageService _damageService;

        /// <summary>
        /// 現在の進行方向。
        /// </summary>
        private Vector3 _direction;

        /// <summary>
        /// 消えるまでの残り時間。
        /// </summary>
        private float _remainingLifetime;

        /// <summary>
        /// これまでに反射した回数。
        /// </summary>
        private int _reflectionCount;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 弾の生成時の情報を受け取る。
        /// </summary>
        /// <param name="view">生成した弾の見た目。</param>
        /// <param name="owner">発射した対象。</param>
        /// <param name="direction">進行方向。</param>
        /// <param name="settings">兵装の設定。</param>
        /// <param name="damageService">ダメージの適用担当。</param>
        public StraightProjectile (
            GameObject view,
            Damageable owner,
            Vector3 direction,
            WeaponSettings settings,
            DamageService damageService)
        {
            _view = view;
            _owner = owner;
            _direction = direction.normalized;
            _settings = settings;
            _damageService = damageService;

            _remainingLifetime = settings.LifetimeSeconds;
        }

        /// <summary>
        /// 命中判定を行い、命中しなければ移動する。
        /// </summary>
        /// <param name="deltaTime">今回の更新時間。</param>
        /// <returns>弾の更新を続ける場合はtrue。</returns>
        public bool Tick(float deltaTime)
        {
            if (_isDisposed || _view == null || _remainingLifetime <= 0)
            {
                return false;
            }

            float stepTime = Mathf.Min(Mathf.Max(0f, deltaTime), _remainingLifetime);
            float remainingDistance = _settings.Speed * stepTime;
            while (remainingDistance > 0f)
            {
                Vector3 origin = _view.transform.position;
                Vector3 displacement = _direction * remainingDistance;

                if (!ProjectileCollision.TryFindHit(_owner, origin, displacement, _settings, out ProjectileHit hit))
                {
                    _view.transform.position += displacement;
                    break;
                }

                float traveled = Mathf.Clamp(hit.Distance, 0f, remainingDistance);

                _view.transform.position += _direction * traveled;
                remainingDistance -= traveled;

                Damageable target = hit.Collider.GetComponentInParent<Damageable>();
                if (target != null)
                {
                    _damageService.TryApplyDamage(_owner, target, _settings.Damage);
                    return false;
                }

                if (!TryReflect(hit))
                {
                    return false;
                }
            }

            _remainingLifetime -= stepTime;

            return _remainingLifetime > 0f;
        }

        /// <summary>
        /// 破壊不可能な壁で反射できるか判断し、方向を変更する。
        /// </summary>
        /// <param name="hit">壁への命中結果。</param>
        /// <returns>反射した場合はtrue。</returns>
        private bool TryReflect(ProjectileHit hit)
        {
            if (_settings.ProjectileType != ProjectileType.Ricochet ||
                hit.StartedOverlapping ||
                _reflectionCount >= _settings.MaxReflectionCount)
            {
                return false;
            }

            ObstacleView obstacle = hit.Collider.GetComponentInParent<ObstacleView>();
            if (obstacle == null || obstacle.ObstacleType != ObstacleType.Indestructible)
            {
                return false;
            }

            if (hit.Normal.sqrMagnitude < DirectionEpsilon)
            {
                return false;
            }

            Vector3 normal = hit.Normal.normalized;
            if (Vector3.Dot(_direction, normal) >= 0)
            {
                return false;
            }

            _direction = Vector3.Reflect(_direction, normal).normalized;

            _reflectionCount++;

            _view.transform.position += normal * SurfaceOffset;
            _view.transform.rotation = Quaternion.LookRotation(_direction, Vector3.up);

            return true;
        }

        /// <summary>
        /// 弾の見た目を非表示にして破棄する。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (_view != null)
            {
                _view.SetActive(false);
                UnityEngine.Object.Destroy(_view);
            }
        }
    }
}
