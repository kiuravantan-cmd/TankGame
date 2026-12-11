using System;
using UnityEngine;

namespace TankGame.UI.Result
{
    /// <summary>
    /// 勝利またはゲームオーバーの表示と操作を担当する。
    /// </summary>
    public sealed class ResultView : MonoBehaviour
    {
        /// <summary>
        /// 勝利またはゲームオーバーを表示する文字。
        /// </summary>
        [SerializeField] private TMPro.TextMeshProUGUI _outcomeText;

        /// <summary>
        /// ゲームが終わった理由を表示する文字。
        /// </summary>
        [SerializeField] private TMPro.TextMeshProUGUI _reasonText;

        /// <summary>
        /// リトライボタン。
        /// </summary>
        [SerializeField] private UnityEngine.UI.Button _retryButton;

        /// <summary>
        /// リトライの要求を知らせる。
        /// </summary>
        public event Action RetryRequested;

        /// <summary>
        /// タイトルへ戻るボタン。
        /// </summary>
        [SerializeField] private UnityEngine.UI.Button _titleButton;

        /// <summary>
        /// タイトルへ戻るの要求を知らせる。
        /// </summary>
        public event Action TitleRequested;

        /// <summary>
        /// 表示中のボタン操作を受け付ける。
        /// </summary>
        private void OnEnable()
        {
            if (_retryButton != null)
            {
                _retryButton.onClick.AddListener(HandleRetryRequested);
            }

            if (_titleButton != null)
            {
                _titleButton.onClick.AddListener(HandleTitleRequested);
            }
        }

        /// <summary>
        /// 非表示時にボタン操作の登録を外す。
        /// </summary>
        private void OnDisable()
        {
            if (_retryButton != null)
            {
                _retryButton.onClick.RemoveListener(HandleRetryRequested);
            }

            if (_titleButton != null)
            {
                _titleButton.onClick.RemoveListener(HandleTitleRequested);
            }
        }

        /// <summary>
        /// 画面を開いたときのボタンを選択する。
        /// </summary>
        public void FocusDefault()
        {
            if (_retryButton != null)
            {
                _retryButton.Select();
            }
        }

        /// <summary>
        /// リトライの要求を伝える。
        /// </summary>
        private void HandleRetryRequested()
        {
            RetryRequested?.Invoke();
        }

        /// <summary>
        /// タイトルへ戻るの要求を伝える。
        /// </summary>
        private void HandleTitleRequested()
        {
            TitleRequested?.Invoke();
        }

        /// <summary>
        /// ゲームの結果と終了した理由を表示する。
        /// </summary>
        /// <param name="outcome">ゲームが終わった理由</param>
        public void ShowOutcome(TankGame.Game.GameOutcome outcome)
        {
            if (_outcomeText != null)
            {
                _outcomeText.text = outcome == TankGame.Game.GameOutcome.Victory
                    ? "勝利" : "ゲームオーバー";
            }

            if (_reasonText != null)
            {
                switch (outcome)
                {
                    case TankGame.Game.GameOutcome.Victory:
                        _reasonText.text = "敵を破壊しました";
                        break;
                    case TankGame.Game.GameOutcome.PlayerDestroyed:
                        _reasonText.text = "自機が破壊されました";
                        break;
                    default:
                        _reasonText.text = "時間切れです";
                        break;
                }
            }
        }
    }
}
