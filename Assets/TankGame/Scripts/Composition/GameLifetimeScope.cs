using TankGame.Game;
using TankGame.Input;
using UnityEngine;
using VContainer;
using VContainer.Unity;


namespace TankGame.Composition
{
    /// <summary>
    /// シーンで使用する参照と接続処理を登録する。
    /// </summary>
    public sealed class GameLifetimeScope : LifetimeScope
    {
        /// <summary>
        /// シーンに配置した画面とゲーム進行の管理。
        /// </summary>
        [SerializeField]
        private GameFlowController _gameFlow;

        /// <summary>
        /// シーンに配置した入力の受け取り。
        /// </summary>
        [SerializeField]
        private GameInputReader _input;

        /// <summary>
        /// 既存のコンポーネントと接続処理を登録する。
        /// </summary>
        /// <param name="builder">登録先のコンテナ構成。</param>
        protected override void Configure(IContainerBuilder builder)
        {
            if (_gameFlow == null || _input == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("GameLifetimeScopeのGame FlowとInputを割り当ててください。");
#endif
                return;
            }

            builder.RegisterInstance(_gameFlow);
            builder.RegisterInstance(_input);

            builder.RegisterEntryPoint<GameInputBinding>(Lifetime.Scoped);
        }
    }
}
