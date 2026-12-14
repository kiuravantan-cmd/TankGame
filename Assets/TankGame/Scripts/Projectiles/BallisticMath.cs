using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 範囲弾の射程制限と放物運動を計算する。
    /// </summary>
    public static class BallisticMath
    {
        /// <summary>
        /// 指定位置を、発射元からの水平射程内へ制限する。
        /// </summary>
        /// <param name="origin">射程の基準位置。</param>
        /// <param name="requested">指定された着弾位置。</param>
        /// <param name="maxRange">最大水平射程。</param>
        /// <param name="groundHeight">地面の高さ。</param>
        /// <returns>射程制限後の地面上の位置。</returns>
        public static Vector3 ClampTarget(Vector3 origin, Vector3 requested, float maxRange, float groundHeight)
        {
            Vector3 offset = requested - origin;
            offset.y = 0f;

            offset = Vector3.ClampMagnitude(offset, Mathf.Max(0f, maxRange));

            Vector3 target = origin + offset;
            target.y = groundHeight;

            return target;
        }

        /// <summary>
        /// 指定時間で着弾する、上向きの初速度を計算する。
        /// </summary>
        /// <param name="start">弾の開始位置。</param>
        /// <param name="target">弾の中心が到達する位置。</param>
        /// <param name="flightTime">飛行時間。</param>
        /// <param name="gravity">下向きの重力加速度の大きさ。</param>
        /// <param name="velocity">計算した初速度。</param>
        /// <returns>上向きに発射できる場合はtrue。</returns>
        public static bool TryCalculateInitialVelocity(Vector3 start, Vector3 target, float flightTime, float gravity, out Vector3 velocity)
        {
            velocity = Vector3.zero;

            if (flightTime <= 0f || gravity <= 0f)
            {
                return false;
            }

            Vector3 acceleration = Vector3.down * gravity;

            // 初速度 = (着弾位置 − 開始位置 − 1 / 2 × 重力加速度 × T²) ÷ T
            velocity = (target - start - acceleration * (0.5f * flightTime * flightTime)) / flightTime;

            return velocity.y > 0f;
        }

        /// <summary>
        /// 発射からの経過時間に対応する位置を求める。
        /// </summary>
        /// <param name="start">開始位置。</param>
        /// <param name="initialVelocity">初速度。</param>
        /// <param name="gravity">重力加速度の大きさ。</param>
        /// <param name="time">発射からの経過時間。</param>
        /// <returns>放物線上の位置。</returns>
        public static Vector3 CalculatePosition(Vector3 start, Vector3 initialVelocity, float gravity, float time)
        {
            // 位置 = 開始位置 + 初速度 × 時間 + 1 / 2 × 重力加速度 × 時間²
            return start + initialVelocity * time + Vector3.down * (0.5f * gravity * time * time);
        }
    }
}
