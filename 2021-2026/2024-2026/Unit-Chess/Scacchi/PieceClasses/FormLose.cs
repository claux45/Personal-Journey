using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scacchi.PieceClasses
{
    public partial class FormEnd : System.Windows.Forms.Form
    {
        
        FormMatch matchRef;
        GameFinalsForm matchRef2;
        
        public FormEnd(FormMatch match1 = null, GameFinalsForm match2 = null)
        {
            InitializeComponent();
            this.Opacity = 0.85;

            if (match1 != null)
                this.matchRef = match1;

            if (match2 != null)
                this.matchRef2 = match2;
       
        }

        private void FormEnd_Load(object sender, EventArgs e)
        {
            
        }
        public void SetGameResult(string title, string result, string winner)
        {
            labelTitle.Text = title;       // Es  "END OF THE GAME"
            labelResult.Text = result;     // Es "Checkmate!"
            labelWinner.Text = winner;     // Es "Black Wins!" o "White Wins!"
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (matchRef != null)
            {
                matchRef.Close();
                FormGameChess gamechess = new FormGameChess();
                gamechess.Show();
               
            }
            else if (matchRef2 != null)
            {
                matchRef2.Close();
                FormGameChess gameChess = new FormGameChess();
                gameChess.Show();
            }
            this.Close();
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            if (matchRef != null)
            {
                // Resetto direttamente la partita in corso
                matchRef.ResetGame();
            }
            else if (matchRef2 != null)
            {
                
                string type = matchRef2.finaleType;
                matchRef2.Close();
                GameFinalsForm match2 = new GameFinalsForm(type);
                match2.Show();
            }

            // Chiudo solo la finestra di fine partita
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string pgn = GameState.CurrentPGN;
            if (!string.IsNullOrEmpty(pgn))
            {
                Clipboard.SetText(pgn);
                MessageBox.Show("PGN copiato negli appunti!", "Copiato", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Nessuna partita da copiare!", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonExitAll_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
