using Scacchi.ChessPieces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scacchi.PieceClasses
{
    public partial class GameFinalsForm : Form
    {
        private Piece[,] boardPieces = new Piece[8, 8];
        private List<Point> highlightedMoves = new List<Point>(); //struttura dati per tenere traccia dei cerchi

        public string finaleType;


        private PictureBox[,] tiles = new PictureBox[8, 8];
        public GameFinalsForm(string namepiece)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            GenerateChessBoard();
            finaleType = namepiece;
            if (finaleType =="Queen")
                SetupInitialPositionQueenRandom();
            if (finaleType == "Rook")
                SetupInitialPositionRookRandom();
            if (finaleType == "Bishops")
                SetupInitialPositionBishopsRandom();

        }

        private void GameFinalsForm_Load(object sender, EventArgs e)
        {
            buttonGoBack.Visible = true;
        }
        private void GenerateChessBoard()
        {
            int tileSize = panelChessBoard.Width / 8; // supponendo sia quadrato

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    PictureBox tile = new PictureBox
                    {
                        Width = tileSize,
                        Height = tileSize,
                        Location = new Point(col * tileSize, row * tileSize),
                        BackColor = (row + col) % 2 == 0 ? Color.Beige : Color.Brown,
                        BorderStyle = BorderStyle.FixedSingle,
                        SizeMode = PictureBoxSizeMode.Zoom,
                        Tag = $"{row},{col}"
                    };

                    tile.Click += Tile_Click;
                    tile.Paint += Tile_Paint;
                    tiles[row, col] = tile;
                    panelChessBoard.Controls.Add(tile);
                }
            }
        }
        private void Tile_Paint(object sender, PaintEventArgs e)
        {
            PictureBox tile = (PictureBox)sender;
            string[] parts = tile.Tag.ToString().Split(',');
            int row = int.Parse(parts[0]);
            int col = int.Parse(parts[1]);

            if (highlightedMoves.Contains(new Point(row, col)))
            {
                int radius = 14; // puoi regolare la dimensione del cerchio
                int x = (tile.Width - radius) / 2;
                int y = (tile.Height - radius) / 2;

                using (Brush brush = new SolidBrush(Color.FromArgb(180, Color.Green)))
                {
                    e.Graphics.FillEllipse(brush, x, y, radius, radius);
                }
            }
        }

        private Point? selectedPiecePosition = null;
        private bool isWhiteTurn = true;
        private int halfMoveClock = 0;
        private int moveCount = 0;
        private bool hasGameStarted = false;
        private Point? enPassantTarget = null; // casella su cui è possibile fare en passant
        private void SetupInitialPositionQueenRandom()
        {
            ClearBoard(); // Svuota la scacchiera

            Random rnd = new Random();

            // Piazza la Regina bianca in una posizione casuale
            Point whiteQueenPos = new Point(rnd.Next(8), rnd.Next(8));
            boardPieces[whiteQueenPos.X, whiteQueenPos.Y] = new Queen("white", LoadPieceImage("QueenW"));

            // Trova una posizione valida per il Re nero che NON sia nella stessa riga, colonna o diagonale della Regina
            Point blackKingPos;
            do
            {
                blackKingPos = new Point(rnd.Next(8), rnd.Next(8));
            }
            while (IsThreatenedByQueen(blackKingPos, whiteQueenPos) || AreAdjacent(blackKingPos, whiteQueenPos));

            boardPieces[blackKingPos.X, blackKingPos.Y] = new King("black", LoadPieceImage("KingB"));

            // Trova una posizione valida per il Re bianco che NON sia adiacente al Re nero
            Point whiteKingPos;
            do
            {
                whiteKingPos = new Point(rnd.Next(8), rnd.Next(8));
            }
            while (AreAdjacent(whiteKingPos, blackKingPos) || whiteKingPos == whiteQueenPos);

            boardPieces[whiteKingPos.X, whiteKingPos.Y] = new King("white", LoadPieceImage("KingW"));

            // Aggiorna immagini
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    tiles[r, c].Image = boardPieces[r, c]?.Image;
                }
            }
        }
        private void SetupInitialPositionRookRandom()
        {
            ClearBoard(); // Svuota la scacchiera

            Random rnd = new Random();

            // Piazza la Torre bianca in una posizione casuale
            Point whiteRookPos = new Point(rnd.Next(8), rnd.Next(8));
            boardPieces[whiteRookPos.X, whiteRookPos.Y] = new Rook("white", LoadPieceImage("RookW"));

            // Trova una posizione valida per il Re nero che NON sia nella stessa riga o colonna della Torre
            Point blackKingPos;
            do
            {
                blackKingPos = new Point(rnd.Next(8), rnd.Next(8));
            }
            while (blackKingPos.X == whiteRookPos.X || blackKingPos.Y == whiteRookPos.Y || AreAdjacent(blackKingPos, whiteRookPos));

            boardPieces[blackKingPos.X, blackKingPos.Y] = new King("black", LoadPieceImage("KingB"));

            // Trova una posizione valida per il Re bianco che NON sia adiacente al Re nero e non sulla torre
            Point whiteKingPos;
            do
            {
                whiteKingPos = new Point(rnd.Next(8), rnd.Next(8));
            }
            while (AreAdjacent(whiteKingPos, blackKingPos) || whiteKingPos == whiteRookPos);

            boardPieces[whiteKingPos.X, whiteKingPos.Y] = new King("white", LoadPieceImage("KingW"));

            // Aggiorna immagini
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    tiles[r, c].Image = boardPieces[r, c]?.Image;
                }
            }
        }

        private void SetupInitialPositionBishopsRandom()
        {
            ClearBoard();
            Random rnd = new Random();

            // --- Funzione locale per determinare colore casella ---
            bool IsLightSquare(Point p) => (p.X + p.Y) % 2 == 0;

            // --- Primo alfiere bianco ---
            Point whiteBishop1Pos = new Point(rnd.Next(8), rnd.Next(8));
            boardPieces[whiteBishop1Pos.X, whiteBishop1Pos.Y] = new Bishop("white", LoadPieceImage("BishopW"));

            // --- Secondo alfiere bianco: posizione diversa, non sulla stessa diagonale e su colore casella diverso ---
            Point whiteBishop2Pos;
            do
            {
                whiteBishop2Pos = new Point(rnd.Next(8), rnd.Next(8));
            }
            while (
                whiteBishop2Pos == whiteBishop1Pos ||
                IsThreatenedByBishop(whiteBishop2Pos, whiteBishop1Pos) ||
                IsLightSquare(whiteBishop2Pos) == IsLightSquare(whiteBishop1Pos) // stesso colore casella -> rigioca
            );
            boardPieces[whiteBishop2Pos.X, whiteBishop2Pos.Y] = new Bishop("white", LoadPieceImage("BishopW"));

            // --- Re nero: non adiacente, non su diagonali degli alfieri ---
            Point blackKingPos;
            do
            {
                blackKingPos = new Point(rnd.Next(8), rnd.Next(8));
            }
            while (
                blackKingPos == whiteBishop1Pos ||
                blackKingPos == whiteBishop2Pos ||
                AreAdjacent(blackKingPos, whiteBishop1Pos) ||
                AreAdjacent(blackKingPos, whiteBishop2Pos) ||
                IsThreatenedByBishop(blackKingPos, whiteBishop1Pos) ||
                IsThreatenedByBishop(blackKingPos, whiteBishop2Pos)
            );
            boardPieces[blackKingPos.X, blackKingPos.Y] = new King("black", LoadPieceImage("KingB"));

            // --- Re bianco: non adiacente al re nero e non sovrapposto ---
            Point whiteKingPos;
            do
            {
                whiteKingPos = new Point(rnd.Next(8), rnd.Next(8));
            }
            while (
                whiteKingPos == blackKingPos ||
                whiteKingPos == whiteBishop1Pos ||
                whiteKingPos == whiteBishop2Pos ||
                AreAdjacent(whiteKingPos, blackKingPos)
            );
            boardPieces[whiteKingPos.X, whiteKingPos.Y] = new King("white", LoadPieceImage("KingW"));

            // --- Aggiorna immagini ---
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    tiles[r, c].Image = boardPieces[r, c]?.Image;
                }
            }
        }

        private bool IsThreatenedByBishop(Point target, Point bishop)
        {
            // Un alfiere minaccia tutte le caselle sulla sua diagonale
            return Math.Abs(target.X - bishop.X) == Math.Abs(target.Y - bishop.Y);
        }


        // Metodo helper per controllare se una posizione è minacciata da una Torre
        private bool IsThreatenedByRook(Point pos, Point rookPos)
        {
            return pos.X == rookPos.X || pos.Y == rookPos.Y;
        }

        private void ClearBoard()
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    boardPieces[r, c] = null;
                    tiles[r, c].Image = null;
                }
            }
        }

        private bool AreAdjacent(Point a, Point b)
        {
            return Math.Abs(a.X - b.X) <= 1 && Math.Abs(a.Y - b.Y) <= 1;
        }

        private bool IsThreatenedByQueen(Point kingPos, Point queenPos)
        {
            return kingPos.X == queenPos.X ||
                   kingPos.Y == queenPos.Y ||
                   Math.Abs(kingPos.X - queenPos.X) == Math.Abs(kingPos.Y - queenPos.Y);
        }


        private bool IsValidMove(Point from, Point to)
        {
            Piece piece = boardPieces[from.X, from.Y];
            if (piece == null)
                return false;

            // Non puoi mangiare il tuo stesso pezzo
            if (boardPieces[to.X, to.Y] != null && boardPieces[to.X, to.Y].Color == piece.Color)
                return false;

            // Non puoi mangiare il re
            if (boardPieces[to.X, to.Y] is King)
                return false;

            var validMoves = piece.GetValidMoves(from.X, from.Y, boardPieces);
            if (!validMoves.Contains((to.X, to.Y)))
                return false;

            // Simulazione della mossa per controllare se il re resta in scacco
            if (piece is King king && Math.Abs(to.Y - from.Y) == 2)
            {
                // Arrocco: simuliamo sia il re che la torre
                // Posizioni della torre per arrocco corto e lungo
                int rookFromCol = to.Y > from.Y ? 7 : 0;
                int rookToCol = to.Y > from.Y ? to.Y - 1 : to.Y + 1;

                Piece rook = boardPieces[from.X, rookFromCol];

                // Salviamo gli originali per ripristinare dopo simulazione
                Piece originalDestination = boardPieces[to.X, to.Y];
                Piece originalRookDestination = boardPieces[from.X, rookToCol];

                // Muoviamo re
                boardPieces[to.X, to.Y] = king;
                boardPieces[from.X, from.Y] = null;

                // Muoviamo torre
                boardPieces[from.X, rookToCol] = rook;
                boardPieces[from.X, rookFromCol] = null;

                bool kingInCheck = IsKingInCheck(piece.Color);

                // Ripristiniamo la scacchiera
                boardPieces[from.X, from.Y] = king;
                boardPieces[to.X, to.Y] = originalDestination;

                boardPieces[from.X, rookFromCol] = rook;
                boardPieces[from.X, rookToCol] = originalRookDestination;

                return !kingInCheck;
            }
            else
            {
                // Simulazione normale
                Piece originalDestination = boardPieces[to.X, to.Y];
                boardPieces[to.X, to.Y] = piece;
                boardPieces[from.X, from.Y] = null;

                bool kingInCheck = IsKingInCheck(piece.Color);

                // Ripristina la scacchiera
                boardPieces[from.X, from.Y] = piece;
                boardPieces[to.X, to.Y] = originalDestination;

                return !kingInCheck;
            }
        }

        private bool IsCheckmate(string color)
        {
            if (!IsKingInCheck(color))
                return false;

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece piece = boardPieces[r, c];
                    if (piece != null && piece.Color == color)
                    {
                        var moves = piece.GetValidMoves(r, c, boardPieces);
                        foreach (var move in moves)
                        {
                            Point from = new Point(r, c);
                            Point to = new Point(move.Item1, move.Item2);

                            Piece captured = boardPieces[to.X, to.Y];
                            boardPieces[to.X, to.Y] = piece;
                            boardPieces[from.X, from.Y] = null;

                            bool stillInCheck = IsKingInCheck(color);

                            boardPieces[from.X, from.Y] = piece;
                            boardPieces[to.X, to.Y] = captured;

                            if (!stillInCheck)
                                return false;
                        }
                    }
                }
            }

            return true;
        }


        private void Tile_Click(object sender, EventArgs e)
        {
            if (!isWhiteTurn)
            {
                MessageBox.Show("Wait White Turn!.");
                return;
            }

            PictureBox clickedTile = (PictureBox)sender;
            string[] parts = clickedTile.Tag.ToString().Split(',');
            int row = int.Parse(parts[0]);
            int col = int.Parse(parts[1]);

            Point clicked = new Point(row, col);
            Piece clickedPiece = boardPieces[row, col];

            // Se nessun pezzo è selezionato
            if (selectedPiecePosition == null)
            {
                if (clickedPiece != null && clickedPiece.Color == "white")
                {
                    selectedPiecePosition = clicked;
                    clickedTile.BorderStyle = BorderStyle.Fixed3D;
                    ShowValidMoves(row, col);
                }
                return;
            }

            Point from = selectedPiecePosition.Value;
            Piece selectedPiece = boardPieces[from.X, from.Y];

            // Deseleziona se clicchi lo stesso pezzo
            if (clicked == from)
            {
                tiles[from.X, from.Y].BorderStyle = BorderStyle.FixedSingle;
                selectedPiecePosition = null;
                ClearHighlights();
                return;
            }

            // Cambia selezione se clicchi un altro tuo pezzo
            if (clickedPiece != null && clickedPiece.Color == "white")
            {
                tiles[from.X, from.Y].BorderStyle = BorderStyle.FixedSingle;
                ClearHighlights();
                selectedPiecePosition = clicked;
                tiles[row, col].BorderStyle = BorderStyle.Fixed3D;
                ShowValidMoves(row, col);
                return;
            }

            // Prova a muovere
            if (IsValidMove(from, clicked))
            {
                if (selectedPiece is Pawn && GameState.EnPassantTarget.HasValue && clicked == GameState.EnPassantTarget.Value)
                {
                    int direction = -1; // il bianco si muove verso l'alto
                    Point capturedPawnPos = new Point(clicked.X + 1, clicked.Y); // il nero è "sotto"
                    Piece capturedPawn = boardPieces[capturedPawnPos.X, capturedPawnPos.Y];

                    if (capturedPawn is Pawn && capturedPawn.Color == "black")
                    {
                        // Esegui cattura en passant
                        boardPieces[clicked.X, clicked.Y] = selectedPiece;
                        boardPieces[from.X, from.Y] = null;
                        boardPieces[capturedPawnPos.X, capturedPawnPos.Y] = null;

                        tiles[clicked.X, clicked.Y].Image = tiles[from.X, from.Y].Image;
                        tiles[from.X, from.Y].Image = null;
                        tiles[capturedPawnPos.X, capturedPawnPos.Y].Image = null;

                        selectedPiece.HasMoved = true;
                        GameState.EnPassantTarget = null;

                        tiles[from.X, from.Y].BorderStyle = BorderStyle.FixedSingle;
                        selectedPiecePosition = null;
                        ClearHighlights();

                        UpdateHalfMoveClock(selectedPiece, true); // cattura
                        UpdatePositionHistory();
                        isWhiteTurn = false;
                        MakeBotMove();
                        return;
                    }
                }
                // Muovi pezzo - controllo speciale arrocco
                if (selectedPiece is King king && Math.Abs(clicked.Y - from.Y) == 2)
                {
                    // Arrocco corto (verso destra)
                    if (clicked.Y > from.Y)
                    {
                        // Muovi re
                        boardPieces[clicked.X, clicked.Y] = king;
                        boardPieces[from.X, from.Y] = null;

                        // Muovi torre da h-file a f-file
                        Piece rook = boardPieces[from.X, 7];
                        boardPieces[from.X, 5] = rook;
                        boardPieces[from.X, 7] = null;

                        // Salva immagini prima di modificarle
                        Image kingImage = tiles[from.X, from.Y].Image;
                        Image rookImage = tiles[from.X, 7].Image;

                        // Aggiorna immagini
                        tiles[clicked.X, clicked.Y].Image = kingImage; // Re
                        tiles[from.X, from.Y].Image = null;

                        tiles[from.X, 5].Image = rookImage; // Torre
                        tiles[from.X, 7].Image = null;

                        king.HasMoved = true;
                        rook.HasMoved = true;
                    }
                    else // Arrocco lungo (verso sinistra)
                    {
                        // Muovi re
                        boardPieces[clicked.X, clicked.Y] = king;
                        boardPieces[from.X, from.Y] = null;

                        // Muovi torre da a-file a d-file
                        Piece rook = boardPieces[from.X, 0];
                        boardPieces[from.X, 3] = rook;
                        boardPieces[from.X, 0] = null;

                        // Salva immagini prima di modificarle
                        Image kingImage = tiles[from.X, from.Y].Image;
                        Image rookImage = tiles[from.X, 0].Image;

                        // Aggiorna immagini
                        tiles[clicked.X, clicked.Y].Image = kingImage; // Re
                        tiles[from.X, from.Y].Image = null;

                        tiles[from.X, 3].Image = rookImage; // Torre
                        tiles[from.X, 0].Image = null;

                        king.HasMoved = true;
                        rook.HasMoved = true;
                    }
                }
                else
                {
                    // Controllo en passant target
                    if (selectedPiece is Pawn)
                    {
                        if (Math.Abs(clicked.X - from.X) == 2)
                        {
                            // Ha mosso di 2 caselle: salva casella en passant target
                            GameState.EnPassantTarget = new Point((from.X + clicked.X) / 2, from.Y);
                        }
                        else
                        {
                            GameState.EnPassantTarget = null;
                        }
                    }
                    else
                    {
                        GameState.EnPassantTarget = null;
                    }
                    // Movimento normale
                    boardPieces[clicked.X, clicked.Y] = selectedPiece;
                    boardPieces[from.X, from.Y] = null;

                    tiles[clicked.X, clicked.Y].Image = tiles[from.X, from.Y].Image;
                    tiles[from.X, from.Y].Image = null;

                    selectedPiece.HasMoved = true;
                }

                tiles[from.X, from.Y].BorderStyle = BorderStyle.FixedSingle;
                selectedPiecePosition = null;
                buttonGoBack.Visible = false;

                ClearHighlights();

                // Controlla promozione pedone
                if (selectedPiece is Pawn)
                {
                    int promotionRow = clicked.X;
                    if ((selectedPiece.Color == "white" && promotionRow == 0) || (selectedPiece.Color == "black" && promotionRow == 7))
                    {
                        // Mostra dialogo di scelta promozione e aggiorna boardPieces e tiles
                        PromotePawn(clicked.X, clicked.Y, selectedPiece.Color);
                    }
                }

                // Scacco?
                if (IsKingInCheck("black"))
                {
                    MessageBox.Show("Check to the Black King!", "Check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    if (IsCheckmate("black"))
                    {


                        FormEnd endForm = new FormEnd(match2:this);
                        endForm.SetGameResult("END OF THE GAME", "Checkmate!", "White Wins!");

                        // Quando chiude, riabilita il form gioco
                        endForm.FormClosed += (s, args) => this.Enabled = true;
                        endForm.StartPosition = FormStartPosition.Manual;
                        endForm.Location = new Point(
                            this.Location.X + (this.Width - endForm.Width) / 2,
                            this.Location.Y + (this.Height - endForm.Height) / 2
                        );
                        endForm.ShowDialog();
                    }
                }
                hasGameStarted = true;
                this.moveCount++;
                isWhiteTurn = false;
                // Salva il pezzo catturato PRIMA che venga sovrascritto
                Piece capturedPiece = clickedPiece;

                // Aggiorna il mezzo contatore (per la regola delle 50 mosse)
                UpdateHalfMoveClock(selectedPiece, capturedPiece != null);

                // Aggiorna la cronologia della posizione per ripetizione
                UpdatePositionHistory();
                if (!HasAnyValidMove("black") && !IsKingInCheck("black"))
                {
                    ShowEndForm_Draw("Stalemate!");
                }
                else if (halfMoveClock >= 100)
                {
                    ShowEndForm_Draw("50-Move Rule!");
                }
                else if (IsMaterialInsufficient())
                {
                    ShowEndForm_Draw("Insufficient Material!");
                }
                else if (IsThreefoldRepetition())
                {
                    ShowEndForm_Draw("Threefold Repetition!");
                }
                // Ora il bot muove
                MakeBotMove();
              

            }
            else
            {
                // Mossa non valida → deseleziona
                MessageBox.Show("Invalid move!");
                tiles[from.X, from.Y].BorderStyle = BorderStyle.FixedSingle;
                selectedPiecePosition = null;
                ClearHighlights();
            }
        }


        private void ShowValidMoves(int row, int col)
        {
            highlightedMoves.Clear();

            var piece = boardPieces[row, col];
            var validMoves = piece?.GetValidMoves(row, col, boardPieces);
            if (validMoves == null) return;

            foreach (var move in validMoves)
            {
                highlightedMoves.Add(new Point(move.Item1, move.Item2));
                tiles[move.Item1, move.Item2].Invalidate(); // forza ridisegno
            }
        }

        private void ClearHighlights()
        {
            foreach (var point in highlightedMoves)
            {
                tiles[point.X, point.Y].Invalidate(); // rimuove cerchio ridisegnando
            }

            highlightedMoves.Clear();
        }

        private void MakeBotMove()
        {
            // Cerca tutte le possibili mosse dei pezzi neri
            List<(Point from, Point to)> possibleMoves = new List<(Point, Point)>();

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece piece = boardPieces[r, c];
                    if (piece != null && piece.Color == "black")
                    {
                        var validMoves = piece.GetValidMoves(r, c, boardPieces);
                        if (validMoves == null) continue;

                        foreach (var mossa in validMoves)
                        {
                            Point to = new Point(mossa.Item1, mossa.Item2);
                            if (IsValidMove(new Point(r, c), to))
                            {
                                possibleMoves.Add((new Point(r, c), to));
                            }
                        }
                    }
                }
            }

            if (possibleMoves.Count == 0)
            {
                return;
            }



            // Scegli una mossa casuale
            var rnd = new Random();
            var move = possibleMoves[rnd.Next(possibleMoves.Count)];

            Piece movingPiece = boardPieces[move.from.X, move.from.Y];

            // Salva il pezzo catturato PRIMA di sovrascrivere (default)
            Piece capturedPiece = boardPieces[move.to.X, move.to.Y];
            bool hasCaptured = capturedPiece != null;

            // Controllo speciale arrocco
            if (movingPiece is King king && Math.Abs(move.to.Y - move.from.Y) == 2)
            {
                if (move.to.Y > move.from.Y)
                {
                    Piece rook = boardPieces[move.from.X, 7];
                    boardPieces[move.to.X, move.to.Y] = king;
                    boardPieces[move.from.X, move.from.Y] = null;
                    boardPieces[move.from.X, 5] = rook;
                    boardPieces[move.from.X, 7] = null;

                    Image kingImage = tiles[move.from.X, move.from.Y].Image;
                    Image rookImage = tiles[move.from.X, 7].Image;

                    tiles[move.to.X, move.to.Y].Image = kingImage;
                    tiles[move.from.X, move.from.Y].Image = null;
                    tiles[move.from.X, 5].Image = rookImage;
                    tiles[move.from.X, 7].Image = null;

                    king.HasMoved = true;
                    rook.HasMoved = true;
                }
                else
                {
                    Piece rook = boardPieces[move.from.X, 0];
                    boardPieces[move.to.X, move.to.Y] = king;
                    boardPieces[move.from.X, move.from.Y] = null;
                    boardPieces[move.from.X, 3] = rook;
                    boardPieces[move.from.X, 0] = null;

                    Image kingImage = tiles[move.from.X, move.from.Y].Image;
                    Image rookImage = tiles[move.from.X, 0].Image;

                    tiles[move.to.X, move.to.Y].Image = kingImage;
                    tiles[move.from.X, move.from.Y].Image = null;
                    tiles[move.from.X, 3].Image = rookImage;
                    tiles[move.from.X, 0].Image = null;

                    king.HasMoved = true;
                    rook.HasMoved = true;
                }
            }
            else
            {
                if (movingPiece is Pawn && GameState.EnPassantTarget.HasValue && move.to == GameState.EnPassantTarget.Value)
                {
                    Point capturedPawnPos = new Point(move.to.X - 1, move.to.Y);
                    Piece capturedPawn = boardPieces[capturedPawnPos.X, capturedPawnPos.Y];

                    if (capturedPawn is Pawn && capturedPawn.Color == "white")
                    {
                        boardPieces[move.to.X, move.to.Y] = movingPiece;
                        boardPieces[move.from.X, move.from.Y] = null;
                        boardPieces[capturedPawnPos.X, capturedPawnPos.Y] = null;

                        tiles[move.to.X, move.to.Y].Image = tiles[move.from.X, move.from.Y].Image;
                        tiles[move.from.X, move.from.Y].Image = null;
                        tiles[capturedPawnPos.X, capturedPawnPos.Y].Image = null;

                        hasCaptured = true;  // en passant cattura un pedone
                        movingPiece.HasMoved = true;
                        GameState.EnPassantTarget = null;
                    }
                }
                else
                {
                    if (movingPiece is Pawn)
                    {
                        if (Math.Abs(move.to.X - move.from.X) == 2)
                        {
                            GameState.EnPassantTarget = new Point((move.from.X + move.to.X) / 2, move.to.Y);
                        }
                        else
                        {
                            GameState.EnPassantTarget = null;
                        }
                    }
                    else
                    {
                        GameState.EnPassantTarget = null;
                    }

                    boardPieces[move.to.X, move.to.Y] = movingPiece;
                    boardPieces[move.from.X, move.from.Y] = null;

                    tiles[move.to.X, move.to.Y].Image = tiles[move.from.X, move.from.Y].Image;
                    tiles[move.from.X, move.from.Y].Image = null;
                    // PROMOZIONE PEDONE NERO
                    if (movingPiece is Pawn && move.to.X == 7)
                    {
                        boardPieces[move.to.X, move.to.Y] = new Queen("black", LoadPieceImage("QueenB"));
                        tiles[move.to.X, move.to.Y].Image = boardPieces[move.to.X, move.to.Y].Image;
                    }

                    movingPiece.HasMoved = true;

                }
            }

            if (IsKingInCheck("white"))
            {
                MessageBox.Show("Check to the White King!", "Check", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (IsCheckmate("white"))
                {
                    FormEnd endForm = new FormEnd(match2:this);
                    endForm.SetGameResult("END OF THE GAME", "Checkmate!", "Black Wins!");
                    endForm.StartPosition = FormStartPosition.Manual;
                    endForm.Location = new Point(
                        this.Location.X + (this.Width - endForm.Width) / 2,
                        this.Location.Y + (this.Height - endForm.Height) / 2
                    );
                    endForm.ShowDialog();
                }
            }

            //  Ora correttamente aggiorna il contatore
            UpdateHalfMoveClock(movingPiece, hasCaptured);

            //  Aggiorna posizione per ripetizione
            UpdatePositionHistory();

            // ☑Controlli pareggio
            if (!HasAnyValidMove("white") && !IsKingInCheck("white"))
            {
                ShowEndForm_Draw("Stalemate!");
            }
            else if (halfMoveClock >= 100)
            {
                ShowEndForm_Draw("50-Move Rule!");
            }
            else if (IsMaterialInsufficient())
            {
                ShowEndForm_Draw("Insufficient Material!");
            }
            else if (IsThreefoldRepetition())
            {
                ShowEndForm_Draw("Threefold Repetition!");
            }

            //  Turno al bianco
            isWhiteTurn = true;
        }





        private Image LoadPieceImage(string name)
        {
            string path = Path.Combine(Application.StartupPath, "pieces", name + ".png");
            return Image.FromFile(path);
        }
      
        private bool IsKingInCheck(string color)
        {
            Point? kingPos = null;

            // Trova la posizione del re del colore dato
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (boardPieces[r, c] is King && boardPieces[r, c].Color == color)
                    {
                        kingPos = new Point(r, c);
                        break;
                    }
                }
                if (kingPos != null) break;
            }

            if (kingPos == null)
                return false; // Il re non esiste? errore.

            // Controlla se un pezzo avversario può attaccare quella posizione
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var attacker = boardPieces[r, c];
                    if (attacker != null && attacker.Color != color)
                    {
                        var moves = attacker.GetAttackMoves(r, c, boardPieces);
                        if (moves.Contains((kingPos.Value.X, kingPos.Value.Y)))
                            return true; // Il re è sotto attacco
                    }
                }
            }

            return false;
        }
        private void PromotePawn(int row, int col, string color)
        {
            bool isPlayerTurn = (color == "white" && isWhiteTurn) || (color == "black" && !isWhiteTurn);

            if (!isPlayerTurn)
            {
                // Promozione automatica in Regina per il bot
                var newPiece = new Queen(color, LoadPieceImage("Queen" + (color == "white" ? "W" : "B")));
                boardPieces[row, col] = newPiece;
                tiles[row, col].Image = newPiece.Image;
            }
            else
            {
                // Mostra il form di promozione all'utente
                using (var promotionForm = new PromotionForm(color))
                {
                    if (promotionForm.ShowDialog() == DialogResult.OK)
                    {
                        Piece newPiece = null;
                        string suffix = (color == "white" ? "W" : "B");

                        switch (promotionForm.SelectedPiece)
                        {
                            case "Queen":
                                newPiece = new Queen(color, LoadPieceImage("Queen" + suffix));
                                break;
                            case "Rook":
                                newPiece = new Rook(color, LoadPieceImage("Rook" + suffix));
                                break;
                            case "Bishop":
                                newPiece = new Bishop(color, LoadPieceImage("Bishop" + suffix));
                                break;
                            case "Knight":
                                newPiece = new Knight(color, LoadPieceImage("Knight" + suffix));
                                break;
                        }

                        if (newPiece != null)
                        {
                            boardPieces[row, col] = newPiece;
                            tiles[row, col].Image = newPiece.Image;
                        }
                    }
                }
            }
        }
        private bool HasAnyValidMove(string color)
        {
            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    Piece piece = boardPieces[r, c];
                    if (piece != null && piece.Color == color)
                    {
                        var moves = piece.GetValidMoves(r, c, boardPieces);
                        foreach (var move in moves)
                        {
                            if (IsValidMove(new Point(r, c), new Point(move.Item1, move.Item2)))
                                return true;
                        }
                    }
                }
            }
            return false;
        }
        private void ShowEndForm_Draw(string reason)
        {
            FormEnd endForm = new FormEnd(match2: this);
            endForm.SetGameResult("END OF THE GAME", reason, "Draw!");
            endForm.StartPosition = FormStartPosition.Manual;
            endForm.Location = new Point(
                this.Location.X + (this.Width - endForm.Width) / 2,
                this.Location.Y + (this.Height - endForm.Height) / 2
            );
            endForm.ShowDialog();  // Questo rende attivo SOLO il formEnd finché non viene chiuso
        }


        Dictionary<string, int> positionHistory = new Dictionary<string, int>();

        string GetPositionHash()
        {
            // Crea una stringa univoca che rappresenta la scacchiera + turno + diritti arrocco + en passant
            // Ad esempio serializza i pezzi e info aggiuntive
            StringBuilder sb = new StringBuilder();

            for (int r = 0; r < 8; r++)
                for (int c = 0; c < 8; c++)
                    sb.Append(boardPieces[r, c]?.ToString() ?? "0"); // usa un metodo ToString specifico per ogni pezzo

            sb.Append(isWhiteTurn ? "W" : "B");


            return sb.ToString();
        }
        private bool IsMaterialInsufficient()
        {
            int whiteBishops = 0, whiteKnights = 0, whiteOthers = 0;
            int blackBishops = 0, blackKnights = 0, blackOthers = 0;

            for (int r = 0; r < 8; r++)
            {
                for (int c = 0; c < 8; c++)
                {
                    var piece = boardPieces[r, c];
                    if (piece == null) continue;

                    if (piece is King)
                        continue; // il re non conta

                    if (piece.Color == "white")
                    {
                        if (piece is Bishop) whiteBishops++;
                        else if (piece is Knight) whiteKnights++;
                        else whiteOthers++;
                    }
                    else
                    {
                        if (piece is Bishop) blackBishops++;
                        else if (piece is Knight) blackKnights++;
                        else blackOthers++;
                    }
                }
            }

            if (whiteOthers > 0 || blackOthers > 0)
                return false;

            if (whiteBishops == 0 && whiteKnights == 0 && blackBishops == 0 && blackKnights == 0)
                return true;

            if ((whiteBishops == 1 && whiteKnights == 0 && blackBishops == 0 && blackKnights == 0 && blackOthers == 0) ||
                (blackBishops == 1 && blackKnights == 0 && whiteBishops == 0 && whiteKnights == 0 && whiteOthers == 0))
                return true;

            if ((whiteKnights == 1 && whiteBishops == 0 && blackBishops == 0 && blackKnights == 0 && blackOthers == 0) ||
                (blackKnights == 1 && blackBishops == 0 && whiteBishops == 0 && whiteKnights == 0 && whiteOthers == 0))
                return true;

            return false;
        }

        void UpdatePositionHistory()
        {
            string hash = GetPositionHash();
            if (positionHistory.ContainsKey(hash))
                positionHistory[hash]++;
            else
                positionHistory[hash] = 1;
        }

        bool IsThreefoldRepetition()
        {
            string hash = GetPositionHash();
            return positionHistory.ContainsKey(hash) && positionHistory[hash] >= 3;
        }
        void UpdateHalfMoveClock(Piece movedPiece, bool hasCaptured)
        {
            if (movedPiece is Pawn || hasCaptured)
                halfMoveClock = 0;
            else
                halfMoveClock++;
        }

        private void buttonGoBack_Click_1(object sender, EventArgs e)
        {
            FormGameChess formGameChess = new FormGameChess();
            formGameChess.Show();

            this.Close();
        }

        private void buttonGiveUp_Click_1(object sender, EventArgs e)
        {
            if (!hasGameStarted)
            {
                MessageBox.Show("You must make at least one move before you can quit.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {

                FormEnd endForm = new FormEnd(match2: this);
                endForm.SetGameResult("END OF THE GAME", "White Resign", "Black Wins!");

                // Quando chiude, riabilita il form gioco
                endForm.FormClosed += (s, args) => this.Enabled = true;
                endForm.StartPosition = FormStartPosition.Manual;
                endForm.Location = new Point(
                    this.Location.X + (this.Width - endForm.Width) / 2,
                    this.Location.Y + (this.Height - endForm.Height) / 2
                );
                endForm.ShowDialog();
            }
        }
    }
}
