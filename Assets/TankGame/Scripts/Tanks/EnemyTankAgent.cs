using TankGame.Combat;
using TankGame.Data;
using TankGame.Projectiles;
using UnityEngine;

namespace TankGame.Tanks
{
    /// <summary>
    /// 敵1体の巡回・照準・発射と初期化を行う。
    /// </summary>
    public sealed class EnemyTankAgent
    {
        /// <summary>
        /// 操作する戦車。
        /// </summary>
        private readonly TankView _view;

        /// <summary>
        /// 敵のHPと発射元。
        /// </summary>
        private readonly Damageable _owner;

        /// <summary>
        /// 巡回する地点。
        /// </summary>
        private readonly EnemyPatrolRoute _route;

        /// <summary>
        /// 移動と砲塔回転の担当。
        /// </summary>
        private readonly TankMotor _motor;

        /// <summary>
        /// 弾の生成担当。
        /// </summary>
        private readonly ProjectileSystem _projectiles;

        /// <summary>
        /// 巡回の基準となる初期位置。
        /// </summary>
        private readonly Vector3 _initialPosition;

        /// <summary>
        /// 次に向かう地点の番号。
        /// </summary>
        private int _waypointIndex;

        /// <summary>
        /// 次の射撃までの残り時間。
        /// </summary>
        private float _remainingShotTime;

        /// <summary>
        /// 敵の部品と共通処理を受け取る。
        /// </summary>
        /// <param name="view">敵の戦車。</param>
        /// <param name="owner">敵のHP。</param>
        /// <param name="route">巡回地点。</param>
        /// <param name="settings">移動と回転の設定。</param>
        /// <param name="projectiles">弾の生成担当。</param>
        public EnemyTankAgent(TankView view, Damageable owner, EnemyPatrolRoute route,
            TankSettings settings, ProjectileSystem projectiles)
        {
            _view = view;
            _owner = owner;
            _route = route;
            _projectiles = projectiles;
            _initialPosition = view.transform.position;
            _motor = new TankMotor(view, settings);
        }

        /// <summary>
        /// 初期姿勢・巡回先・射撃待ち時間を復元する。
        /// </summary>
        /// <param name="difficulty">今回の難易度設定。</param>
        public void Reset(DifficultySettings difficulty)
        {
            if (_view == null)
            {
                return;
            }

            _motor.ResetPose();
            _waypointIndex = 0;
            _remainingShotTime = difficulty != null ? difficulty.EnemyShotInterval : 0f;
            SetMovementEnabled(difficulty != null && difficulty.EnemyCanMove);
        }

        /// <summary>
        /// 巡回し、射線と照準がそろった場合に通常弾を撃つ。
        /// </summary>
        /// <param name="deltaTime">今回の更新時間。</param>
        /// <param name="difficulty">移動・射撃の許可と間隔。</param>
        /// <param name="weapon">敵が使用する通常弾。</param>
        /// <param name="player">狙う自機。</param>
        public void Tick(float deltaTime, DifficultySettings difficulty,
            WeaponSettings weapon, Damageable player)
        {
            if (_view == null || _owner == null || !_owner.IsAlive ||
                !_view.isActiveAndEnabled || difficulty == null)
            {
                Stop();
                return;
            }

            if (difficulty.EnemyCanMove)
            {
                UpdatePatrol(deltaTime);
            }

            if (!difficulty.EnemyCanShoot || weapon == null || player == null || !player.IsAlive)
            {
                return;
            }

            _remainingShotTime = Mathf.Max(0f, _remainingShotTime - deltaTime);
            _motor.AimAt(player.transform.position, deltaTime);

            Vector3 aimDirection = player.transform.position - _view.Muzzle.position;
            aimDirection.y = 0f;
            float distance = aimDirection.magnitude;
            if (_remainingShotTime > 0f || distance <= 0.001f ||
                distance > difficulty.EnemyShotRange ||
                Vector3.Angle(_view.Muzzle.forward, aimDirection) > difficulty.EnemyAimTolerance)
            {
                return;
            }

            // 実際の発射方向を調べ、味方や壁の向こうにいる自機は撃たない。
            if (!ProjectileCollision.TryFindHit(_owner, _view.TurretPivot.position,
                _view.Muzzle.position - _view.TurretPivot.position,
                weapon, out _) &&
                ProjectileCollision.TryFindHit(_owner, _view.Muzzle.position,
                _view.Muzzle.forward * (distance + 1f), weapon, out ProjectileHit hit) &&
                hit.Collider.GetComponentInParent<Damageable>() == player &&
                _projectiles.TryFire(_owner, _view.TurretPivot.position,
                    _view.Muzzle.position, _view.Muzzle.forward, weapon))
            {
                _remainingShotTime = Mathf.Max(difficulty.EnemyShotInterval, weapon.FireInterval);
            }
        }

        /// <summary>
        /// 次の巡回地点へ移動する。
        /// </summary>
        /// <param name="deltaTime">今回の更新時間。</param>
        private void UpdatePatrol(float deltaTime)
        {
            if (_route == null || _route.WaypointCount == 0)
            {
                _motor.Stop();
                return;
            }

            Vector3 direction = _route.GetWaypoint(_initialPosition, _waypointIndex)
                - _view.Rigidbody.position;
            direction.y = 0f;
            if (direction.sqrMagnitude <= _route.ArrivalDistance * _route.ArrivalDistance)
            {
                _waypointIndex = (_waypointIndex + 1) % _route.WaypointCount;
                _motor.Stop();
                return;
            }

            direction.Normalize();
            _motor.Move(direction);
            _motor.RotateBody(direction, deltaTime);
        }

        /// <summary>
        /// 難易度と画面に合わせて物理移動の固定を切り替える。
        /// </summary>
        /// <param name="enabled">移動を許可する場合はtrue。</param>
        public void SetMovementEnabled(bool enabled)
        {
            if (_view == null || _view.Rigidbody == null)
            {
                return;
            }

            _motor.Stop();
            _view.Rigidbody.constraints = enabled
                ? RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezeRotation
                : RigidbodyConstraints.FreezeAll;
        }

        /// <summary>
        /// 移動を停止する。
        /// </summary>
        public void Stop()
        {
            _motor.Stop();
        }
    }
}
