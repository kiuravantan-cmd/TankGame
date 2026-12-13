using System;
using System.Collections.Generic;
using TankGame.Combat;
using UnityEngine;

namespace TankGame.Stage
{
    /// <summary>
    /// ステージに配置した被弾対象の参照を保持する。
    /// </summary>
    public sealed class CombatStageView : MonoBehaviour
    {
        [SerializeField, Header("自機・敵・破壊可能な障害物。")]
        private Damageable[] _targets = Array.Empty<Damageable>();

        /// <summary>
        /// 初期化と被弾受付の切り替えに使う対象。
        /// </summary>
        public IReadOnlyList<Damageable> Targets => _targets;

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
