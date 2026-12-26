using System.Collections.Generic;
using System.Drawing;
using System.Text;

public static class GameState
{
    public static Point? EnPassantTarget;
    // Lista delle mosse (in notazione tipo e2e4, Nf3, ecc.)
    public static List<string> MoveHistory = new List<string>();

    // PGN generato al termine della partita
    public static string CurrentPGN = "";

    // Metodo per generare il PGN da MoveHistory
    public static string GeneratePGN()
    {
        StringBuilder pgn = new StringBuilder();
        int moveNumber = 1;

        for (int i = 0; i < MoveHistory.Count; i++)
        {
            if (i % 2 == 0)
            {
                pgn.Append($"{moveNumber}. ");
                moveNumber++;
            }
            pgn.Append($"{MoveHistory[i]} ");
        }

        return pgn.ToString().Trim();
    }
}