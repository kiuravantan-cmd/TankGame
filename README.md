# TankGame

数学・物理・シェーダーを学ぶための、タンクを操作して敵を破壊するゲームです。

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

1. このリポジトリを取得する。
2. Unity Hubから、`Assets`・`Packages`・`ProjectSettings`があるフォルダを追加する。
3. Unity 6000.3.14f1で開き、パッケージとアセットの読み込みを待つ。
4. `Assets/TankGame/Scenes/Title.unity`を開き、Playを押す。

## 現在できる画面操作

* タイトルのイージー・ノーマルを押すと、選んだ難易度でプレイ画面へ進みます。
* プレイ画面のポーズ、またはEscで一時停止します。再開またはEscで戻れます。
* ポーズと結果画面から、同じ難易度でリトライするか、タイトルへ戻れます。
* タイトルのゲーム終了は、EditorではPlayの停止、実行ファイルではアプリケーションの終了です。

現在は同じシーン内でCanvasを切り替えます。戦車・弾・敵・時間制限による自動の決着は、後続の実装で接続します。

結果画面を試す場合は、Play中にHierarchyの`GameFlow`を選び、GameFlowControllerのコンポーネントメニューから`画面確認`を選んでください。勝利・自機破壊・時間切れを表示できます。時間切れはノーマルでのみ受け付けます。

リトライではGameStartedを通知します。今後追加する戦車・敵・弾・タイマーなどは、この通知を受けて初期化する構成にします。

## 現在できるゲーム入力

WASD、マウス位置、左クリック、1・2・3による弾の選択をInputActionで受け取ります。プレイ中だけ有効にし、ポーズ・結果・タイトルでは停止します。UI上のクリックでは発射要求を送りません。

戦車・床・障害物のPrefabを用意しています。移動・発射と、ゲーム開始時の配置は後続で実装します。今はGameFlowのGameInputReaderを選び、Inspectorの「実行中の入力」で値を確認できます。キーを試すときはGameビューへフォーカスを当てます。

## 資料

* [ゲーム仕様書](Docs/Specifications/GameSpecification.md)
* [講師側の実装計画](Docs/TeacherImplementationPlan.md)
* [フォルダ構成と配置のルール](Docs/ProjectStructure.md)
* [画面遷移とゲーム処理の接続方法](Docs/ScreenFlow.md)
* [入力基盤と操作の確認方法](Docs/InputFoundation.md)
* [戦車・床・障害物のPrefab](Docs/PrefabFoundation.md)
* [Googleスプレッドシートの仕様書](https://docs.google.com/spreadsheets/d/1F_xcyzCk9qehDj0G52ChOWFmoWeWvUnCXmEUYArBWac/edit)

ローカルの仕様書では、確定・案・未決定を区別しています。仕様を変更した場合は、該当する資料の内容もそろえます。

## Gitで管理するもの

* `Assets/`と、その中の`.meta`ファイル
* `Packages/`と`ProjectSettings/`
* `Docs/`、`README.md`、`.gitignore`

`Library/`、`Temp/`、`Logs/`、`UserSettings/`などの生成物は管理しません。アセットを移動・改名するときは、参照を保つためUnityのProjectウィンドウで操作してください。

## フォント

日本語表示にNoto Sans CJK JPを使用します。ライセンスは`Assets/TankGame/Fonts/OFL.txt`を参照してください。フォント本体とライセンスを合わせて管理します。

