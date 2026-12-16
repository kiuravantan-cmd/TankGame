using System;
using UnityEngine;

namespace TankGame.Projectiles
{
    /// <summary>
    /// 地面上で広がる円を表示する。
    /// </summary>
    public sealed class ExplosionEffect : IDisposable
    {
        /// <summary>
        /// 円を構成する頂点数。
        /// </summary>
        private const int SegmentCount = 48;

        /// <summary>
        /// 地面との表示の重なりを避ける高さ。
        /// </summary>
        private const float GroundOffset = 0.02f;

        /// <summary>
        /// 生成した演出オブジェクト。
        /// </summary>
        private readonly GameObject _view;

        /// <summary>
        /// 円を描画する線。
        /// </summary>
        private readonly LineRenderer _line;

        /// <summary>
        /// 最後に表示する半径。
        /// </summary>
        private readonly float _radius;

        /// <summary>
        /// 円が広がる時間。
        /// </summary>
        private readonly float _duration;

        /// <summary>
        /// 演出開始からの経過時間。
        /// </summary>
        private float _elapsedTime;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 演出を生成する。
        /// </summary>
        /// <param name="prefab">LineRendererを持つPrefab。</param>
        /// <param name="parent">生成先。</param>
        /// <param name="groundPoint">地面上の中心位置。</param>
        /// <param name="radius">最終的な半径。</param>
        /// <param name="duration">広がる時間。</param>
        public ExplosionEffect(GameObject prefab, Transform parent, Vector3 groundPoint, float radius, float duration)
        {
            _radius = radius;
            _duration = duration;

            _view = UnityEngine.Object.Instantiate(prefab, groundPoint + Vector3.up * GroundOffset, Quaternion.identity, parent);

            _line = _view.GetComponent<LineRenderer>();
            _line.useWorldSpace = false;
            _line.loop = true;
            _line.positionCount = SegmentCount;
        }

        /// <summary>
        /// 経過時間に合わせて円を広げる。
        /// </summary>
        /// <param name="deltaTime">今回の更新時間。</param>
        /// <returns>表示を続ける場合はtrue。</returns>
        public bool Tick (float deltaTime)
        {
            if (_isDisposed || _view == null)
            {
                return false;
            }

            _elapsedTime += Mathf.Max(0f, deltaTime);

            // TODO[実装04-B] 経過時間と演出時間から、0～1の進み具合を求める。
            // 開始用：完成した半径のまま表示する。終了と片付けは下の処理が行う。
            float progress = 1f;

            SetRadius(_radius * progress);

            return _elapsedTime < _duration;
        }

        /// <summary>
        /// 指定半径の円をXZ平面へ描く。
        /// </summary>
        /// <param name="radius">表示する半径。</param>
        private void SetRadius(float radius)
        {
            for (int i = 0; i < SegmentCount; i++)
            {
                // TODO[実装04-A] i番目の角度を求め、半径radiusの円周上へ頂点を置く。
                // この線はローカル座標。円の中心は_viewのTransformが持つ。
                // 開始用：頂点を中心にまとめ、円を表示しない。
                _line.SetPosition(i, Vector3.zero);
            }
        }

        /// <summary>
        /// 演出を非表示にして破棄する。
        /// </summary>
        public void Dispose ()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (_view != null)
            {
                _view.SetActive(false);
                UnityEngine.Object.Destroy(_view);
            }
        }
    }
}
