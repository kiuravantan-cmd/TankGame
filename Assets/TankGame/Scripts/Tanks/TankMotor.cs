using TankGame.Data;
using UnityEngine;

namespace TankGame.Tanks
{
    /// <summary>
    /// 戦車の移動・回転と初期姿勢の復元を行う。
    /// </summary>
    public sealed class TankMotor
    {
        /// <summary>
        /// 操作する戦車の部品。
        /// </summary>
        private readonly TankView _view;

        /// <summary>
        /// 移動速度と回転速度。
        /// </summary>
        private readonly TankSettings _settings;

        /// <summary>
        /// シーンに配置した初期位置。
        /// </summary>
        private readonly Vector3 _initialPosition;

        /// <summary>
        /// 戦車全体の初期回転。
        /// </summary>
        private readonly Quaternion _initialRotation;

        /// <summary>
        /// 車体の初期ローカル回転。
        /// </summary>
        private readonly Quaternion _initialBodyRotation;

        /// <summary>
        /// 砲塔の初期ローカル回転。
        /// </summary>
        private readonly Quaternion _initialTurretRotation;

        /// <summary>
        /// 操作対象と設定を受け取り、初期姿勢を記録する。
        /// </summary>
        /// <param name="view">戦車の部品。</param>
        /// <param name="settings">移動と回転の設定。</param>
        public TankMotor(TankView view, TankSettings settings)
        {
            _view = view;
            _settings = settings;

            _initialPosition = view.transform.position;
            _initialRotation = view.transform.rotation;
            _initialBodyRotation = view.BodyPivot.localRotation;
            _initialTurretRotation = view.TurretPivot.localRotation;
        }

        /// <summary>
        /// 水平方向の移動速度を設定する。
        /// </summary>
        /// <param name="direction">長さが1以下の移動方向。</param>
        public void Move(Vector3 direction)
        {
            // TODO[12/19 1.4] 地面に沿わせ、入力の長さを1以下にする。
            // 開始時は呼び出し元が用意した平面上の方向を使う。
            direction.y = 0f;
            direction = Vector3.ClampMagnitude(direction, 1);

            _view.Rigidbody.linearVelocity = direction * _settings.MoveSpeed;
        }

        /// <summary>
        /// 車体を移動方向へ回転させる。
        /// </summary>
        /// <param name="direction">移動方向。</param>
        /// <param name="deltaTime">今回の更新時間。</param>
        public void RotateBody(Vector3 direction, float deltaTime)
        {
            _view.BodyPivot.rotation = 
                TankMath.RotateTowardsDirection(
                _view.BodyPivot.rotation,
                direction,
                _settings.BodyTurnSpeed * deltaTime);
        }

        /// <summary>
        /// 砲塔を地面上の照準位置へ回転させる。
        /// </summary>
        /// <param name="aimPoint">地面上の照準位置。</param>
        /// <param name="deltaTime">今回の更新時間。</param>
        public void AimAt(Vector3 aimPoint, float deltaTime)
        {
            // TODO[12/19 2.4] 砲塔の設定から今回の回転角度を求める。
            // 開始用の回転計算は角度の上限を使わない。
            Vector3 direction = aimPoint - _view.TurretPivot.position;

            _view.TurretPivot.rotation =
                TankMath.RotateTowardsDirection(
                    _view.TurretPivot.rotation,
                    direction,
                    _settings.TurretTurnSpeed * deltaTime);
        }

        /// <summary>
        /// 移動と物理回転の速度を停止する。
        /// </summary>
        public void Stop()
        {
            if (_view?.Rigidbody == null)
            {
                return;
            }

            _view.Rigidbody.linearVelocity = Vector3.zero;
            _view.Rigidbody.angularVelocity = Vector3.zero;
        }

        /// <summary>
        /// 初期位置と向きを復元し、速度を停止する。
        /// </summary>
        public void ResetPose()
        {
            Stop();

            _view.Rigidbody.position = _initialPosition;
            _view.Rigidbody.rotation = _initialRotation;

            _view.BodyPivot.localRotation = _initialBodyRotation;
            _view.TurretPivot.localRotation = _initialTurretRotation;
        }
    }
}
