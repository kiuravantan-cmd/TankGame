using System;
using System.Collections.Generic;
using TankGame.Combat;
using TankGame.Tanks;
using UnityEngine;

namespace TankGame.Stage
{
    /// <summary>
    /// ステージの対象とプレイヤーの参照を保持する。
    /// </summary>
    public sealed class CombatStageView : MonoBehaviour
    {
        [SerializeField, Header("自機・敵・破壊可能な障害物。")]
        private Damageable[] _targets = Array.Empty<Damageable>();

        [SerializeField, Header("プレイヤーが操作する戦車。")]
        private TankView _playerTank;

        /// <summary>
        /// 初期化と被弾受付の切り替えに使う対象。
        /// </summary>
        public IReadOnlyList<Damageable> Targets => _targets;

        /// <summary>
        /// プレイヤーの戦車。
        /// </summary>
        public TankView PlayerTank => _playerTank;

        /// <summary>
        /// ステージの原点を基準とする地面の高さ。
        /// </summary>
        public float GroundHeight => transform.position.y;

        /// <summary>
        /// ステージ全体の表示を切り替える。
        /// </summary>
        /// <param name="visible">表示する場合はtrue。</param>
        public void SetVisible(bool isVisible)
        {
            gameObject.SetActive(isVisible);
        }
    }
}
