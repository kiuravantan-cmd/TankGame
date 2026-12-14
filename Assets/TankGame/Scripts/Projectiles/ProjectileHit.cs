using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 弾の命中対象・移動距離・法線を保持する。
    /// </summary>
    public sealed class ProjectileHit
    {
        /// <summary>
        /// 命中したCollider。
        /// </summary>
        public Collider Collider { get; }

        /// <summary>
        /// 弾の中心が命中までに進む距離。
        /// </summary>
        public float Distance { get; }

        /// <summary>
        /// 命中面の法線。
        /// </summary>
        public Vector3 Normal { get; }

        /// <summary>
        /// 判定開始時点ですでに重なっていたか。
        /// </summary>
        public bool StartedOverlapping { get; }

        /// <summary>
        /// 命中結果を受け取る。
        /// </summary>
        /// <param name="collider">命中したCollider。</param>
        /// <param name="distance">命中までの移動距離。</param>
        /// <param name="normal">命中面の法線。</param>
        /// <param name="startedOverlapping">開始時点で重なっていたか。</param>
        public ProjectileHit(Collider collider, float distance, Vector3 normal, bool startedOverlapping)
        {
            Collider = collider;
            Distance = distance;
            Normal = normal;
            StartedOverlapping = startedOverlapping;
        }
    }
}