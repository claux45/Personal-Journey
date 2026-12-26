using Scacchi.PieceClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scacchi
{
    public partial class FormGameChess : Form
    {
        public FormGameChess()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void FormGameChess_Load(object sender, EventArgs e)
        {
            this.Width = 800;
            this.Height = 530;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

            SelectGameMode  selectGame = new SelectGameMode();
            selectGame.Show();
            this.Hide();   
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            FinalsForm finals = new FinalsForm();
            finals.Show();
            this.Hide();
        }
    }
}
