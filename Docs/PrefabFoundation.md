# 戦車・床・障害物のPrefab

## 保存場所

| Prefab | 保存先 | 色・用途 |
|---|---|---|
| PlayerTank | Assets/TankGame/Prefabs/Tanks/PlayerTank.prefab | 青色の自機 |
| EnemyTank | Assets/TankGame/Prefabs/Tanks/EnemyTank.prefab | 赤色の敵 |
| Ground | Assets/TankGame/Prefabs/Stage/Ground.prefab | 床 |
| DestructibleObstacle | Assets/TankGame/Prefabs/Stage/DestructibleObstacle.prefab | 茶色の破壊可能な障害物 |
| IndestructibleObstacle | Assets/TankGame/Prefabs/Stage/IndestructibleObstacle.prefab | 灰色の破壊不可能な障害物 |

マテリアルはAssets/TankGame/Materials/TanksとStageへ保存しています。形状と寸法は教材用の仮値です。

## 戦車の構成

```text
PlayerTank / EnemyTank
├─ BodyPivot
│  └─ BodyVisual
└─ TurretPivot
   ├─ TurretVisual
   ├─ BarrelVisual
   └─ Muzzle
```

ルートのTankViewにはRigidbody・BodyPivot・TurretPivot・Muzzleを割り当てています。前方向はローカル+Zです。車体と砲塔のPivotは兄弟なので、別々の方向へ回転できます。

Rigidbodyは重力なし・動的で、Y位置と全軸の物理回転を固定しています。回転は今後追加する処理から子のPivotを操作します。BoxColliderはルートに1つだけ配置し、Visual側にはColliderを付けていません。

## 床と障害物

床は20×20、上面はルート位置のY=0です。障害物は幅2・高さ2・奥行2で、底面がルート位置のY=0になります。ルートのScaleはすべて1です。

障害物のObstacleViewには、それぞれDestructibleとIndestructibleを設定しています。破壊可能な障害物はDamageableを持ち、CombatSessionでHPを初期化します。授業用ステージではシーン上のインスタンスのVisualとBoxColliderを同じ寸法へ調整しています。

## レイヤー

Ground、Tank、DestructibleObstacle、IndestructibleObstacle、Projectileを追加しました。各Prefabと子へ対応するレイヤーを設定しています。Tankと床・両障害物の衝突は有効です。Projectileは後続の弾実装で使用します。

## 配置

ProjectウィンドウからPrefabをSceneへドラッグして配置できます。床のルートをY=0に置いた場合、戦車と障害物のルートもY=0にします。

TitleシーンのCombatStageへ配置しています。授業用の初期位置・壁の寸法・巡回範囲は[授業用ステージの配置と試し方](TeachingStage.md)を参照してください。ゲーム開始とリトライで位置・HPなどを初期化します。

## 確認済みの内容

* 5種類のPrefabを保存後に読み直し、Missing Scriptがないこと。
* 戦車の4つの参照と、Muzzleの前方向。
* 各PrefabのColliderが1つであること。
* 障害物の種類、レイヤー、URPマテリアルの割り当て。
* Tankと床・両障害物の衝突が有効であること。
