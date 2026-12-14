using TankGame.Combat;
using TankGame.Data;
using TankGame.Stage;
using Unity.VisualScripting;
using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 範囲弾の放物運動と着弾時の爆発を管理する。
    /// </summary>
    public sealed class AreaProjectile : IProjectile
    {
        /// <summary>
        /// 飛行中の弾の見た目。
        /// </summary>
        private readonly GameObject _view;

        /// <summary>
        /// 弾を発射した対象。
        /// </summary>
        private readonly Damageable _owner;

        /// <summary>
        /// 範囲弾の設定。
        /// </summary>
        private readonly WeaponSettings _settings;

        /// <summary>
        /// ダメージの適用担当。
        /// </summary>
        private readonly DamageService _damageService;

        /// <summary>
        /// 対象の一覧と演出の生成先。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 発射時の位置。
        /// </summary>
        private readonly Vector3 _startPosition;

        /// <summary>
        /// 発射時に計算した初速度。
        /// </summary>
        private readonly Vector3 _initialVelocity;

        /// <summary>
        /// 発射時に確定した飛行時間。
        /// </summary>
        private readonly float _flightTime;

        /// <summary>
        /// 発射時に確定した重力の大きさ。
        /// </summary>
        private readonly float _gravity;

        /// <summary>
        /// 飛行開始からの経過時間。
        /// </summary>
        private float _elapsedTime;

        /// <summary>
        /// 着弾後の円の演出。
        /// </summary>
        private ExplosionEffect _explosion;

        /// <summary>
        /// 爆発処理を開始済みか。
        /// </summary>
        private bool _hasExploded;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 範囲弾の生成情報を受け取る。
        /// </summary>
        /// <param name="view">生成した弾の見た目。</param>
        /// <param name="owner">発射した対象。</param>
        /// <param name="initialVelocity">計算済みの初速度。</param>
        /// <param name="settings">兵装設定。</param>
        /// <param name="damageService">ダメージ担当。</param>
        /// <param name="stage">ステージの参照。</param>
        public AreaProjectile(
            GameObject view,
            Damageable owner,
            Vector3 initialVelocity,
            WeaponSettings settings,
            DamageService damageService,
            CombatStageView stage)
        {
            _view = view;
            _owner = owner;
            _initialVelocity = initialVelocity;
            _settings = settings;
            _damageService = damageService;
            _stage = stage;

            _startPosition = view.transform.position;
            _flightTime = settings.FlightTime;
            _gravity = settings.Gravity;
        }

        /// <summary>
        /// 飛行または着弾後の演出を更新する。
        /// </summary>
        /// <param name="deltaTime">今回の更新時間。</param>
        /// <returns>更新を続ける場合はtrue。</returns>
        public bool Tick (float deltaTime)
        {
            if (_isDisposed || _stage == null)
            {
                return false;
            }

            if (_hasExploded)
            {
                return _explosion.Tick(deltaTime);
            }

            if (_view == null)
            {
                return false;
            }

            float nextTime = Mathf.Min(_elapsedTime + Mathf.Max(0f, deltaTime), _flightTime);
            Vector3 nextPosition = BallisticMath.CalculatePosition(_startPosition, _initialVelocity, _gravity, nextTime);

            Vector3 origin = _view.transform.position;
            Vector3 displacement = nextPosition - origin;

            if (ProjectileCollision.TryFindHit(_owner, origin, displacement, _settings, out ProjectileHit hit))
            {
                Vector3 impactPosition = origin;
                if (displacement.sqrMagnitude > 0f)
                {
                    impactPosition += displacement.normalized * Mathf.Clamp(hit.Distance, 0f, displacement.magnitude);
                }

                Explode(impactPosition);
                return !_isDisposed;
            }

            _view.transform.position = nextPosition;
            _elapsedTime = nextTime;

            if (_elapsedTime >= _flightTime)
            {
                Explode(nextPosition);
            }

            return !_isDisposed;
        }

        /// <summary>
        /// 演出を生成し、範囲内へ1回だけダメージを与える。
        /// </summary>
        /// <param name="position">爆発位置。</param>
        private void Explode(Vector3 position)
        {
            if (_hasExploded || _isDisposed)
            {
                return;
            }

            _hasExploded = true;
            _view.SetActive(false);

            Vector3 groundPoint = position;
            groundPoint.y = _stage.GroundHeight;

            _explosion = new ExplosionEffect(
                _settings.ExplosionPrefab,
                _stage.transform,
                groundPoint,
                _settings.ExplosionRadius,
                _settings.ExplosionDuration);

            _damageService.ApplyAreaDamage(
                _owner,
                position,
                _settings.ExplosionRadius,
                _stage.Targets,
                _settings.Damage,
                _settings.ExplosionBlockingMask);
        }

        /// <summary>
        /// 飛行中の弾と着弾演出を片付ける。
        /// </summary>
        public void Dispose ()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            _explosion?.Dispose();

            if (_view != null)
            {
                _view.SetActive(false);
                UnityEngine.Object.Destroy(_view);
            }
        }
    }
}
