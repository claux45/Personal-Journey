using System.Collections.Generic;
using System.Drawing;

namespace Scacchi.ChessPieces
{
    public class Rook : Piece
    {
        public Rook(string color, Image image) : base(color, image)
        {
            Name = "rook";
        }
        public override string Symbol => "R";

        public override List<(int, int)> GetValidMoves(int row, int col, Piece[,] board)
        {
            var moves = new List<(int, int)>();

            int[,] directions = new int[,] { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 } };

            for (int d = 0; d < directions.GetLength(0); d++)
            {
                int dx = directions[d, 0];
                int dy = directions[d, 1];
                int r = row + dx;
                int c = col + dy;

                while (IsInside(r, c))
                {
                    if (board[r, c] == null)
                    {
                        moves.Add((r, c));
                    }
                    else
                    {
                        if (board[r, c].Color != Color && !(board[r, c] is King))
                            moves.Add((r, c));
                        break; // non può andare oltre un pezzo
                    }

                    r += dx;
                    c += dy;
                }
            }

            return moves;
        }

        private bool IsInside(int r, int c) => r >= 0 && r < 8 && c >= 0 && c < 8;
        public override List<(int, int)> GetAttackMoves(int row, int col, Piece[,] board)
        {
            var attackMoves = new List<(int, int)>();
            int[,] directions = new int[,]
            {
        { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 }
            };

            for (int d = 0; d < 4; d++)
            {
                int r = row + directions[d, 0];
                int c = col + directions[d, 1];

                while (IsInside(r, c))
                {
                    if (board[r, c] == null)
                        attackMoves.Add((r, c));
                    else
                    {
                        // ✅ ora include anche il Re (per scacco)
                        if (board[r, c].Color != Color)
                            attackMoves.Add((r, c));
                        break;
                    }

                    r += directions[d, 0];
                    c += directions[d, 1];
                }
            }

            return attackMoves;
        }
        public override List<(int, int)> GetProtectedSquares(int row, int col, Piece[,] board)
        {
            var protectedSquares = new List<(int, int)>();
            int[,] directions = new int[,] { { -1, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 } };

            for (int d = 0; d < directions.GetLength(0); d++)
            {
                int dx = directions[d, 0];
                int dy = directions[d, 1];
                int r = row + dx;
                int c = col + dy;

                while (IsInside(r, c))
                {
                    if (board[r, c] == null)
                    {
                        protectedSquares.Add((r, c));
                    }
                    else
                    {
                        // Se c'è un pezzo alleato, è protetto
                        if (board[r, c].Color == this.Color)
                            protectedSquares.Add((r, c));

                        break;
                    }

                    r += dx;
                    c += dy;
                }
            }

            return protectedSquares;
        }



    }
}
    