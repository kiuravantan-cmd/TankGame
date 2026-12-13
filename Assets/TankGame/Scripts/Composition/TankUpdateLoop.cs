using TankGame.Tanks;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.Composition
{
    /// <summary>
    /// 戦車に関する物理更新の順番を管理する。
    /// </summary>
    public sealed class TankUpdateLoop : IFixedTickable
    {
        /// <summary>
        /// プレイヤーの戦車操作。
        /// </summary>
        private readonly PlayerTankController _playerTank;

        /// <summary>
        /// 更新する担当を受け取る。
        /// </summary>
        /// <param name="playerTank">プレイヤーの戦車操作。</param>
        [Inject]
        public TankUpdateLoop(PlayerTankController playerTank)
        {
            _playerTank = playerTank;
        }

        /// <summary>
        /// 移動・車体回転、照準・砲塔回転の順に更新する。
        /// </summary>
        public void FixedTick()
        {
            float deltaTime = Time.fixedDeltaTime;

            _playerTank.UpdateMovement(deltaTime);
            _playerTank.UpdateAim(deltaTime);
        }
    }
}
