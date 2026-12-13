using TankGame.Game;
using TankGame.Projectiles;
using UnityEngine;

namespace TankGame.Data
{
    /// <summary>
    /// ゲームで使用する各設定の参照をまとめる。
    /// </summary>
    [CreateAssetMenu(fileName = "GameSettings", menuName = "TankGame/Settings/Game")]
    public sealed class GameSettings : ScriptableObject
    {
        [SerializeField, Header("イージーの設定。")]
        private DifficultySettings _easy;

        [SerializeField, Header("ノーマルの設定。")]
        private DifficultySettings _normal;

        [SerializeField, Header("自機の設定。")]
        private TankSettings _playerTank;

        [SerializeField, Header("敵の設定。")]
        private TankSettings _enemyTank;

        [SerializeField, Header("通常弾の設定。")]
        private WeaponSettings _normalWeapon;

        [SerializeField, Header("跳弾の設定。")]
        private WeaponSettings _ricochetWeapon;

        [SerializeField, Header("範囲弾の設定。")]
        private WeaponSettings _areaWeapon;

        [SerializeField, Min(1), Header("破壊可能な障害物の最大HP。")]
        private int _destructibleObstacleMaxHp = 1;

        /// <summary>
        /// 自機の設定。
        /// </summary>
        public TankSettings PlayerTank => _playerTank;

        /// <summary>
        /// 敵の設定。
        /// </summary>
        public TankSettings EnemyTank => _enemyTank;

        /// <summary>
        /// 破壊可能な障害物の最大HP。
        /// </summary>
        public int DestructibleObstacleMaxHp =>
            Mathf.Max(1, _destructibleObstacleMaxHp);

        /// <summary>
        /// 指定した難易度の設定を取得する。
        /// </summary>
        /// <param name="difficulty">取得する難易度。</param>
        /// <param name="settings">取得できた設定。</param>
        /// <returns>対応する設定がある場合はtrue。</returns>
        public bool TryGetDifficulty(GameDifficulty difficulty, out DifficultySettings settings)
        {
            switch (difficulty)
            {
                case GameDifficulty.Easy:
                    settings = _easy;
                    break;

                case GameDifficulty.Normal:
                    settings = _normal;
                    break;

                default:
                    settings = null;
                    return false;
            }

            if (settings == null || settings.Difficulty != difficulty)
            {
                settings = null;
                return false;
            }

            return true;
        }

        /// <summary>
        /// 指定した弾の設定を取得する。
        /// </summary>
        /// <param name="projectileType">取得する弾の種類。</param>
        /// <param name="settings">取得できた設定。</param>
        /// <returns>対応する設定がある場合はtrue。</returns>
        public bool TryGetWeapon(ProjectileType projectileType, out WeaponSettings settings)
        {
            switch (projectileType)
            {
                case ProjectileType.Normal:
                    settings = _normalWeapon;
                    break;

                case ProjectileType.Ricochet:
                    settings = _ricochetWeapon;
                    break;

                case ProjectileType.Area:
                    settings = _areaWeapon;
                    break;

                default:
                    settings = null;
                    return false;
            }

            if (settings == null || settings.ProjectileType != projectileType)
            {
                settings = null;
                return false;
            }

            return true;
        }
    }
}
