using System;
using TankGame.Game;
using UnityEngine;

namespace TankGame.UI.Title
{
    /// <summary>
    /// タイトルの難易度選択と終了操作を処理する。
    /// </summary>
    public sealed class TitlePresenter : MonoBehaviour
    {
        /// <summary>
        /// タイトル画面の表示担当。
        /// </summary>
        [SerializeField] private TitleView _view;

        /// <summary>
        /// 画面を開いたときに選ぶ難易度。
        /// </summary>
        [SerializeField] private GameDifficulty _initialDifficulty = GameDifficulty.Easy;

        /// <summary>
        /// 現在選択されている難易度。
        /// </summary>
        public GameDifficulty SelectedDifficulty { get; private set; }

        /// <summary>
        /// 選択した難易度を、ゲーム開始の担当へ知らせる。
        /// </summary>
        public event Action<GameDifficulty> DifficultySelected;

        /// <summary>
        /// 最初の選択を用意する。
        /// </summary>
        private void Awake()
        {
            SelectedDifficulty = _initialDifficulty;
        }

        /// <summary>
        /// 画面の操作を受け付け、選択を表示する。
        /// </summary>
        private void OnEnable()
        {
            if (_view == null)
            {
                return;
            }

            _view.DifficultyRequested += HandleDifficulty;
            _view.QuitRequested += HandleQuit;
            _view.ShowDifficulty(SelectedDifficulty);
        }

        /// <summary>
        /// 画面操作の購読を終了する。
        /// </summary>
        private void OnDisable()
        {
            if (_view == null)
            {
                return;
            }

            _view.DifficultyRequested -= HandleDifficulty;
            _view.QuitRequested -= HandleQuit;
        }

        /// <summary>
        /// 難易度を覚え、表示と開始要求を更新する。
        /// </summary>
        /// <param name="difficulty">選択した難易度</param>
        private void HandleDifficulty(GameDifficulty difficulty)
        {
            SelectedDifficulty = difficulty;
            _view.ShowDifficulty(difficulty);
            DifficultySelected?.Invoke(difficulty);
        }

        /// <summary>
        /// 実行ファイルを終了し、Editorでは再生を停止する。
        /// </summary>
        private void HandleQuit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
