using System.Collections.Generic;
using UnityEngine;

namespace TankGame.Projectiles.Prediction
{
    /// <summary>
    /// 計算された予測経路をLineRendererへ表示する。
    /// </summary>
    public sealed class ProjectilePreviewView : MonoBehaviour
    {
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
        /// 表示に必要な参照が割り当てられているか。
        /// </summary>
        public bool IsConfigured =>
            _line != null &&
            _normalMaterial != null &&
            _ricochetMaterial != null;

        /// <summary>
        /// 初期状態では予測線を隠す。
        /// </summary>
        private void Awake()
        {
            Hide();
        }

        /// <summary>
        /// 弾種に合わせたマテリアルで経路を表示する。
        /// </summary>
        /// <param name="positions">ワールド座標の経路。</param>
        /// <param name="projectileType">表示する弾種。</param>
        public void Show(IReadOnlyList<Vector3> positions, ProjectileType projectileType)
        {
            if (_line == null)
            {
                return;
            }

            if (positions == null || positions.Count < 2)
            {
                Hide();
                return;
            }

            Material material = projectileType switch
            {
                ProjectileType.Normal => _normalMaterial,
                ProjectileType.Ricochet => _ricochetMaterial,
                _ => null,
            };

            if (material == null)
            {
                Hide();
                return;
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
        }

        /// <summary>
        /// 予測線を隠して座標をクリアする。
        /// </summary>
        public void Hide()
        {
            if (_line == null)
            {
                return;
            }

            _line.enabled = false;
            _line.positionCount = 0;
        }
    }
}
