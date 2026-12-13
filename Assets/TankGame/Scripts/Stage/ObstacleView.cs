using UnityEngine;

namespace TankGame.Stage
{
    /// <summary>
    /// 障害物の種類を保持する。
    /// </summary>
    public sealed class ObstacleView : MonoBehaviour
    {
        /// <summary>
        /// 破壊できるかを表す種類。
        /// </summary>
        [SerializeField]
        private ObstacleType _obstacleType;

        /// <summary>
        /// 障害物の種類。
        /// </summary>
        public ObstacleType ObstacleType => _obstacleType;
    }
}
