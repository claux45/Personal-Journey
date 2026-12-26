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
    public partial class PromotionForm : Form
    {
        public string SelectedPiece { get; private set; }
        public PromotionForm(string color)
        {
            InitializeComponent();
            pictureBoxQueen.Click += (s, e) => { SelectedPiece = "Queen"; this.DialogResult = DialogResult.OK; };
            pictureBoxRook.Click += (s, e) => { SelectedPiece = "Rook"; this.DialogResult = DialogResult.OK; };
            pictureBoxBishop.Click += (s, e) => { SelectedPiece = "Bishop"; this.DialogResult = DialogResult.OK; };
            pictureBoxKnight.Click += (s, e) => { SelectedPiece = "Knight"; this.DialogResult = DialogResult.OK; };
            if (color == "white")
            {
                pictureBoxQueen.Image = Image.FromFile("pieces/QueenW.png");
                pictureBoxRook.Image = Image.FromFile("pieces/RookW.png");
                pictureBoxBishop.Image = Image.FromFile("pieces/BishopW.png");
                pictureBoxKnight.Image = Image.FromFile("pieces/KnightW.png");
            }
            else
            {
                pictureBoxQueen.Image = Image.FromFile("pieces/QueenB.png");
                pictureBoxRook.Image = Image.FromFile("pieces/RookB.png");
                pictureBoxBishop.Image = Image.FromFile("pieces/BishopB.png");
                pictureBoxKnight.Image = Image.FromFile("pieces/KnightB.png");
            }
        }

        private void PromotionForm_Load(object sender, EventArgs e)
        {

        }
    }
}
