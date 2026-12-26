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

namespace Scacchi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            txtPassword.UseSystemPasswordChar = true;
            txtComPassword.UseSystemPasswordChar = true;
            txtPassword2.UseSystemPasswordChar = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 800;
            this.Height = 530;
            

            buttonLogin.Image = ResizeImageZoomAlignLeft(Properties.Resources.pearson, buttonLogin.Size);
            buttonSignUp.Image= ResizeImageZoomAlignLeft(Properties.Resources.pearson, buttonLogin.Size);
            panelmain.Visible= true;    
            panelheader.Visible= true;
            paneliside.Visible = true;
            ShowPanelInMain(panelHome);
        }
        private Image ResizeImageZoomAlignLeft(Image img, Size targetSize)
        {
            int sourceWidth = img.Width;
            int sourceHeight = img.Height;

            float nPercentW = (float)targetSize.Width / sourceWidth;
            float nPercentH = (float)targetSize.Height / sourceHeight;

            float nPercent = Math.Min(nPercentW, nPercentH);

            int destWidth = (int)(sourceWidth * nPercent);
            int destHeight = (int)(sourceHeight * nPercent);

            Bitmap finalImage = new Bitmap(targetSize.Width, targetSize.Height);
            using (Graphics g = Graphics.FromImage(finalImage))
            {
                g.Clear(Color.Transparent);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                int yPos = (targetSize.Height - destHeight) / 2;
                g.DrawImage(img, 0, yPos, destWidth, destHeight);
            }
            return finalImage;
        }
        private void ShowPanelInMain(Control panel)
        {
            panelmain.Controls.Clear();
            panel.Dock = DockStyle.Fill;
            panelmain.Controls.Add(panel);
        }
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            ShowPanelInMain(panelLogin1);
           
        }

        private void buttonSignUp_Click(object sender, EventArgs e)
        {
            ShowPanelInMain(panelSignUp);
           
        }

        private void buttonLogin_MouseEnter(object sender, EventArgs e)
        {
            buttonLogin.BackColor = Color.Transparent;  
        }

        private void buttonLogin_MouseLeave(object sender, EventArgs e)
        {
            buttonLogin.BackColor = Color.Purple;
        }

        private void buttonSignUp_MouseEnter(object sender, EventArgs e)
        {
            buttonLogin.BackColor = Color.Transparent;
        }

        private void buttonSignUp_MouseLeave(object sender, EventArgs e)
        {
            buttonSignUp.BackColor = Color.FromArgb(0, 192, 0);
        }

        private void buttonToHome_Click(object sender, EventArgs e)
        {
            ShowPanelInMain(panelHome);
        }

        private void buttonToHome2_Click(object sender, EventArgs e)
        {
            ShowPanelInMain(panelHome);
        }
       

        private void buttonLogin1_Click(object sender, EventArgs e)
        {
            string username = txtUsername2.Text.Trim();
            string password = txtPassword2.Text;
            string filePath = "user.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("No registered users.");
                return;
            }

            var lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length == 2 && parts[0] == username && parts[1] == password)
                {
                    // Accesso riuscito
                    FormGameChess gameForm = new FormGameChess();
                    gameForm.Show();
                    this.Hide();
                    return;
                }
            }

            MessageBox.Show("Incorrect username or password.");
        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtComPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Enter your username and password.");
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("The passwords do not match.");
                return;
            }

            string filePath = "user.txt"; // Salva nella stessa cartella dell'eseguibile

            // Controlla se l'utente esiste già
            if (File.Exists(filePath))
            {
                var lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    var parts = line.Split(',');
                    if (parts[0] == username)
                    {
                        MessageBox.Show("Already existing user.");
                        return;
                    }
                }
            }

            // Salva
            File.AppendAllText(filePath, $"{username},{password}\n");
            MessageBox.Show("Registration completed!");
        }

        private void CheckbxShowPas_CheckedChanged(object sender, EventArgs e)
        {
            bool show = CheckbxShowPas.Checked;
            txtPassword.UseSystemPasswordChar = !show;
            txtComPassword.UseSystemPasswordChar = !show;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtComPassword.Text = "";
            CheckbxShowPas.Checked = false;
        }

        private void txtComPassword2_CheckedChanged(object sender, EventArgs e)
        {
            bool show = txtComPassword2.Checked;
            txtPassword2.UseSystemPasswordChar = !show;
        }

        private void buttonClear2_Click(object sender, EventArgs e)
        {
            txtUsername2.Text = "";
            txtPassword2.Text = "";
            txtComPassword2.Checked = false;
        }

        private void pictureBoxLogo_Click(object sender, EventArgs e)
        {

        }
    }
}
