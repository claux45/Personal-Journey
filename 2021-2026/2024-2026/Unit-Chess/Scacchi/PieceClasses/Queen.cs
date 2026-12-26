using System.Collections.Generic;
using System.Drawing;

namespace Scacchi.ChessPieces
{
    public class Queen : Piece
    {
        public Queen(string color, Image image) : base(color, image)
        {
            Name = "queen";
        }
        public override string Symbol => "Q";
        public override List<(int, int)> GetValidMoves(int row, int col, Piece[,] board)
        {
            var moves = new List<(int, int)>();
            int[,] directions = new int[,]
            {
                { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 },
                { -1, -1 }, { -1, 1 }, { 1, -1 }, { 1, 1 }
            };

            for (int d = 0; d < 8; d++)
            {
                int r = row + directions[d, 0];
                int c = col + directions[d, 1];

                while (IsInside(r, c))
                {
                    if (board[r, c] == null)
                        moves.Add((r, c));
                    else
                    {
                        if (board[r, c].Color != Color && !(board[r, c] is King))
                            moves.Add((r, c));
                        break;
                    }
                    r += directions[d, 0];
                    c += directions[d, 1];
                }
            }

            return moves;
        }

        private bool IsInside(int r, int c) => r >= 0 && r < 8 && c >= 0 && c < 8;
        public override List<(int, int)> GetAttackMoves(int row, int col, Piece[,] board)
        {
            var moves = new List<(int, int)>();
            int[,] directions = new int[,]
            {
        { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 },
        { -1, -1 }, { -1, 1 }, { 1, -1 }, { 1, 1 }
            };

            for (int d = 0; d < 8; d++)
            {
                int r = row + directions[d, 0];
                int c = col + directions[d, 1];

                while (IsInside(r, c))
                {
                    if (board[r, c] == null)
                        moves.Add((r, c));
                    else
                    {
                        if (board[r, c].Color != Color)
                            moves.Add((r, c));
                        break;
                    }
                    r += directions[d, 0];
                    c += directions[d, 1];
                }
            }

            return moves;
        }
        public override List<(int, int)> GetProtectedSquares(int row, int col, Piece[,] board)
        {
            var protectedSquares = new List<(int, int)>();
            int[,] directions = new int[,]
            {
                { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 },
                { -1, -1 }, { -1, 1 }, { 1, -1 }, { 1, 1 }
            };

            for (int d = 0; d < 8; d++)
            {
                int r = row + directions[d, 0];
                int c = col + directions[d, 1];

                while (IsInside(r, c))
                {
                    if (board[r, c] == null)
                    {
                        r += directions[d, 0];
                        c += directions[d, 1];
                        continue;
                    }

                    if (board[r, c].Color == Color) // alleato → protetto
                        protectedSquares.Add((r, c));

                    break; // qualsiasi pezzo blocca il raggio
                }
            }

            return protectedSquares;
        }

    }
}
