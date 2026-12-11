namespace TankGame.Game
{
    /// <summary>
    /// ゲーム開始時に選ぶ難易度。
    /// </summary>
    public enum GameDifficulty
    {
        /// <summary>
        /// 敵が移動・射撃せず、制限時間もない難易度。
        /// </summary>
        Easy,

        /// <summary>
        /// 敵が行動し、制限時間がある難易度。
        /// </summary>
        Normal
    }
}
