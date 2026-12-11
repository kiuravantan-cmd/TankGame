namespace TankGame.Game
{
    /// <summary>
    /// 現在表示しているゲーム画面。
    /// </summary>
    public enum GameScreenState
    {
        /// <summary>
        /// 難易度を選ぶタイトル。
        /// </summary>
        Title,

        /// <summary>
        /// ゲームを進める画面。
        /// </summary>
        Playing,

        /// <summary>
        /// ゲームを一時停止した画面。
        /// </summary>
        Paused,

        /// <summary>
        /// 決着を表示する画面。
        /// </summary>
        Result
    }
}
