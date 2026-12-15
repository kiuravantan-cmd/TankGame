using System;
using R3;
using TankGame.Combat;
using TankGame.Game;
using TankGame.Input;
using TankGame.Projectiles;
using TankGame.Stage;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace TankGame.UI.Hud
{
    /// <summary>
    /// 戦闘状態の通知とHUDの表示を接続する。
    /// </summary>
    public sealed class PlayPresenter : IStartable, IDisposable
    {
        /// <summary>
        /// 開始・リトライの通知元。
        /// </summary>
        private readonly GameFlowController _gameFlow;

        /// <summary>
        /// 自機の配置。
        /// </summary>
        private readonly CombatStageView _stage;

        /// <summary>
        /// 選択中の弾の通知元。
        /// </summary>
        private readonly GameInputReader _input;

        /// <summary>
        /// 残敵数の通知元。
        /// </summary>
        private readonly CombatSession _session;

        /// <summary>
        /// 残り時間の通知元。
        /// </summary>
        private readonly CombatRules _rules;

        /// <summary>
        /// 発射待ち時間の通知元。
        /// </summary>
        private readonly PlayerWeaponController _weapon;

        /// <summary>
        /// 戦闘状態を表示する画面。
        /// </summary>
        private readonly PlayView _view;

        /// <summary>
        /// 状態通知の購読。
        /// </summary>
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        /// <summary>
        /// 自機のHP。
        /// </summary>
        private Damageable _player;

        /// <summary>
        /// 購読を開始済みか。
        /// </summary>
        private bool _isStarted;

        /// <summary>
        /// 終了処理を実行済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// HUDの表示と通知元を受け取る。
        /// </summary>
        /// <param name="gameFlow">ゲーム進行。</param>
        /// <param name="stage">自機の配置。</param>
        /// <param name="input">弾の選択。</param>
        /// <param name="session">残敵数の管理。</param>
        /// <param name="rules">時間と勝敗の管理。</param>
        /// <param name="weapon">自機の発射管理。</param>
        /// <param name="view">HUDの表示。</param>
        [Inject]
        public PlayPresenter (
            GameFlowController gameFlow,
            CombatStageView stage,
            GameInputReader input,
            CombatSession session,
            CombatRules rules,
            PlayerWeaponController weapon,
            PlayView view)
        {
            _gameFlow = gameFlow;
            _stage = stage;
            _input = input;
            _session = session;
            _rules = rules;
            _weapon = weapon;
            _view = view;
        }

        /// <summary>
        /// 自機を取得し、HUDに必要な通知を購読する。
        /// </summary>
        public void Start()
        {
            if (_isDisposed || _isStarted)
            {
                return;
            }

            if (_view == null || _stage == null || _stage.PlayerTank == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "HUDのPlayViewとステージのPlayer Tankを割り当ててください。");
#endif
                return;
            }

            _player = _stage.PlayerTank.GetComponent<Damageable>();

            if (_player == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("自機にDamageableを追加してください。");
#endif
                return;
            }

            _isStarted = true;

            _player.CurrentHpChanged.Subscribe(HandleHpChanged).AddTo(_subscriptions);
            _session.EnemyCountChanged.Subscribe(HandleEnemyCountChanged).AddTo(_subscriptions);

            // 表示する秒数が変わったときだけ文字を更新する
            _rules.RemainingTimeChanged
                .Select(seconds => Mathf.CeilToInt(seconds))
                .DistinctUntilChanged()
                .Subscribe(HandleRemainingTimeChanged)
                .AddTo(_subscriptions);

            _input.ProjectileChanged
                .Subscribe(HandleProjectileChanged)
                .AddTo(_subscriptions);

            _weapon.RemainingCooldownChanged
                .Subscribe(HandleCooldownChanged)
                .AddTo(_subscriptions);

            _gameFlow.GameStarted += HandleGameStarted;

            RefreshAll();
        }

        /// <summary>
        /// 現在の状態で全ての表示をそろえる。
        /// </summary>
        private void RefreshAll()
        {
            HandleHpChanged(_player.CurrentHp);
            HandleEnemyCountChanged(_session.EnemyCount);
            HandleRemainingTimeChanged(Mathf.CeilToInt(_rules.RemainingTime));
            HandleProjectileChanged(_input.SelectedProjectile);
            HandleCooldownChanged(_weapon.RemainingCooldown);
        }

        /// <summary>
        /// 自機のHPを表示する。
        /// </summary>
        /// <param name="currentHp">通知された現在HP。</param>
        private void HandleHpChanged(int currentHp)
        {
            if (_view == null || _player == null)
            {
                return;
            }

            _view.ShowHp(currentHp, _player.MaxHp);
        }

        /// <summary>
        /// 残りの敵数を表示する。
        /// </summary>
        /// <param name="count">通知された残敵数。</param>
        private void HandleEnemyCountChanged(int count)
        {
            if (_view == null)
            {
                return;
            }

            _view.ShowEnemyCount(count);
        }

        /// <summary>
        /// 残り時間を難易度に合わせて表示する。
        /// </summary>
        /// <param name="seconds">表示する残り秒数。</param>
        private void HandleRemainingTimeChanged (int seconds)
        {
            if (_view == null)
            {
                return;
            }

            _view.ShowRemainingTime(seconds, _rules.HasTimeLimit);
        }

        /// <summary>
        /// 選択中の弾と、その発射待ち時間を表示する。
        /// </summary>
        /// <param name="projectileType">選択した弾種。</param>
        private void HandleProjectileChanged(ProjectileType projectileType)
        {
            if (_view == null)
            {
                return;
            }

            _view.ShowProjectile(projectileType);
            _view.ShowCooldown(_weapon.GetRemainingCooldown(projectileType));
        }

        /// <summary>
        /// 選択中の弾の発射待ち時間を表示する。
        /// </summary>
        /// <param name="seconds">通知された残り時間。</param>
        private void HandleCooldownChanged(float seconds)
        {
            if (_view == null)
            {
                return;
            }

            _view.ShowCooldown(seconds);
        }

        /// <summary>
        /// 初期化後の状態で全ての表示を更新する。
        /// </summary>
        /// <param name="difficulty">開始する難易度。</param>
        private void HandleGameStarted(GameDifficulty difficulty)
        {
            RefreshAll();
        }

        /// <summary>
        /// 状態通知とゲーム開始の購読を終了する。
        /// </summary>
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;

            if (_isStarted && _gameFlow != null)
            {
                _gameFlow.GameStarted -= HandleGameStarted;
            }

            _subscriptions.Dispose();
            _isStarted = false;
        }
    }
}
