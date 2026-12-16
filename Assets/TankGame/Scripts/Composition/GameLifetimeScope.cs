using System;
using TankGame.Combat;
using TankGame.Data;
using TankGame.Game;
using TankGame.Input;
using TankGame.Projectiles;
using TankGame.Projectiles.Prediction;
using TankGame.Stage;
using TankGame.Tanks;
using TankGame.UI.Hud;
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
        [SerializeField, Header(" シーンに配置した画面とゲーム進行の管理。")]
        private GameFlowController _gameFlow;

        [SerializeField, Header("シーンに配置した入力の受け取り。")]
        private GameInputReader _input;

        [SerializeField, Header("ゲーム全体で使用する設定。")]
        private GameSettings _settings;

        [SerializeField, Header("シーンに配置したステージの参照。")]
        private CombatStageView _stage;

        [SerializeField, Header("ゲームを映すカメラ。")]
        private Camera _gameplayCamera;

        [SerializeField, Header("シーンに配置したプレイ画面")]
        private PlayView _playView;

        [SerializeField, Header("シーンに配置した予測線の表示。")]
        private ProjectilePreviewView _projectilePreviewView;

        /// <summary>
        /// コンポーネントとゲーム処理を登録する。
        /// </summary>
        /// <param name="builder">登録先のコンテナ構成。</param>
        protected override void Configure (IContainerBuilder builder)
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

            if (_settings == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("GameLifetimeScopeのGame Settingsを割り当ててください。");
#endif
                return;
            }

            builder.RegisterInstance(_settings);

            if (_stage == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("GameLifetimeScopeのStage Viewを割り当ててください。");
#endif
                return;
            }

            builder.RegisterInstance(_stage);
            builder.Register<DamageService>(Lifetime.Scoped);

            // AsSelf()は、後でHUDなどへ`CombatSession`を注入し、EnemyCountChangedを購読できるようにする指定です。
            builder.RegisterEntryPoint<CombatSession>(Lifetime.Scoped).AsSelf();

            if (_gameplayCamera == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("GameLifetimeScopeのGameplay Cameraを割り当ててください。");
#endif
                return;
            }

            builder.RegisterInstance(_gameplayCamera);

            builder.RegisterEntryPoint<PlayerTankController>(Lifetime.Scoped).AsSelf();
            builder.RegisterEntryPoint<ProjectileSystem>(Lifetime.Scoped).AsSelf();
            builder.RegisterEntryPoint<PlayerWeaponController>(Lifetime.Scoped).AsSelf();

            builder.RegisterEntryPoint<EnemyTankController>(Lifetime.Scoped).AsSelf();
            builder.RegisterEntryPoint<CombatRules>(Lifetime.Scoped).AsSelf();
            builder.RegisterEntryPoint<TankUpdateLoop>(Lifetime.Scoped);

            if (_playView == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError("GameLifetimeScopeのPlay Viewを割り当ててください。");
#endif
                return;
            }


            builder.RegisterInstance(_playView);
            builder.RegisterEntryPoint<PlayPresenter>(Lifetime.Scoped);

            if (_projectilePreviewView == null)
            {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
                Debug.LogError(
                    "GameLifetimeScopeのProjectile Preview Viewを割り当ててください。");
#endif
                return;
            }

            builder.RegisterInstance(_projectilePreviewView);
            builder.RegisterEntryPoint<ProjectilePreviewController>(Lifetime.Scoped).AsSelf();
        }
    }
}
