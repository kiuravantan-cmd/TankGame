using System;
using TankGame.Projectiles;
using UnityEngine;

namespace TankGame.Data
{
    /// <summary>
    /// 弾の威力・発射間隔・飛行条件を定義する。
    /// </summary>
    [CreateAssetMenu(fileName = "WeaponSettings", menuName = "TankGame/Settings/Weapon")]
    public sealed class WeaponSettings : ScriptableObject
    {
        [SerializeField, Header("この設定が対応する弾の種類。")]
        private ProjectileType _projectileType;

        [SerializeField, Min(1), Header("命中した対象へ与えるダメージ。")]
        private int _damage = 1;

        [SerializeField, Min(0.01f), Header("次の発射までに必要な時間。単位は秒。")]
        private float _fireInterval = 0.4f;

        [SerializeField, Min(0.01f), Header("通常弾・跳弾の移動速度。")]
        private float _speed = 12f;

        [SerializeField, Min(0.01f), Header("弾を残せる最大時間。単位は秒。")]
        private float _lifetimeSeconds = 5f;

        [SerializeField, Min(0), Header("跳弾が壁で反射できる最大回数。")]
        private int _maxReflectionCount = 1;

        [SerializeField, Min(0.01f), Header("範囲弾の着弾地点までの最大水平距離。")]
        private float _maxRange = 15f;

        [SerializeField, Min(0.01f), Header("範囲弾が着弾するまでの時間。単位は秒。")]
        private float _flightTime = 1.2f;

        [SerializeField, Min(0.01f), Header("範囲弾に適用する下向きの重力加速度の大きさ。")]
        private float _gravity = 9.81f;

        [SerializeField, Min(0.01f), Header("範囲弾の着弾時に攻撃する半径。")]
        private float _explosionRadius = 2.5f;

        [SerializeField, Header("生成する弾の見た目のPrefab。")]
        private GameObject _projectilePrefab;

        [SerializeField, Min(0.01f), Header("弾の当たり判定の半径。")]
        private float _collisionRadius = 0.1f;

        [SerializeField, Header("弾が命中する対象のレイヤー。")]
        private LayerMask _hitMask;

        [SerializeField, Header("広がる円を表示するPrefab。")]
        private GameObject _explosionPrefab;

        [SerializeField, Min(0.01f), Header("円が広がる時間。単位は秒。")]
        private float _explosionDuration = 0.3f;

        [SerializeField, Header("爆風を遮る障害物のレイヤー。")]
        private LayerMask _explosionBlockingMask;

        /// <summary>
        /// 弾の種類。
        /// </summary>
        public ProjectileType ProjectileType => _projectileType;

        /// <summary>
        /// 1回の命中によるダメージ。
        /// </summary>
        public int Damage => Mathf.Max(1, _damage);

        /// <summary>
        /// 発射間隔。単位は秒。
        /// </summary>
        public float FireInterval =>
            Mathf.Max(0.01f, _fireInterval);

        /// <summary>
        /// 通常弾・跳弾の移動速度。
        /// </summary>
        public float Speed => Mathf.Max(0.01f, _speed);

        /// <summary>
        /// 弾の最大生存時間。単位は秒。
        /// </summary>
        public float LifetimeSeconds =>
            Mathf.Max(0.01f, _lifetimeSeconds);

        /// <summary>
        /// 跳弾の最大反射回数。他の弾では0。
        /// </summary>
        public int MaxReflectionCount =>
            _projectileType == ProjectileType.Ricochet
                ? Mathf.Max(0, _maxReflectionCount)
                : 0;

        /// <summary>
        /// 範囲弾の最大水平射程。
        /// </summary>
        public float MaxRange => Mathf.Max(0.01f, _maxRange);

        /// <summary>
        /// 範囲弾の飛行時間。単位は秒。
        /// </summary>
        public float FlightTime => Mathf.Max(0.01f, _flightTime);

        /// <summary>
        /// 範囲弾の重力加速度の大きさ。
        /// </summary>
        public float Gravity => Mathf.Max(0.01f, _gravity);

        /// <summary>
        /// 範囲弾の攻撃半径。
        /// </summary>
        public float ExplosionRadius =>
            Mathf.Max(0.01f, _explosionRadius);

        /// <summary>
        /// 弾の見た目のPrefab。
        /// </summary>
        public GameObject ProjectilePrefab => _projectilePrefab;

        /// <summary>
        /// 弾の当たり判定の半径。
        /// </summary>
        public float CollisionRadius => Mathf.Max(0.01f, _collisionRadius);

        /// <summary>
        /// 命中判定に使用するレイヤー。
        /// </summary>
        public LayerMask HitMask => _hitMask;

        /// <summary>
        /// 爆発の円を表示するPrefab。
        /// </summary>
        public GameObject ExplosionPrefab => _explosionPrefab;

        /// <summary>
        /// 円が広がる時間。
        /// </summary>
        public float ExplosionDuration =>
            Mathf.Max(0.01f, _explosionDuration);

        /// <summary>
        /// 爆風を遮るレイヤー。
        /// </summary>
        public LayerMask ExplosionBlockingMask => _explosionBlockingMask;
    }
}
