using UnityEngine;

namespace TetrisGame
{
    /// <summary>
    /// 盤面と落下中のテトリミノを描画するクラス
    /// </summary>
    public class BoardRenderer : MonoBehaviour
    {
        public TetrisBoard Board;
        public TetrominoController Controller;
        public TetrominoData Data;
        public GameObject BlockPrefab; // SpriteRendererを持つプレハブ
        public Transform BoardOrigin; // グリッドの左下 (0,0) のワールド座標

        private SpriteRenderer[,] _gridRenderers;
        private SpriteRenderer[] _activePieceRenderers;
        
        // プール管理は簡易的に済ませるため、初期化時に全グリッド分生成してもよいが、
        // ここでは動的に表示・非表示を切り替える方式にする。
        
        private void Start()
        {
            // グリッド用レンダラーの初期化
            _gridRenderers = new SpriteRenderer[Board.Width, Board.VisibleHeight];
            for (int x = 0; x < Board.Width; x++)
            {
                for (int y = 0; y < Board.VisibleHeight; y++)
                {
                    GameObject obj = Instantiate(BlockPrefab, BoardOrigin);
                    obj.transform.localPosition = new Vector3(x, y, 0);
                    obj.name = $"Block_{x}_{y}";
                    var sr = obj.GetComponent<SpriteRenderer>();
                    sr.enabled = false;
                    _gridRenderers[x, y] = sr;
                }
            }

            // アクティブピース用レンダラー (最大4つ)
            _activePieceRenderers = new SpriteRenderer[4];
            for (int i = 0; i < 4; i++)
            {
                GameObject obj = Instantiate(BlockPrefab, BoardOrigin);
                obj.name = $"ActivePiece_{i}";
                var sr = obj.GetComponent<SpriteRenderer>();
                sr.enabled = false;
                sr.sortingOrder = 10; // 手前に表示
                _activePieceRenderers[i] = sr;
            }
        }

        private void LateUpdate()
        {
            RenderGrid();
            RenderActivePiece();
        }

        private void RenderGrid()
        {
            for (int x = 0; x < Board.Width; x++)
            {
                for (int y = 0; y < Board.VisibleHeight; y++)
                {
                    int cellType = Board.GetCell(x, y);
                    var sr = _gridRenderers[x, y];

                    if (cellType > 0)
                    {
                        sr.enabled = true;
                        // cellType = TetrominoType + 1
                        TetrominoType type = (TetrominoType)(cellType - 1);
                        sr.color = Data.GetDefinition(type).Color;
                    }
                    else
                    {
                        sr.enabled = false;
                    }
                }
            }
        }

        private void RenderActivePiece()
        {
            // Hide all first
            foreach (var sr in _activePieceRenderers) sr.enabled = false;

            if (Controller == null || Controller.CurrentCells == null) return;

            var def = Data.GetDefinition(Controller.CurrentType);
            Color c = def.Color;

            for (int i = 0; i < Controller.CurrentCells.Length; i++)
            {
                Vector2Int pos = Controller.CurrentCells[i] + Controller.Position;

                // 可視領域内のみ描画
                if (pos.x >= 0 && pos.x < Board.Width && pos.y >= 0 && pos.y < Board.VisibleHeight)
                {
                    var sr = _activePieceRenderers[i];
                    sr.enabled = true;
                    sr.color = c;
                    sr.transform.localPosition = new Vector3(pos.x, pos.y, 0);
                }
            }
        }
    }
}
