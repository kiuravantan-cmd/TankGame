using System.Collections.Generic;
using UnityEngine;

namespace TankGame.Combat
{
    /// <summary>
    /// 命中対象へダメージを適用する。
    /// </summary>
    public sealed class DamageService
    {
        /// <summary>
        /// 自分以外の対象へダメージを与える。
        /// </summary>
        /// <param name="attacker">弾を発射した対象。</param>
        /// <param name="target">命中した対象。</param>
        /// <param name="damage">与えるダメージ。</param>
        /// <returns>ダメージを与えられた場合はtrue。</returns>
        public bool TryApplyDamage(Damageable attacker, Damageable target, int damage)
        {
            if (attacker == null || target == null)
            {
                return false;
            }

            if (attacker == target || damage <= 0)
            {
                return false;
            }

            return target.TakeDamage(damage);
        }


        /// <summary>
        /// 範囲内の各対象へ1回ずつダメージを与える。
        /// </summary>
        /// <param name="attacker">範囲弾を発射した対象。</param>
        /// <param name="hits">範囲判定で取得したColliderの一覧。</param>
        /// <param name="damage">対象1体へ与えるダメージ。</param>
        /// <returns>ダメージを与えた対象の数。</returns>
        public int ApplyAreaDamage(Damageable attacker, IReadOnlyList<Collider> hits, int damage)
        {
            if (attacker == null || hits == null || damage <= 0)
            {
                return 0;
            }

            var processedTargets = new HashSet<Damageable>();
            int damagedCount = 0;

            for (int i = 0; i < hits.Count; i++)
            {
                var hit = hits[i];
                if (hit == null)
                {
                    continue;
                }

                var target = hit.GetComponentInParent<Damageable>();
                if (target == null || !processedTargets.Add(target))
                {
                    continue;
                }

                if (TryApplyDamage(attacker, target, damage))
                {
                    damagedCount++;
                }
            }

            return damagedCount;
        }

        /// <summary>
        /// 円内にあり、爆風が届く対象へ1回ずつダメージを与える。
        /// </summary>
        /// <param name="attacker">範囲弾を発射した対象。</param>
        /// <param name="center">爆発した位置。</param>
        /// <param name="radius">水平な攻撃半径。</param>
        /// <param name="targets">ステージに登録した対象。</param>
        /// <param name="damage">対象1体へ与えるダメージ。</param>
        /// <param name="blockingMask">爆風を遮るレイヤー。</param>
        /// <returns>ダメージを与えた対象の数。</returns>
        public int ApplyAreaDamage(Damageable attacker, Vector3 center, float radius, IReadOnlyList<Damageable> targets, int damage, LayerMask blockingMask)
        {
            if (attacker == null || targets == null || radius <= 0f || damage <= 0)
            {
                return 0;
            }

            if (Physics.CheckSphere(center, 0.001f, blockingMask, QueryTriggerInteraction.Ignore))
            {
                return 0;
            }

            var processedTargets = new HashSet<Damageable>();
            int damagedCount = 0;

            for (int i = 0; i < targets.Count; i++)
            {
                Damageable target = targets[i];

                if (target == null || target == attacker || !processedTargets.Add(target) || !target.CanReceiveDamage)
                {
                    continue;
                }

                // TODO[実装05-A] 中心から対象までの水平距離の二乗で、円内か判断する。
                // Yは比べず、円周上も含める。開始用：範囲ダメージを与えない。
                bool isInsideRadius = false;
                if (!isInsideRadius)
                {
                    continue;
                }

                Vector3 targetPoint = target.transform.position;
                Collider targetCollider = target.GetComponent<Collider>();
                if (targetCollider != null)
                {
                    targetPoint = targetCollider.bounds.center;
                }

                // TODO[実装05-B] centerからtargetPointまでに、blockingMaskの壁があるか調べる。
                // 開始用：遮断しない。05-Aだけでは壁越しに当たるため、05-Bも同じ段階で仕上げる。
                bool isBlocked = false;
                if (isBlocked)
                {
                    continue;
                }

                if (TryApplyDamage(attacker, target, damage))
                {
                    damagedCount++;
                }
            }

            return damagedCount;
        }
    }
}
