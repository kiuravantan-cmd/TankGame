using TankGame.Data;
using TankGame.Stage;
using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 実弾と予測線で共通の反射条件を扱う。
    /// </summary>
    public static class ProjectileReflection
    {
        /// <summary>
        /// 反射後に壁から離す距離。
        /// </summary>
        private const float SurfaceOffset = 0.001f;

        /// <summary>
        /// 方向を計算できる長さの基準。
        /// </summary>
        private const float DirectionEpsilon = 0.0001f;

        /// <summary>
        /// 反射可能なら、反射方向と位置補正を取得する。
        /// </summary>
        /// <param name="settings">兵装設定。</param>
        /// <param name="hit">命中結果。</param>
        /// <param name="direction">反射前の進行方向。</param>
        /// <param name="reflectionCount">反射済みの回数。</param>
        /// <param name="reflectedDirection">反射後の進行方向。</param>
        /// <param name="positionOffset">壁から離す位置補正。</param>
        /// <returns>反射できる場合はtrue。</returns>
        public static bool TryCalculate(
            WeaponSettings settings,
            ProjectileHit hit,
            Vector3 direction,
            int reflectionCount,
            out Vector3 reflectedDirection,
            out Vector3 positionOffset)
        {
            reflectedDirection = Vector3.zero;
            positionOffset = Vector3.zero;
            if (settings == null ||
                hit == null ||
                hit.Collider == null ||
                settings.ProjectileType != ProjectileType.Ricochet ||
                hit.StartedOverlapping ||
                reflectionCount >= settings.MaxReflectionCount)
            {
                return false;
            }

            ObstacleView obstacle = hit.Collider.GetComponentInChildren<ObstacleView>();
            if (obstacle == null || obstacle.ObstacleType != ObstacleType.Indestructible)
            {
                return false;
            }

            if (direction.sqrMagnitude < DirectionEpsilon ||
                hit.Normal.sqrMagnitude < DirectionEpsilon)
            {
                return false;
            }

            Vector3 normal = hit.Normal.normalized;

            // 壁から離れる方向なら反射させない。
            if (Vector3.Dot(direction, normal) >= 0)
            {
                return false;
            }

            reflectedDirection = Vector3.Reflect(direction.normalized, normal).normalized;

            positionOffset = normal * SurfaceOffset;

            return true;
        }
    }
}
