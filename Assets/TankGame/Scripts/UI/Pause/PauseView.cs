using System;
using UnityEngine;

namespace TankGame.UI.Pause
{
    /// <summary>
    /// ポーズ画面の表示と操作を担当する。
    /// </summary>
    public sealed class PauseView : MonoBehaviour
    {
        /// <summary>
        /// 再開ボタン。
        /// </summary>
        [SerializeField] private UnityEngine.UI.Button _resumeButton;

        /// <summary>
        /// 再開の要求を知らせる。
        /// </summary>
        public event Action ResumeRequested;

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
            if (_resumeButton != null)
            {
                _resumeButton.onClick.AddListener(HandleResumeRequested);
            }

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
            if (_resumeButton != null)
            {
                _resumeButton.onClick.RemoveListener(HandleResumeRequested);
            }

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
            if (_resumeButton != null)
            {
                _resumeButton.Select();
            }
        }

        /// <summary>
        /// 再開の要求を伝える。
        /// </summary>
        private void HandleResumeRequested()
        {
            ResumeRequested?.Invoke();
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

    }
}
