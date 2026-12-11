# キーボードとマウスの入力基盤

## この段階でできること

InputActionで移動・照準・発射・弾の選択・ポーズを受け取り、画面に合わせて受付を切り替えます。戦車の移動・砲塔の回転・弾の生成は後続で接続します。

## キー割り当て

| Action Map | Action | 入力 | 内容 |
|---|---|---|---|
| Gameplay | Move | WASD | 移動方向をVector2で取得 |
| Gameplay | Aim | マウス位置 | 画面内のピクセル座標を取得 |
| Gameplay | Fire | 左クリック | 発射の要求と押し続けている状態を取得 |
| Gameplay | SelectNormal | 1 | 通常弾を選択 |
| Gameplay | SelectRicochet | 2 | 跳弾を選択 |
| Gameplay | SelectArea | 3 | 範囲弾を選択 |
| System | Pause | Esc | ポーズの開始・解除 |

設定は`Assets/TankGame/Input/TankGameInput.inputactions`で変更します。数字キーのデバイスパスは`<Keyboard>/1`・`<Keyboard>/2`・`<Keyboard>/3`です。

移動の2DVectorはDigitalで設定しています。W+Dなら(1, 1)を返します。斜め移動の速度をそろえる正規化は、数学の学習として移動担当側で扱います。

## 画面による入力受付

| 画面 | 移動・照準・発射・弾選択 | Esc | UI操作 |
|---|---|---|---|
| タイトル | 停止 | 画面を変えない | 有効 |
| プレイ | 有効 | ポーズへ進む | 有効 |
| ポーズ | 停止 | プレイへ戻る | 有効 |
| 結果 | 停止 | 画面を変えない | 有効 |

Gameplayマップだけを無効にするため、ポーズ中もEscとUI操作は使えます。停止時は移動を(0, 0)、照準の取得値を(0, 0)、発射の押下状態をfalseとして扱います。最後に選んだ弾はポーズ中も保持し、新しい開始・リトライでは通常弾へ戻します。

開始や再開のために押していた左クリックを、発射要求として再送しません。開始後の新しいクリックで発射を通知します。

## 役割と配置

| ファイル | 担当 |
|---|---|
| Scripts/Input/GameInputReader.cs | InputActionを読み、値と操作の通知を渡す |
| Scripts/Composition/GameInputBinding.cs | ScreenChanged・GameStartedと入力を接続し、Escをポーズ処理へ渡す |
| Scripts/Projectiles/ProjectileType.cs | 通常弾・跳弾・範囲弾の種類 |
| Scripts/Input/Editor/GameInputReaderEditor.cs | 実行中の入力値をInspectorへ表示。ビルドには含まれない |
| Scripts/Game/GameFlowController.cs | 画面遷移の判断。InputActionの生成は行わない |

Title.unityのGameFlowオブジェクトへ、GameInputReaderとGameInputBindingを配置済みです。アセットとGameFlowの参照も割り当てています。

元のInput Actionsアセットは直接有効化せず、GameInputReaderが実行時のコピーを作ります。既存のEventSystemが使うUI入力は変更しません。無効化時に購読とコピーを終了し、再有効化時に作り直します。

GameFlowControllerを無効にした場合もScreenChangedで入力の停止を知らせます。ゲーム入力の受付を任意の場所から増減させず、通常はGameInputBindingへ任せます。

## 後続の処理が使う値と通知

| API | 型 | 使い方 |
|---|---|---|
| GameplayEnabled | bool | ゲーム操作を受け付けるか |
| MoveInput | Vector2 | 移動方向。速度やdeltaTimeはまだ掛けていない |
| AimScreenPosition | Vector2 | マウスの画面座標。地面上の座標への変換は照準担当で行う |
| IsFireHeld | bool | 発射ボタンを押し続けているか。UI上ではfalse |
| SelectedProjectile | ProjectileType | 発射する弾の種類。接続時に現在値も読む |
| MoveChanged | Action<Vector2> | 移動入力が変わったとき。受付停止時のゼロも通知 |
| FireRequested | Action | 新しく左クリックしたとき。発射間隔や弾の生成は発射担当が判断 |
| ProjectileChanged | Action<ProjectileType> | 選択する弾が変わったとき |

通知を購読する担当は、無効化や破棄のタイミングで購読を外します。入力基盤にはUpdateやFixedUpdateを追加していません。今後の移動や発射間隔は、ゲーム側の更新管理へ接続します。

IsFireHeldは連射を実装する場合に使えます。現時点では押下状態の取得までで、連射の仕様は確定していません。

## UIクリックによる誤射を防ぐ

左クリックはUIとゲームの両方へ届きます。発射を通知する前に、現在のマウス位置でEventSystem.RaycastAllを行い、GraphicRaycasterが検出したUI上なら発射を通知しません。押し続けている状態を読む場合も、現在の位置で調べます。

InputActionのコールバックでは前のフレームの情報になり得るため、IsPointerOverGameObjectは使いません。HUDの装飾や文字に不要なRaycast Targetを付けると、そこでも射撃できなくなるため注意します。

## 戦車を配置する前の確認方法

1. Title.unityでPlayを押し、HierarchyのGameFlowを選ぶ。
2. GameInputReaderのInspectorにある「実行中の入力」を見る。
3. タイトルでは、ゲーム入力の受付がオフであることを見る。
4. 難易度を選び、Gameビューをクリックしてフォーカスを当てる。
5. WASD・マウス移動・左クリック・1～3で値が変わることを見る。
6. Escでポーズを開き、ゲーム入力の受付と移動・発射が停止することを見る。
7. Escで再開し、入力が戻ることを見る。
8. ポーズボタン上のクリックは発射として扱われないことを見る。

値の表示はEditorの確認用です。ゲーム画面へ確認用の表示やキー操作は追加していません。
