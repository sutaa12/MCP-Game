using System.Collections.Generic;
using UnityEngine;

namespace Chess
{
    public class ChessAI
    {
        private int maxDepth;
        private System.Random random;

        // Piece values for evaluation
        private static readonly Dictionary<PieceType, int> PieceValues = new Dictionary<PieceType, int>
        {
            { PieceType.Pawn, 100 },
            { PieceType.Knight, 320 },
            { PieceType.Bishop, 330 },
            { PieceType.Rook, 500 },
            { PieceType.Queen, 900 },
            { PieceType.King, 20000 }
        };

        // Piece-square tables for positional evaluation
        private static readonly int[,] PawnTable = {
            {  0,  0,  0,  0,  0,  0,  0,  0 },
            { 50, 50, 50, 50, 50, 50, 50, 50 },
            { 10, 10, 20, 30, 30, 20, 10, 10 },
            {  5,  5, 10, 25, 25, 10,  5,  5 },
            {  0,  0,  0, 20, 20,  0,  0,  0 },
            {  5, -5,-10,  0,  0,-10, -5,  5 },
            {  5, 10, 10,-20,-20, 10, 10,  5 },
            {  0,  0,  0,  0,  0,  0,  0,  0 }
        };

        private static readonly int[,] KnightTable = {
            {-50,-40,-30,-30,-30,-30,-40,-50 },
            {-40,-20,  0,  0,  0,  0,-20,-40 },
            {-30,  0, 10, 15, 15, 10,  0,-30 },
            {-30,  5, 15, 20, 20, 15,  5,-30 },
            {-30,  0, 15, 20, 20, 15,  0,-30 },
            {-30,  5, 10, 15, 15, 10,  5,-30 },
            {-40,-20,  0,  5,  5,  0,-20,-40 },
            {-50,-40,-30,-30,-30,-30,-40,-50 }
        };

        private static readonly int[,] BishopTable = {
            {-20,-10,-10,-10,-10,-10,-10,-20 },
            {-10,  0,  0,  0,  0,  0,  0,-10 },
            {-10,  0,  5, 10, 10,  5,  0,-10 },
            {-10,  5,  5, 10, 10,  5,  5,-10 },
            {-10,  0, 10, 10, 10, 10,  0,-10 },
            {-10, 10, 10, 10, 10, 10, 10,-10 },
            {-10,  5,  0,  0,  0,  0,  5,-10 },
            {-20,-10,-10,-10,-10,-10,-10,-20 }
        };

        private static readonly int[,] RookTable = {
            {  0,  0,  0,  0,  0,  0,  0,  0 },
            {  5, 10, 10, 10, 10, 10, 10,  5 },
            { -5,  0,  0,  0,  0,  0,  0, -5 },
            { -5,  0,  0,  0,  0,  0,  0, -5 },
            { -5,  0,  0,  0,  0,  0,  0, -5 },
            { -5,  0,  0,  0,  0,  0,  0, -5 },
            { -5,  0,  0,  0,  0,  0,  0, -5 },
            {  0,  0,  0,  5,  5,  0,  0,  0 }
        };

        private static readonly int[,] QueenTable = {
            {-20,-10,-10, -5, -5,-10,-10,-20 },
            {-10,  0,  0,  0,  0,  0,  0,-10 },
            {-10,  0,  5,  5,  5,  5,  0,-10 },
            { -5,  0,  5,  5,  5,  5,  0, -5 },
            {  0,  0,  5,  5,  5,  5,  0, -5 },
            {-10,  5,  5,  5,  5,  5,  0,-10 },
            {-10,  0,  5,  0,  0,  0,  0,-10 },
            {-20,-10,-10, -5, -5,-10,-10,-20 }
        };

        private static readonly int[,] KingMiddleGameTable = {
            {-30,-40,-40,-50,-50,-40,-40,-30 },
            {-30,-40,-40,-50,-50,-40,-40,-30 },
            {-30,-40,-40,-50,-50,-40,-40,-30 },
            {-30,-40,-40,-50,-50,-40,-40,-30 },
            {-20,-30,-30,-40,-40,-30,-30,-20 },
            {-10,-20,-20,-20,-20,-20,-20,-10 },
            { 20, 20,  0,  0,  0,  0, 20, 20 },
            { 20, 30, 10,  0,  0, 10, 30, 20 }
        };

        private static readonly int[,] KingEndGameTable = {
            {-50,-40,-30,-20,-20,-30,-40,-50 },
            {-30,-20,-10,  0,  0,-10,-20,-30 },
            {-30,-10, 20, 30, 30, 20,-10,-30 },
            {-30,-10, 30, 40, 40, 30,-10,-30 },
            {-30,-10, 30, 40, 40, 30,-10,-30 },
            {-30,-10, 20, 30, 30, 20,-10,-30 },
            {-30,-30,  0,  0,  0,  0,-30,-30 },
            {-50,-30,-30,-30,-30,-30,-30,-50 }
        };

        public ChessAI(int depth = 4)
        {
            maxDepth = depth;
            random = new System.Random();
        }

        public Move? GetBestMove(ChessBoard board)
        {
            var moves = board.GetAllLegalMoves(board.CurrentTurn);
            if (moves.Count == 0) return null;

            // Shuffle moves for variety
            ShuffleMoves(moves);

            Move? bestMove = null;
            int bestScore = int.MinValue;
            int alpha = int.MinValue;
            int beta = int.MaxValue;

            foreach (var move in moves)
            {
                var clonedBoard = board.Clone();
                clonedBoard.MakeMove(move);
                
                int score = -AlphaBeta(clonedBoard, maxDepth - 1, -beta, -alpha);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = move;
                }

                alpha = Mathf.Max(alpha, score);
            }

            return bestMove;
        }

        private int AlphaBeta(ChessBoard board, int depth, int alpha, int beta)
        {
            if (depth == 0)
            {
                return QuiescenceSearch(board, alpha, beta, 4);
            }

            var moves = board.GetAllLegalMoves(board.CurrentTurn);

            if (moves.Count == 0)
            {
                if (board.IsInCheck(board.CurrentTurn))
                {
                    return -20000 - depth; // Checkmate - prefer faster mate
                }
                return 0; // Stalemate
            }

            // Order moves for better pruning
            OrderMoves(board, moves);

            foreach (var move in moves)
            {
                var clonedBoard = board.Clone();
                clonedBoard.MakeMove(move);

                int score = -AlphaBeta(clonedBoard, depth - 1, -beta, -alpha);

                if (score >= beta)
                {
                    return beta; // Beta cutoff
                }

                alpha = Mathf.Max(alpha, score);
            }

            return alpha;
        }

        private int QuiescenceSearch(ChessBoard board, int alpha, int beta, int depth)
        {
            int standPat = Evaluate(board);

            if (depth == 0)
            {
                return standPat;
            }

            if (standPat >= beta)
            {
                return beta;
            }

            if (standPat > alpha)
            {
                alpha = standPat;
            }

            var moves = board.GetAllLegalMoves(board.CurrentTurn);
            
            // Only consider captures
            var captures = new List<Move>();
            foreach (var move in moves)
            {
                if (!board.GetPiece(move.To).IsEmpty || move.IsEnPassant)
                {
                    captures.Add(move);
                }
            }

            OrderMoves(board, captures);

            foreach (var move in captures)
            {
                var clonedBoard = board.Clone();
                clonedBoard.MakeMove(move);

                int score = -QuiescenceSearch(clonedBoard, -beta, -alpha, depth - 1);

                if (score >= beta)
                {
                    return beta;
                }

                alpha = Mathf.Max(alpha, score);
            }

            return alpha;
        }

        private void OrderMoves(ChessBoard board, List<Move> moves)
        {
            moves.Sort((a, b) => {
                int scoreA = MoveScore(board, a);
                int scoreB = MoveScore(board, b);
                return scoreB.CompareTo(scoreA);
            });
        }

        private int MoveScore(ChessBoard board, Move move)
        {
            int score = 0;

            var captured = board.GetPiece(move.To);
            var moving = board.GetPiece(move.From);

            // Prioritize captures
            if (!captured.IsEmpty)
            {
                score += 10 * PieceValues[captured.Type] - PieceValues[moving.Type];
            }

            // Prioritize promotions
            if (move.Promotion != PieceType.None)
            {
                score += PieceValues[move.Promotion];
            }

            // Prioritize castling
            if (move.IsCastling)
            {
                score += 50;
            }

            return score;
        }

        private int Evaluate(ChessBoard board)
        {
            int score = 0;
            int whiteMaterial = 0;
            int blackMaterial = 0;

            for (int x = 0; x < 8; x++)
            {
                for (int y = 0; y < 8; y++)
                {
                    var piece = board.GetPiece(x, y);
                    if (piece.IsEmpty) continue;

                    int value = PieceValues[piece.Type];
                    int positionValue = GetPositionValue(piece, x, y, whiteMaterial + blackMaterial < 2600);

                    if (piece.Color == PieceColor.White)
                    {
                        whiteMaterial += value;
                        score += value + positionValue;
                    }
                    else
                    {
                        blackMaterial += value;
                        score -= value + positionValue;
                    }
                }
            }

            // Mobility bonus
            int whiteMobility = board.CurrentTurn == PieceColor.White ? 
                board.GetAllLegalMoves(PieceColor.White).Count : 0;
            int blackMobility = board.CurrentTurn == PieceColor.Black ? 
                board.GetAllLegalMoves(PieceColor.Black).Count : 0;
            score += (whiteMobility - blackMobility) * 5;

            // Return score from current player's perspective
            return board.CurrentTurn == PieceColor.White ? score : -score;
        }

        private int GetPositionValue(ChessPiece piece, int x, int y, bool isEndGame)
        {
            int tableX = x;
            int tableY = piece.Color == PieceColor.White ? 7 - y : y;

            switch (piece.Type)
            {
                case PieceType.Pawn:
                    return PawnTable[tableY, tableX];
                case PieceType.Knight:
                    return KnightTable[tableY, tableX];
                case PieceType.Bishop:
                    return BishopTable[tableY, tableX];
                case PieceType.Rook:
                    return RookTable[tableY, tableX];
                case PieceType.Queen:
                    return QueenTable[tableY, tableX];
                case PieceType.King:
                    return isEndGame ? KingEndGameTable[tableY, tableX] : KingMiddleGameTable[tableY, tableX];
                default:
                    return 0;
            }
        }

        private void ShuffleMoves(List<Move> moves)
        {
            for (int i = moves.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                var temp = moves[i];
                moves[i] = moves[j];
                moves[j] = temp;
            }
        }
    }
}
