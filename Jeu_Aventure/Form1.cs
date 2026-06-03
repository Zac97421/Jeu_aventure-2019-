using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Jeu_Aventure
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            var Page2 = new Form2();
            Page2.Location = this.Location;
            Page2.StartPosition = FormStartPosition.Manual;
            Page2.FormClosing += delegate { this.Show(); };
            Page2.Show();
            this.Hide();
        }

    }
}
