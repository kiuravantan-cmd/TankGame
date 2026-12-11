namespace TankGame.Projectiles
{
    /// <summary>
    /// 選択できる弾の種類。
    /// </summary>
    public enum ProjectileType
    {
        /// <summary>
        /// 直線に飛ぶ通常弾。
        /// </summary>
        Normal,

        /// <summary>
        /// 壁で反射する跳弾。
        /// </summary>
        Ricochet,

        /// <summary>
        /// 着弾地点の周囲へ攻撃する範囲弾。
        /// </summary>
        Area
    }
}
