# フォルダ構成

ゲーム固有のアセットは`Assets/TankGame/`へ置きます。スクリプトは`Scripts`から機能別に分けます。

```text
TankGame/
├─ Assets/
│  ├─ TankGame/
│  │  ├─ Scripts/
│  │  │  ├─ Composition/
│  │  │  ├─ Game/
│  │  │  ├─ Input/
│  │  │  ├─ Tanks/
│  │  │  ├─ Projectiles/
│  │  │  ├─ Combat/
│  │  │  ├─ Enemies/
│  │  │  ├─ Stage/
│  │  │  ├─ Data/
│  │  │  └─ UI/
│  │  │     ├─ Title/
│  │  │     ├─ Hud/
│  │  │     ├─ Pause/
│  │  │     └─ Result/
│  │  ├─ Input/
│  │  ├─ Scenes/
│  │  ├─ Prefabs/
│  │  │  ├─ UI/
│  │  │  ├─ Tanks/
│  │  │  ├─ Projectiles/
│  │  │  └─ Stage/
│  │  ├─ Data/
│  │  │  ├─ Difficulty/
│  │  │  ├─ Weapons/
│  │  │  └─ Stages/
│  │  ├─ Materials/
│  │  │  ├─ UI/
│  │  │  ├─ Tanks/
│  │  │  ├─ Projectiles/
│  │  │  └─ Stage/
│  │  ├─ Shaders/
│  │  └─ Fonts/
│  ├─ TextMesh Pro/
│  ├─ Scenes/
│  └─ Settings/
├─ Docs/
│  ├─ Specifications/
│  │  └─ GameSpecification.md
│  └─ ProjectStructure.md
├─ Packages/
├─ ProjectSettings/
└─ README.md
```

## スクリプトの置き場所

| フォルダ | 役割・配置する内容 |
|---|---|
| Composition | 必要な担当の生成・接続。シーン開始時の組み立て |
| Game | 難易度、開始・終了・ポーズなどゲーム全体の状態と進行 |
| Input | InputActionの値・操作をゲーム側へ渡す処理 |
| Tanks | 車体の移動、砲塔の照準と回転 |
| Projectiles | 発射、弾の移動・反射・放物運動・終了、予測経路 |
| Combat | 耐久値、ダメージ、範囲攻撃、破壊 |
| Enemies | 敵の巡回・照準・射撃判断。移動や発射の実行は対応する担当へ頼む |
| Stage | ステージの配置、障害物、敵の出現と管理 |
| Data | 設定データの型。難易度・兵装・ステージの定義 |
| UI/Title | タイトルの表示と操作。既存のTitleViewとTitlePresenter |
| UI/Hud | 耐久値・残り時間・弾種などの表示 |
| UI/Pause | ポーズメニューの表示と操作 |
| UI/Result | 勝利・ゲームオーバー画面の表示と操作 |

既存のGameDifficultyは`Scripts/Game/`を使います。既存のタイトルのコードやアセットは移動しません。

## スクリプト以外の置き場所

| フォルダ | 内容 |
|---|---|
| Input | Input Actionsアセット。TankGameInput.inputactions |
| Scenes | ゲームで使用するシーン。タイトルはTitle.unity |
| Prefabs | UI、戦車、弾、ステージ部品のPrefab |
| Data | 設定値を保存したアセット。ScriptableObjectを使う場合もここに置く |
| Materials | シェーダーへ色や模様などの値を設定したマテリアル |
| Shaders | 予測線などに使用するシェーダー |
| Fonts | フォント本体、TMPフォントアセット、ライセンス |

`Scripts/Data`はC#の型、`Assets/TankGame/Data`は設定値を入れたアセットの置き場所です。

## 配置のルール

* Viewへダメージ計算や敵の判断を集めない。
* 移動、反射、放物運動の計算は、小さな関数へ分けて授業で追えるようにする。
* 設定値と処理を分け、同じ速度やダメージの数字を複数箇所へ書かない。
* Editor専用コードが必要になったときは、関連機能の下にEditorフォルダを作る。
* 既存のテンプレート用Scenes・Settings、TMPのリソースは今回移動しない。
* 今回追加する空フォルダには`.gitkeep`を置く。Gitは空フォルダ自体を保存しないため、共有先でも配置場所を残すために使う。
* Unityが参照に使う`.meta`は、対応するフォルダやファイルと一緒に管理する。
