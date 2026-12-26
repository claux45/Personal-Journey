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
    public partial class FinalsForm : Form
    {
        public FinalsForm()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void buttonQueen_Click(object sender, EventArgs e)
        {
            string namepiece = "Queen";
            GameFinalsForm gamefinal = new GameFinalsForm(namepiece);
            gamefinal.Show();
            this.Close();   
        }

        private void buttonRook_Click(object sender, EventArgs e)
        {
            string namepiece = "Rook";
            GameFinalsForm gamefinal = new GameFinalsForm(namepiece);
            gamefinal.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string namepiece = "Bishops";
            GameFinalsForm gamefinal = new GameFinalsForm(namepiece);
            gamefinal.Show();
            this.Close();
        }

        private void FinalsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
