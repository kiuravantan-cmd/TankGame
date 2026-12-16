using System.Collections.Generic;
using TankGame.Combat;
using TankGame.Data;
using UnityEngine;

namespace TankGame.Projectiles.Prediction
{
    /// <summary>
    /// 通常弾と跳弾の予測経路を計算する。
    /// </summary>
    public static class StraightProjectilePrediction
    {
        /// <summary>
        /// 進行方向を計算できる長さの基準。
        /// </summary>
        private const float DirectionEpsilon = 0.0001f;

        /// <summary>
        /// 現在の配置から、命中または寿命までの経路を取得する。
        /// </summary>
        /// <param name="owner">発射元の自機。</param>
        /// <param name="barrelStart">砲塔側の判定開始位置。</param>
        /// <param name="muzzlePosition">弾の生成位置。</param>
        /// <param name="direction">銃口が向いている方向。</param>
        /// <param name="settings">兵装設定。</param>
        /// <param name="positions">計算結果を書き込む一覧。</param>
        public static void Calculate(
            Damageable owner,
            Vector3 barrelStart,
            Vector3 muzzlePosition,
            Vector3 direction,
            WeaponSettings settings,
            List<Vector3> positions)
        {
            if (positions == null)
            {
                return;
            }

            positions.Clear();

            if (owner == null ||
                !owner.IsAlive ||
                settings == null ||
                settings.ProjectilePrefab == null ||
                settings.HitMask.value == 0 ||
                direction.sqrMagnitude < DirectionEpsilon ||
                (settings.ProjectileType != ProjectileType.Normal &&
                 settings.ProjectileType != ProjectileType.Ricochet))
            {
                return;
            }

            // 実弾と同じく、砲塔から銃口までの遮蔽物を先に調べる。
            Vector3 barrelDisplacement = muzzlePosition - barrelStart;

            if (ProjectileCollision.TryFindHit(
                owner,
                barrelStart,
                barrelDisplacement,
                settings,
                out ProjectileHit blockedHit))
            {
                float distance = Mathf.Clamp(
                    blockedHit.Distance,
                    0f,
                    barrelDisplacement.magnitude);

                positions.Add(barrelStart);

                positions.Add(
                    barrelStart +
                    barrelDisplacement.normalized * distance);

                return;
            }

            Vector3 origin = muzzlePosition;
            direction.Normalize();

            // 通常弾・跳弾は、速度と寿命で移動距離が決まる。
            float remainingDistance =
                settings.Speed * settings.LifetimeSeconds;

            int reflectionCount = 0;

            positions.Add(origin);

            while (remainingDistance > 0f)
            {
                Vector3 displacement = direction * remainingDistance;

                if (!ProjectileCollision.TryFindHit(
                    owner,
                    origin,
                    displacement,
                    settings,
                    out ProjectileHit hit))
                {
                    positions.Add(origin + displacement);
                    return;
                }

                float traveled = Mathf.Clamp(
                    hit.Distance,
                    0f,
                    remainingDistance);

                origin += direction * traveled;
                remainingDistance -= traveled;

                positions.Add(origin);

                // HPを持つ対象への命中では、実弾と同じく終了する。
                Damageable target =
                    hit.Collider.GetComponentInParent<Damageable>();

                if (target != null)
                {
                    return;
                }

                if (!ProjectileReflection.TryCalculate(
                    settings,
                    hit,
                    direction,
                    reflectionCount,
                    out Vector3 reflectedDirection,
                    out Vector3 positionOffset))
                {
                    return;
                }

                direction = reflectedDirection;
                reflectionCount++;

                // 実弾と同じ位置補正を次の判定へ反映する。
                origin += positionOffset;
                positions.Add(origin);
            }
        }
    }
}
