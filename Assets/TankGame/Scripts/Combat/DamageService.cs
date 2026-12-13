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
    }
}
