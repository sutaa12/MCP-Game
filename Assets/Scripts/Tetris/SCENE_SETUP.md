# テトリスゲーム シーンセットアップ手順

このドキュメントでは、Unity上でテトリスゲームのシーンを構築する手順を説明します。

## 前提条件

- Unity 6（またはUnity 2023 LTS相当）
- TextMeshProがインポート済み（Window > TextMeshPro > Import TMP Essential Resources）

## ステップ1: テトリミノデータの生成

1. Unityエディタのメニューから `Tetris > Generate Tetromino Data` を選択
2. `Assets/Scripts/Tetris/Data/Resources/` フォルダに7種類のテトリミノデータが生成されます

## ステップ2: シーンの作成

1. Unityエディタで新しいシーンを作成: `File > New Scene`
2. シーン名を `TetrisGame` に変更して保存

## ステップ3: ゲームオブジェクトの階層構造

以下のような階層でGameObjectを作成してください：

```
TetrisGame (Scene)
├── GameRoot
│   ├── TetrisGameManager (コンポーネント)
│   └── InputHandler (コンポーネント)
├── BoardRoot
│   └── BoardRenderer (コンポーネント)
│       ├── BoardBlocks (RectTransform, Vertical Layout Group)
│       └── CurrentPiece (RectTransform)
└── UIRoot
    └── Canvas (Canvas, Canvas Scaler, Graphic Raycaster)
        ├── ScoreText (TextMeshProUGUI)
        ├── LevelText (TextMeshProUGUI)
        ├── LinesText (TextMeshProUGUI)
        ├── NextPanel (Panel)
        │   ├── NextPiece1 (NextPieceView)
        │   ├── NextPiece2 (NextPieceView)
        │   └── NextPiece3 (NextPieceView)
        ├── HoldPanel (Panel)
        │   └── HoldPiece (NextPieceView)
        ├── TitleMessage (TextMeshProUGUI)
        ├── PauseMessage (TextMeshProUGUI)
        ├── GameOverMessage (TextMeshProUGUI)
        └── RetryButton (Button)
└── EventSystem
```

## ステップ4: 各GameObjectの詳細設定

### 4.1 GameRoot

1. 空のGameObjectを作成し、名前を `GameRoot` に変更
2. `TetrisGameManager` コンポーネントを追加
3. `TetrisInputHandler` コンポーネントを追加

**TetrisGameManager の設定:**
- Tetromino Data Array: サイズを7に設定し、以下の順序でデータを割り当て
  - [0] TetrominoData_I
  - [1] TetrominoData_O
  - [2] TetrominoData_T
  - [3] TetrominoData_S
  - [4] TetrominoData_Z
  - [5] TetrominoData_J
  - [6] TetrominoData_L
- Base Fall Interval: 1.0
- UI Controller: UIRoot/Canvas/TetrisUIController をドラッグ
- Board Renderer: BoardRoot/BoardRenderer をドラッグ
- Audio Source: AudioSourceコンポーネントを追加（オプション、効果音用）

### 4.2 BoardRoot

1. 空のGameObjectを作成し、名前を `BoardRoot` に変更
2. `BoardRenderer` コンポーネントを追加

**BoardRenderer の設定:**
- Block Size: 30
- Block Prefab: 後述の「ブロックPrefab」を設定
- Board Blocks Parent: BoardRoot/BoardRenderer/BoardBlocks を設定
- Current Piece Parent: BoardRoot/BoardRenderer/CurrentPiece を設定

3. `BoardBlocks` 子オブジェクトを作成（RectTransformのみ）
4. `CurrentPiece` 子オブジェクトを作成（RectTransformのみ）

### 4.3 UIRoot

1. `Canvas` を作成: `GameObject > UI > Canvas`
2. Canvas設定:
   - Render Mode: Screen Space - Overlay
   - Canvas Scaler: UI Scale Mode = Scale With Screen Size
   - Reference Resolution: 1920 x 1080

3. `TetrisUIController` コンポーネントをCanvasに追加

**Canvas配下に以下のUI要素を作成:**

#### ScoreText, LevelText, LinesText
- `GameObject > UI > Text - TextMeshPro`
- フォントサイズ: 24
- 配置: 左上など見やすい位置

#### NextPanel
- `GameObject > UI > Panel` を作成
- 配下に `NextPiece1`, `NextPiece2`, `NextPiece3` を作成
- 各NextPieceには `NextPieceView` コンポーネントを追加
- NextPieceView設定:
  - Block Size: 20
  - Block Prefab: 後述の「ブロックPrefab」を設定
  - Blocks Parent: 自分自身を設定

#### HoldPanel
- `GameObject > UI > Panel` を作成
- 配下に `HoldPiece` を作成
- `NextPieceView` コンポーネントを追加（設定はNextPieceと同じ）

#### TitleMessage, PauseMessage, GameOverMessage
- `GameObject > UI > Text - TextMeshPro`
- テキスト内容:
  - TitleMessage: "TETRIS\nPress any key to start"
  - PauseMessage: "PAUSED\nPress ESC to resume"
  - GameOverMessage: "GAME OVER"
- 初期状態: TitleMessageのみ表示、他は非表示

#### RetryButton
- `GameObject > UI > Button - TextMeshPro`
- テキスト: "Retry"
- 初期状態: 非表示
- OnClickイベント: TetrisGameManager.Retry() を設定

**TetrisUIController の設定:**
- Score Text: ScoreText をドラッグ
- Level Text: LevelText をドラッグ
- Lines Text: LinesText をドラッグ
- Next Pieces Parent: NextPanel をドラッグ
- Next Piece Prefab: 後述の「NextPiecePrefab」を設定
- Hold Piece Parent: HoldPanel をドラッグ
- Hold Piece Prefab: 後述の「NextPiecePrefab」を設定
- Title Message: TitleMessage をドラッグ
- Pause Message: PauseMessage をドラッグ
- Game Over Message: GameOverMessage をドラッグ
- Retry Button: RetryButton をドラッグ

### 4.4 EventSystem

1. `GameObject > UI > Event System` を作成
2. 特に設定不要（デフォルトで動作）

## ステップ5: Prefabの作成

### ブロックPrefab（BoardRenderer用）

1. `GameObject > UI > Image` を作成
2. 名前を `BlockPrefab` に変更
3. Image設定:
   - Color: 白色（後で色が変わる）
   - Raycast Target: オフ（パフォーマンス向上）
4. RectTransform: サイズ 30x30
5. `BlockView` コンポーネントを追加
6. `Assets/Prefabs/` フォルダにPrefabとして保存

### ブロックPrefab（NextPieceView用）

1. 上記と同じ手順で作成
2. 名前を `NextBlockPrefab` に変更
3. RectTransform: サイズ 20x20
4. `Assets/Prefabs/` フォルダにPrefabとして保存

### NextPiecePrefab

1. 空のGameObjectを作成し、名前を `NextPiecePrefab` に変更
2. `NextPieceView` コンポーネントを追加
3. NextPieceView設定:
   - Block Size: 20
   - Block Prefab: NextBlockPrefab を設定
   - Blocks Parent: 自分自身を設定
4. `Assets/Prefabs/` フォルダにPrefabとして保存

## ステップ6: 最終確認

1. すべての参照が正しく設定されているか確認
2. 特に以下を確認:
   - TetrisGameManagerのTetromino Data Arrayが7つすべて設定されている
   - BoardRendererのBlock Prefabが設定されている
   - TetrisUIControllerのすべての参照が設定されている
   - NextPieceViewのBlock Prefabが設定されている

3. Playボタンを押してテスト
   - タイトル画面が表示される
   - キーを押すとゲームが開始される
   - 矢印キーでピースが動く
   - Z/Xキーで回転
   - Spaceキーでハードドロップ
   - Cキーでホールド
   - Escキーでポーズ

## トラブルシューティング

### コンパイルエラーが発生する場合

- TextMeshProがインポートされているか確認
- すべてのスクリプトファイルが `Assets/Scripts/Tetris/` フォルダに正しく配置されているか確認
- 名前空間が正しく使用されているか確認

### ピースが表示されない場合

- BoardRendererのBlock Prefabが設定されているか確認
- BoardRendererの親オブジェクトが正しく設定されているか確認
- BlockViewコンポーネントがPrefabに追加されているか確認

### 入力が効かない場合

- TetrisInputHandlerコンポーネントがGameRootに追加されているか確認
- EventSystemがシーンに存在するか確認

### UIが表示されない場合

- Canvasが正しく設定されているか確認
- TetrisUIControllerのすべての参照が設定されているか確認
- TextMeshProが正しくインポートされているか確認

## 依存関係の概要

- **TetrisGameManager**: ゲーム全体の統括。TetrisBoard, TetrominoController, TetrisRandomizer, TetrisHoldController, TetrisInputHandlerを使用
- **TetrisBoard**: 盤面の状態管理。他のクラスから独立
- **TetrominoController**: 現在のピースの操作。TetrisBoardに依存
- **TetrisInputHandler**: 入力処理。TetrisGameManagerにコールバックを提供
- **TetrisRandomizer**: 7-Bagシステム。TetrisGameManagerに次のピースを提供
- **TetrisHoldController**: ホールド機能。TetrisGameManagerから使用される
- **BoardRenderer**: 盤面の視覚表現。TetrisBoardとTetrominoControllerからデータを取得
- **TetrisUIController**: UI更新。TetrisGameManager, TetrisRandomizer, TetrisHoldControllerからデータを取得
- **NextPieceView**: Next/Hold表示。TetrominoDataを使用
