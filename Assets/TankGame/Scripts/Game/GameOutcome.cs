namespace TankGame.Game
{
    /// <summary>
    /// 勝利またはゲームオーバーになった理由。
    /// </summary>
    public enum GameOutcome
    {
        /// <summary>
        /// 敵を破壊して勝利した。
        /// </summary>
        Victory,

        /// <summary>
        /// 自機が破壊された。
        /// </summary>
        PlayerDestroyed,

        /// <summary>
        /// 制限時間が切れた。
        /// </summary>
        TimeExpired
    }
}
