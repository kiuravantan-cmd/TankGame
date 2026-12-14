using UnityEngine;

namespace TankGame.Tanks
{
    /// <summary>
    /// 敵の初期位置からの巡回地点を保持する。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EnemyPatrolRoute : MonoBehaviour
    {
        /// <summary>
        /// 初期位置を基準とするワールド方向の移動先。
        /// </summary>
        [SerializeField] private Vector3[] _waypointOffsets =
        {
            new Vector3(-1.25f, 0f, 0f),
            new Vector3(1.25f, 0f, 0f),
        };

        /// <summary>
        /// 地点へ到着したとみなす距離。
        /// </summary>
        [SerializeField, Min(0.01f)] private float _arrivalDistance = 0.15f;

        /// <summary>
        /// 巡回地点の数。
        /// </summary>
        public int WaypointCount => _waypointOffsets?.Length ?? 0;

        /// <summary>
        /// 地点への到着距離。
        /// </summary>
        public float ArrivalDistance => Mathf.Max(0.01f, _arrivalDistance);

        /// <summary>
        /// 戦車の現在位置に影響されない移動先を取得する。
        /// </summary>
        /// <param name="initialPosition">ゲーム開始前の初期位置。</param>
        /// <param name="index">移動先の番号。</param>
        /// <returns>地面に沿った巡回地点。</returns>
        public Vector3 GetWaypoint(Vector3 initialPosition, int index)
        {
            if (index < 0 || index >= WaypointCount)
            {
                return initialPosition;
            }

            Vector3 offset = _waypointOffsets[index];
            offset.y = 0f;
            return initialPosition + offset;
        }
    }
}
