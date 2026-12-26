using System.Collections.Generic;
using System.Drawing;

namespace Scacchi.ChessPieces
{
    public abstract class Piece
    {
        public string Color { get; set; }  // "white" o "black"
        public Image Image { get; set; }
        public bool HasMoved { get; set; } = false;  //verfica se un pezzo  è stao mai mosso
        public virtual string Symbol => "";
        public string Name { get; protected set; }  // es. "pawn", "rook"

        protected Piece(string color, Image image)
        {
            Color = color;
            Image = image;
        }

        // Metodo astratto per calcolare mosse valide da implementare in ogni pezzo
        public abstract List<(int, int)> GetValidMoves(int row, int col, Piece[,] board);
        public abstract List<(int, int)> GetAttackMoves(int row, int col, Piece[,] board);
        public virtual List<(int, int)> GetProtectedSquares(int row, int col, Piece[,] board)
        {
            return new List<(int, int)>(); // default vuoto
        }
    }
}
