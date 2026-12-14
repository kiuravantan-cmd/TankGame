using System;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 管理された順番で更新・終了できる弾。
    /// </summary>
    public interface IProjectile : IDisposable
    {
        /// <summary>
        /// 弾と着弾演出を更新する。
        /// </summary>
        /// <param name="deltaTime">今回の更新時間。</param>
        /// <returns>更新を続ける場合はtrue。</returns>
        bool Tick (float deltaTime);
    }
}
