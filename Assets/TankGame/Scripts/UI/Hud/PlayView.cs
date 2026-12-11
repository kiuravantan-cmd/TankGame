using System;
using UnityEngine;

namespace TankGame.UI.Hud
{
    /// <summary>
    /// プレイ画面の難易度表示とポーズ操作を担当する。
    /// </summary>
    public sealed class PlayView : MonoBehaviour
    {
        /// <summary>
        /// 現在の難易度を表示する文字。
        /// </summary>
        [SerializeField] private TMPro.TextMeshProUGUI _difficultyText;

        /// <summary>
        /// ポーズボタン。
        /// </summary>
        [SerializeField] private UnityEngine.UI.Button _pauseButton;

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
        public void ShowDifficulty(TankGame.Game.GameDifficulty difficulty)
        {
            if (_difficultyText != null)
            {
                _difficultyText.text = difficulty == TankGame.Game.GameDifficulty.Easy
                    ? "イージー" : "ノーマル";
            }
        }
    }
}
