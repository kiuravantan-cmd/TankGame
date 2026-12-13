namespace TankGame.Stage
{
    /// <summary>
    /// 障害物が破壊できるかを表す。
    /// </summary>
    public enum ObstacleType
    {
        /// <summary>
        /// 攻撃で破壊できる。
        /// </summary>
        Destructible = 0,

        /// <summary>
        /// 攻撃で破壊できない。
        /// </summary>
        Indestructible = 1
    }
}
