using System;
using TankGame.Game;
using UnityEngine;

namespace TankGame.UI.Title
{
    /// <summary>
    /// タイトルのボタン操作と選択表示を担当する。
    /// </summary>
    public sealed class TitleView : MonoBehaviour
    {
        /// <summary>
        /// イージーを選ぶボタン。
        /// </summary>
        [SerializeField] private UnityEngine.UI.Button _easyButton;

        /// <summary>
        /// ノーマルを選ぶボタン。
        /// </summary>
        [SerializeField] private UnityEngine.UI.Button _normalButton;

        /// <summary>
        /// ゲームを終了するボタン。
        /// </summary>
        [SerializeField] private UnityEngine.UI.Button _quitButton;

        /// <summary>
        /// 選択中の難易度を示す色。
        /// </summary>
        [SerializeField] private Color _selectedColor = new Color32(83, 114, 84, 255);

        /// <summary>
        /// 未選択の難易度を示す色。
        /// </summary>
        [SerializeField] private Color _normalColor = new Color32(38, 48, 43, 255);

        /// <summary>
        /// 難易度ボタンが押されたことを知らせる。
        /// </summary>
        public event Action<GameDifficulty> DifficultyRequested;

        /// <summary>
        /// 終了ボタンが押されたことを知らせる。
        /// </summary>
        public event Action QuitRequested;

        /// <summary>
        /// 表示中のボタン操作を受け付ける。
        /// </summary>
        private void OnEnable()
        {
            if (_easyButton != null)
            {
                _easyButton.onClick.AddListener(HandleEasy);
            }

            if (_normalButton != null)
            {
                _normalButton.onClick.AddListener(HandleNormal);
            }

            if (_quitButton != null)
            {
                _quitButton.onClick.AddListener(HandleQuit);
            }
        }

        /// <summary>
        /// 非表示時にボタン操作の登録を外す。
        /// </summary>
        private void OnDisable()
        {
            if (_easyButton != null)
            {
                _easyButton.onClick.RemoveListener(HandleEasy);
            }

            if (_normalButton != null)
            {
                _normalButton.onClick.RemoveListener(HandleNormal);
            }

            if (_quitButton != null)
            {
                _quitButton.onClick.RemoveListener(HandleQuit);
            }
        }

        /// <summary>
        /// 選択した難易度のボタン色を変える。
        /// </summary>
        /// <param name="difficulty">表示する難易度</param>
        public void ShowDifficulty(GameDifficulty difficulty)
        {
            SetButtonColor(_easyButton, difficulty == GameDifficulty.Easy);
            SetButtonColor(_normalButton, difficulty == GameDifficulty.Normal);

            var selected = difficulty == GameDifficulty.Easy ? _easyButton : _normalButton;
            if (selected != null && selected.gameObject.activeInHierarchy)
            {
                selected.Select();
            }
        }

        /// <summary>
        /// ボタンの通常時の色を選択状態に合わせる。
        /// </summary>
        /// <param name="button">表示を変えるボタン</param>
        /// <param name="isSelected">現在選ばれているか</param>
        private void SetButtonColor(UnityEngine.UI.Button button, bool isSelected)
        {
            if (button == null)
            {
                return;
            }

            var colors = button.colors;
            colors.normalColor = isSelected ? _selectedColor : _normalColor;
            button.colors = colors;
        }

        /// <summary>
        /// イージーの選択を知らせる。
        /// </summary>
        private void HandleEasy()
        {
            DifficultyRequested?.Invoke(GameDifficulty.Easy);
        }

        /// <summary>
        /// ノーマルの選択を知らせる。
        /// </summary>
        private void HandleNormal()
        {
            DifficultyRequested?.Invoke(GameDifficulty.Normal);
        }

        /// <summary>
        /// ゲーム終了の要求を知らせる。
        /// </summary>
        private void HandleQuit()
        {
            QuitRequested?.Invoke();
        }
    }
}
