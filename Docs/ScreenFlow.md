# 画面遷移

## 起動するシーン

`Assets/TankGame/Scenes/Title.unity`を使います。この段階ではシーンを読み替えず、同じシーン内で各画面の表示を切り替えます。

```text
タイトル
  イージー／ノーマルを選ぶ → プレイ
  ゲーム終了 → アプリケーションを終了

プレイ
  ポーズボタン／Esc → ポーズ
  勝利・自機破壊・時間切れの通知 → 結果

ポーズ
  再開／Esc → 同じゲームを再開
  リトライ → 同じ難易度で新しく開始
  タイトルへ戻る → タイトル

結果
  リトライ → 同じ難易度で新しく開始
  タイトルへ戻る → タイトル
```

## 画面と担当

| オブジェクト・クラス | 役割 |
|---|---|
| GameFlow / GameFlowController | 難易度と現在の画面を保持し、各画面を切り替える |
| TitleScreen / TitleView・TitlePresenter | 難易度の選択とゲーム終了 |
| PlayScreen / PlayView | 難易度の表示とポーズ操作 |
| PauseScreen / PauseView | 再開、リトライ、タイトルへ戻る |
| ResultScreen / ResultView | 結果・理由の表示、リトライ、タイトルへ戻る |
| EventSystem | Input SystemでマウスとキーボードのUI操作を処理する |

Viewはボタン操作をイベントで知らせます。画面を進める判断はGameFlowControllerが担当します。各画面のCanvasは`Assets/TankGame/Prefabs/UI/`にPrefabとして保存しています。

## 戦闘処理を追加する際の入口

GameFlowControllerは次のイベントを公開しています。今後の組み立て担当で、ゲームの処理を接続します。

| イベント | 通知されるとき | 接続する処理 |
|---|---|---|
| GameStarted(GameDifficulty) | タイトルからの開始とリトライ | 自機・敵・障害物・弾・タイマーなどを初期化し、難易度を適用 |
| ScreenChanged(GameScreenState) | 表示画面が切り替わる | Playingのときだけ、移動・射撃などのゲーム操作を受け付ける |
| GameFinished(GameOutcome) | プレイ中の結果を最初に確定したとき | 戦闘側の終了処理 |
| TitleReturned() | タイトルの表示時 | ゲーム側のオブジェクトと状態を片付ける。接続直後の呼び出しにも対応できる形にする |

GameStartedはリトライのたびに通知します。購読側は、前のゲームを片付けて新しく開始できるようにします。ゲーム開始・結果表示の途中で、これらの購読側から別の画面遷移を重ねて呼ばないようにします。

決着したときは、参照を受け取ったGameFlowControllerの関数を呼びます。

```csharp
// 敵の破壊など、勝利条件を満たした場合。
gameFlow.FinishGame(GameOutcome.Victory);

// 自機が破壊された場合。
gameFlow.FinishGame(GameOutcome.PlayerDestroyed);

// ノーマルで時間切れになった場合。
gameFlow.FinishGame(GameOutcome.TimeExpired);
```

この例は呼び出す側の処理に合わせて1つを選びます。3行続けて実行するコードではありません。型の名前空間は`TankGame.Game`です。

FinishGameはプレイ中だけ受け付け、結果が出た後の重複した通知は無視します。イージーでは時間切れの通知も無視します。同じ更新内で勝敗条件が重なった場合の優先順位はまだ未決定のため、後続の勝敗判定担当で条件をまとめて選び、1つの結果を渡します。

## ポーズと時間

* ポーズと結果の表示中はTime.timeScaleを0にする。
* 再開・リトライ・タイトルへ戻るときは、停止前の値へ戻す。
* この担当を無効にした場合も、この担当が止めた時間を戻す。
* EscのInputActionとUIは、ゲーム時間が止まっていても操作できる。
* Time.timeScaleを止めただけでは入力や非スケール時間の処理は止まらない。後続の入力はCurrentScreenまたはScreenChangedを使って受付を制限する。

入力はGameInputReaderとGameInputBindingへまとめています。EscはSystemマップ、移動・照準・射撃・弾選択はGameplayマップで受け付けます。詳しくは[入力基盤](InputFoundation.md)を参照してください。

## 戦闘実装前に結果を試す方法

1. Title.unityでPlayを押す。
2. タイトルで難易度を選ぶ。
3. HierarchyでGameFlowを選ぶ。
4. InspectorのGameFlowControllerのコンポーネントメニューを開く。
5. `画面確認/勝利を表示`、`画面確認/自機破壊を表示`、`画面確認/時間切れを表示`から選ぶ。
6. 結果のリトライと、タイトルへ戻る操作を試す。

時間切れはノーマルで試します。確認用メニューはEditorだけにあり、実行ファイルには含めません。
