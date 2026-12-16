using TankGame.Combat;
using TankGame.Projectiles;
using TankGame.Projectiles.Prediction;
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
        /// 全ての敵の行動。
        /// </summary>
        private readonly EnemyTankController _enemies;

        /// <summary>
        /// 時間と勝敗の判定。
        /// </summary>
        private readonly CombatRules _rules;

        /// <summary>
        /// 自機の予測線。
        /// </summary>
        private readonly ProjectilePreviewController _projectilePreview;

        /// <summary>
        /// 更新する担当を受け取る。
        /// </summary>
        /// <param name="playerTank">移動と照準。</param>
        /// <param name="playerWeapon">発射操作。</param>
        /// <param name="projectiles">弾の更新。</param>
        /// <param name="enemies">敵の移動と発射。</param>
        /// <param name="rules">時間と勝敗の判定。</param>
        /// <param name="projectilePreview">予測線の更新。</param>
        [Inject]
        public TankUpdateLoop (
            PlayerTankController playerTank,
            PlayerWeaponController playerWeapon,
            ProjectileSystem projectiles,
            EnemyTankController enemies,
            CombatRules rules,
            ProjectilePreviewController projectilePreview)
        {
            _playerTank = playerTank;
            _playerWeapon = playerWeapon;
            _projectiles = projectiles;
            _enemies = enemies;
            _rules = rules;
            _projectilePreview = projectilePreview;
        }

        /// <summary>
        /// 自機・敵・弾を更新し、全てのダメージが確定してから勝敗を調べる。
        /// </summary>
        public void FixedTick()
        {
            float deltaTime = Time.fixedDeltaTime;

            _playerTank.UpdateMovement(deltaTime);
            _playerTank.UpdateAim(deltaTime);
            _playerWeapon.UpdateShooting(deltaTime);
            _enemies.Tick(deltaTime);
            _projectiles.Tick(deltaTime);
            _rules.Tick(deltaTime);
            _projectilePreview.Tick();
        }
    }
}
