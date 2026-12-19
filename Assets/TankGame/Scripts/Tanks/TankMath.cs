using UnityEngine;

namespace TankGame.Tanks
{
    /// <summary>
    /// 戦車の移動方向・照準位置・回転を計算する。
    /// </summary>
    public static class TankMath
    {
        /// <summary>
        /// 方向を計算できる長さか判断する基準。
        /// </summary>
        private const float DirectionEpsilon = 0.0001f;

        /// <summary>
        /// カメラの右方向を基準に、地面上の移動方向を求める。
        /// </summary>
        /// <param name="input">左右・上下の移動入力。</param>
        /// <param name="cameraRight">カメラの右方向。</param>
        /// <returns>長さが1以下の水平移動方向。</returns>
        public static Vector3 CalculateMoveDirection(Vector2 input, Vector3 cameraRight)
        {
            // TODO[実装01-A] カメラの右方向を地面へ投影し、前方向も求める。
            // 入力と2方向を組み合わせ、斜め移動でも長さが1を超えないようにする。
            // 開始用：ワールドのX・Z方向へ移動する。現在のカメラ配置では操作できる。
            Vector3 right = Vector3.ProjectOnPlane(cameraRight, Vector3.up);
            if (right.sqrMagnitude < DirectionEpsilon) {
                right = Vector3.right;
            }

            right.Normalize();

            Vector3 forward = Vector3.Cross(right, Vector3.up);
            Vector3 direction = right * input.x + forward * input.y;

            return Vector3.ClampMagnitude(direction, 1);
        }


        /// <summary>
        /// マウスの画面座標を、水平な地面上の座標へ変換する。
        /// </summary>
        /// <param name="camera">ゲームを映すカメラ。</param>
        /// <param name="screenPosition">マウスの画面座標。</param>
        /// <param name="groundHeight">地面の高さ。</param>
        /// <param name="aimPoint">取得できた地面上の照準位置。</param>
        /// <returns>照準位置を取得できた場合はtrue。</returns>
        public static bool TryGetAimPoint(Camera camera, Vector2 screenPosition, float groundHeight, out Vector3 aimPoint)
        {
            // TODO[12/19 2.2] Rayと水平面の交点を求める。
            // 開始時の地面Colliderによる照準はPlayerTankControllerが担当する。
            aimPoint = Vector3.zero;
            if (camera == null || !camera.pixelRect.Contains(screenPosition)) {
                return false;
            }

            Ray ray = camera.ScreenPointToRay(screenPosition);

            var groundPlane = new Plane(Vector3.up, new Vector3(0f, groundHeight, 0f));
            if (!groundPlane.Raycast(ray, out float distance)) {
                return false;
            }

            aimPoint = ray.GetPoint(distance);

            return true;
        }

        /// <summary>
        /// 水平方向へ、指定した角度以内で回転する。
        /// </summary>
        /// <param name="current">現在の回転。</param>
        /// <param name="direction">向きたい方向。</param>
        /// <param name="maxDegreesDelta">今回回転できる最大角度。</param>
        /// <returns>計算後の回転。</returns>
        public static Quaternion RotateTowardsDirection(Quaternion current, Vector3 direction, float maxDegreesDelta)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude < DirectionEpsilon)
            {
                return current;
            }

            Quaternion target = Quaternion.LookRotation(direction.normalized, Vector3.up);

            // TODO[実装01-B] 今の回転から目標へ、maxDegreesDelta以内で回転する。
            // 開始用：すぐ目標へ向ける。照準と通常弾はこの状態でも使える。
            return Quaternion.RotateTowards(current, target, Mathf.Max(0f, maxDegreesDelta));
        }
    }
}
