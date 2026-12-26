using System.Collections.Generic;
using System.Drawing;

namespace Scacchi.ChessPieces
{
    public class Knight : Piece
    {
        public Knight(string color, Image image) : base(color, image)
        {
            Name = "knight";
        }
        public override string Symbol => "N";
        public override List<(int, int)> GetValidMoves(int row, int col, Piece[,] board)
        {
            var moves = new List<(int, int)>();
            int[,] steps = new int[,]
            {
                { -2, -1 }, { -2, 1 }, { -1, -2 }, { -1, 2 },
                { 1, -2 }, { 1, 2 }, { 2, -1 }, { 2, 1 }
            };

            for (int i = 0; i < steps.GetLength(0); i++)
            {
                int r = row + steps[i, 0];
                int c = col + steps[i, 1];

                if (IsInside(r, c) && (board[r, c] == null || (board[r, c].Color != Color && !(board[r, c] is King))))
                    moves.Add((r, c));
            }

            return moves;
        }

        private bool IsInside(int r, int c) => r >= 0 && r < 8 && c >= 0 && c < 8;
        public override List<(int, int)> GetAttackMoves(int row, int col, Piece[,] board)
        {
            var moves = new List<(int, int)>();
            int[,] offsets = new int[,]
            {
        { -2, -1 }, { -2, 1 }, { -1, -2 }, { -1, 2 },
        { 1, -2 }, { 1, 2 }, { 2, -1 }, { 2, 1 }
            };

            for (int i = 0; i < 8; i++)
            {
                int r = row + offsets[i, 0];
                int c = col + offsets[i, 1];

                if (IsInside(r, c))
                {
                    // Se è vuota o c'è un nemico (non importa se re o no)
                    if (board[r, c] == null || board[r, c].Color != Color)
                        moves.Add((r, c));
                }
            }

            return moves;
        }
        public override List<(int, int)> GetProtectedSquares(int row, int col, Piece[,] board)
        {
            var protectedSquares = new List<(int, int)>();
            int[,] moves = new int[,]
            {
        { -2, -1 }, { -2, 1 }, { -1, -2 }, { -1, 2 },
        { 1, -2 }, { 1, 2 }, { 2, -1 }, { 2, 1 }
            };

            for (int i = 0; i < moves.GetLength(0); i++)
            {
                int r = row + moves[i, 0];
                int c = col + moves[i, 1];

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
