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
        /// 開始位置と移動区間から命中結果を取得する。
        /// </summary>
        /// <param name="owner">弾を発射した対象。</param>
        /// <param name="origin">判定の開始位置。</param>
        /// <param name="displacement">今回移動する向きと距離。</param>
        /// <param name="settings">弾の半径と命中レイヤー。</param>
        /// <param name="result">最初の命中結果。</param>
        /// <returns>命中した場合はtrue。</returns>
        public static bool TryFindHit (
            Damageable owner,
            Vector3 origin,
            Vector3 displacement,
            WeaponSettings settings,
            out ProjectileHit result)
        {
            result = null;

            // TODO[12/19 3.3–3.5] 開始時の重なりと、半径を持つ弾の最初の命中を調べる。
            // 開始用の試し撃ちは、弾の中心が通る線で調べる。
            Collider[] overlaps = Physics.OverlapSphere(
                origin,
                settings.CollisionRadius,
                settings.HitMask,
                QueryTriggerInteraction.Ignore);

            for (int i = 0; i < overlaps.Length; i++) {
                Collider candidate = overlaps[i];
                if (candidate == null || IsOwnerCollider(candidate, owner)) {
                    continue;
                }

                result = new ProjectileHit(candidate, 0f, Vector3.zero, true);
                return true;
            }

            float distance = displacement.magnitude;
            if (distance <= 0f) {
                return false;
            }

            RaycastHit[] hits = Physics.SphereCastAll(
                origin,
                settings.CollisionRadius,
                displacement / distance,
                distance,
                settings.HitMask,
                QueryTriggerInteraction.Ignore);

            float nearestDistance = float.PositiveInfinity;
            RaycastHit nearestHit = default;
            bool found = false;
            for (int i = 0; i < hits.Length; i++) {
                RaycastHit hit = hits[i];
                if (hit.collider == null || IsOwnerCollider(hit.collider, owner)) {
                    continue;
                }

                if (hit.distance < nearestDistance) {
                    nearestDistance = hit.distance;
                    nearestHit = hit;
                    found = true;
                }
            }

            if (!found) {
                return false;
            }

            result = new ProjectileHit(nearestHit.collider, nearestDistance,
                                       nearestHit.normal, false);
            return true;
        }

        private static bool IsOwnerCollider(Collider collider, Damageable owner) {
            return owner != null 
                && collider.GetComponentInParent<Damageable>() == owner; 
        }
    }
}
