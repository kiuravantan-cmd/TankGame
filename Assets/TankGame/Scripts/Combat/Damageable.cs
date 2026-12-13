using R3;
using UnityEngine;
using UnityEngine.InputSystem.iOS;

namespace TankGame.Combat
{
    /// <summary>
    /// 対象1体のHPと破壊状態を管理する。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Damageable : MonoBehaviour
    {
        [SerializeField, Header("最大HPの取得と対象の区別に使う種類。")]
        private DamageTargetType _targetType;

        /// <summary>
        /// 現在のHP。
        /// </summary>
        private readonly ReactiveProperty<int> _currentHp = new ReactiveProperty<int>(0);

        /// <summary>
        /// HPが0になった対象を通知する。
        /// </summary>
        private readonly Subject<Damageable> _destroyed = new Subject<Damageable>();


        /// <summary>
        /// 最大HPを設定済みか。
        /// </summary>
        private bool _isInitialized;

        /// <summary>
        /// 破壊されたか。
        /// </summary>
        private bool _isDestroyed;

        /// <summary>
        /// ゲーム進行から被弾を許可されているか。
        /// </summary>
        private bool _damageEnabled;

        /// <summary>
        /// 通知元を破棄済みか。
        /// </summary>
        private bool _isDisposed;

        /// <summary>
        /// 対象の種類。
        /// </summary>
        public DamageTargetType TargetType => _targetType;

        /// <summary>
        /// 今回のゲームの最大HP。
        /// </summary>
        public int MaxHp { get; private set; }

        /// <summary>
        /// 現在のHP。
        /// </summary>
        public int CurrentHp => _currentHp.Value;

        /// <summary>
        /// 初期化済みで、まだ破壊されていないか。
        /// </summary>
        public bool IsAlive =>
            !_isDisposed &&
            _isInitialized &&
            !_isDestroyed &&
            _currentHp.Value > 0;

        /// <summary>
        /// 現在ダメージを受けられるか。
        /// </summary>
        public bool CanReceiveDamage => IsAlive && _damageEnabled && isActiveAndEnabled;

        /// <summary>
        /// 現在のHPと、その変化を公開する。
        /// </summary>
        public ReadOnlyReactiveProperty<int> CurrentHpChanged => _currentHp;

        /// <summary>
        /// 破壊されたことを通知する。
        /// </summary>
        public Observable<Damageable> Destroyed => _destroyed;

        /// <summary>
        /// HPと破壊状態を初期化し、対象を表示する。
        /// </summary>
        /// <param name="maxHp">設定データから取得した最大HP。</param>
        /// <returns>初期化できた場合はtrue。</returns>
        public bool Initialize(int maxHp)
        {
            if (_isDisposed || maxHp <= 0)
            {
                return false;
            }

            MaxHp = maxHp;
            _isInitialized = true;
            _isDestroyed = false;
            _damageEnabled = false;

            _currentHp.Value = maxHp;
            gameObject.SetActive(true);

            return true;
        }

        /// <summary>
        /// ゲーム進行に合わせて被弾の受付を切り替える。
        /// </summary>
        /// <param name="enabled">被弾を許可する場合はtrue。</param>
        public void SetDamageEnabled(bool enabled)
        {
            if (_isDisposed)
            {
                return;
            }

            _damageEnabled = enabled;
        }

        /// <summary>
        /// HPを減らし、0になったら破壊する。
        /// </summary>
        /// <param name="damage">与える正のダメージ。</param>
        /// <returns>ダメージを受け付けた場合はtrue。</returns>
        public bool TakeDamage (int damage)
        {
            if (!CanReceiveDamage || damage <= 0)
            {
                return false;
            }

            int nextHp = Mathf.Max(0, _currentHp.Value - damage);
            bool destroyed = nextHp <= 0;

            if (destroyed)
            {
                _isDestroyed = true;
                _damageEnabled = false;

                gameObject.SetActive(false);
            }

            _currentHp.Value = nextHp;

            if (destroyed)
            {
                _destroyed.OnNext(this);
            }

            return true;
        }

        /// <summary>
        /// 自分が所有する通知元を終了する。
        /// </summary>
        private void OnDestroy ()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            
            _destroyed.Dispose();
            _currentHp.Dispose();
        }
    }
}
