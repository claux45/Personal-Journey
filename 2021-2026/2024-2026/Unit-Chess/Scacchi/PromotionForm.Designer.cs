namespace Scacchi
{
    partial class PromotionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBoxKnight = new System.Windows.Forms.PictureBox();
            this.pictureBoxBishop = new System.Windows.Forms.PictureBox();
            this.pictureBoxRook = new System.Windows.Forms.PictureBox();
            this.pictureBoxQueen = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKnight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBishop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRook)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxQueen)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxKnight
            // 
            this.pictureBoxKnight.Image = global::Scacchi.Properties.Resources.KnightW;
            this.pictureBoxKnight.Location = new System.Drawing.Point(263, 12);
            this.pictureBoxKnight.Name = "pictureBoxKnight";
            this.pictureBoxKnight.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxKnight.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxKnight.TabIndex = 3;
            this.pictureBoxKnight.TabStop = false;
            // 
            // pictureBoxBishop
            // 
            this.pictureBoxBishop.Image = global::Scacchi.Properties.Resources.BishopW;
            this.pictureBoxBishop.Location = new System.Drawing.Point(185, 12);
            this.pictureBoxBishop.Name = "pictureBoxBishop";
            this.pictureBoxBishop.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxBishop.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxBishop.TabIndex = 2;
            this.pictureBoxBishop.TabStop = false;
            // 
            // pictureBoxRook
            // 
            this.pictureBoxRook.Image = global::Scacchi.Properties.Resources.RookW;
            this.pictureBoxRook.Location = new System.Drawing.Point(100, 12);
            this.pictureBoxRook.Name = "pictureBoxRook";
            this.pictureBoxRook.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxRook.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxRook.TabIndex = 1;
            this.pictureBoxRook.TabStop = false;
            // 
            // pictureBoxQueen
            // 
            this.pictureBoxQueen.Image = global::Scacchi.Properties.Resources.QueenW;
            this.pictureBoxQueen.Location = new System.Drawing.Point(12, 12);
            this.pictureBoxQueen.Name = "pictureBoxQueen";
            this.pictureBoxQueen.Size = new System.Drawing.Size(60, 60);
            this.pictureBoxQueen.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxQueen.TabIndex = 0;
            this.pictureBoxQueen.TabStop = false;
            // 
            // PromotionForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaGreen;
            this.ClientSize = new System.Drawing.Size(347, 100);
            this.Controls.Add(this.pictureBoxKnight);
            this.Controls.Add(this.pictureBoxBishop);
            this.Controls.Add(this.pictureBoxRook);
            this.Controls.Add(this.pictureBoxQueen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "PromotionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "PromotionForm";
            this.Load += new System.EventHandler(this.PromotionForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxKnight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBishop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxRook)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxQueen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxQueen;
        private System.Windows.Forms.PictureBox pictureBoxRook;
        private System.Windows.Forms.PictureBox pictureBoxBishop;
        private System.Windows.Forms.PictureBox pictureBoxKnight;
    }
}