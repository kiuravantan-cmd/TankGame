using UnityEngine;

namespace TankGame.Data
{
    /// <summary>
    /// 戦車の耐久値と移動・回転の設定を定義する。
    /// </summary>
    [CreateAssetMenu(fileName = "TankSettings", menuName = "TankGame/Settings/Tank")]
    public sealed class TankSettings : ScriptableObject
    {
        [SerializeField, Min(1), Header("ゲーム開始時の最大HP")]
        private int _maxHp = 3;

        [SerializeField, Min(0f), Header("1秒間に移動する距離")]
        private float _moveSpeed = 5f;

        [SerializeField, Min(0f), Header("車体が1秒間に回転できる角度")]
        private float _bodyTurnSpeed = 360f;

        [SerializeField, Min(0f), Header("砲塔が1秒間に回転できる角度")]
        private float _turretTurnSpeed = 540f;

        /// <summary>
        /// 最大HP。
        /// </summary>
        public int MaxHp => _maxHp;

        /// <summary>
        /// 移動速度。単位は距離毎秒。
        /// </summary>
        public float MoveSpeed => Mathf.Max(0f, _moveSpeed);

        /// <summary>
        /// 車体の回転速度。単位は度毎秒。
        /// </summary>
        public float BodyTurnSpeed => Mathf.Max(0f, _bodyTurnSpeed);

        /// <summary>
        /// 砲塔の回転速度。単位は度毎秒。
        /// </summary>
        public float TurretTurnSpeed => Mathf.Max(0f, _turretTurnSpeed);
    }
}
