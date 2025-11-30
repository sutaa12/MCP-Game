using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Tetris.Core;
using Tetris.Controller;
using Tetris.Visual;

namespace Tetris.Visual
{
    /// <summary>
    /// テトリス盤面の視覚表現を管理するクラス
    /// グリッドの各セルと現在のピースを描画
    /// </summary>
    public class BoardRenderer : MonoBehaviour
    {
        [Header("設定")]
        /// <summary>
        /// 1ブロックのサイズ（ピクセル）
        /// </summary>
        [SerializeField]
        private float blockSize = 30f;

        /// <summary>
        /// ブロックのPrefab
        /// </summary>
        [SerializeField]
        private GameObject blockPrefab;

        [Header("親オブジェクト")]
        /// <summary>
        /// 盤面ブロックの親オブジェクト
        /// </summary>
        [SerializeField]
        private Transform boardBlocksParent;

        /// <summary>
        /// 現在のピースブロックの親オブジェクト
        /// </summary>
        [SerializeField]
        private Transform currentPieceParent;

        /// <summary>
        /// 盤面への参照
        /// </summary>
        private TetrisBoard board;

        /// <summary>
        /// 盤面のブロックビューの配列 [x][y]
        /// </summary>
        private BlockView[,] boardBlockViews;

        /// <summary>
        /// 現在のピースのブロックビュー
        /// </summary>
        private List<BlockView> currentPieceViews = new List<BlockView>();

        /// <summary>
        /// 盤面を設定
        /// </summary>
        /// <param name="board">盤面インスタンス</param>
        public void SetBoard(TetrisBoard board)
        {
            this.board = board;
            CreateBoardVisuals();
        }

        /// <summary>
        /// 盤面の視覚表現を作成
        /// </summary>
        private void CreateBoardVisuals()
        {
            if (board == null || blockPrefab == null)
                return;

            // 既存のビューを削除
            if (boardBlockViews != null)
            {
                for (int x = 0; x < boardBlockViews.GetLength(0); x++)
                {
                    for (int y = 0; y < boardBlockViews.GetLength(1); y++)
                    {
                        if (boardBlockViews[x, y] != null)
                        {
                            Destroy(boardBlockViews[x, y].gameObject);
                        }
                    }
                }
            }

            // 新しいビューを作成（表示範囲のみ）
            boardBlockViews = new BlockView[TetrisBoard.WIDTH, TetrisBoard.VISIBLE_HEIGHT];

            for (int y = 0; y < TetrisBoard.VISIBLE_HEIGHT; y++)
            {
                for (int x = 0; x < TetrisBoard.WIDTH; x++)
                {
                    GameObject blockObj = Instantiate(blockPrefab, boardBlocksParent);
                    blockObj.name = $"Block_{x}_{y}";
                    
                    RectTransform rect = blockObj.GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        rect.anchoredPosition = new Vector2(
                            x * blockSize - (TetrisBoard.WIDTH * blockSize) / 2f + blockSize / 2f,
                            y * blockSize - (TetrisBoard.VISIBLE_HEIGHT * blockSize) / 2f + blockSize / 2f
                        );
                        rect.sizeDelta = new Vector2(blockSize, blockSize);
                    }

                    BlockView view = blockObj.GetComponent<BlockView>();
                    if (view == null)
                    {
                        view = blockObj.AddComponent<BlockView>();
                    }

                    boardBlockViews[x, y] = view;
                    view.SetVisible(false);
                }
            }
        }

        /// <summary>
        /// 盤面と現在のピースの視覚表現を更新
        /// </summary>
        /// <param name="board">盤面</param>
        /// <param name="pieceController">現在のピースコントローラー</param>
        public void UpdateVisual(TetrisBoard board, TetrominoController pieceController)
        {
            if (board == null)
                return;

            // 盤面のブロックを更新（表示範囲のみ）
            for (int y = 0; y < TetrisBoard.VISIBLE_HEIGHT; y++)
            {
                for (int x = 0; x < TetrisBoard.WIDTH; x++)
                {
                    // バッファ行を考慮して実際の行を取得
                    int actualY = y;
                    CellState state = board.GetCell(x, actualY);
                    Color color = board.GetCellColor(x, actualY);

                    if (boardBlockViews != null && x < boardBlockViews.GetLength(0) && y < boardBlockViews.GetLength(1))
                    {
                        BlockView view = boardBlockViews[x, y];
                        if (view != null)
                        {
                            if (state == CellState.Block || state == CellState.Clearing)
                            {
                                view.SetColor(color);
                                view.SetVisible(true);
                            }
                            else
                            {
                                view.SetVisible(false);
                            }
                        }
                    }
                }
            }

            // 現在のピースを描画
            UpdateCurrentPiece(pieceController);
        }

        /// <summary>
        /// 現在のピースの視覚表現を更新
        /// </summary>
        /// <param name="pieceController">ピースコントローラー</param>
        private void UpdateCurrentPiece(TetrominoController pieceController)
        {
            if (pieceController == null || currentPieceParent == null || blockPrefab == null)
                return;

            var data = pieceController.GetTetrominoData();
            if (data == null)
            {
                ClearCurrentPiece();
                return;
            }

            // 既存のピースビューを削除
            ClearCurrentPiece();

            // 新しいピースビューを作成
            var shape = pieceController.GetCurrentShape();
            var position = pieceController.GetPosition();

            // 4x4ローカルグリッドをチェック
            for (int localY = 0; localY < 4; localY++)
            {
                for (int localX = 0; localX < 4; localX++)
                {
                    int index = localY * 4 + localX;
                    if (shape[index])
                    {
                        int worldX = position.x + localX;
                        int worldY = position.y + localY;

                        // 表示範囲内のみ描画
                        if (worldX >= 0 && worldX < TetrisBoard.WIDTH &&
                            worldY >= 0 && worldY < TetrisBoard.VISIBLE_HEIGHT)
                        {
                            GameObject blockObj = Instantiate(blockPrefab, currentPieceParent);
                            RectTransform rect = blockObj.GetComponent<RectTransform>();
                            if (rect != null)
                            {
                                rect.anchoredPosition = new Vector2(
                                    worldX * blockSize - (TetrisBoard.WIDTH * blockSize) / 2f + blockSize / 2f,
                                    worldY * blockSize - (TetrisBoard.VISIBLE_HEIGHT * blockSize) / 2f + blockSize / 2f
                                );
                                rect.sizeDelta = new Vector2(blockSize, blockSize);
                            }

                            BlockView view = blockObj.GetComponent<BlockView>();
                            if (view == null)
                            {
                                view = blockObj.AddComponent<BlockView>();
                            }

                            view.SetColor(data.color);
                            currentPieceViews.Add(view);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 現在のピースのビューをクリア
        /// </summary>
        private void ClearCurrentPiece()
        {
            foreach (var view in currentPieceViews)
            {
                if (view != null)
                {
                    Destroy(view.gameObject);
                }
            }
            currentPieceViews.Clear();
        }
    }
}
