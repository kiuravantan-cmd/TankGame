using System;
using TankGame.UI.Hud;
using TankGame.UI.Pause;
using TankGame.UI.Result;
using TankGame.UI.Title;
using UnityEngine;

namespace TankGame.Game
{
    /// <summary>
    /// タイトル・プレイ・ポーズ・結果の切り替えを管理する。
    /// </summary>
    public sealed class GameFlowController : MonoBehaviour
    {
        /// <summary>
        /// タイトルで難易度を選ぶ担当。
        /// </summary>
        [SerializeField] private TitlePresenter _title;

        /// <summary>
        /// プレイ画面の表示担当。
        /// </summary>
        [SerializeField] private PlayView _play;

        /// <summary>
        /// ポーズ画面の表示担当。
        /// </summary>
        [SerializeField] private PauseView _pause;

        /// <summary>
        /// 結果画面の表示担当。
        /// </summary>
        [SerializeField] private ResultView _result;

        /// <summary>
        /// 一時停止する前の時間の進み方。
        /// </summary>
        private float _resumeTimeScale;

        /// <summary>
        /// この担当が時間を止めているか。
        /// </summary>
        private bool _ownsTimePause;

        /// <summary>
        /// 操作の接続が完了しているか。
        /// </summary>
        private bool _isConnected;

        /// <summary>
        /// 現在の画面。
        /// </summary>
        public GameScreenState CurrentScreen { get; private set; }

        /// <summary>
        /// 今回のゲームで使用する難易度。
        /// </summary>
        public GameDifficulty SelectedDifficulty { get; private set; }

        /// <summary>
        /// 今回のゲームが終わった理由。開始時にクリアする。
        /// </summary>
        public GameOutcome? LastOutcome { get; private set; }

        /// <summary>
        /// 新しいゲームの初期化を依頼する。リトライでも通知する。
        /// </summary>
        public event Action<GameDifficulty> GameStarted;

        /// <summary>
        /// 確定した結果を知らせる。
        /// </summary>
        public event Action<GameOutcome> GameFinished;

        /// <summary>
        /// タイトルへ戻った際に、ゲーム側の片付けを依頼する。
        /// </summary>
        public event Action TitleReturned;

        /// <summary>
        /// ゲーム側へ操作受付の切り替えを知らせる。
        /// </summary>
        public event Action<GameScreenState> ScreenChanged;

        /// <summary>
        /// 画面操作を接続してタイトルを開く。
        /// </summary>
        private void OnEnable()
        {
            if (_title == null || _play == null || _pause == null || _result == null)
            {
                return;
            }

            _title.DifficultySelected += StartGame;
            _play.PauseRequested += PauseGame;
            _pause.ResumeRequested += ResumeGame;
            _pause.RetryRequested += RetryGame;
            _pause.TitleRequested += ReturnToTitle;
            _result.RetryRequested += RetryGame;
            _result.TitleRequested += ReturnToTitle;
            _isConnected = true;
            ReturnToTitle();
        }

        /// <summary>
        /// 購読と入力を終了し、自分が止めた時間を戻す。
        /// </summary>
        private void OnDisable()
        {
            if (_isConnected)
            {
                _title.DifficultySelected -= StartGame;
                _play.PauseRequested -= PauseGame;
                _pause.ResumeRequested -= ResumeGame;
                _pause.RetryRequested -= RetryGame;
                _pause.TitleRequested -= ReturnToTitle;
                _result.RetryRequested -= RetryGame;
                _result.TitleRequested -= ReturnToTitle;
                _isConnected = false;
                CurrentScreen = GameScreenState.Title;
                ScreenChanged?.Invoke(CurrentScreen);
            }

            RestoreTime();
        }

        /// <summary>
        /// タイトルで選んだ難易度から新しく始める。
        /// </summary>
        /// <param name="difficulty">使用する難易度</param>
        private void StartGame(GameDifficulty difficulty)
        {
            if (!_isConnected || CurrentScreen != GameScreenState.Title)
            {
                return;
            }

            SelectedDifficulty = difficulty;
            StartNewGame();
        }

        /// <summary>
        /// 選択中の難易度を保ち、ゲーム側へ初期化を依頼する。
        /// </summary>
        private void StartNewGame()
        {
            RestoreTime();
            LastOutcome = null;
            _play.ShowDifficulty(SelectedDifficulty);
            ShowScreen(GameScreenState.Playing);
            GameStarted?.Invoke(SelectedDifficulty);
        }

        /// <summary>
        /// プレイ中のゲームを一時停止する。
        /// </summary>
        public void PauseGame()
        {
            if (!_isConnected || CurrentScreen != GameScreenState.Playing)
            {
                return;
            }

            PauseTime();
            ShowScreen(GameScreenState.Paused);
        }

        /// <summary>
        /// ポーズ前のゲームを再開する。
        /// </summary>
        public void ResumeGame()
        {
            if (!_isConnected || CurrentScreen != GameScreenState.Paused)
            {
                return;
            }

            RestoreTime();
            ShowScreen(GameScreenState.Playing);
        }

        /// <summary>
        /// ポーズまたは結果から同じ難易度でやり直す。
        /// </summary>
        public void RetryGame()
        {
            if (!_isConnected || (CurrentScreen != GameScreenState.Paused
                && CurrentScreen != GameScreenState.Result))
            {
                return;
            }

            StartNewGame();
        }

        /// <summary>
        /// 結果を1回だけ確定し、結果画面を開く。
        /// </summary>
        /// <param name="outcome">勝利・自機破壊・時間切れのいずれか</param>
        public void FinishGame(GameOutcome outcome)
        {
            if (!_isConnected || CurrentScreen != GameScreenState.Playing
                || !Enum.IsDefined(typeof(GameOutcome), outcome)
                || (outcome == GameOutcome.TimeExpired && SelectedDifficulty == GameDifficulty.Easy))
            {
                return;
            }

            LastOutcome = outcome;
            PauseTime();
            _result.ShowOutcome(outcome);
            ShowScreen(GameScreenState.Result);
            GameFinished?.Invoke(outcome);
        }

        /// <summary>
        /// ゲームを片付ける要求を送り、タイトルへ戻る。
        /// </summary>
        public void ReturnToTitle()
        {
            if (!_isConnected)
            {
                return;
            }

            RestoreTime();
            LastOutcome = null;
            ShowScreen(GameScreenState.Title);
            TitleReturned?.Invoke();
        }

        /// <summary>
        /// 状態に対応した画面だけを表示する。
        /// </summary>
        /// <param name="screen">次に表示する画面</param>
        private void ShowScreen(GameScreenState screen)
        {
            CurrentScreen = screen;
            _title.gameObject.SetActive(screen == GameScreenState.Title);
            _play.gameObject.SetActive(screen == GameScreenState.Playing
                || screen == GameScreenState.Paused);
            _pause.gameObject.SetActive(screen == GameScreenState.Paused);
            _result.gameObject.SetActive(screen == GameScreenState.Result);

            switch (screen)
            {
                case GameScreenState.Playing:
                    _play.FocusDefault();
                    break;
                case GameScreenState.Paused:
                    _pause.FocusDefault();
                    break;
                case GameScreenState.Result:
                    _result.FocusDefault();
                    break;
            }

            ScreenChanged?.Invoke(screen);
        }

        /// <summary>
        /// 変更前の速さを覚え、ゲーム時間を止める。
        /// </summary>
        private void PauseTime()
        {
            if (_ownsTimePause)
            {
                return;
            }

            _resumeTimeScale = Time.timeScale;
            _ownsTimePause = true;
            Time.timeScale = 0f;
        }

        /// <summary>
        /// この担当が止めたゲーム時間だけを元に戻す。
        /// </summary>
        private void RestoreTime()
        {
            if (!_ownsTimePause)
            {
                return;
            }

            Time.timeScale = _resumeTimeScale;
            _ownsTimePause = false;
        }

#if UNITY_EDITOR
        /// <summary>
        /// 戦闘実装前に、Editorから勝利画面を開く。
        /// </summary>
        [ContextMenu("画面確認/勝利を表示")]
        private void PreviewVictory()
        {
            if (Application.isPlaying)
            {
                FinishGame(GameOutcome.Victory);
            }
        }

        /// <summary>
        /// 戦闘実装前に、Editorから自機破壊の画面を開く。
        /// </summary>
        [ContextMenu("画面確認/自機破壊を表示")]
        private void PreviewPlayerDestroyed()
        {
            if (Application.isPlaying)
            {
                FinishGame(GameOutcome.PlayerDestroyed);
            }
        }

        /// <summary>
        /// 戦闘実装前に、Editorから時間切れの画面を開く。
        /// </summary>
        [ContextMenu("画面確認/時間切れを表示")]
        private void PreviewTimeExpired()
        {
            if (Application.isPlaying)
            {
                FinishGame(GameOutcome.TimeExpired);
            }
        }
#endif
    }
}
