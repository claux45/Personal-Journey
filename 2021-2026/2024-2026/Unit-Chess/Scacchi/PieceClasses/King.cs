using System;
using System.Collections.Generic;
using System.Drawing;

namespace Scacchi.ChessPieces
{
    public class King : Piece
    {
        public King(string color, Image image) : base(color, image)
        {
            Name = "king";
        }
        public override string Symbol => "K";
        public override List<(int, int)> GetValidMoves(int row, int col, Piece[,] board)
        {
            var moves = new List<(int, int)>();

            // Trova posizione del re avversario
            Point? opponentKingPos = null;
            string opponentColor = this.Color == "white" ? "black" : "white";

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (board[r, c] is King k && k.Color == opponentColor)
                    {
                        opponentKingPos = new Point(r, c);
                        break;
                    }
                }
                if (opponentKingPos != null) break;
            }

            // Arrocco (puoi lasciare come prima)
            if (!this.HasMoved && !IsInCheck(row, col, board))
            {
                if (CanCastleShort(board, row, col, this.Color))
                    moves.Add((row, col + 2));

                if (CanCastleLong(board, row, col, this.Color))
                    moves.Add((row, col - 2));
            }

            int[,] steps = new int[,]
            {
        { -1, -1 }, { -1, 0 }, { -1, 1 },
        { 0, -1 },            { 0, 1 },
        { 1, -1 },  { 1, 0 }, { 1, 1 }
            };

            for (int i = 0; i < steps.GetLength(0); i++)
            {
                int r = row + steps[i, 0];
                int c = col + steps[i, 1];

                if (IsInside(r, c) && (board[r, c] == null || board[r, c].Color != this.Color))
                {
                    // Controlla se la casella è adiacente al re avversario
                    bool isAdjacentToOpponentKing = false;

                    if (opponentKingPos != null)
                    {
                        int dr = Math.Abs(r - opponentKingPos.Value.X);
                        int dc = Math.Abs(c - opponentKingPos.Value.Y);

                        if (dr <= 1 && dc <= 1)
                        {
                            // La casella è adiacente al re avversario → scarta
                            isAdjacentToOpponentKing = true;
                        }
                    }

                    if (!isAdjacentToOpponentKing)
                        moves.Add((r, c));
                }
            }

            return moves;
        }

        private bool CanCastleShort(Piece[,] board, int row, int col, string color)
        {
            var rook = board[row, 7] as Rook;
            if (rook == null || rook.Color != color || rook.HasMoved) return false;

            if (board[row, 5] != null || board[row, 6] != null) return false;

            if (IsInCheck(row, col, board) || IsInCheck(row, col + 1, board) || IsInCheck(row, col + 2, board))
                return false;

            return true;
        }

        private bool CanCastleLong(Piece[,] board, int row, int col, string color)
        {
            var rook = board[row, 0] as Rook;
            if (rook == null || rook.Color != color || rook.HasMoved) return false;

            if (board[row, 1] != null || board[row, 2] != null || board[row, 3] != null) return false;

            if (IsInCheck(row, col, board) || IsInCheck(row, col - 1, board) || IsInCheck(row, col - 2, board))
                return false;

            return true;
        }

        private bool IsInCheck(int row, int col, Piece[,] board)
        {
            // ⚠️ DA IMPLEMENTARE nel GameManager per controllo vero
            // Questo è un segnaposto per evitare errori
            return false;
        }

        private bool IsInside(int r, int c) => r >= 0 && r < 8 && c >= 0 && c < 8;

        public override List<(int, int)> GetAttackMoves(int row, int col, Piece[,] board)
        {
            return new List<(int, int)>();
        }

        public override List<(int, int)> GetProtectedSquares(int row, int col, Piece[,] board)
        {
            var protectedSquares = new List<(int, int)>();
            int[,] directions = new int[,]
            {
                { -1, -1 }, { -1, 0 }, { -1, 1 },
                { 0, -1 },            { 0, 1 },
                { 1, -1 },  { 1, 0 }, { 1, 1 }
            };

            for (int d = 0; d < directions.GetLength(0); d++)
            {
                int r = row + directions[d, 0];
                int c = col + directions[d, 1];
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
