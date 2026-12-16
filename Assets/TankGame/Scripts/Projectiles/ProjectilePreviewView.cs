using System.Collections.Generic;
using UnityEngine;

namespace TankGame.Projectiles.Prediction
{
    /// <summary>
    /// 弾の予測経路と着弾範囲を表示する。
    /// </summary>
    public sealed class ProjectilePreviewView : MonoBehaviour
    {
        /// <summary>
        /// 範囲円を構成する頂点数。
        /// </summary>
        private const int CircleSegmentCount = 48;

        /// <summary>
        /// 地面との重なりを避ける高さ。
        /// </summary>
        private const float GroundOffset = 0.02f;

        /// <summary>
        /// 予測線を描画する部品。
        /// </summary>
        [SerializeField] private LineRenderer _line;

        /// <summary>
        /// 通常弾の予測線に使用するマテリアル。
        /// </summary>
        [SerializeField] private Material _normalMaterial;

        /// <summary>
        /// 跳弾の予測線に使用するマテリアル。
        /// </summary>
        [SerializeField] private Material _ricochetMaterial;

        /// <summary>
        /// 範囲弾の放物線。
        /// </summary>
        [SerializeField] private Material _areaMaterial;

        /// <summary>
        /// 着弾範囲の円を描画する部品。
        /// </summary>
        [SerializeField] private LineRenderer _areaCircle;

        /// <summary>
        /// 着弾範囲の円に使用するマテリアル。
        /// </summary>
        [SerializeField] private Material _areaCircleMaterial;

        /// <summary>
        /// 通常弾・跳弾の表示に必要な参照があるか。
        /// </summary>
        public bool IsConfigured =>
            _line != null &&
            _normalMaterial != null &&
            _ricochetMaterial != null;

        /// <summary>
        /// 範囲弾の表示に必要な参照があるか。
        /// </summary>
        public bool IsAreaConfigured =>
            _line != null &&
            _areaCircle != null &&
            _line != _areaCircle &&
            _areaMaterial != null &&
            _areaCircleMaterial != null;

        /// <summary>
        /// 初期状態では予測線を隠す。
        /// </summary>
        private void Awake()
        {
            Hide();
        }

        /// <summary>
        /// 通常弾または跳弾の経路を表示する。
        /// </summary>
        /// <param name="positions">ワールド座標の経路。</param>
        /// <param name="projectileType">表示する弾種。</param>
        public void Show(IReadOnlyList<Vector3> positions, ProjectileType projectileType)
        {
            HideAreaCircle();

            Material material = projectileType switch
            {
                ProjectileType.Normal => _normalMaterial,
                ProjectileType.Ricochet => _ricochetMaterial,
                _ => null,
            };

            ShowPath(positions, material);
        }

        /// <summary>
        /// 範囲弾の放物線と地面上の範囲円を表示する。
        /// </summary>
        /// <param name="positions">放物線上の経路。</param>
        /// <param name="impactPosition">予測された着弾位置。</param>
        /// <param name="radius">攻撃範囲の半径。</param>
        /// <param name="groundHeight">地面の高さ。</param>
        public void ShowArea(
            IReadOnlyList<Vector3> positions,
            Vector3 impactPosition,
            float radius,
            float groundHeight)
        {
            if (!IsAreaConfigured || radius <= 0f)
            {
                Hide();
                return;
            }

            if (!ShowPath(positions, _areaMaterial))
            {
                return;
            }

            if (_areaCircle.sharedMaterial != _areaCircleMaterial)
            {
                _areaCircle.sharedMaterial = _areaCircleMaterial;
            }

            // 空中で障害物が当たる場合も、円は地面へ表示する。
            Vector3 center = impactPosition;
            center.y = groundHeight + GroundOffset;

            _areaCircle.positionCount = CircleSegmentCount;

            for (int i = 0; i < CircleSegmentCount; i++)
            {
                float angle = Mathf.PI * 2f * i / CircleSegmentCount;

                Vector3 offset = new Vector3(
                    Mathf.Cos(angle) * radius,
                    0,
                    Mathf.Sin(angle) * radius);

                _areaCircle.SetPosition(i, center + offset);
            }

            _areaCircle.enabled = true;
        }

        /// <summary>
        /// 指定された経路とマテリアルを線へ反映する。
        /// </summary>
        /// <param name="positions">ワールド座標の経路。</param>
        /// <param name="material">使用するマテリアル。</param>
        /// <returns>表示できた場合はtrue。</returns>
        private bool ShowPath(IReadOnlyList<Vector3> positions, Material material)
        {
            if (_line == null || material == null || positions == null || positions.Count < 2)
            {
                Hide();
                return false;
            }

            if (_line.sharedMaterial != material)
            {
                _line.sharedMaterial = material;
            }

            _line.positionCount = positions.Count;

            for (int i = 0; i < positions.Count; i++)
            {
                _line.SetPosition(i, positions[i]);
            }

            _line.enabled = true;
            return true;
        }

        /// <summary>
        /// 着弾範囲の円を隠す。
        /// </summary>
        private void HideAreaCircle()
        {
            if (_areaCircle == null)
            {
                return;
            }

            _areaCircle.enabled = false;
            _areaCircle.positionCount = 0;
        }

        /// <summary>
        /// 全ての予測表示を隠して座標をクリアする。
        /// </summary>
        public void Hide ()
        {
            if (_line != null)
            {
                _line.enabled = false;
                _line.positionCount = 0;
            }

            HideAreaCircle();
        }
    }
}
