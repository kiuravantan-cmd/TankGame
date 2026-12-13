namespace TankGame.Combat
{
    /// <summary>
    /// ダメージを受ける対象の種類。
    /// </summary>
    public enum DamageTargetType
    {
        /// <summary>
        /// プレイヤーの戦車。
        /// </summary>
        Player,

        /// <summary>
        /// 敵の戦車。
        /// </summary>
        Enemy,

        /// <summary>
        /// 破壊可能な障害物。
        /// </summary>
        DestructibleObstacle,
    }
}
