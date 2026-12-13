using UnityEngine;

namespace TankGame.Tanks
{
    /// <summary>
    /// 戦車の移動・照準・発射に使う部品を保持する。
    /// </summary>
    public sealed class TankView : MonoBehaviour
    {
        /// <summary>
        /// 戦車全体の物理移動を担当する。
        /// </summary>
        [SerializeField]
        private Rigidbody _rigidbody;

        /// <summary>
        /// 車体の向きを変更する基準。
        /// </summary>
        [SerializeField]
        private Transform _bodyPivot;

        /// <summary>
        /// 砲塔の向きを変更する基準。
        /// </summary>
        [SerializeField]
        private Transform _turretPivot;

        /// <summary>
        /// 弾を生成する位置と発射方向。
        /// </summary>
        [SerializeField]
        private Transform _muzzle;

        /// <summary>
        /// 戦車全体のRigidbody。
        /// </summary>
        public Rigidbody Rigidbody => _rigidbody;

        /// <summary>
        /// 車体の回転基準。
        /// </summary>
        public Transform BodyPivot => _bodyPivot;

        /// <summary>
        /// 砲塔の回転基準。
        /// </summary>
        public Transform TurretPivot => _turretPivot;

        /// <summary>
        /// 発射位置。前方向を弾の進行方向に使う。
        /// </summary>
        public Transform Muzzle => _muzzle;
    }
}
