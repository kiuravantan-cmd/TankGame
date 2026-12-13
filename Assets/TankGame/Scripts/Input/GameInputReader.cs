using System;
using System.Collections.Generic;
using R3;
using TankGame.Projectiles;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace TankGame.Input
{
    /// <summary>
    /// キーボードとマウスの入力を、ゲームの操作として読み取る。
    /// </summary>
    public sealed class GameInputReader : MonoBehaviour
    {
        /// <summary>
        /// キーの割り当てを保存したアセット。
        /// </summary>
        [SerializeField] private InputActionAsset _inputActions;

        /// <summary>
        /// この担当だけが有効・無効を切り替える実行時のコピー。
        /// </summary>
        private InputActionAsset _runtimeActions;

        /// <summary>
        /// プレイ中だけ受け付ける操作のグループ。
        /// </summary>
        private InputActionMap _gameplayMap;

        /// <summary>
        /// ポーズの開始・解除に使う操作のグループ。
        /// </summary>
        private InputActionMap _systemMap;

        /// <summary>
        /// WASDによる移動の入力。
        /// </summary>
        private InputAction _moveAction;

        /// <summary>
        /// マウスの画面座標。
        /// </summary>
        private InputAction _aimAction;

        /// <summary>
        /// 左クリックによる発射の入力。
        /// </summary>
        private InputAction _fireAction;

        /// <summary>
        /// 通常弾を選ぶ入力。
        /// </summary>
        private InputAction _normalAction;

        /// <summary>
        /// 跳弾を選ぶ入力。
        /// </summary>
        private InputAction _ricochetAction;

        /// <summary>
        /// 範囲弾を選ぶ入力。
        /// </summary>
        private InputAction _areaAction;

        /// <summary>
        /// Escによるポーズ操作。
        /// </summary>
        private InputAction _pauseAction;

        /// <summary>
        /// 画面側から要求された入力の受付状態。
        /// </summary>
        private bool _gameplayRequested;

        /// <summary>
        /// 通知元の破棄が完了したか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// UIとの重なりを調べるときのEventSystem。
        /// </summary>
        private EventSystem _pointerEventSystem;

        /// <summary>
        /// UIとの重なりを調べる座標データ。
        /// </summary>
        private PointerEventData _pointerEvent;

        /// <summary>
        /// UIへの当たり判定の結果を再利用するリスト。
        /// </summary>
        private readonly List<RaycastResult> _uiHits = new List<RaycastResult>();

        /// <summary>
        /// ゲーム入力の受付状態と、その変化。
        /// </summary>
        private readonly ReactiveProperty<bool> _gamePlayEnabled = new ReactiveProperty<bool>(false);

        /// <summary>
        /// 現在の移動入力と、その変化。
        /// </summary>
        private readonly ReactiveProperty<Vector2> _moveInput = new ReactiveProperty<Vector2>(Vector2.zero);

        /// <summary>
        /// 現在選択している弾と、その変化。
        /// </summary>
        private readonly ReactiveProperty<ProjectileType> _selectedProjectile = new ReactiveProperty<ProjectileType>(ProjectileType.Normal);

        /// <summary>
        /// 新しく発生した発射要求。
        /// </summary>
        private readonly Subject<Unit> _fireRequested = new Subject<Unit>();

        /// <summary>
        /// 新しく発生したポーズ要求。
        /// </summary>
        private readonly Subject<Unit> _pauseRequested = new Subject<Unit>();

        /// <summary>
        /// ゲーム入力を受け付けているか。
        /// </summary>
        public bool GameplayEnabled => _gamePlayEnabled.Value;

        /// <summary>
        /// 入力された移動方向。正規化は移動処理側で行う。
        /// </summary>
        public Vector2 MoveInput => _moveInput.Value;

        /// <summary>
        /// 照準に使うマウスの画面座標。ワールド座標ではない。
        /// </summary>
        public Vector2 AimScreenPosition => GameplayEnabled && _aimAction != null
            ? _aimAction.ReadValue<Vector2>() : Vector2.zero;

        /// <summary>
        /// UI上を除き、発射ボタンを押し続けているか。
        /// </summary>
        public bool IsFireHeld => GameplayEnabled && _fireAction != null
            && _fireAction.IsPressed() && !IsPointerOverUi();

        /// <summary>
        /// 現在選択されている弾。
        /// </summary>
        public ProjectileType SelectedProjectile => _selectedProjectile.Value;

        /// <summary>
        /// 入力受付の現在値と変化を購読する入口。
        /// </summary>
        public ReadOnlyReactiveProperty<bool> GameplayEnabledChanged => _gamePlayEnabled;

        /// <summary>
        /// 移動入力の現在値と変化を購読する入口。
        /// </summary>
        public ReadOnlyReactiveProperty<Vector2> MoveChanged => _moveInput;

        /// <summary>
        /// 選択中の弾の現在値と変化を購読する入口。
        /// </summary>
        public ReadOnlyReactiveProperty<ProjectileType> ProjectileChanged => _selectedProjectile;

        /// <summary>
        /// 発射要求を購読する入口。
        /// </summary>
        public Observable<Unit> FireRequested => _fireRequested;

        /// <summary>
        /// ポーズ要求を購読する入口。
        /// </summary>
        public Observable<Unit> PauseRequested => _pauseRequested;

        /// <summary>
        /// 自分専用の操作を準備し、入力を開始する。
        /// </summary>
        private void OnEnable()
        {
            if (_isDisposed || _inputActions == null)
            {
                return;
            }

            _runtimeActions = Instantiate(_inputActions);
            _runtimeActions.Disable();
            _gameplayMap = _runtimeActions.FindActionMap("Gameplay", false);
            _systemMap = _runtimeActions.FindActionMap("System", false);
            _moveAction = _gameplayMap?.FindAction("Move", false);
            _aimAction = _gameplayMap?.FindAction("Aim", false);
            _fireAction = _gameplayMap?.FindAction("Fire", false);
            _normalAction = _gameplayMap?.FindAction("SelectNormal", false);
            _ricochetAction = _gameplayMap?.FindAction("SelectRicochet", false);
            _areaAction = _gameplayMap?.FindAction("SelectArea", false);
            _pauseAction = _systemMap?.FindAction("Pause", false);

            if (_moveAction == null || _aimAction == null || _fireAction == null
                || _normalAction == null || _ricochetAction == null
                || _areaAction == null || _pauseAction == null)
            {
                ReleaseActions();
                return;
            }

            _moveAction.performed += HandleMove;
            _moveAction.canceled += HandleMove;
            _fireAction.performed += HandleFire;
            _normalAction.performed += HandleNormal;
            _ricochetAction.performed += HandleRicochet;
            _areaAction.performed += HandleArea;
            _pauseAction.performed += HandlePause;

            _systemMap.Enable();
            SetGameplayEnabled(_gameplayRequested);
        }

        /// <summary>
        /// InputActionの購読と実行時のコピーを終了する。
        /// </summary>
        private void OnDisable()
        {
            ReleaseActions();
        }

        /// <summary>
        /// コンポーネントの破棄時にR3の通知元を終了する。
        /// </summary>
        private void OnDestroy ()
        {
            if (_isDisposed)
            {
                return;
            }

            ReleaseActions();
            _isDisposed = true;

            _fireRequested.Dispose();
            _pauseRequested.Dispose();
            _gamePlayEnabled.Dispose();
            _moveInput.Dispose();
            _selectedProjectile.Dispose();
        }

        /// <summary>
        /// 画面の状態に合わせ、ゲーム入力だけを切り替える。
        /// </summary>
        /// <param name="enabled">プレイ用の入力を受け付けるか</param>
        public void SetGameplayEnabled(bool enabled)
        {
            if (_isDisposed)
            {
                return;
            }

            _gameplayRequested = enabled;
            _gamePlayEnabled.Value = enabled && isActiveAndEnabled && _gameplayMap != null;
            if (GameplayEnabled)
            {
                _gameplayMap.Enable();
            }
            else
            {
                _gameplayMap?.Disable();
                SetMove(Vector2.zero);
            }
        }

        /// <summary>
        /// 新しいゲームでは通常弾を選ぶ。
        /// </summary>
        public void ResetForNewGame()
        {
            if (_isDisposed)
            {
                return;
            }

            SelectProjectile(ProjectileType.Normal);
        }

        /// <summary>
        /// 変化した移動入力を覚える。
        /// </summary>
        /// <param name="context">移動の入力</param>
        private void HandleMove(InputAction.CallbackContext context)
        {
            SetMove(GameplayEnabled ? context.ReadValue<Vector2>() : Vector2.zero);
        }

        /// <summary>
        /// 移動値を更新し、変化を通知する。
        /// </summary>
        /// <param name="value">新しい移動入力</param>
        private void SetMove(Vector2 value)
        {
            _moveInput.Value = value;
        }

        /// <summary>
        /// UIへのクリックを除いて発射を知らせる。
        /// </summary>
        /// <param name="context">発射の入力</param>
        private void HandleFire(InputAction.CallbackContext context)
        {
            if (GameplayEnabled && !IsPointerOverUi())
            {
                _fireRequested.OnNext(Unit.Default);
            }
        }

        /// <summary>
        /// 通常弾を選ぶ。
        /// </summary>
        /// <param name="context">弾を選ぶ入力</param>
        private void HandleNormal(InputAction.CallbackContext context)
        {
            if (GameplayEnabled)
            {
                SelectProjectile(ProjectileType.Normal);
            }
        }

        /// <summary>
        /// 跳弾を選ぶ。
        /// </summary>
        /// <param name="context">弾を選ぶ入力</param>
        private void HandleRicochet(InputAction.CallbackContext context)
        {
            if (GameplayEnabled)
            {
                SelectProjectile(ProjectileType.Ricochet);
            }
        }

        /// <summary>
        /// 範囲弾を選ぶ。
        /// </summary>
        /// <param name="context">弾を選ぶ入力</param>
        private void HandleArea(InputAction.CallbackContext context)
        {
            if (GameplayEnabled)
            {
                SelectProjectile(ProjectileType.Area);
            }
        }

        /// <summary>
        /// 弾の選択を更新し、変化を通知する。
        /// </summary>
        /// <param name="projectile">選択する弾</param>
        private void SelectProjectile(ProjectileType projectile)
        {
            _selectedProjectile.Value = projectile;
        }

        /// <summary>
        /// ポーズの開始・解除の要求を知らせる。
        /// </summary>
        /// <param name="context">ポーズの入力</param>
        private void HandlePause(InputAction.CallbackContext context)
        {
            _pauseRequested.OnNext(Unit.Default);
        }

        /// <summary>
        /// 現在のマウス位置が、操作を受けるUI上にあるか調べる。
        /// </summary>
        private bool IsPointerOverUi()
        {
            var current = EventSystem.current;
            if (current == null || Mouse.current == null)
            {
                return false;
            }

            if (_pointerEventSystem != current || _pointerEvent == null)
            {
                _pointerEventSystem = current;
                _pointerEvent = new PointerEventData(current);
            }

            _pointerEvent.Reset();
            _pointerEvent.position = Mouse.current.position.ReadValue();

            _uiHits.Clear();
            current.RaycastAll(_pointerEvent, _uiHits);

            bool blocked = false;
            foreach (var hit in _uiHits)
            {
                if (hit.module is UnityEngine.UI.GraphicRaycaster)
                {
                    blocked = true;
                    break;
                }
            }

            _uiHits.Clear();
            return blocked;
        }

        /// <summary>
        /// 作成した操作と購読だけを終了する。
        /// </summary>
        private void ReleaseActions()
        {
            if (_isDisposed)
            {
                return;
            }

            _gamePlayEnabled.Value = false;

            if (_moveAction != null)
            {
                _moveAction.performed -= HandleMove;
                _moveAction.canceled -= HandleMove;
            }

            if (_fireAction != null)
            {
                _fireAction.performed -= HandleFire;
            }

            if (_normalAction != null)
            {
                _normalAction.performed -= HandleNormal;
            }

            if (_ricochetAction != null)
            {
                _ricochetAction.performed -= HandleRicochet;
            }

            if (_areaAction != null)
            {
                _areaAction.performed -= HandleArea;
            }

            if (_pauseAction != null)
            {
                _pauseAction.performed -= HandlePause;
            }

            if (_runtimeActions != null)
            {
                _runtimeActions.Disable();
                Destroy(_runtimeActions);
            }

            _runtimeActions = null;
            _gameplayMap = null;
            _systemMap = null;
            _moveAction = null;
            _aimAction = null;
            _fireAction = null;
            _normalAction = null;
            _ricochetAction = null;
            _areaAction = null;
            _pauseAction = null;

            _pointerEventSystem = null;
            _pointerEvent = null;
            _uiHits.Clear();

            SetMove(Vector2.zero);
        }
    }
}
