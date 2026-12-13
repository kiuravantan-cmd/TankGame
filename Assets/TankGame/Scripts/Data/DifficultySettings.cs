using TankGame.Game;
using UnityEngine;

namespace TankGame.Data
{
    /// <summary>
    /// 難易度ごとの敵の行動と制限時間を定義する。
    /// </summary>
    [CreateAssetMenu(fileName = "DifficultySettings", menuName = "TankGame/Settings/Difficulty")]
    public sealed class DifficultySettings : ScriptableObject
    {
        [SerializeField, Header("この設定が対応する難易度")]
        private GameDifficulty _difficulty;

        [SerializeField, Header("ノーマルで敵の射撃を許可するか")]
        private bool _enemyCanShoot = true;

        [SerializeField, Min(1f), Header("制限時間（秒）")]
        private float _timeLimitSeconds = 120f;

        /// <summary>
        /// 対応する難易度。
        /// </summary>
        public GameDifficulty Difficulty => _difficulty;

        /// <summary>
        /// 敵が移動できるか。
        /// </summary>
        public bool EnemyCanMove => _difficulty == GameDifficulty.Normal;


        /// <summary>
        /// 敵が射撃できるか。
        /// </summary>
        public bool EnemyCanShoot => _difficulty == GameDifficulty.Normal && _enemyCanShoot;

        /// <summary>
        /// 制限時間があるか。
        /// </summary>
        public bool HasTimeLimit => _difficulty == GameDifficulty.Normal;

        /// <summary>
        /// 制限時間。時間制限なしの場合は0。
        /// </summary>
        public float TimeLimitSeconds => HasTimeLimit ? Mathf.Max(1f, _timeLimitSeconds) : 0f;
    }
}
