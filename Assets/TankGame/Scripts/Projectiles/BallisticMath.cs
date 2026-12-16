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

            // TODO[実装03-A] 指定した飛行時間でtargetへ届く初速度を求める。
            // 重力は下向き。velocityへ結果を入れ、上向きに発射できるときだけtrueを返す。
            // 実装03-Bと一緒に仕上げる。開始用：範囲弾を生成しない。
            return false;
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
            // TODO[実装03-B] 開始位置・初速度・重力・経過時間から弾の位置を求める。
            // 実装03-Aと一緒に仕上げる。実弾と予測線の両方から呼ばれる。
            // 開始用：開始位置を返す。03-Aがfalseなので範囲弾はまだ生成されない。
            return start;
        }
    }
}
