using TankGame.Combat;
using TankGame.Data;
using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 弾の移動区間にある命中対象を調べる。
    /// </summary>
    public static class ProjectileCollision
    {
        /// <summary>
        /// 開始位置と移動区間から、最初に当たる対象を取得する。
        /// </summary>
        /// <param name="owner">弾を発射した対象。</param>
        /// <param name="origin">判定の開始位置。</param>
        /// <param name="displacement">今回移動する向きと距離。</param>
        /// <param name="settings">弾の半径と命中レイヤー。</param>
        /// <param name="hitCollider">最初に当たるCollider。</param>
        /// <returns>命中対象がある場合はtrue。</returns>
        public static bool TryFindHit(
            Damageable owner,
            Vector3 origin,
            Vector3 displacement,
            WeaponSettings settings,
            out Collider hitCollider)
        {
            hitCollider = null;

            Collider[] overlaps = Physics.OverlapSphere(
                origin,
                settings.CollisionRadius,
                settings.HitMask,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < overlaps.Length; i++)
            {
                Collider candidate = overlaps[i];
                if (IsOwnerCollider(candidate, owner))
                {
                    continue;
                }

                hitCollider = candidate;
                return true;
            }

            float distance = displacement.magnitude;

            if (distance <= 0)
            {
                return false;
            }

            RaycastHit[] hits = Physics.SphereCastAll(
                origin,
                settings.CollisionRadius,
                displacement / distance,
                distance,
                settings.HitMask,
                QueryTriggerInteraction.Ignore
                );

            float nearestDistance = float.PositiveInfinity;

            for (int i = 0; i < hits.Length; i++)
            {
                RaycastHit hit = hits[i];

                if (hit.collider == null || IsOwnerCollider(hit.collider, owner))
                {
                    continue;
                }

                if (hit.distance < nearestDistance)
                {
                    nearestDistance = hit.distance;
                    hitCollider = hit.collider;
                }
            }

            return hitCollider != null;
        }

        /// <summary>
        /// 発射元自身のColliderか調べる。
        /// </summary>
        /// <param name="collider">判定するCollider。</param>
        /// <param name="owner">発射した対象。</param>
        /// <returns>発射元自身の場合はtrue。</returns>
        private static bool IsOwnerCollider(Collider collider, Damageable owner)
        {
            return owner != null && collider.GetComponent<Damageable>() == owner;
        }
    }
}
