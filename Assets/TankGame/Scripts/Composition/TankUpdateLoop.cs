using TankGame.Projectiles;
using TankGame.Tanks;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.Composition
{
    /// <summary>
    /// 戦車・発射・弾の更新順を管理する。
    /// </summary>
    public sealed class TankUpdateLoop : IFixedTickable
    {
        /// <summary>
        /// プレイヤーの戦車操作。
        /// </summary>
        private readonly PlayerTankController _playerTank;

        /// <summary>
        /// 自機の発射操作。
        /// </summary>
        private readonly PlayerWeaponController _playerWeapon;

        /// <summary>
        /// 生成した弾の更新。
        /// </summary>
        private readonly ProjectileSystem _projectiles;

        /// <summary>
        /// 更新する担当を受け取る。
        /// </summary>
        /// <param name="playerTank">移動と照準。</param>
        /// <param name="playerWeapon">発射操作。</param>
        /// <param name="projectiles">弾の更新。</param>
        [Inject]
        public TankUpdateLoop (
            PlayerTankController playerTank,
            PlayerWeaponController playerWeapon,
            ProjectileSystem projectiles)
        {
            _playerTank = playerTank;
            _playerWeapon = playerWeapon;
            _projectiles = projectiles;
        }

        /// <summary>
        /// 移動・車体回転、照準・砲塔回転の順に更新する。
        /// </summary>
        public void FixedTick()
        {
            float deltaTime = Time.fixedDeltaTime;

            _playerTank.UpdateMovement(deltaTime);
            _playerTank.UpdateAim(deltaTime);
            _playerWeapon.UpdateShooting(deltaTime);
            _projectiles.Tick(deltaTime);
        }
    }
}
