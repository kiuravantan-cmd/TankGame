# TankGame

数学・物理・シェーダーを学ぶための、タンクを操作して敵を破壊するゲームです。

## 学生配布版の開始状態

このstudentブランチでは、数学・物理・シェーダーで書く箇所をTODOとして整理しています。入力と画面操作、移動・照準の開始用処理、通常弾、HPと勝敗は動く状態です。

**最初に[開始状態と実装する場所](Docs/StudentStart.md)を読んでください。** 以下のゲーム説明と既存の技術資料は完成後の動作を含みます。開始状態では跳弾は反射せず、範囲弾は発射せず、線は単色です。講師用完成版はmasterの81dc44aに残しています。

## 開発環境

| 項目 | バージョン・設定 |
|---|---|
| Unity Editor | 6000.3.14f1 |
| 描画 | Universal Render Pipeline 17.3.0 |
| 入力 | Input System 1.19.0。Active Input HandlingはInput System Package |
| UI | uGUI、TextMeshProUGUI |
| Unityのファイル形式 | Visible Meta Files、Force Text |

Unityの正確なバージョンは`ProjectSettings/ProjectVersion.txt`、パッケージは`Packages/manifest.json`と`Packages/packages-lock.json`で管理します。

## 開き方

配布ZIPを展開し、`Assets`・`Packages`・`ProjectSettings`があるフォルダーをUnity Hubへ追加します。Unity 6000.3.14f1で開き、`Assets/TankGame/Scenes/Title.unity`を再生してイージーを選びます。授業ごとの準備は[配布手順と授業開始チェック](Docs/StudentDistribution.md)を参照してください。

## 現在できる画面操作

* タイトルのイージー・ノーマルを押すと、選んだ難易度でプレイ画面へ進みます。
* プレイ画面のポーズ、またはEscで一時停止します。再開またはEscで戻れます。
* ポーズと結果画面から、同じ難易度でリトライするか、タイトルへ戻れます。
* タイトルのゲーム終了は、EditorではPlayの停止、実行ファイルではアプリケーションの終了です。

現在は同じシーン内でCanvasを切り替えます。自機の移動・照準、3種類の弾、HPと破壊、難易度別の敵行動・制限時間・自動の勝敗判定を接続済みです。イージーの敵は移動・射撃せず、時間制限もありません。ノーマルでは敵が巡回し、自機が見えると通常弾を撃ちます。制限時間の初期値は120秒です。

結果画面を試す場合は、Play中にHierarchyの`GameFlow`を選び、GameFlowControllerのコンポーネントメニューから`画面確認`を選んでください。勝利・自機破壊・時間切れを表示できます。時間切れはノーマルでのみ受け付けます。

敵をすべて破壊すると勝利、自機破壊またはノーマルの時間切れで敗北です。同時に起きた場合は、自機破壊・敵の全滅・時間切れの順に判定します。リトライでは自機と敵の位置・向き・HP、障害物のHPと表示、残敵数、制限時間、巡回先、弾と発射待ち時間を初期化します。HUDにはHP・残敵数・時間・弾種・発射待ち時間を表示します。イージーの時間表示は∞です。選択した弾の予測経路と、範囲弾の着弾範囲を表示します。カメラは65度に傾けています。

## 現在できるゲーム入力

WASD、マウス位置、左クリック、1・2・3による弾の選択をInputActionで受け取ります。プレイ中だけ有効にし、ポーズ・結果・タイトルでは停止します。UI上のクリックでは発射要求を送りません。

WASDで移動し、マウスが指す方向へ砲塔を回転します。1キーで通常弾、2キーで跳弾を選び、左クリック1回で1発撃ちます。跳弾は破壊不可能な障害物で反射します。3キーの範囲弾は放物線で飛び、着弾時に円内へ1回だけダメージを与えます。GameFlowのGameInputReaderを選ぶと、Inspectorの「実行中の入力」で値を確認できます。キーを試すときはGameビューへフォーカスを当てます。

## 資料

* [ゲーム仕様書](Docs/Specifications/GameSpecification.md)
* [講師側の実装計画](Docs/TeacherImplementationPlan.md)
* [数学・物理の講義計画](Docs/MathPhysicsTeachingPlan.md)
* [授業用ステージの配置と試し方](Docs/TeachingStage.md)
* [数学・物理の動作確認用シーン](Docs/StageCheck.md)
* [フォルダ構成と配置のルール](Docs/ProjectStructure.md)
* [画面遷移とゲーム処理の接続方法](Docs/ScreenFlow.md)
* [入力基盤と操作の確認方法](Docs/InputFoundation.md)
* [戦車・床・障害物のPrefab](Docs/PrefabFoundation.md)
* [通常弾・跳弾・範囲弾の処理](Docs/Projectiles.md)
* [敵の行動・制限時間・勝敗判定](Docs/EnemyAndCombatRules.md)
* [Googleスプレッドシートの仕様書](https://docs.google.com/spreadsheets/d/1F_xcyzCk9qehDj0G52ChOWFmoWeWvUnCXmEUYArBWac/edit)

ローカルの仕様書では、確定・案・未決定を区別しています。仕様を変更した場合は、該当する資料の内容もそろえます。

## Gitで管理するもの

* `Assets/`と、その中の`.meta`ファイル
* `Packages/`と`ProjectSettings/`
* `Docs/`、`README.md`、`.gitignore`

`Library/`、`Temp/`、`Logs/`、`UserSettings/`などの生成物は管理しません。アセットを移動・改名するときは、参照を保つためUnityのProjectウィンドウで操作してください。

## フォント

日本語表示にNoto Sans CJK JPを使用します。ライセンスは`Assets/TankGame/Fonts/OFL.txt`を参照してください。フォント本体とライセンスを合わせて管理します。
