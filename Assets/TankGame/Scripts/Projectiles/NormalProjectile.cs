using System;
using TankGame.Combat;
using TankGame.Data;
using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 通常弾1発の移動・命中・寿命を管理する。
    /// </summary>
    public sealed class NormalProjectile : IDisposable
    {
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
        /// 発射時に確定した進行方向。
        /// </summary>
        private readonly Vector3 _direction;

        /// <summary>
        /// 消えるまでの残り時間。
        /// </summary>
        private float _remainingLifetime;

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
        public NormalProjectile (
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
            Vector3 displacement = _direction * _settings.Speed * deltaTime;
            if (ProjectileCollision.TryFindHit(_owner, _view.transform.position, displacement, _settings, out Collider hit))
            {
                Damageable target = hit.GetComponentInParent<Damageable>();
                _damageService.TryApplyDamage(_owner, target, _settings.Damage);

                return false;
            }

            _view.transform.position += displacement;
            _remainingLifetime -= stepTime;

            return _remainingLifetime > 0f;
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
