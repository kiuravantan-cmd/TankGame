using System.Collections.Generic;
using TankGame.Combat;
using TankGame.Data;
using UnityEngine;

namespace TankGame.Projectiles.Prediction
{
    /// <summary>
    /// 範囲弾の放物線と着弾位置を予測する。
    /// </summary>
    public static class AreaProjectilePrediction
    {
        /// <summary>
        /// 実弾と同じ条件で、着弾までの経路を計算する。
        /// </summary>
        /// <param name="owner">発射元の自機。</param>
        /// <param name="barrelStart">砲塔側の判定開始位置。</param>
        /// <param name="muzzlePosition">弾の生成位置。</param>
        /// <param name="requestedTarget">マウスで指定した地面の位置。</param>
        /// <param name="groundHeight">地面の高さ。</param>
        /// <param name="settings">範囲弾の設定。</param>
        /// <param name="simulationStep">衝突を調べる時間間隔。</param>
        /// <param name="positions">経路を書き込む一覧。</param>
        /// <param name="impactPosition">予測された着弾位置。</param>
        /// <returns>予測できた場合はtrue。</returns>
        public static bool TryCalculate(
            Damageable owner,
            Vector3 barrelStart,
            Vector3 muzzlePosition,
            Vector3 requestedTarget,
            float groundHeight,
            WeaponSettings settings,
            float simulationStep,
            List<Vector3> positions,
            out Vector3 impactPosition)
        {
            impactPosition = Vector3.zero;

            if (positions == null)
            {
                return false;
            }

            positions.Clear();

            if (owner == null ||
                !owner.IsAlive ||
                settings == null ||
                settings.ProjectileType != ProjectileType.Area ||
                settings.ProjectilePrefab == null ||
                settings.ExplosionPrefab == null ||
                settings.HitMask.value == 0 ||
                settings.LifetimeSeconds < settings.FlightTime ||
                simulationStep <= 0f)
            {
                return false;
            }

            if (settings.ExplosionPrefab.GetComponent<LineRenderer>() == null)
            {
                return false;
            }

            // 実弾と同じく、砲塔から銃口までが遮られていれば発射できない。
            if (ProjectileCollision.TryFindHit(
                owner,
                barrelStart,
                muzzlePosition - barrelStart,
                settings,
                out _))
            {
                return false;
            }

            Vector3 target = BallisticMath.ClampTarget(
                owner.transform.position,
                requestedTarget,
                settings.MaxRange,
                groundHeight);


            // 地面へ到達したときの弾の中心位置。
            target.y += settings.CollisionRadius;

            if (!BallisticMath.TryCalculateInitialVelocity(
                muzzlePosition,
                target,
                settings.FlightTime,
                settings.Gravity,
                out Vector3 initialVelocity))
            {
                return false;
            }

            float elapsedTime = 0f;
            Vector3 origin = muzzlePosition;

            positions.Add(origin);

            while (elapsedTime < settings.FlightTime)
            {
                float nextTime = Mathf.Min(elapsedTime + simulationStep, settings.FlightTime);

                // 時間が進められない場合は予測を中止する。
                if (nextTime <= elapsedTime)
                {
                    return false;
                }

                Vector3 nextPosition = BallisticMath.CalculatePosition(
                    muzzlePosition,
                    initialVelocity,
                    settings.Gravity,
                    nextTime);

                Vector3 displacement = nextPosition - origin;

                if (ProjectileCollision.TryFindHit(
                    owner,
                    origin,
                    displacement,
                    settings,
                    out ProjectileHit hit))
                {
                    impactPosition = origin;

                    if (displacement.sqrMagnitude > 0f)
                    {
                        float distance = Mathf.Clamp(hit.Distance, 0f, displacement.magnitude);
                        impactPosition += displacement.normalized * distance;
                    }

                    positions.Add(impactPosition);
                    return true;
                }

                positions.Add(nextPosition);

                origin = nextPosition;
                elapsedTime = nextTime;
            }

            impactPosition = origin;
            return true;
        }
    }
}
