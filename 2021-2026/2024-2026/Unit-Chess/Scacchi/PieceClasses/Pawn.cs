using System;
using System.Collections.Generic;
using System.Drawing;

namespace Scacchi.ChessPieces
{
    public class Pawn : Piece
    {
        public Pawn(string color, Image image) : base(color, image)
        {
            Name = "pawn";
        }
        public override string Symbol => "";
        public override List<(int, int)> GetValidMoves(int row, int col, Piece[,] board)
        {
            var validMoves = new List<(int, int)>();
            int direction = Color == "white" ? -1 : 1;
            int nextRow = row + direction;

            // Movimento semplice in avanti
            if (IsInside(nextRow, col) && board[nextRow, col] == null)
            {
                validMoves.Add((nextRow, col));

                // Prima mossa: due passi avanti
                int startRow = Color == "white" ? 6 : 1;
                int doubleStepRow = row + 2 * direction;
                if (row == startRow && board[doubleStepRow, col] == null)
                {
                    validMoves.Add((doubleStepRow, col));
                }
            }

            // Catture diagonali
            for (int dc = -1; dc <= 1; dc += 2)
            {
                int diagCol = col + dc;
                if (IsInside(nextRow, diagCol))
                {
                    Piece target = board[nextRow, diagCol];
                    if (target != null && target.Color != Color && !(target is King))
                    {
                        validMoves.Add((nextRow, diagCol));
                    }
                }
            }

            // En passant
            if (GameState.EnPassantTarget.HasValue)
            {
                Point ep = GameState.EnPassantTarget.Value;
                if (Math.Abs(ep.Y - col) == 1 && ep.X == row + direction)
                {
                    validMoves.Add((ep.X, ep.Y));
                }
            }

            return validMoves;
        }
        private bool IsInside(int row, int col)
        {
            return row >= 0 && row < 8 && col >= 0 && col < 8;
        }
        public override List<(int, int)> GetAttackMoves(int row, int col, Piece[,] board)
        {
            List<(int, int)> moves = new List<(int, int)>();
            int direction = (Color == "white") ? -1 : 1;

            int newRow = row + direction;

            if (newRow >= 0 && newRow < 8)
            {
                if (col - 1 >= 0)
                    moves.Add((newRow, col - 1));
                if (col + 1 < 8)
                    moves.Add((newRow, col + 1));
            }

            return moves;
        }
        public override List<(int, int)> GetProtectedSquares(int row, int col, Piece[,] board)
        {
            var protectedSquares = new List<(int, int)>();
            int direction = (this.Color == "white") ? -1 : 1;

            int[] colsToCheck = { col - 1, col + 1 };

            foreach (int c in colsToCheck)
            {
                int r = row + direction;
                if (IsInside(r, c))
                {
                    if (board[r, c] == null || board[r, c].Color == this.Color)
                        protectedSquares.Add((r, c));
                }
            }

            return protectedSquares;
        }

    }
}
