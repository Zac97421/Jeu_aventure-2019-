namespace Jeu_Aventure
{
    partial class Form2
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
            this.components = new System.ComponentModel.Container();
            this.tmReposDroit = new System.Windows.Forms.Timer(this.components);
            this.tmMarcheDroit = new System.Windows.Forms.Timer(this.components);
            this.tmMarcheGauche = new System.Windows.Forms.Timer(this.components);
            this.tmReposGauche = new System.Windows.Forms.Timer(this.components);
            this.tmAttaqueDroit = new System.Windows.Forms.Timer(this.components);
            this.tmAttaqueGauche = new System.Windows.Forms.Timer(this.components);
            this.tmDeplacement = new System.Windows.Forms.Timer(this.components);
            this.lblPosition = new System.Windows.Forms.Label();
            this.gbRyu = new System.Windows.Forms.GroupBox();
            this.pbPerso = new System.Windows.Forms.PictureBox();
            this.pbRyuCorps = new System.Windows.Forms.PictureBox();
            this.pbRyuGauche = new System.Windows.Forms.PictureBox();
            this.pbRyuDroit = new System.Windows.Forms.PictureBox();
            this.gbSquelette1 = new System.Windows.Forms.GroupBox();
            this.pbSquelette1 = new System.Windows.Forms.PictureBox();
            this.pbSquelette1Gauche = new System.Windows.Forms.PictureBox();
            this.pbSquelette1Corps = new System.Windows.Forms.PictureBox();
            this.pbSquelette1Droit = new System.Windows.Forms.PictureBox();
            this.tmSquelette1MarcheDroit = new System.Windows.Forms.Timer(this.components);
            this.tmSquelette1MarcheGauche = new System.Windows.Forms.Timer(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.prgVie = new System.Windows.Forms.ProgressBar();
            this.gbRyu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPerso)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRyuCorps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRyuGauche)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRyuDroit)).BeginInit();
            this.gbSquelette1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1Gauche)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1Corps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1Droit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // tmReposDroit
            // 
            this.tmReposDroit.Enabled = true;
            this.tmReposDroit.Interval = 150;
            this.tmReposDroit.Tick += new System.EventHandler(this.tmReposDroit_Tick);
            // 
            // tmMarcheDroit
            // 
            this.tmMarcheDroit.Interval = 35;
            this.tmMarcheDroit.Tick += new System.EventHandler(this.tmMarcheDroit_Tick);
            // 
            // tmMarcheGauche
            // 
            this.tmMarcheGauche.Interval = 35;
            this.tmMarcheGauche.Tick += new System.EventHandler(this.tmMarcheGauche_Tick);
            // 
            // tmReposGauche
            // 
            this.tmReposGauche.Interval = 150;
            this.tmReposGauche.Tick += new System.EventHandler(this.tmReposGauche_Tick);
            // 
            // tmAttaqueDroit
            // 
            this.tmAttaqueDroit.Interval = 10;
            this.tmAttaqueDroit.Tick += new System.EventHandler(this.tmAttaqueDroit_Tick);
            // 
            // tmAttaqueGauche
            // 
            this.tmAttaqueGauche.Interval = 10;
            this.tmAttaqueGauche.Tick += new System.EventHandler(this.tmAttaqueGauche_Tick);
            // 
            // tmDeplacement
            // 
            this.tmDeplacement.Enabled = true;
            this.tmDeplacement.Interval = 10;
            this.tmDeplacement.Tick += new System.EventHandler(this.tmDeplacements_Tick);
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(308, 91);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(35, 13);
            this.lblPosition.TabIndex = 1;
            this.lblPosition.Text = "label1";
            // 
            // gbRyu
            // 
            this.gbRyu.Controls.Add(this.pbPerso);
            this.gbRyu.Controls.Add(this.pbRyuCorps);
            this.gbRyu.Controls.Add(this.pbRyuGauche);
            this.gbRyu.Controls.Add(this.pbRyuDroit);
            this.gbRyu.Location = new System.Drawing.Point(144, 330);
            this.gbRyu.Name = "gbRyu";
            this.gbRyu.Size = new System.Drawing.Size(128, 136);
            this.gbRyu.TabIndex = 4;
            this.gbRyu.TabStop = false;
            // 
            // pbPerso
            // 
            this.pbPerso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPerso.Image = global::Jeu_Aventure.Properties.Resources.Right_Idle0;
            this.pbPerso.Location = new System.Drawing.Point(0, 8);
            this.pbPerso.Name = "pbPerso";
            this.pbPerso.Size = new System.Drawing.Size(128, 128);
            this.pbPerso.TabIndex = 0;
            this.pbPerso.TabStop = false;
            // 
            // pbRyuCorps
            // 
            this.pbRyuCorps.Location = new System.Drawing.Point(28, 18);
            this.pbRyuCorps.Name = "pbRyuCorps";
            this.pbRyuCorps.Size = new System.Drawing.Size(70, 100);
            this.pbRyuCorps.TabIndex = 5;
            this.pbRyuCorps.TabStop = false;
            // 
            // pbRyuGauche
            // 
            this.pbRyuGauche.Location = new System.Drawing.Point(0, 66);
            this.pbRyuGauche.Name = "pbRyuGauche";
            this.pbRyuGauche.Size = new System.Drawing.Size(32, 51);
            this.pbRyuGauche.TabIndex = 4;
            this.pbRyuGauche.TabStop = false;
            // 
            // pbRyuDroit
            // 
            this.pbRyuDroit.Location = new System.Drawing.Point(96, 66);
            this.pbRyuDroit.Name = "pbRyuDroit";
            this.pbRyuDroit.Size = new System.Drawing.Size(32, 51);
            this.pbRyuDroit.TabIndex = 3;
            this.pbRyuDroit.TabStop = false;
            // 
            // gbSquelette1
            // 
            this.gbSquelette1.Controls.Add(this.pbSquelette1);
            this.gbSquelette1.Controls.Add(this.pbSquelette1Gauche);
            this.gbSquelette1.Controls.Add(this.pbSquelette1Corps);
            this.gbSquelette1.Controls.Add(this.pbSquelette1Droit);
            this.gbSquelette1.Location = new System.Drawing.Point(544, 330);
            this.gbSquelette1.Name = "gbSquelette1";
            this.gbSquelette1.Size = new System.Drawing.Size(128, 136);
            this.gbSquelette1.TabIndex = 5;
            this.gbSquelette1.TabStop = false;
            // 
            // pbSquelette1
            // 
            this.pbSquelette1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbSquelette1.Image = global::Jeu_Aventure.Properties.Resources.E_Right_Walking00;
            this.pbSquelette1.Location = new System.Drawing.Point(0, 8);
            this.pbSquelette1.Name = "pbSquelette1";
            this.pbSquelette1.Size = new System.Drawing.Size(128, 128);
            this.pbSquelette1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbSquelette1.TabIndex = 0;
            this.pbSquelette1.TabStop = false;
            // 
            // pbSquelette1Gauche
            // 
            this.pbSquelette1Gauche.Location = new System.Drawing.Point(0, 66);
            this.pbSquelette1Gauche.Name = "pbSquelette1Gauche";
            this.pbSquelette1Gauche.Size = new System.Drawing.Size(32, 51);
            this.pbSquelette1Gauche.TabIndex = 4;
            this.pbSquelette1Gauche.TabStop = false;
            // 
            // pbSquelette1Corps
            // 
            this.pbSquelette1Corps.Location = new System.Drawing.Point(31, 17);
            this.pbSquelette1Corps.Name = "pbSquelette1Corps";
            this.pbSquelette1Corps.Size = new System.Drawing.Size(61, 100);
            this.pbSquelette1Corps.TabIndex = 6;
            this.pbSquelette1Corps.TabStop = false;
            // 
            // pbSquelette1Droit
            // 
            this.pbSquelette1Droit.Location = new System.Drawing.Point(96, 66);
            this.pbSquelette1Droit.Name = "pbSquelette1Droit";
            this.pbSquelette1Droit.Size = new System.Drawing.Size(32, 51);
            this.pbSquelette1Droit.TabIndex = 3;
            this.pbSquelette1Droit.TabStop = false;
            // 
            // tmSquelette1MarcheDroit
            // 
            this.tmSquelette1MarcheDroit.Enabled = true;
            this.tmSquelette1MarcheDroit.Interval = 50;
            this.tmSquelette1MarcheDroit.Tick += new System.EventHandler(this.tmSquelette1MarcheDroit_Tick);
            // 
            // tmSquelette1MarcheGauche
            // 
            this.tmSquelette1MarcheGauche.Interval = 50;
            this.tmSquelette1MarcheGauche.Tick += new System.EventHandler(this.tmSquelette1MarcheGauche_Tick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pictureBox1.Location = new System.Drawing.Point(-7, 446);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(2237, 899);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.pictureBox2.Location = new System.Drawing.Point(-7, -4);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(2237, 451);
            this.pictureBox2.TabIndex = 6;
            this.pictureBox2.TabStop = false;
            // 
            // prgVie
            // 
            this.prgVie.Location = new System.Drawing.Point(37, 12);
            this.prgVie.Name = "prgVie";
            this.prgVie.Size = new System.Drawing.Size(235, 23);
            this.prgVie.TabIndex = 7;
            this.prgVie.Tag = "";
            this.prgVie.Value = 100;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.prgVie);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.gbSquelette1);
            this.Controls.Add(this.gbRyu);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.pictureBox2);
            this.Name = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.Form2_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Form2_KeyUp);
            this.gbRyu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbPerso)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRyuCorps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRyuGauche)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRyuDroit)).EndInit();
            this.gbSquelette1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1Gauche)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1Corps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbSquelette1Droit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer tmReposDroit;
        private System.Windows.Forms.Timer tmMarcheDroit;
        private System.Windows.Forms.Timer tmMarcheGauche;
        private System.Windows.Forms.Timer tmReposGauche;
        private System.Windows.Forms.Timer tmAttaqueDroit;
        private System.Windows.Forms.Timer tmAttaqueGauche;
        private System.Windows.Forms.Timer tmDeplacement;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pbRyuDroit;
        private System.Windows.Forms.GroupBox gbRyu;
        private System.Windows.Forms.PictureBox pbPerso;
        private System.Windows.Forms.PictureBox pbRyuGauche;
        private System.Windows.Forms.GroupBox gbSquelette1;
        private System.Windows.Forms.PictureBox pbSquelette1;
        private System.Windows.Forms.PictureBox pbSquelette1Droit;
        private System.Windows.Forms.PictureBox pbSquelette1Gauche;
        private System.Windows.Forms.Timer tmSquelette1MarcheDroit;
        private System.Windows.Forms.Timer tmSquelette1MarcheGauche;
        private System.Windows.Forms.PictureBox pbRyuCorps;
        private System.Windows.Forms.PictureBox pbSquelette1Corps;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ProgressBar prgVie;

    }
}