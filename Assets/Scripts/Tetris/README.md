# テトリスゲーム - Unity 6実装

完全に動作するテトリスゲームのUnity実装です。外部アセット不要で、Unityの標準機能のみで実装されています。

## 特徴

- **完全なテトリス実装**: 7種類のテトリミノ、回転、ホールド、ライン消去などの基本機能を実装
- **7-Bagランダマイザ**: 公平なランダマイズシステム
- **SRS風回転システム**: 壁蹴り機能を含む回転システム
- **DAS/ARR対応**: キー押しっぱなし時の自動移動機能
- **ロックディレイ**: 接地後の猶予時間
- **スコアシステム**: ライン消去数に応じたスコア加算
- **レベルシステム**: ライン数に応じてレベルアップ、落下速度が上昇

## 操作方法

- **← / →**: 左右移動（押しっぱなしで自動連続移動）
- **↓**: ソフトドロップ（押下中は落下速度が上昇）
- **Z**: 左回転（反時計回り）
- **X**: 右回転（時計回り）
- **Space**: ハードドロップ（瞬時に落下）
- **C**: ホールド（現在のピースをホールド、1ターン1回まで）
- **Esc**: ポーズ/再開

## プロジェクト構造

```
Assets/Scripts/Tetris/
├── Core/                    # コアゲームロジック
│   ├── CellState.cs        # セル状態のenum
│   ├── GameState.cs        # ゲーム状態のenum
│   ├── TetrisBoard.cs      # 盤面管理クラス
│   ├── TetrisGameManager.cs # ゲーム全体の管理クラス
│   └── TetrominoType.cs    # テトリミノ種類のenum
├── Controller/              # コントローラー
│   ├── TetrisHoldController.cs    # ホールド機能
│   ├── TetrisInputHandler.cs      # 入力処理
│   ├── TetrisRandomizer.cs        # 7-Bagランダマイザ
│   └── TetrominoController.cs     # ピース操作
├── Data/                    # データ定義
│   └── TetrominoData.cs    # テトリミノデータ（ScriptableObject）
├── Editor/                  # エディタースクリプト
│   └── TetrominoDataGenerator.cs  # テトリミノデータ生成ツール
├── UI/                      # UI関連
│   ├── NextPieceView.cs    # Next/Hold表示
│   └── TetrisUIController.cs     # UI管理
└── Visual/                  # 視覚表現
    ├── BlockView.cs        # ブロック表示
    └── BoardRenderer.cs    # 盤面描画
```

## セットアップ手順

詳細なセットアップ手順は [SCENE_SETUP.md](SCENE_SETUP.md) を参照してください。

### クイックセットアップ

1. **テトリミノデータの生成**
   - Unityメニュー: `Tetris > Generate Tetromino Data`
   - `Assets/Scripts/Tetris/Data/Resources/` に7種類のデータが生成されます

2. **シーンの作成**
   - 新しいシーンを作成
   - セットアップガイドに従ってGameObjectを配置

3. **Prefabの作成**
   - ブロック用のImage Prefabを作成
   - BlockViewコンポーネントを追加

4. **参照の設定**
   - TetrisGameManagerのTetromino Data Arrayに7種類のデータを設定
   - その他の参照を設定

## アーキテクチャ

### 主要クラスの役割

#### TetrisGameManager
- ゲーム全体の状態管理（Title/Playing/Paused/GameOver）
- スコア、レベル、ライン数の管理
- ピース生成、ライン消去、ゲームオーバー判定

#### TetrisBoard
- 10x20（+バッファ行）のグリッド管理
- ブロック配置、ライン消去、衝突判定

#### TetrominoController
- 現在のピースの位置・回転状態の管理
- 移動、回転、ハードドロップ
- ロックディレイの管理

#### TetrisInputHandler
- キーボード入力の処理
- DAS/ARRの実装
- コールバック関数を通じて操作を通知

#### TetrisRandomizer
- 7-Bagランダマイザの実装
- 次のピースキューを管理

#### BoardRenderer
- 盤面の視覚表現
- 現在のピースの表示

#### TetrisUIController
- UI要素の更新（スコア、レベル、ライン数、Next、Hold）

### 依存関係

```
TetrisGameManager
  ├─ TetrisBoard (独立)
  ├─ TetrominoController → TetrisBoard
  ├─ TetrisRandomizer (独立)
  ├─ TetrisHoldController (独立)
  ├─ TetrisInputHandler → コールバック経由
  ├─ BoardRenderer → TetrisBoard, TetrominoController
  └─ TetrisUIController → TetrisGameManager, TetrisRandomizer, TetrisHoldController
```

## ゲームルール

### スコアシステム

- **1行消去**: 100 × レベル
- **2行消去**: 300 × レベル
- **3行消去**: 500 × レベル
- **4行消去（Tetris）**: 800 × レベル
- **ソフトドロップ**: 1マスにつき1点
- **ハードドロップ**: 1マスにつき2点

### レベルシステム

- 10ライン消去ごとにレベルアップ
- レベルが上がると落下速度が速くなる
- 落下間隔 = BaseInterval × (0.8 ^ (Level - 1))

### ロックディレイ

- ピースが接地してから0.5秒後にロック
- ロックディレイ中に移動・回転すればタイマーリセット

## 実装の詳細

### 7-Bagランダマイザ

7種類のテトリミノを一度ずつ含むバッグを生成し、シャッフルして順次提供します。これにより、長期的に公平なランダマイズが実現されます。

### SRS風回転システム

回転時に壁やブロックと衝突した場合、複数のキックオフセットを試して移動しながら回転を成立させます。

### DAS/ARR

- **DAS (Delayed Auto Shift)**: キーを押してから0.15秒後に連続移動が開始
- **ARR (Auto Repeat Rate)**: 連続移動の間隔は0.03秒

## トラブルシューティング

### よくある問題

1. **コンパイルエラー**
   - TextMeshProがインポートされているか確認
   - すべてのスクリプトが正しいフォルダに配置されているか確認

2. **ピースが表示されない**
   - BlockViewコンポーネントがPrefabに追加されているか確認
   - BoardRendererの参照が正しく設定されているか確認

3. **入力が効かない**
   - EventSystemがシーンに存在するか確認
   - TetrisInputHandlerコンポーネントが追加されているか確認

詳細は [SCENE_SETUP.md](SCENE_SETUP.md) のトラブルシューティングセクションを参照してください。

## ライセンス

このプロジェクトは教育目的で作成されています。自由に使用・改変できます。

## 今後の拡張案

- ゴーストピース（落下位置の予測表示）
- スピン判定（Tスピンなど）
- より高度なSRSキックデータ
- パーティクルエフェクト
- BGM/効果音の追加
- ハイスコアの保存
