using System.Collections.Generic;
using UnityEngine;

namespace Chess
{
    public class ChessVisualizer : MonoBehaviour
    {
        [Header("Board Settings")]
        public float squareSize = 1f;
        public float pieceHeight = 0.1f;
        public Color lightSquareColor = new Color(0.9f, 0.85f, 0.7f);
        public Color darkSquareColor = new Color(0.4f, 0.26f, 0.13f);
        public Color highlightColor = new Color(0.5f, 0.8f, 0.3f, 0.5f);

        [Header("Piece Colors")]
        public Color whitePieceColor = new Color(0.95f, 0.95f, 0.9f);
        public Color blackPieceColor = new Color(0.15f, 0.15f, 0.15f);

        private ChessBoard board;
        private Dictionary<Vector2Int, GameObject> pieceObjects = new Dictionary<Vector2Int, GameObject>();
        private GameObject boardContainer;
        private GameObject piecesContainer;
        private GameObject highlightObject;
        private GameObject selectionHighlight;
        private List<GameObject> legalMoveHighlights = new List<GameObject>();
        private Move? lastMove;

        private Material lightMaterial;
        private Material darkMaterial;
        private Material whitePieceMaterial;
        private Material blackPieceMaterial;
        private Material highlightMaterial;
        private Material selectionMaterial;
        private Material legalMoveMaterial;

        public void Initialize(ChessBoard chessBoard)
        {
            board = chessBoard;
            board.OnMoveMade += OnMoveMade;

            CreateMaterials();
            CreateBoard();
            CreateAllPieces();
        }

        private void CreateMaterials()
        {
            // Use URP Lit shader if available, fallback to Standard
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                shader = Shader.Find("Standard");
            }

            lightMaterial = new Material(shader);
            lightMaterial.color = lightSquareColor;

            darkMaterial = new Material(shader);
            darkMaterial.color = darkSquareColor;

            whitePieceMaterial = new Material(shader);
            whitePieceMaterial.color = whitePieceColor;

            blackPieceMaterial = new Material(shader);
            blackPieceMaterial.color = blackPieceColor;

            // Transparent material for highlights
            Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlitShader == null)
            {
                unlitShader = Shader.Find("Unlit/Color");
            }
            highlightMaterial = new Material(unlitShader);
            highlightMaterial.color = highlightColor;
            
            // Enable transparency
            highlightMaterial.SetFloat("_Surface", 1); // Transparent
            highlightMaterial.SetFloat("_Blend", 0); // Alpha
            highlightMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            highlightMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            highlightMaterial.SetInt("_ZWrite", 0);
            highlightMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            highlightMaterial.renderQueue = 3000;

            // Selection highlight material (yellow)
            selectionMaterial = new Material(unlitShader);
            selectionMaterial.color = new Color(1f, 0.9f, 0.3f, 0.6f);
            selectionMaterial.SetFloat("_Surface", 1);
            selectionMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            selectionMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            selectionMaterial.SetInt("_ZWrite", 0);
            selectionMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            selectionMaterial.renderQueue = 3000;

            // Legal move highlight material (blue)
            legalMoveMaterial = new Material(unlitShader);
            legalMoveMaterial.color = new Color(0.3f, 0.6f, 1f, 0.5f);
            legalMoveMaterial.SetFloat("_Surface", 1);
            legalMoveMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            legalMoveMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            legalMoveMaterial.SetInt("_ZWrite", 0);
            legalMoveMaterial.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            legalMoveMaterial.renderQueue = 3000;
        }

        private void CreateBoard()
        {
            boardContainer = new GameObject("ChessBoard");
            boardContainer.transform.SetParent(transform);

            // Create base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseObj.name = "BoardBase";
            baseObj.transform.SetParent(boardContainer.transform);
            baseObj.transform.localPosition = new Vector3(3.5f * squareSize, -0.1f, 3.5f * squareSize);
            baseObj.transform.localScale = new Vector3(9f * squareSize, 0.2f, 9f * squareSize);
            var baseMat = new Material(darkMaterial);
            baseMat.color = new Color(0.3f, 0.2f, 0.1f);
            baseObj.GetComponent<Renderer>().material = baseMat;

            // Create squares
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var square = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    square.name = $"Square_{(char)('a' + x)}{y + 1}";
                    square.transform.SetParent(boardContainer.transform);
                    square.transform.localPosition = new Vector3(x * squareSize, 0, y * squareSize);
                    square.transform.localScale = new Vector3(squareSize * 0.95f, 0.1f, squareSize * 0.95f);

                    bool isLight = (x + y) % 2 == 1;
                    square.GetComponent<Renderer>().material = isLight ? lightMaterial : darkMaterial;
                }
            }

            // Create coordinate labels
            CreateCoordinateLabels();

            // Create highlight plane
            highlightObject = GameObject.CreatePrimitive(PrimitiveType.Quad);
            highlightObject.name = "MoveHighlight";
            highlightObject.transform.SetParent(boardContainer.transform);
            highlightObject.transform.localRotation = Quaternion.Euler(90, 0, 0);
            highlightObject.transform.localScale = new Vector3(squareSize * 2.1f, squareSize * 1.05f, 1);
            highlightObject.GetComponent<Renderer>().material = highlightMaterial;
            highlightObject.SetActive(false);

            // Remove collider from highlight
            Destroy(highlightObject.GetComponent<Collider>());

            // Create selection highlight
            selectionHighlight = GameObject.CreatePrimitive(PrimitiveType.Quad);
            selectionHighlight.name = "SelectionHighlight";
            selectionHighlight.transform.SetParent(boardContainer.transform);
            selectionHighlight.transform.localRotation = Quaternion.Euler(90, 0, 0);
            selectionHighlight.transform.localScale = new Vector3(squareSize * 0.95f, squareSize * 0.95f, 1);
            selectionHighlight.GetComponent<Renderer>().material = selectionMaterial;
            selectionHighlight.SetActive(false);
            Destroy(selectionHighlight.GetComponent<Collider>());
        }

        private void CreateCoordinateLabels()
        {
            // File labels (a-h)
            for (int x = 0; x < 8; x++)
            {
                CreateLabel($"{(char)('a' + x)}", new Vector3(x * squareSize, 0.06f, -0.6f * squareSize));
                CreateLabel($"{(char)('a' + x)}", new Vector3(x * squareSize, 0.06f, 8.6f * squareSize));
            }

            // Rank labels (1-8)
            for (int y = 0; y < 8; y++)
            {
                CreateLabel($"{y + 1}", new Vector3(-0.6f * squareSize, 0.06f, y * squareSize));
                CreateLabel($"{y + 1}", new Vector3(8.6f * squareSize, 0.06f, y * squareSize));
            }
        }

        private void CreateLabel(string text, Vector3 position)
        {
            var labelObj = new GameObject($"Label_{text}");
            labelObj.transform.SetParent(boardContainer.transform);
            labelObj.transform.localPosition = position;
            labelObj.transform.localRotation = Quaternion.Euler(90, 0, 0);

            var textMesh = labelObj.AddComponent<TextMesh>();
            textMesh.text = text;
            textMesh.fontSize = 32;
            textMesh.characterSize = 0.15f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = Color.white;
        }

        private void CreateAllPieces()
        {
            piecesContainer = new GameObject("ChessPieces");
            piecesContainer.transform.SetParent(transform);

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = board.GetPiece(x, y);
                    if (!piece.IsEmpty)
                    {
                        CreatePieceVisual(new Vector2Int(x, y), piece);
                    }
                }
            }
        }

        private void CreatePieceVisual(Vector2Int pos, ChessPiece piece)
        {
            var pieceObj = CreatePieceMesh(piece.Type);
            pieceObj.name = $"{piece.Color}_{piece.Type}_{pos.x}_{pos.y}";
            pieceObj.transform.SetParent(piecesContainer.transform);
            pieceObj.transform.localPosition = GetWorldPosition(pos);

            // Apply material
            var renderers = pieceObj.GetComponentsInChildren<Renderer>();
            var mat = piece.Color == PieceColor.White ? whitePieceMaterial : blackPieceMaterial;
            foreach (var renderer in renderers)
            {
                renderer.material = mat;
            }

            pieceObjects[pos] = pieceObj;
        }

        private GameObject CreatePieceMesh(PieceType type)
        {
            GameObject pieceObj = new GameObject(type.ToString());

            switch (type)
            {
                case PieceType.Pawn:
                    CreatePawn(pieceObj);
                    break;
                case PieceType.Rook:
                    CreateRook(pieceObj);
                    break;
                case PieceType.Knight:
                    CreateKnight(pieceObj);
                    break;
                case PieceType.Bishop:
                    CreateBishop(pieceObj);
                    break;
                case PieceType.Queen:
                    CreateQueen(pieceObj);
                    break;
                case PieceType.King:
                    CreateKing(pieceObj);
                    break;
            }

            return pieceObj;
        }

        private void CreatePawn(GameObject parent)
        {
            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.transform.SetParent(parent.transform);
            baseObj.transform.localPosition = new Vector3(0, 0.1f, 0);
            baseObj.transform.localScale = new Vector3(0.4f, 0.1f, 0.4f);
            Destroy(baseObj.GetComponent<Collider>());

            // Body
            var body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.transform.SetParent(parent.transform);
            body.transform.localPosition = new Vector3(0, 0.3f, 0);
            body.transform.localScale = new Vector3(0.25f, 0.15f, 0.25f);
            Destroy(body.GetComponent<Collider>());

            // Head
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(parent.transform);
            head.transform.localPosition = new Vector3(0, 0.55f, 0);
            head.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            Destroy(head.GetComponent<Collider>());
        }

        private void CreateRook(GameObject parent)
        {
            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.transform.SetParent(parent.transform);
            baseObj.transform.localPosition = new Vector3(0, 0.1f, 0);
            baseObj.transform.localScale = new Vector3(0.5f, 0.1f, 0.5f);
            Destroy(baseObj.GetComponent<Collider>());

            // Tower body
            var body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            body.transform.SetParent(parent.transform);
            body.transform.localPosition = new Vector3(0, 0.4f, 0);
            body.transform.localScale = new Vector3(0.35f, 0.25f, 0.35f);
            Destroy(body.GetComponent<Collider>());

            // Top
            var top = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            top.transform.SetParent(parent.transform);
            top.transform.localPosition = new Vector3(0, 0.7f, 0);
            top.transform.localScale = new Vector3(0.45f, 0.08f, 0.45f);
            Destroy(top.GetComponent<Collider>());

            // Battlements
            for (int i = 0; i < 4; i++)
            {
                var merlon = GameObject.CreatePrimitive(PrimitiveType.Cube);
                merlon.transform.SetParent(parent.transform);
                float angle = i * 90f * Mathf.Deg2Rad;
                merlon.transform.localPosition = new Vector3(Mathf.Cos(angle) * 0.15f, 0.85f, Mathf.Sin(angle) * 0.15f);
                merlon.transform.localScale = new Vector3(0.12f, 0.15f, 0.12f);
                Destroy(merlon.GetComponent<Collider>());
            }
        }

        private void CreateKnight(GameObject parent)
        {
            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.transform.SetParent(parent.transform);
            baseObj.transform.localPosition = new Vector3(0, 0.1f, 0);
            baseObj.transform.localScale = new Vector3(0.5f, 0.1f, 0.5f);
            Destroy(baseObj.GetComponent<Collider>());

            // Neck
            var neck = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            neck.transform.SetParent(parent.transform);
            neck.transform.localPosition = new Vector3(0, 0.4f, 0.05f);
            neck.transform.localRotation = Quaternion.Euler(15, 0, 0);
            neck.transform.localScale = new Vector3(0.25f, 0.25f, 0.2f);
            Destroy(neck.GetComponent<Collider>());

            // Head
            var head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.transform.SetParent(parent.transform);
            head.transform.localPosition = new Vector3(0, 0.7f, 0.15f);
            head.transform.localRotation = Quaternion.Euler(25, 0, 0);
            head.transform.localScale = new Vector3(0.2f, 0.25f, 0.35f);
            Destroy(head.GetComponent<Collider>());

            // Ear
            var ear = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ear.transform.SetParent(parent.transform);
            ear.transform.localPosition = new Vector3(0, 0.88f, 0.05f);
            ear.transform.localScale = new Vector3(0.08f, 0.12f, 0.08f);
            Destroy(ear.GetComponent<Collider>());
        }

        private void CreateBishop(GameObject parent)
        {
            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.transform.SetParent(parent.transform);
            baseObj.transform.localPosition = new Vector3(0, 0.1f, 0);
            baseObj.transform.localScale = new Vector3(0.5f, 0.1f, 0.5f);
            Destroy(baseObj.GetComponent<Collider>());

            // Body
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(parent.transform);
            body.transform.localPosition = new Vector3(0, 0.5f, 0);
            body.transform.localScale = new Vector3(0.3f, 0.35f, 0.3f);
            Destroy(body.GetComponent<Collider>());

            // Mitre (pointed hat)
            var mitre = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mitre.transform.SetParent(parent.transform);
            mitre.transform.localPosition = new Vector3(0, 0.85f, 0);
            mitre.transform.localScale = new Vector3(0.2f, 0.3f, 0.2f);
            Destroy(mitre.GetComponent<Collider>());

            // Notch
            var notch = GameObject.CreatePrimitive(PrimitiveType.Cube);
            notch.transform.SetParent(parent.transform);
            notch.transform.localPosition = new Vector3(0, 0.93f, 0.08f);
            notch.transform.localRotation = Quaternion.Euler(45, 0, 0);
            notch.transform.localScale = new Vector3(0.05f, 0.1f, 0.05f);
            Destroy(notch.GetComponent<Collider>());
        }

        private void CreateQueen(GameObject parent)
        {
            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.transform.SetParent(parent.transform);
            baseObj.transform.localPosition = new Vector3(0, 0.1f, 0);
            baseObj.transform.localScale = new Vector3(0.55f, 0.1f, 0.55f);
            Destroy(baseObj.GetComponent<Collider>());

            // Body
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(parent.transform);
            body.transform.localPosition = new Vector3(0, 0.5f, 0);
            body.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
            Destroy(body.GetComponent<Collider>());

            // Crown base
            var crownBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            crownBase.transform.SetParent(parent.transform);
            crownBase.transform.localPosition = new Vector3(0, 0.85f, 0);
            crownBase.transform.localScale = new Vector3(0.3f, 0.05f, 0.3f);
            Destroy(crownBase.GetComponent<Collider>());

            // Crown points
            for (int i = 0; i < 8; i++)
            {
                var point = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                point.transform.SetParent(parent.transform);
                float angle = i * 45f * Mathf.Deg2Rad;
                point.transform.localPosition = new Vector3(Mathf.Cos(angle) * 0.12f, 0.95f, Mathf.Sin(angle) * 0.12f);
                point.transform.localScale = new Vector3(0.08f, 0.08f, 0.08f);
                Destroy(point.GetComponent<Collider>());
            }

            // Top jewel
            var jewel = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            jewel.transform.SetParent(parent.transform);
            jewel.transform.localPosition = new Vector3(0, 1.0f, 0);
            jewel.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
            Destroy(jewel.GetComponent<Collider>());
        }

        private void CreateKing(GameObject parent)
        {
            // Base
            var baseObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            baseObj.transform.SetParent(parent.transform);
            baseObj.transform.localPosition = new Vector3(0, 0.1f, 0);
            baseObj.transform.localScale = new Vector3(0.55f, 0.1f, 0.55f);
            Destroy(baseObj.GetComponent<Collider>());

            // Body
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(parent.transform);
            body.transform.localPosition = new Vector3(0, 0.5f, 0);
            body.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);
            Destroy(body.GetComponent<Collider>());

            // Crown base
            var crownBase = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            crownBase.transform.SetParent(parent.transform);
            crownBase.transform.localPosition = new Vector3(0, 0.85f, 0);
            crownBase.transform.localScale = new Vector3(0.3f, 0.05f, 0.3f);
            Destroy(crownBase.GetComponent<Collider>());

            // Cross vertical
            var crossV = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crossV.transform.SetParent(parent.transform);
            crossV.transform.localPosition = new Vector3(0, 1.05f, 0);
            crossV.transform.localScale = new Vector3(0.08f, 0.3f, 0.08f);
            Destroy(crossV.GetComponent<Collider>());

            // Cross horizontal
            var crossH = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crossH.transform.SetParent(parent.transform);
            crossH.transform.localPosition = new Vector3(0, 1.1f, 0);
            crossH.transform.localScale = new Vector3(0.2f, 0.08f, 0.08f);
            Destroy(crossH.GetComponent<Collider>());
        }

        private Vector3 GetWorldPosition(Vector2Int boardPos)
        {
            return new Vector3(boardPos.x * squareSize, pieceHeight, boardPos.y * squareSize);
        }

        private void OnMoveMade(Move move)
        {
            // Remove captured piece
            if (pieceObjects.ContainsKey(move.To))
            {
                Destroy(pieceObjects[move.To]);
                pieceObjects.Remove(move.To);
            }

            // Handle en passant capture
            if (move.IsEnPassant)
            {
                var piece = board.GetPiece(move.To);
                int captureY = piece.Color == PieceColor.White ? move.To.y - 1 : move.To.y + 1;
                var capturePos = new Vector2Int(move.To.x, captureY);
                if (pieceObjects.ContainsKey(capturePos))
                {
                    Destroy(pieceObjects[capturePos]);
                    pieceObjects.Remove(capturePos);
                }
            }

            // Handle castling - move rook
            if (move.IsCastling)
            {
                int row = move.From.y;
                Vector2Int rookFrom, rookTo;
                if (move.To.x == 6) // King-side
                {
                    rookFrom = new Vector2Int(7, row);
                    rookTo = new Vector2Int(5, row);
                }
                else // Queen-side
                {
                    rookFrom = new Vector2Int(0, row);
                    rookTo = new Vector2Int(3, row);
                }

                if (pieceObjects.ContainsKey(rookFrom))
                {
                    var rookObj = pieceObjects[rookFrom];
                    pieceObjects.Remove(rookFrom);
                    pieceObjects[rookTo] = rookObj;
                    AnimatePiece(rookObj, GetWorldPosition(rookTo));
                }
            }

            // Move the piece
            if (pieceObjects.ContainsKey(move.From))
            {
                var pieceObj = pieceObjects[move.From];
                pieceObjects.Remove(move.From);

                // Handle promotion
                if (move.Promotion != PieceType.None)
                {
                    var piece = board.GetPiece(move.To);
                    Destroy(pieceObj);
                    CreatePieceVisual(move.To, piece);
                }
                else
                {
                    pieceObjects[move.To] = pieceObj;
                    AnimatePiece(pieceObj, GetWorldPosition(move.To));
                }
            }

            // Update highlight
            UpdateMoveHighlight(move);
            lastMove = move;
        }

        private void AnimatePiece(GameObject pieceObj, Vector3 targetPos)
        {
            StartCoroutine(AnimatePieceCoroutine(pieceObj, targetPos));
        }

        private System.Collections.IEnumerator AnimatePieceCoroutine(GameObject pieceObj, Vector3 targetPos)
        {
            Vector3 startPos = pieceObj.transform.localPosition;
            float duration = 0.3f;
            float elapsed = 0;

            // Arc height
            float arcHeight = 0.3f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Smooth step
                t = t * t * (3f - 2f * t);

                Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
                // Add arc
                pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
                
                pieceObj.transform.localPosition = pos;
                yield return null;
            }

            pieceObj.transform.localPosition = targetPos;
        }

        private void UpdateMoveHighlight(Move move)
        {
            if (highlightObject != null)
            {
                highlightObject.SetActive(true);
                Vector3 fromPos = GetWorldPosition(move.From);
                Vector3 toPos = GetWorldPosition(move.To);
                Vector3 center = (fromPos + toPos) / 2f;
                center.y = 0.06f;
                highlightObject.transform.localPosition = center;

                // Rotate to align with move direction
                Vector3 dir = toPos - fromPos;
                if (dir.magnitude > 0.01f)
                {
                    float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                    highlightObject.transform.localRotation = Quaternion.Euler(90, angle + 90, 0);
                    highlightObject.transform.localScale = new Vector3(dir.magnitude + squareSize * 0.5f, squareSize * 0.9f, 1);
                }
            }
        }

        public void RefreshBoard()
        {
            // Clear existing pieces
            foreach (var kvp in pieceObjects)
            {
                if (kvp.Value != null)
                    Destroy(kvp.Value);
            }
            pieceObjects.Clear();

            // Recreate all pieces
            CreateAllPieces();

            // Hide highlight
            if (highlightObject != null)
                highlightObject.SetActive(false);
        }

        public void ShowSelection(Vector2Int? selectedSquare, List<Move> legalMoves)
        {
            // Clear existing legal move highlights
            foreach (var highlight in legalMoveHighlights)
            {
                if (highlight != null)
                    Destroy(highlight);
            }
            legalMoveHighlights.Clear();

            // Show/hide selection highlight
            if (selectedSquare.HasValue && selectionHighlight != null)
            {
                selectionHighlight.SetActive(true);
                Vector3 pos = GetWorldPosition(selectedSquare.Value);
                pos.y = 0.06f;
                selectionHighlight.transform.localPosition = pos;

                // Show legal move indicators
                if (legalMoves != null)
                {
                    foreach (var move in legalMoves)
                    {
                        var indicator = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                        indicator.name = "LegalMoveIndicator";
                        indicator.transform.SetParent(boardContainer.transform);

                        Vector3 indicatorPos = GetWorldPosition(move.To);
                        indicatorPos.y = 0.06f;
                        indicator.transform.localPosition = indicatorPos;

                        // Check if it's a capture move
                        bool isCapture = !board.GetPiece(move.To).IsEmpty || move.IsEnPassant;
                        if (isCapture)
                        {
                            indicator.transform.localScale = new Vector3(squareSize * 0.8f, 0.02f, squareSize * 0.8f);
                        }
                        else
                        {
                            indicator.transform.localScale = new Vector3(squareSize * 0.3f, 0.02f, squareSize * 0.3f);
                        }

                        indicator.GetComponent<Renderer>().material = legalMoveMaterial;
                        Destroy(indicator.GetComponent<Collider>());

                        legalMoveHighlights.Add(indicator);
                    }
                }
            }
            else if (selectionHighlight != null)
            {
                selectionHighlight.SetActive(false);
            }
        }

        public void ClearSelection()
        {
            ShowSelection(null, null);
        }

        private void OnDestroy()
        {
            if (board != null)
            {
                board.OnMoveMade -= OnMoveMade;
            }
        }
    }
}
