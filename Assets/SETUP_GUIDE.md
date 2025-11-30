# ゲームセットアップガイド

このガイドでは、作成したスクリプトを使ってゲームをセットアップする手順を説明します。

## クイックセットアップ（自動）✨ 推奨

Unityエディタのメニューから以下を実行すると、**完全自動でセットアップ**が行われます：

1. **Unityエディタのメニュー** → **Game Setup** → **Setup Game Scene** を選択
2. これにより以下が**完全自動**で設定されます：
   - ✅ タグの作成（Player, Enemy, Bullet）
   - ✅ プレハブの作成と設定（BulletPrefab, EnemyPrefab）
   - ✅ プレイヤーの設定（PlayerController、BulletPrefab、Camera、FirePoint）
   - ✅ GameManagerの設定（EnemyPrefab、PlayerController、UI要素すべて）
   - ✅ UIの作成（Canvas、ScoreText、HealthText、GameOverText）

**完了！** これでゲームをすぐにプレイできます。Playボタンを押して開始してください。

**注意**: もし何か設定が不足している場合は、Inspectorで手動設定も可能です。

---

## 手動セットアップ（詳細）

## 1. プレハブの作成

### 弾のプレハブ（BulletPrefab）

1. Hierarchyで `BulletPrefab` を選択
2. Inspectorで以下を設定：
   - **Tag**: "Bullet" に設定（Tagが存在しない場合は作成）
   - **Scale**: (0.2, 0.2, 0.2) に設定（小さくする）
3. **Bullet.cs** スクリプトをアタッチ
4. **Rigidbody** コンポーネントを追加（自動で追加される場合あり）
   - Use Gravity: **false**
   - Is Kinematic: **false**
5. **Sphere Collider** を確認（既に存在）
   - Is Trigger: **true** にチェック
6. Projectウィンドウで `Assets/Prefabs` フォルダを作成（存在しない場合）
7. `BulletPrefab` を `Assets/Prefabs` にドラッグしてプレハブ化

### 敵のプレハブ（EnemyPrefab）

1. Hierarchyで `EnemyPrefab` を選択
2. Inspectorで以下を設定：
   - **Tag**: "Enemy" に設定（Tagが存在しない場合は作成）
   - **Scale**: (1, 1, 1) のまま
3. **Enemy.cs** スクリプトをアタッチ
4. **Rigidbody** コンポーネントを追加（自動で追加される場合あり）
   - Use Gravity: **true**
5. **Capsule Collider** を確認（既に存在）
   - Is Trigger: **false**（物理衝突を有効にする）
6. `EnemyPrefab` を `Assets/Prefabs` にドラッグしてプレハブ化

### EnemyData の作成（オプション）

1. Projectウィンドウで右クリック → **Create → Game → Enemy Data**
2. 名前を `DefaultEnemyData` に変更
3. Inspectorでパラメータを調整：
   - Max HP: 3
   - Move Speed: 3
   - Damage: 10
   - Score Value: 10
4. 敵のプレハブの `Enemy` コンポーネントの `Enemy Data` フィールドに、このアセットをドラッグ

## 2. プレイヤーの設定

1. Hierarchyで `Player` を選択
2. **PlayerController.cs** スクリプトをアタッチ
   - CharacterControllerが自動で追加されます
3. Inspectorで以下を設定：
   - **Player Camera**: `Main Camera` をドラッグ
   - **Bullet Prefab**: `Assets/Prefabs/BulletPrefab` をドラッグ
   - **Fire Point**: `Main Camera` のTransformをドラッグ（または自動設定）
   - **Move Speed**: 5
   - **Mouse Sensitivity**: 2
   - **Max HP**: 100

## 3. カメラの設定

1. `Main Camera` は既に `Player` の子オブジェクトになっています
2. 位置を確認：
   - Local Position: (0, 0.5, 0) が推奨

## 4. GameManagerの設定

1. Hierarchyで `GameManager` を選択
2. **GameManager.cs** スクリプトをアタッチ
3. Inspectorで以下を設定：
   - **Enemy Prefab**: `Assets/Prefabs/EnemyPrefab` をドラッグ
   - **Player Controller**: `Player` の `PlayerController` コンポーネントをドラッグ
   - **Spawn Interval**: 2
   - **Spawn Distance**: 10
   - **Spawn Height**: 1（地面の上にスポーン）

## 5. UIの設定

### Canvasの作成

1. Hierarchyで右クリック → **UI → Canvas**
2. Canvasの設定：
   - Render Mode: **Screen Space - Overlay**
   - Canvas Scaler → UI Scale Mode: **Scale With Screen Size**
   - Reference Resolution: (1920, 1080)

### スコア表示（ScoreText）

1. Canvasの子として右クリック → **UI → Text - TextMeshPro**
2. 名前を `ScoreText` に変更
3. RectTransformの設定：
   - Anchor: Top-Left
   - Position: (50, -50, 0)
4. TextMeshProの設定：
   - Text: "Score: 0"
   - Font Size: 36
   - Alignment: Left
5. GameManagerの **Score Text** フィールドにドラッグ

### HP表示（HealthText）

1. Canvasの子として右クリック → **UI → Text - TextMeshPro**
2. 名前を `HealthText` に変更
3. RectTransformの設定：
   - Anchor: Top-Right
   - Position: (-50, -50, 0)
4. TextMeshProの設定：
   - Text: "HP: 100 / 100"
   - Font Size: 36
   - Alignment: Right
5. GameManagerの **Health Text** フィールドにドラッグ

### ゲームオーバー表示（GameOverText）

1. Canvasの子として右クリック → **UI → Text - TextMeshPro**
2. 名前を `GameOverText` に変更
3. RectTransformの設定：
   - Anchor: Center
   - Position: (0, 0, 0)
4. TextMeshProの設定：
   - Text: "Game Over\nPress R to Restart"
   - Font Size: 48
   - Alignment: Center
   - Color: Red
5. **GameObjectを非アクティブにする**（Inspectorの左上のチェックを外す）
6. GameManagerの **Game Over Text** フィールドにドラッグ

## 6. 地面の設定

1. `Ground` オブジェクトを確認
2. 必要に応じてマテリアルを設定（見やすくするため）

## 7. Tagの設定

以下のTagが存在しない場合は作成してください：

1. Edit → Project Settings → Tags and Layers
2. 以下のTagを追加：
   - **Player**
   - **Enemy**
   - **Bullet**（オプション）

## 8. テスト

1. Playボタンを押してゲームを開始
2. 操作確認：
   - **W/A/S/D**: 移動
   - **マウス**: 視点操作
   - **左クリック**: 射撃
   - **Rキー**: リスタート（ゲームオーバー時）

## トラブルシューティング

- **弾が発射されない**: BulletPrefabがPlayerControllerに設定されているか確認
- **敵がスポーンしない**: EnemyPrefabがGameManagerに設定されているか確認
- **UIが表示されない**: CanvasとTextMeshProが正しく設定されているか確認
- **プレイヤーが動かない**: CharacterControllerがアタッチされているか確認
- **敵が動かない**: EnemyのTagが"Enemy"に設定されているか確認

## 完成！

これでゲームが動作するはずです。敵が2秒ごとにスポーンし、プレイヤーは移動・射撃・視点操作ができます。

