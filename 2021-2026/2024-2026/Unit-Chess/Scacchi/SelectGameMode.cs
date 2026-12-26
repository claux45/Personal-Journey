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
    public partial class SelectGameMode : Form
    {
        public SelectGameMode()
        {
            InitializeComponent();
            this.Width = 800;
            this.Height = 530;
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormMatch gameMatch = new FormMatch("bot");
            gameMatch.Show();

            this.Close();
        }

        private void localHostbtn_Click(object sender, EventArgs e)
        {

            FormMatch gameMatch = new FormMatch("local");
            gameMatch.Show();

            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
