using System;
using System.Collections.Generic;
using UnityEngine;

namespace Chess
{
    public enum PieceType { None, King, Queen, Rook, Bishop, Knight, Pawn }
    public enum PieceColor { None, White, Black }

    [Serializable]
    public struct ChessPiece
    {
        public PieceType Type;
        public PieceColor Color;

        public ChessPiece(PieceType type, PieceColor color)
        {
            Type = type;
            Color = color;
        }

        public bool IsEmpty => Type == PieceType.None;
        public static ChessPiece Empty => new ChessPiece(PieceType.None, PieceColor.None);
    }

    [Serializable]
    public struct Move
    {
        public Vector2Int From;
        public Vector2Int To;
        public PieceType Promotion;
        public bool IsCastling;
        public bool IsEnPassant;

        public Move(Vector2Int from, Vector2Int to, PieceType promotion = PieceType.None)
        {
            From = from;
            To = to;
            Promotion = promotion;
            IsCastling = false;
            IsEnPassant = false;
        }

        public override string ToString()
        {
            string fromStr = $"{(char)('a' + From.x)}{From.y + 1}";
            string toStr = $"{(char)('a' + To.x)}{To.y + 1}";
            return $"{fromStr}{toStr}";
        }
    }

    public class ChessBoard
    {
        public ChessPiece[,] Board { get; private set; } = new ChessPiece[8, 8];
        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;
        public bool WhiteKingMoved { get; private set; }
        public bool BlackKingMoved { get; private set; }
        public bool[] WhiteRookMoved { get; private set; } = new bool[2]; // [0]=a-file, [1]=h-file
        public bool[] BlackRookMoved { get; private set; } = new bool[2];
        public Vector2Int? EnPassantTarget { get; private set; }
        public int HalfMoveClock { get; private set; }
        public int FullMoveNumber { get; private set; } = 1;
        public List<Move> MoveHistory { get; private set; } = new List<Move>();

        public event Action<Move> OnMoveMade;
        public event Action<PieceColor> OnGameOver;

        public ChessBoard()
        {
            InitializeBoard();
        }

        public void InitializeBoard()
        {
            // Clear board
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    Board[x, y] = ChessPiece.Empty;

            // Place white pieces
            PlacePiece(0, 0, PieceType.Rook, PieceColor.White);
            PlacePiece(1, 0, PieceType.Knight, PieceColor.White);
            PlacePiece(2, 0, PieceType.Bishop, PieceColor.White);
            PlacePiece(3, 0, PieceType.Queen, PieceColor.White);
            PlacePiece(4, 0, PieceType.King, PieceColor.White);
            PlacePiece(5, 0, PieceType.Bishop, PieceColor.White);
            PlacePiece(6, 0, PieceType.Knight, PieceColor.White);
            PlacePiece(7, 0, PieceType.Rook, PieceColor.White);
            for (int x = 0; x < 8; x++)
                PlacePiece(x, 1, PieceType.Pawn, PieceColor.White);

            // Place black pieces
            PlacePiece(0, 7, PieceType.Rook, PieceColor.Black);
            PlacePiece(1, 7, PieceType.Knight, PieceColor.Black);
            PlacePiece(2, 7, PieceType.Bishop, PieceColor.Black);
            PlacePiece(3, 7, PieceType.Queen, PieceColor.Black);
            PlacePiece(4, 7, PieceType.King, PieceColor.Black);
            PlacePiece(5, 7, PieceType.Bishop, PieceColor.Black);
            PlacePiece(6, 7, PieceType.Knight, PieceColor.Black);
            PlacePiece(7, 7, PieceType.Rook, PieceColor.Black);
            for (int x = 0; x < 8; x++)
                PlacePiece(x, 6, PieceType.Pawn, PieceColor.Black);

            CurrentTurn = PieceColor.White;
            WhiteKingMoved = false;
            BlackKingMoved = false;
            WhiteRookMoved = new bool[2];
            BlackRookMoved = new bool[2];
            EnPassantTarget = null;
            HalfMoveClock = 0;
            FullMoveNumber = 1;
            MoveHistory.Clear();
        }

        private void PlacePiece(int x, int y, PieceType type, PieceColor color)
        {
            Board[x, y] = new ChessPiece(type, color);
        }

        public ChessPiece GetPiece(int x, int y)
        {
            if (x < 0 || x > 7 || y < 0 || y > 7) return ChessPiece.Empty;
            return Board[x, y];
        }

        public ChessPiece GetPiece(Vector2Int pos) => GetPiece(pos.x, pos.y);

        public bool IsValidPosition(int x, int y) => x >= 0 && x < 8 && y >= 0 && y < 8;
        public bool IsValidPosition(Vector2Int pos) => IsValidPosition(pos.x, pos.y);

        public List<Move> GetAllLegalMoves(PieceColor color)
        {
            var moves = new List<Move>();
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = Board[x, y];
                    if (piece.Color == color)
                    {
                        moves.AddRange(GetLegalMovesForPiece(new Vector2Int(x, y)));
                    }
                }
            }
            return moves;
        }

        public List<Move> GetLegalMovesForPiece(Vector2Int pos)
        {
            var legalMoves = new List<Move>();
            var pseudoMoves = GetPseudoLegalMoves(pos);

            foreach (var move in pseudoMoves)
            {
                if (IsMoveLegal(move))
                {
                    legalMoves.Add(move);
                }
            }

            return legalMoves;
        }

        private List<Move> GetPseudoLegalMoves(Vector2Int pos)
        {
            var moves = new List<Move>();
            var piece = GetPiece(pos);
            if (piece.IsEmpty) return moves;

            switch (piece.Type)
            {
                case PieceType.Pawn:
                    AddPawnMoves(pos, piece.Color, moves);
                    break;
                case PieceType.Knight:
                    AddKnightMoves(pos, piece.Color, moves);
                    break;
                case PieceType.Bishop:
                    AddSlidingMoves(pos, piece.Color, moves, true, false);
                    break;
                case PieceType.Rook:
                    AddSlidingMoves(pos, piece.Color, moves, false, true);
                    break;
                case PieceType.Queen:
                    AddSlidingMoves(pos, piece.Color, moves, true, true);
                    break;
                case PieceType.King:
                    AddKingMoves(pos, piece.Color, moves);
                    break;
            }

            return moves;
        }

        private void AddPawnMoves(Vector2Int pos, PieceColor color, List<Move> moves)
        {
            int direction = color == PieceColor.White ? 1 : -1;
            int startRow = color == PieceColor.White ? 1 : 6;
            int promotionRow = color == PieceColor.White ? 7 : 0;

            // Forward move
            var forward = new Vector2Int(pos.x, pos.y + direction);
            if (IsValidPosition(forward) && GetPiece(forward).IsEmpty)
            {
                if (forward.y == promotionRow)
                {
                    moves.Add(new Move(pos, forward, PieceType.Queen));
                    moves.Add(new Move(pos, forward, PieceType.Rook));
                    moves.Add(new Move(pos, forward, PieceType.Bishop));
                    moves.Add(new Move(pos, forward, PieceType.Knight));
                }
                else
                {
                    moves.Add(new Move(pos, forward));
                }

                // Double move from start
                if (pos.y == startRow)
                {
                    var doubleForward = new Vector2Int(pos.x, pos.y + 2 * direction);
                    if (GetPiece(doubleForward).IsEmpty)
                    {
                        moves.Add(new Move(pos, doubleForward));
                    }
                }
            }

            // Captures
            for (int dx = -1; dx <= 1; dx += 2)
            {
                var capture = new Vector2Int(pos.x + dx, pos.y + direction);
                if (IsValidPosition(capture))
                {
                    var target = GetPiece(capture);
                    if (!target.IsEmpty && target.Color != color)
                    {
                        if (capture.y == promotionRow)
                        {
                            moves.Add(new Move(pos, capture, PieceType.Queen));
                            moves.Add(new Move(pos, capture, PieceType.Rook));
                            moves.Add(new Move(pos, capture, PieceType.Bishop));
                            moves.Add(new Move(pos, capture, PieceType.Knight));
                        }
                        else
                        {
                            moves.Add(new Move(pos, capture));
                        }
                    }

                    // En passant
                    if (EnPassantTarget.HasValue && capture == EnPassantTarget.Value)
                    {
                        var move = new Move(pos, capture);
                        move.IsEnPassant = true;
                        moves.Add(move);
                    }
                }
            }
        }

        private void AddKnightMoves(Vector2Int pos, PieceColor color, List<Move> moves)
        {
            int[] dx = { -2, -1, 1, 2, 2, 1, -1, -2 };
            int[] dy = { 1, 2, 2, 1, -1, -2, -2, -1 };

            for (int i = 0; i < 8; i++)
            {
                var to = new Vector2Int(pos.x + dx[i], pos.y + dy[i]);
                if (IsValidPosition(to))
                {
                    var target = GetPiece(to);
                    if (target.IsEmpty || target.Color != color)
                    {
                        moves.Add(new Move(pos, to));
                    }
                }
            }
        }

        private void AddSlidingMoves(Vector2Int pos, PieceColor color, List<Move> moves, bool diagonal, bool straight)
        {
            var directions = new List<Vector2Int>();
            if (diagonal)
            {
                directions.Add(new Vector2Int(1, 1));
                directions.Add(new Vector2Int(1, -1));
                directions.Add(new Vector2Int(-1, 1));
                directions.Add(new Vector2Int(-1, -1));
            }
            if (straight)
            {
                directions.Add(new Vector2Int(1, 0));
                directions.Add(new Vector2Int(-1, 0));
                directions.Add(new Vector2Int(0, 1));
                directions.Add(new Vector2Int(0, -1));
            }

            foreach (var dir in directions)
            {
                var current = pos + dir;
                while (IsValidPosition(current))
                {
                    var target = GetPiece(current);
                    if (target.IsEmpty)
                    {
                        moves.Add(new Move(pos, current));
                    }
                    else
                    {
                        if (target.Color != color)
                        {
                            moves.Add(new Move(pos, current));
                        }
                        break;
                    }
                    current += dir;
                }
            }
        }

        private void AddKingMoves(Vector2Int pos, PieceColor color, List<Move> moves)
        {
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    var to = new Vector2Int(pos.x + dx, pos.y + dy);
                    if (IsValidPosition(to))
                    {
                        var target = GetPiece(to);
                        if (target.IsEmpty || target.Color != color)
                        {
                            moves.Add(new Move(pos, to));
                        }
                    }
                }
            }

            // Castling
            bool kingMoved = color == PieceColor.White ? WhiteKingMoved : BlackKingMoved;
            bool[] rookMoved = color == PieceColor.White ? WhiteRookMoved : BlackRookMoved;
            int row = color == PieceColor.White ? 0 : 7;

            if (!kingMoved && !IsInCheck(color))
            {
                // King-side castling
                if (!rookMoved[1] && 
                    GetPiece(5, row).IsEmpty && 
                    GetPiece(6, row).IsEmpty &&
                    !IsSquareAttacked(new Vector2Int(5, row), color) &&
                    !IsSquareAttacked(new Vector2Int(6, row), color))
                {
                    var move = new Move(pos, new Vector2Int(6, row));
                    move.IsCastling = true;
                    moves.Add(move);
                }

                // Queen-side castling
                if (!rookMoved[0] && 
                    GetPiece(1, row).IsEmpty && 
                    GetPiece(2, row).IsEmpty && 
                    GetPiece(3, row).IsEmpty &&
                    !IsSquareAttacked(new Vector2Int(2, row), color) &&
                    !IsSquareAttacked(new Vector2Int(3, row), color))
                {
                    var move = new Move(pos, new Vector2Int(2, row));
                    move.IsCastling = true;
                    moves.Add(move);
                }
            }
        }

        private bool IsSquareAttacked(Vector2Int square, PieceColor defendingColor)
        {
            PieceColor attackingColor = defendingColor == PieceColor.White ? PieceColor.Black : PieceColor.White;

            // Check for pawn attacks
            int pawnDir = defendingColor == PieceColor.White ? 1 : -1;
            for (int dx = -1; dx <= 1; dx += 2)
            {
                var pawnPos = new Vector2Int(square.x + dx, square.y + pawnDir);
                if (IsValidPosition(pawnPos))
                {
                    var piece = GetPiece(pawnPos);
                    if (piece.Type == PieceType.Pawn && piece.Color == attackingColor)
                        return true;
                }
            }

            // Check for knight attacks
            int[] knightDx = { -2, -1, 1, 2, 2, 1, -1, -2 };
            int[] knightDy = { 1, 2, 2, 1, -1, -2, -2, -1 };
            for (int i = 0; i < 8; i++)
            {
                var knightPos = new Vector2Int(square.x + knightDx[i], square.y + knightDy[i]);
                if (IsValidPosition(knightPos))
                {
                    var piece = GetPiece(knightPos);
                    if (piece.Type == PieceType.Knight && piece.Color == attackingColor)
                        return true;
                }
            }

            // Check for king attacks
            for (int dx = -1; dx <= 1; dx++)
            {
                for (int dy = -1; dy <= 1; dy++)
                {
                    if (dx == 0 && dy == 0) continue;
                    var kingPos = new Vector2Int(square.x + dx, square.y + dy);
                    if (IsValidPosition(kingPos))
                    {
                        var piece = GetPiece(kingPos);
                        if (piece.Type == PieceType.King && piece.Color == attackingColor)
                            return true;
                    }
                }
            }

            // Check for sliding piece attacks (bishop, rook, queen)
            var diagonals = new Vector2Int[] {
                new Vector2Int(1, 1), new Vector2Int(1, -1),
                new Vector2Int(-1, 1), new Vector2Int(-1, -1)
            };
            var straights = new Vector2Int[] {
                new Vector2Int(1, 0), new Vector2Int(-1, 0),
                new Vector2Int(0, 1), new Vector2Int(0, -1)
            };

            foreach (var dir in diagonals)
            {
                var current = square + dir;
                while (IsValidPosition(current))
                {
                    var piece = GetPiece(current);
                    if (!piece.IsEmpty)
                    {
                        if (piece.Color == attackingColor && 
                            (piece.Type == PieceType.Bishop || piece.Type == PieceType.Queen))
                            return true;
                        break;
                    }
                    current += dir;
                }
            }

            foreach (var dir in straights)
            {
                var current = square + dir;
                while (IsValidPosition(current))
                {
                    var piece = GetPiece(current);
                    if (!piece.IsEmpty)
                    {
                        if (piece.Color == attackingColor && 
                            (piece.Type == PieceType.Rook || piece.Type == PieceType.Queen))
                            return true;
                        break;
                    }
                    current += dir;
                }
            }

            return false;
        }

        private Vector2Int FindKing(PieceColor color)
        {
            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = Board[x, y];
                    if (piece.Type == PieceType.King && piece.Color == color)
                        return new Vector2Int(x, y);
                }
            }
            return new Vector2Int(-1, -1);
        }

        public bool IsInCheck(PieceColor color)
        {
            var kingPos = FindKing(color);
            return IsSquareAttacked(kingPos, color);
        }

        private bool IsMoveLegal(Move move)
        {
            var piece = GetPiece(move.From);
            
            // Make temporary move
            var capturedPiece = Board[move.To.x, move.To.y];
            Board[move.To.x, move.To.y] = piece;
            Board[move.From.x, move.From.y] = ChessPiece.Empty;

            // Handle en passant capture
            ChessPiece enPassantCaptured = ChessPiece.Empty;
            if (move.IsEnPassant)
            {
                int captureY = piece.Color == PieceColor.White ? move.To.y - 1 : move.To.y + 1;
                enPassantCaptured = Board[move.To.x, captureY];
                Board[move.To.x, captureY] = ChessPiece.Empty;
            }

            bool isLegal = !IsInCheck(piece.Color);

            // Undo move
            Board[move.From.x, move.From.y] = piece;
            Board[move.To.x, move.To.y] = capturedPiece;
            if (move.IsEnPassant)
            {
                int captureY = piece.Color == PieceColor.White ? move.To.y - 1 : move.To.y + 1;
                Board[move.To.x, captureY] = enPassantCaptured;
            }

            return isLegal;
        }

        public bool MakeMove(Move move)
        {
            var piece = GetPiece(move.From);
            if (piece.IsEmpty || piece.Color != CurrentTurn)
                return false;

            var legalMoves = GetLegalMovesForPiece(move.From);
            Move? legalMove = null;
            foreach (var m in legalMoves)
            {
                if (m.To == move.To && m.Promotion == move.Promotion)
                {
                    legalMove = m;
                    break;
                }
            }

            if (!legalMove.HasValue)
                return false;

            move = legalMove.Value;

            // Update half-move clock
            var captured = GetPiece(move.To);
            if (piece.Type == PieceType.Pawn || !captured.IsEmpty)
                HalfMoveClock = 0;
            else
                HalfMoveClock++;

            // Handle special moves
            if (move.IsCastling)
            {
                int row = piece.Color == PieceColor.White ? 0 : 7;
                if (move.To.x == 6) // King-side
                {
                    Board[5, row] = Board[7, row];
                    Board[7, row] = ChessPiece.Empty;
                }
                else // Queen-side
                {
                    Board[3, row] = Board[0, row];
                    Board[0, row] = ChessPiece.Empty;
                }
            }

            if (move.IsEnPassant)
            {
                int captureY = piece.Color == PieceColor.White ? move.To.y - 1 : move.To.y + 1;
                Board[move.To.x, captureY] = ChessPiece.Empty;
            }

            // Update en passant target
            if (piece.Type == PieceType.Pawn && Mathf.Abs(move.To.y - move.From.y) == 2)
            {
                EnPassantTarget = new Vector2Int(move.From.x, (move.From.y + move.To.y) / 2);
            }
            else
            {
                EnPassantTarget = null;
            }

            // Update castling rights
            if (piece.Type == PieceType.King)
            {
                if (piece.Color == PieceColor.White)
                    WhiteKingMoved = true;
                else
                    BlackKingMoved = true;
            }
            if (piece.Type == PieceType.Rook)
            {
                if (piece.Color == PieceColor.White)
                {
                    if (move.From.x == 0) WhiteRookMoved[0] = true;
                    if (move.From.x == 7) WhiteRookMoved[1] = true;
                }
                else
                {
                    if (move.From.x == 0) BlackRookMoved[0] = true;
                    if (move.From.x == 7) BlackRookMoved[1] = true;
                }
            }

            // Make the move
            if (move.Promotion != PieceType.None)
            {
                Board[move.To.x, move.To.y] = new ChessPiece(move.Promotion, piece.Color);
            }
            else
            {
                Board[move.To.x, move.To.y] = piece;
            }
            Board[move.From.x, move.From.y] = ChessPiece.Empty;

            MoveHistory.Add(move);

            // Update turn
            if (CurrentTurn == PieceColor.Black)
                FullMoveNumber++;
            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;

            OnMoveMade?.Invoke(move);

            // Check for game over
            if (IsGameOver(out PieceColor winner))
            {
                OnGameOver?.Invoke(winner);
            }

            return true;
        }

        public bool IsGameOver(out PieceColor winner)
        {
            winner = PieceColor.None;
            var legalMoves = GetAllLegalMoves(CurrentTurn);

            if (legalMoves.Count == 0)
            {
                if (IsInCheck(CurrentTurn))
                {
                    // Checkmate
                    winner = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
                }
                // else: Stalemate (winner remains None)
                return true;
            }

            // 50-move rule
            if (HalfMoveClock >= 100)
            {
                return true;
            }

            return false;
        }

        public ChessBoard Clone()
        {
            var clone = new ChessBoard();
            for (int x = 0; x < 8; x++)
                for (int y = 0; y < 8; y++)
                    clone.Board[x, y] = Board[x, y];

            clone.CurrentTurn = CurrentTurn;
            clone.WhiteKingMoved = WhiteKingMoved;
            clone.BlackKingMoved = BlackKingMoved;
            clone.WhiteRookMoved = (bool[])WhiteRookMoved.Clone();
            clone.BlackRookMoved = (bool[])BlackRookMoved.Clone();
            clone.EnPassantTarget = EnPassantTarget;
            clone.HalfMoveClock = HalfMoveClock;
            clone.FullMoveNumber = FullMoveNumber;
            return clone;
        }
    }
}
