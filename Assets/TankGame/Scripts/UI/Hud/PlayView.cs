using System;
using TankGame.Game;
using TankGame.Projectiles;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TankGame.UI.Hud
{
    /// <summary>
    /// 戦闘状態の表示とポーズ操作を担当する。
    /// </summary>
    public sealed class PlayView : MonoBehaviour
    {
        /// <summary>
        /// 現在の難易度。
        /// </summary>
        [SerializeField] private TextMeshProUGUI _difficultyText;

        /// <summary>
        /// 自機の現在HPと最大HP。
        /// </summary>
        [SerializeField] private TextMeshProUGUI _hpText;

        /// <summary>
        /// 残りの敵数。
        /// </summary>
        [SerializeField] private TextMeshProUGUI _enemyCountText;

        /// <summary>
        /// 残り時間。
        /// </summary>
        [SerializeField] private TextMeshProUGUI _remainingTimeText;

        /// <summary>
        /// 選択中の弾。
        /// </summary>
        [SerializeField] private TextMeshProUGUI _projectileText;

        /// <summary>
        /// 次に撃てるまでの時間。
        /// </summary>
        [SerializeField] private TextMeshProUGUI _cooldownText;

        /// <summary>
        /// ポーズボタン。
        /// </summary>
        [SerializeField] private Button _pauseButton;

        /// <summary>
        /// ポーズの要求を知らせる。
        /// </summary>
        public event Action PauseRequested;

        /// <summary>
        /// 表示中のボタン操作を受け付ける。
        /// </summary>
        private void OnEnable()
        {
            if (_pauseButton != null)
            {
                _pauseButton.onClick.AddListener(HandlePauseRequested);
            }
        }

        /// <summary>
        /// 非表示時にボタン操作の登録を外す。
        /// </summary>
        private void OnDisable()
        {
            if (_pauseButton != null)
            {
                _pauseButton.onClick.RemoveListener(HandlePauseRequested);
            }
        }

        /// <summary>
        /// 画面を開いたときのボタンを選択する。
        /// </summary>
        public void FocusDefault()
        {
            if (_pauseButton != null)
            {
                _pauseButton.Select();
            }
        }

        /// <summary>
        /// ポーズの要求を伝える。
        /// </summary>
        private void HandlePauseRequested()
        {
            PauseRequested?.Invoke();
        }

        /// <summary>
        /// 今回の難易度を表示する。
        /// </summary>
        /// <param name="difficulty">開始した難易度</param>
        public void ShowDifficulty(GameDifficulty difficulty)
        {
            if (_difficultyText != null)
            {
                _difficultyText.SetText(difficulty == GameDifficulty.Easy ? "イージー" : "ノーマル");
            }
        }

        /// <summary>
        /// 自機の現在HPと最大HPを表示する。
        /// </summary>
        /// <param name="currentHp">現在HP。</param>
        /// <param name="maxHp">最大HP。</param>
        public void ShowHp (int currentHp, int maxHp)
        {
            if (_hpText == null)
            {
                return;
            }

            _hpText.SetText($"HP：{currentHp} / {maxHp}");
        }

        /// <summary>
        /// 残りの敵数を表示する。
        /// </summary>
        /// <param name="count">残っている敵の数。</param>
        public void ShowEnemyCount (int count)
        {
            if (_enemyCountText == null)
            {
                return;
            }

            _enemyCountText.SetText($"残りの敵：{count}");
        }

        /// <summary>
        /// 残り時間または時間制限なしを表示する。
        /// </summary>
        /// <param name="seconds">残り秒数。</param>
        /// <param name="hasTimeLimit">制限時間がある場合はtrue。</param>
        public void ShowRemainingTime (int seconds, bool hasTimeLimit)
        {
            if (_remainingTimeText == null)
            {
                return;
            }

            if (!hasTimeLimit)
            {
                _remainingTimeText.SetText("∞");
                return;
            }

            int totalSeconds = Mathf.Max(0, seconds);
            int minutes = totalSeconds / 60;
            int remainingSeconds = totalSeconds % 60;

            _remainingTimeText.SetText($"残り時間：{minutes:00}:{remainingSeconds:00}");
        }

        /// <summary>
        /// 選択中の弾と切り替えキーを表示する。
        /// </summary>
        /// <param name="projectileType">選択中の弾種。</param>
        public void ShowProjectile (ProjectileType projectileType)
        {
            if (_projectileText == null)
            {
                return;
            }

            _projectileText.SetText(projectileType switch
            {
                ProjectileType.Normal => "1：通常弾",
                ProjectileType.Ricochet => "2：跳弾",
                ProjectileType.Area => "3：範囲弾",
                _ => "弾種なし",
            });
        }

        /// <summary>
        /// 選択中の弾を再び撃てるまでの時間を表示する。
        /// </summary>
        /// <param name="seconds">残りの発射待ち時間。</param>
        public void ShowCooldown (float seconds)
        {
            if (_cooldownText == null)
            {
                return;
            }

            if (seconds <= 0f)
            {
                _cooldownText.SetText("発射可能");
                return;
            }

            // 待ち時間が残っている間は0.0秒と表示しない。
            float displaySeconds = Mathf.Ceil(seconds * 10f) / 10f;
            _cooldownText.SetText($"あと{displaySeconds:0.0}秒");
        }
    }
}
