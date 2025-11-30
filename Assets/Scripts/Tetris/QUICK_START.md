# テトリスゲーム クイックスタートガイド

## 自動セットアップ（推奨）

Unityエディタが起動している状態で、以下の手順を実行してください。

### 1. 完全自動セットアップ（ワンクリック）

Unityエディタのメニューバーから以下を選択：

```
Tetris > Complete Setup
```

これで以下の処理が自動的に実行されます：
1. ✅ テトリミノデータの生成（7種類）
2. ✅ ブロックPrefabの作成
3. ✅ シーンの構築（GameObject階層の作成）
4. ✅ すべての参照の設定
5. ✅ テトリミノデータ配列の設定

**完了後、すぐにPlayボタンを押してプレイできます！**

---

## 手動セットアップ（ステップバイステップ）

自動セットアップがうまくいかない場合は、以下を個別に実行できます。

### ステップ1: テトリミノデータの生成

```
Tetris > Generate Tetromino Data
```

### ステップ2: ブロックPrefabの作成

```
Tetris > Create Block Prefabs
```

### ステップ3: シーンの構築

```
Tetris > Build Scene
```

### ステップ4: 手動で参照を設定（必要に応じて）

シーンが構築された後、以下を確認してください：

1. **TetrisGameManager** (GameRoot)
   - Tetromino Data Array に7種類のデータが設定されているか確認
   - UI Controller、Board Renderer、Audio Source の参照を確認

2. **BoardRenderer** (BoardRoot)
   - Block Prefab が設定されているか確認
   - Board Blocks Parent、Current Piece Parent が設定されているか確認

3. **TetrisUIController** (Canvas)
   - すべてのUI要素の参照が設定されているか確認
   - Next Piece Prefab が設定されているか確認

---

## トラブルシューティング

### 「Complete Setup」を実行した後の確認事項

1. **コンソールにエラーがないか確認**
   - エラーがある場合は、各ステップを個別に実行してください

2. **Tetromino Data が生成されているか確認**
   - `Assets/Scripts/Tetris/Data/Resources/` フォルダに7つの `.asset` ファイルがあるか確認

3. **Prefab が作成されているか確認**
   - `Assets/Prefabs/` フォルダに以下があるか確認：
     - `BlockPrefab.prefab`
     - `NextBlockPrefab.prefab`
     - `NextPiecePrefab.prefab`

4. **シーンが保存されているか確認**
   - `Assets/Scenes/TetrisGame.unity` が存在するか確認

### よくある問題

**Q: テトリミノデータが見つからない**
- A: `Tetris > Generate Tetromino Data` を実行してください

**Q: Prefab参照が設定されていない**
- A: `Tetris > Create Block Prefabs` を実行後、手動で参照を設定してください

**Q: UIが表示されない**
- A: Canvasとその配下のGameObjectが正しく作成されているか確認してください
- TextMeshProがインポートされているか確認してください

**Q: ピースが表示されない**
- A: BoardRendererのBlock Prefabが設定されているか確認してください
- シーンを再読み込みしてみてください

---

## セットアップ完了後の確認

以下の項目を確認して、すべてが正常に動作することを確認してください：

- [ ] シーンを開くと、GameRoot、BoardRoot、Canvas、EventSystemが存在する
- [ ] TetrisGameManagerのTetromino Data Arrayに7種類のデータが設定されている
- [ ] BoardRendererのBlock Prefabが設定されている
- [ ] TetrisUIControllerのすべての参照が設定されている
- [ ] Playボタンを押すとタイトル画面が表示される
- [ ] キーを押すとゲームが開始される

すべてのチェックが完了したら、ゲームを楽しんでください！

---

## 操作方法

- **← / →**: 左右移動
- **↓**: ソフトドロップ
- **Z**: 左回転
- **X**: 右回転
- **Space**: ハードドロップ
- **C**: ホールド
- **Esc**: ポーズ/再開
