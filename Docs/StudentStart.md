# 学生配布版：開始状態と実装する場所

Unity Hubでの開き方と当日のチェック項目は、[配布手順と授業開始チェック](StudentDistribution.md)を参照してください。

[12/19の授業資料](Lessons/2026-12-19.md)に、最初の4コマで書くコードと演習があります。

## このプロジェクトの位置づけ

Unity **6000.3.14f1**を使う。講師用完成版はmasterの81dc44a、学生配布版はそこから分けたstudentで管理する。この資料の番号は**実装する順番**で、授業回数やコマ数ではない。

開始時はAssets/TankGame/Scenes/Title.unityを開き、イージーで遊ぶ。入力、画面、通常弾、HP、敵、勝敗、HUD、R3とVContainerの接続は用意してある。新しく作り直したり、Inspectorの参照を外したりしない。

完成版へ戻るときは、先に学生側の変更をコミットしてからmasterへ切り替える。未コミットの変更を持ったまま切り替えると、変更が完成版側にも残ることがある。

## 最初にできること

| 操作・機能 | 開始状態 |
|---|---|
| WASD | ワールドのX・Z方向へ移動できる。車体の回転との接続は12/19の1コマ目で扱う |
| マウス | 床のCollider上で照準でき、砲塔がすぐその方向を向く。水平面との交点と滑らかな回転は12/19の2コマ目で扱う |
| 1・左クリック | 弾の中心が通る線で判定し、通常弾で敵と壊せる壁へダメージを与えられる。弾の半径を含む判定は12/19の3コマ目で扱う |
| 2・左クリック | 遅い弾を撃てるが、壁では反射せず終了する |
| 3・左クリック | 弾種の選択はできる。範囲弾の生成と放物線表示は実装03まで行わない。発射できなければ待ち時間は発生しない |
| 予測線 | 通常弾と跳弾の直線を単色で表示する。跳弾は最初の壁まで |
| Esc・画面のボタン | ポーズ・再開・リトライ・タイトルへ戻る操作ができる |
| 難易度 | イージーは敵が移動・射撃せず、時間制限なし。ノーマルは完成版と同じ敵行動と時間制限がある |

範囲弾の未実装部分は敵も使わない。通常弾で敵をすべて破壊すれば勝利まで進める。

## 実装する場所

ProjectウィンドウでAssets/TankGame/Scriptsを開く。コードの **TODO[実装** と **TODO[12/19** を検索すると対象を見つけられる。以下の関数は名前・引数・戻り値を変えず、開始用の処理を置き換える。開始用のreturnより下へ書き足さない。

| 順番 | ファイルと関数 | 書く内容 | 仕上げたら見える変化 |
|---|---|---|---|
| 01-A | Tanks/TankMath.cs：CalculateMoveDirection | 地面への投影、外積、入力の合成、長さの上限 | カメラの向きに沿い、斜めでも速くなりすぎない移動 |
| 01-B | 同上：RotateTowardsDirection | 今の回転・目標・最大角度から次の回転を求める | 車体と砲塔が設定された速さで向きを変える |
| 02 | Projectiles/ProjectileReflection.cs：TryCalculate | 内積で壁へ向かうか判断し、反射方向と位置補正を返す | 実弾と予測線が同じ壁で反射する |
| 03-A・B | Projectiles/BallisticMath.cs：TryCalculateInitialVelocity、CalculatePosition | 指定時間で届く初速度と、重力を受ける位置を求める | 範囲弾が放物線で飛び、予測線と同じ場所へ着弾する |
| 04-A | Projectiles/ExplosionEffect.cs：SetRadiusのfor文 | ラジアン、sin・cosで円周の座標を求める | 着弾時に地面上へ円が出る |
| 04-B | 同上：Tickのprogress | 経過時間を0～1へ変換する | 円が小さい状態から広がる |
| 04-C | Projectiles/ProjectilePreviewView.cs：ShowAreaのfor文 | 同じ円の計算に中心座標を足す | 発射前にも地面上の攻撃範囲が見える |
| 05-A・B | Combat/DamageService.cs：座標を受け取るApplyAreaDamage | isInsideRadiusへ円内判定、isBlockedへ壁の有無を入れる | 円内へ1回だけダメージを与え、壁の向こうには届かない |
| 06-A | Assets/TankGame/Shaders/PredictionLine.shader：Frag | UVの周期、表示割合、透明度で破線を作る | マテリアルの設定で単色と破線を切り替えられる |
| 06-B | 同上：Frag | 時間と速度をUVへ反映する | 破線の模様が流れる |

03-A・Bは一組で実装する。05-A・Bも一組で実装する。片方だけだと、弾が飛ばない、位置が変わらない、壁越しに当たるなどの途中状態になる。

04では円の表示だけを完成させる。ダメージは05まで発生しない。05が完成した後も、攻撃は着弾時に1回だけ行う。広がる線が敵へ触れたタイミングで攻撃する方式ではない。

## 呼び出される流れ

~~~text
InputAction → GameInputReader → PlayerTankController / PlayerWeaponController
                                      ↓
TankUpdateLoop → 移動・照準 → 発射 → 敵 → 弾 → 勝敗 → 予測表示
                    ↓          ↓        ↓                ↓
                 TankMath  ProjectileSystem        予測経路の計算
                              ↓                         ↓
                 StraightProjectile ← ProjectileReflection → 直線・反射の予測
                   AreaProjectile   ←    BallisticMath    → 放物線の予測
                          ↓
                    着弾時に1回
                 ┌────────┴────────┐
          DamageService       ExplosionEffect
          円内・壁・HP          広がる円の見た目
~~~

予測線と実弾は同じ反射・放物運動の関数を使う。それぞれに違う計算を書かない。予測線は描画するための座標を計算し、ダメージを与えない。Shaderは線の見た目を変え、弾の進路や当たり判定を変更しない。

## あらかじめ用意してある部分

* TankMotor：移動速度・更新時間を使う移動、Rigidbodyへの反映、姿勢の初期化。
* 照準の開始用処理：PlayerTankControllerが床のColliderを使って照準位置を取得する。
* ProjectileCollision：配布直後は弾の中心が通る線で命中を調べる。12/19に球を使う判定へ切り替え、必須課題で命中面の法線を渡す。課題を終えると、次回の跳弾で使える。[12/19の授業資料](Lessons/2026-12-19.md)
* ProjectileReflection.TryCalculateの前半：弾種・壁の種類・反射回数などの条件。
* BallisticMath.ClampTarget：最大射程への制限。実装01のベクトルの長さとつなげて読む。
* ProjectileSystemと各Projectile：生成、寿命、着弾、リストの更新、片付け。
* DamageServiceの対象ループ：自分の除外、同じ対象を2回数えない管理、HPの変更。爆発位置が壁の内部にある場合の除外も残す。
* GameFlowController、CombatSession、CombatRules：画面、HP・敵の再配置、難易度、勝敗。
* R3の通知と購読の終了、VContainerの登録、TankUpdateLoopの更新順、HUDとボタンの参照。
* Shaderの頂点変換と基本色：開始状態から線を描画できる土台。破線と流れだけを追加する。

## 各段階で試す場所

Assets/TankGame/Scenes/StageCheck.unityを開いてイージーを選ぶ。床の丸印は射撃位置と照準位置の目安。詳しい配置は[StageCheck](StageCheck.md)を参照する。

| 仕上げた段階 | 使う区画と見方 |
|---|---|
| 開始時・01 | 区画1で通常弾を撃つ。移動、照準、HP減少を見て、ポーズから再開する |
| 02 | 区画2で壁に当て、予測線と実弾の反射、回数の上限を見る |
| 03 | 区画3で低い壁を越える弾と、高い壁へ途中で当たる弾を見る。この時点では範囲のダメージはない |
| 04 | 区画3・5で着弾前の円と着弾後の円、広がる速さを比べる |
| 05 | 区画5で2体に1回ずつ、区画6で壁のない側だけに当たることを見る |
| 06 | 通常弾・跳弾・範囲弾を切り替え、単色・破線・流れる線を比べる |

StageCheckのノーマルボタンは無効。通常のゲーム全体を遊ぶときはTitleシーンを使う。シーン・Prefab・設定アセットの割り当ては開始状態から変更不要。

既存のゲーム仕様書・弾の説明・ステージの射撃例は**完成後の目標**を説明している。開始状態で使える範囲はこの資料を基準にする。Windowsビルドは今回の準備に含めない。
