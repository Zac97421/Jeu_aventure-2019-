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
    public partial class Form2 : Form
    {
        //Variables
        //Idle
        int iIdleDroit = 0;
        int iIdleGauche = 0;
        //Marche
        int iMarcheDroit = 0;
        int iMarcheGauche = 0;
        //Attaque
        int iAttaqueDroit = 0;
        int iAttaqueGauche = 0;
        //Coté
        string sCote = "Droit";
        string sDirection = "";
        //Saut
        bool jump;
        int G = 20;
        int Force;
        bool right, left;

        //Marche ennemi
        int iSquelette1 = 0;
        int iCompteurSquelette = 0;
        bool S1right = true, S1left;
        bool attaquedroit, attaquegauche;

        //
        int iText;
        int iVie = 100;

        public Form2()
        {
            InitializeComponent();
        }

        //Reset Timers Mouvements
        private void ResetMouvements()
        {
            ResetIdleDroit();
            ResetMarcheDroit();
            ResetAttaqueDroit();
            ResetIdleGauche();
            ResetMarcheGauche();
            ResetAttaqueGauche();
        }

        //ResetDroit
        private void ResetDroit()
        {
            ResetIdleDroit();
            ResetMarcheDroit();
            ResetAttaqueDroit();
        }

        private void ResetIdleDroit()
        {
            tmReposDroit.Enabled = false;
            iIdleDroit = 0;
        }
        private void ResetMarcheDroit()
        {
            tmMarcheDroit.Enabled = false;
            iMarcheDroit = 0;
        }
        private void ResetAttaqueDroit()
        {
            tmAttaqueDroit.Enabled = false;
            iAttaqueDroit = 0;
        }

        //ResetGauche
        private void ResetGauche()
        {
            ResetIdleGauche();
            ResetMarcheGauche();
            ResetAttaqueGauche();
        }

        private void ResetIdleGauche()
        {
            tmReposGauche.Enabled = false;
            iIdleGauche = 0;
        }
        private void ResetMarcheGauche()
        {
            tmMarcheGauche.Enabled = false;
            iMarcheGauche = 0;
        }
        private void ResetAttaqueGauche()
        {
            tmAttaqueGauche.Enabled = false;
            iAttaqueGauche = 0;
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            this.WindowState = FormWindowState.Maximized;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            pbPerso.BackColor = Color.Transparent;
            gbRyu.BackColor = Color.Transparent;
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            //Flèche droite
            if (e.KeyCode == Keys.D)
            {
                sDirection = "Droite";
                sCote = "Droit";
                ResetIdleDroit();
                ResetAttaqueDroit();
                ResetGauche();
                tmMarcheDroit.Enabled = true;
                right = true;
            }
            //Flèche gauche
            if (e.KeyCode == Keys.A)
            {
                sDirection = "Gauche";
                sCote = "Gauche";
                ResetIdleGauche();
                ResetAttaqueGauche();
                ResetDroit();
                tmMarcheGauche.Enabled = true;
                left = true;
            }
            //Touche K
            if (e.KeyCode == Keys.K)
            {
                if (sCote == "Droit")
                {
                    attaquedroit = true;
                    ResetDroit();
                    tmAttaqueDroit.Enabled = true;
                }
                else if (sCote == "Gauche")
                {
                    attaquegauche = true;
                    ResetGauche();
                    tmAttaqueGauche.Enabled = true;
                }
            }
            if(jump != true)
            {
                //Flèche haut
                if (e.KeyCode == Keys.W)
                {
                    ResetMouvements();
                    jump = true;
                    Force = G;
                }
            }
        }

        private void Form2_KeyUp(object sender, KeyEventArgs e)
        {
            //Flèche droite
            if (e.KeyCode == Keys.D)
            {
                sDirection = "";
                right = false;
                tmMarcheDroit.Enabled = false;
                ResetMarcheDroit();
                tmReposDroit.Enabled = true;
            }
            //Flèche gauche
            else if (e.KeyCode == Keys.A)
            {
                sDirection = "";
                left = false;
                tmMarcheGauche.Enabled = false;
                ResetMarcheGauche();
                tmReposGauche.Enabled = true;
            }
        }

        private void tmReposDroit_Tick(object sender, EventArgs e)
        {
            if (iIdleDroit == 0)
            {
                pbPerso.Image = Properties.Resources.Right_Idle0;
                iIdleDroit++;
            }
            else if (iIdleDroit == 1)
            {
                pbPerso.Image = Properties.Resources.Right_Idle1;
                iIdleDroit++;
            }
            else if (iIdleDroit == 2)
            {
                pbPerso.Image = Properties.Resources.Right_Idle2;
                iIdleDroit++;
            }
            else if (iIdleDroit == 3)
            {
                pbPerso.Image = Properties.Resources.Right_Idle3;
                iIdleDroit++;
            }
            else if (iIdleDroit == 4)
            {
                pbPerso.Image = Properties.Resources.Right_Idle4;
                iIdleDroit++;
            }
            else if (iIdleDroit == 5)
            {
                pbPerso.Image = Properties.Resources.Right_Idle5;
                iIdleDroit++;
            }
            else if (iIdleDroit == 6)
            {
                pbPerso.Image = Properties.Resources.Right_Idle6;
                iIdleDroit++;
            }
            else if (iIdleDroit == 7)
            {
                pbPerso.Image = Properties.Resources.Right_Idle7;
                iIdleDroit++;
            }
            else if (iIdleDroit == 8)
            {
                pbPerso.Image = Properties.Resources.Right_Idle8;
                iIdleDroit++;
            }
            else if (iIdleDroit == 9)
            {
                pbPerso.Image = Properties.Resources.Right_Idle9;
                iIdleDroit++;
            }
            else if (iIdleDroit == 10)
            {
                pbPerso.Image = Properties.Resources.Right_Idle10;
                iIdleDroit = 0;
            }
            else if (iIdleDroit == 11)
            {
                pbPerso.Image = Properties.Resources.Right_Idle11;
                iIdleDroit = 0;
            }
        }

        private void tmMarcheDroit_Tick(object sender, EventArgs e)
        {
            if (iMarcheDroit == 0)
            {
                pbPerso.Image = Properties.Resources.Right_Walking00;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 1)
            {
                pbPerso.Image = Properties.Resources.Right_Walking01;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 2)
            {
                pbPerso.Image = Properties.Resources.Right_Walking02;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 3)
            {
                pbPerso.Image = Properties.Resources.Right_Walking03;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 4)
            {
                pbPerso.Image = Properties.Resources.Right_Walking04;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 5)
            {
                pbPerso.Image = Properties.Resources.Right_Walking05;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 6)
            {
                pbPerso.Image = Properties.Resources.Right_Walking06;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 7)
            {
                pbPerso.Image = Properties.Resources.Right_Walking07;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 8)
            {
                pbPerso.Image = Properties.Resources.Right_Walking08;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 9)
            {
                pbPerso.Image = Properties.Resources.Right_Walking09;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 10)
            {
                pbPerso.Image = Properties.Resources.Right_Walking10;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 11)
            {
                pbPerso.Image = Properties.Resources.Right_Walking11;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 12)
            {
                pbPerso.Image = Properties.Resources.Right_Walking12;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 13)
            {
                pbPerso.Image = Properties.Resources.Right_Walking13;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 14)
            {
                pbPerso.Image = Properties.Resources.Right_Walking14;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 15)
            {
                pbPerso.Image = Properties.Resources.Right_Walking15;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 16)
            {
                pbPerso.Image = Properties.Resources.Right_Walking16;
                iMarcheDroit++;
            }
            else if (iMarcheDroit == 17)
            {
                pbPerso.Image = Properties.Resources.Right_Walking17;
                iMarcheDroit = 0;
            }
        }

        private void tmMarcheGauche_Tick(object sender, EventArgs e)
        {
            if (iMarcheGauche == 0)
            {
                pbPerso.Image = Properties.Resources.Left_Walking00;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 1)
            {
                pbPerso.Image = Properties.Resources.Left_Walking01;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 2)
            {
                pbPerso.Image = Properties.Resources.Left_Walking02;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 3)
            {
                pbPerso.Image = Properties.Resources.Left_Walking03;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 4)
            {
                pbPerso.Image = Properties.Resources.Left_Walking04;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 5)
            {
                pbPerso.Image = Properties.Resources.Left_Walking05;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 6)
            {
                pbPerso.Image = Properties.Resources.Left_Walking06;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 7)
            {
                pbPerso.Image = Properties.Resources.Left_Walking07;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 8)
            {
                pbPerso.Image = Properties.Resources.Left_Walking08;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 9)
            {
                pbPerso.Image = Properties.Resources.Left_Walking09;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 10)
            {
                pbPerso.Image = Properties.Resources.Left_Walking10;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 11)
            {
                pbPerso.Image = Properties.Resources.Left_Walking11;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 12)
            {
                pbPerso.Image = Properties.Resources.Left_Walking12;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 13)
            {
                pbPerso.Image = Properties.Resources.Left_Walking13;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 14)
            {
                pbPerso.Image = Properties.Resources.Left_Walking14;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 15)
            {
                pbPerso.Image = Properties.Resources.Left_Walking15;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 16)
            {
                pbPerso.Image = Properties.Resources.Left_Walking16;
                iMarcheGauche++;
            }
            else if (iMarcheGauche == 17)
            {
                pbPerso.Image = Properties.Resources.Left_Walking17;
                iMarcheGauche = 0;
            }
        }

        private void tmReposGauche_Tick(object sender, EventArgs e)
        {
            switch (iIdleGauche)
            {
                case 0:
                    pbPerso.Image = Properties.Resources.Left_Idle00;
                    iIdleGauche++;
                    break;
                case 1:
                    pbPerso.Image = Properties.Resources.Left_Idle01;
                    iIdleGauche++;
                    break;
                case 2:
                    pbPerso.Image = Properties.Resources.Left_Idle02;
                    iIdleGauche++;
                    break;
                case 3:
                    pbPerso.Image = Properties.Resources.Left_Idle03;
                    iIdleGauche++;
                    break;
                case 4:
                    pbPerso.Image = Properties.Resources.Left_Idle04;
                    iIdleGauche++;
                    break;
                case 5:
                    pbPerso.Image = Properties.Resources.Left_Idle05;
                    iIdleGauche++;
                    break;
                case 6:
                    pbPerso.Image = Properties.Resources.Left_Idle06;
                    iIdleGauche++;
                    break;
                case 7:
                    pbPerso.Image = Properties.Resources.Left_Idle07;
                    iIdleGauche++;
                    break;
                case 8:
                    pbPerso.Image = Properties.Resources.Left_Idle08;
                    iIdleGauche++;
                    break;
                case 9:
                    pbPerso.Image = Properties.Resources.Left_Idle09;
                    iIdleGauche++;
                    break;
                case 10:
                    pbPerso.Image = Properties.Resources.Left_Idle10;
                    iIdleGauche++;
                    break;
                case 11:
                    pbPerso.Image = Properties.Resources.Left_Idle11;
                    iIdleGauche = 0;
                    break;
            }
        }

        private void tmAttaqueDroit_Tick(object sender, EventArgs e)
        {
            switch (iAttaqueDroit)
            {
                case 0:
                    pbPerso.Image = Properties.Resources.Right_Slashing00;
                    iAttaqueDroit++;
                    break;
                case 1:
                    pbPerso.Image = Properties.Resources.Right_Slashing01;
                    iAttaqueDroit++;
                    break;
                case 2:
                    pbPerso.Image = Properties.Resources.Right_Slashing02;
                    iAttaqueDroit++;
                    break;
                case 3:
                    pbPerso.Image = Properties.Resources.Right_Slashing03;
                    iAttaqueDroit++;
                    break;
                case 4:
                    pbPerso.Image = Properties.Resources.Right_Slashing04;
                    iAttaqueDroit++;
                    break;
                case 5:
                    pbPerso.Image = Properties.Resources.Right_Slashing05;
                    iAttaqueDroit++;
                    break;
                case 6:
                    pbPerso.Image = Properties.Resources.Right_Slashing06;
                    iAttaqueDroit++;
                    break;
                case 7:
                    pbPerso.Image = Properties.Resources.Right_Slashing07;
                    iAttaqueDroit++;
                    break;
                case 8:
                    pbPerso.Image = Properties.Resources.Right_Slashing08;
                    iAttaqueDroit++;
                    break;
                case 9:
                    pbPerso.Image = Properties.Resources.Right_Slashing09;
                    iAttaqueDroit++;
                    break;
                case 10:
                    pbPerso.Image = Properties.Resources.Right_Slashing10;
                    iAttaqueDroit++;
                    break;
                case 11:
                    pbPerso.Image = Properties.Resources.Right_Slashing11;
                    iAttaqueDroit = 0;
                    tmAttaqueDroit.Enabled = false;
                    attaquedroit = false;
                    if (sDirection == "Droite")
                    {
                        tmMarcheDroit.Enabled = true;
                    }
                    else
                    {
                        tmReposDroit.Enabled = true;
                    }
                    break;
            }
        }

        private void tmAttaqueGauche_Tick(object sender, EventArgs e)
        {
            switch (iAttaqueGauche)
            {
                case 0:
                    pbPerso.Image = Properties.Resources.Left_Slashing00;
                    iAttaqueGauche++;
                    break;
                case 1:
                    pbPerso.Image = Properties.Resources.Left_Slashing01;
                    iAttaqueGauche++;
                    break;
                case 2:
                    pbPerso.Image = Properties.Resources.Left_Slashing02;
                    iAttaqueGauche++;
                    break;
                case 3:
                    pbPerso.Image = Properties.Resources.Left_Slashing03;
                    iAttaqueGauche++;
                    break;
                case 4:
                    pbPerso.Image = Properties.Resources.Left_Slashing04;
                    iAttaqueGauche++;
                    break;
                case 5:
                    pbPerso.Image = Properties.Resources.Left_Slashing05;
                    iAttaqueGauche++;
                    break;
                case 6:
                    pbPerso.Image = Properties.Resources.Left_Slashing06;
                    iAttaqueGauche++;
                    break;
                case 7:
                    pbPerso.Image = Properties.Resources.Left_Slashing07;
                    iAttaqueGauche++;
                    break;
                case 8:
                    pbPerso.Image = Properties.Resources.Left_Slashing08;
                    iAttaqueGauche++;
                    break;
                case 9:
                    pbPerso.Image = Properties.Resources.Left_Slashing09;
                    iAttaqueGauche++;
                    break;
                case 10:
                    pbPerso.Image = Properties.Resources.Left_Slashing10;
                    iAttaqueGauche++;
                    break;
                case 11:
                    pbPerso.Image = Properties.Resources.Left_Slashing11;
                    iAttaqueGauche = 0;
                    tmAttaqueGauche.Enabled = false;
                    attaquegauche = false;
                    if (sDirection == "Gauche")
                    {
                        tmMarcheGauche.Enabled = true;
                    }
                    else
                    {
                        tmReposGauche.Enabled = true;
                    }
                    break;
            }
        }

        private void tmDeplacements_Tick(object sender, EventArgs e)
        {
            if (right == true) { gbRyu.Left += 5; }
            if (left == true) { gbRyu.Left -= 5; }
            if (S1right == true) { gbSquelette1.Left += 3; }
            if (S1left == true) { gbSquelette1.Left -= 3; }

            if (jump == true)
            {
                gbRyu.Top -= Force;
                Force -= 1;
                if (gbRyu.Top == 330)
                {
                    jump = false;
                    if (sDirection == "Droite")
                    {
                        iMarcheDroit = 0;
                        tmMarcheDroit.Enabled = true;
                    }
                    else if (sDirection == "Gauche")
                    {
                        iMarcheGauche = 0;
                        tmMarcheGauche.Enabled = true;
                    }
                    else
                    {
                        if (sCote == "Droit")
                        {
                            tmReposDroit.Enabled = true;
                        }
                        if (sCote == "Gauche")
                        {
                            tmReposGauche.Enabled = true;
                        }
                    }
                }
            }
            if (attaquedroit == true)
            {
                if (pbRyuDroit.Right + gbRyu.Left > pbSquelette1Corps.Left + gbSquelette1.Left && pbRyuDroit.Left + gbRyu.Left < pbSquelette1Corps.Right + gbSquelette1.Left || pbRyuDroit.Left + gbRyu.Left > pbSquelette1Corps.Left + gbSquelette1.Left && pbRyuDroit.Left + gbRyu.Left < pbSquelette1Corps.Right + gbSquelette1.Left)
                {
                    iText++;
                    lblPosition.Text = iText.ToString();
                    attaquedroit = false;
                }
            }
            if (attaquegauche == true)
            {
                if (pbRyuGauche.Left + gbRyu.Left < pbSquelette1Corps.Right + gbSquelette1.Left && pbRyuGauche.Left + gbRyu.Left > pbSquelette1Corps.Left + gbSquelette1.Left || pbRyuGauche.Right + gbRyu.Left > pbSquelette1Corps.Left + gbSquelette1.Left && pbRyuGauche.Right + gbRyu.Left < pbSquelette1Corps.Right + gbSquelette1.Left)
                {
                    iText ++;
                    lblPosition.Text = iText.ToString();
                    attaquegauche = false;
                }
            }
            if (iText == 5)
            {
                gbSquelette1.Visible = false;
            }
        }

        private void tmSquelette1MarcheDroit_Tick(object sender, EventArgs e)
        {
            if (iCompteurSquelette == 3)
            {
                iCompteurSquelette = 0;
                iSquelette1 = 0;
                tmSquelette1MarcheDroit.Enabled = false;
                S1right = false;
                S1left = true;
                tmSquelette1MarcheGauche.Enabled = true; 
            }
            else
            {
                switch (iSquelette1)
                {
                    case 0:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking00;
                        iSquelette1++;
                        break;
                    case 1:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking01;
                        iSquelette1++;
                        break;
                    case 2:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking02;
                        iSquelette1++;
                        break;
                    case 3:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking03;
                        iSquelette1++;
                        break;
                    case 4:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking04;
                        iSquelette1++;
                        break;
                    case 5:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking05;
                        iSquelette1++;
                        break;
                    case 6:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking06;
                        iSquelette1++;
                        break;
                    case 7:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking07;
                        iSquelette1++;
                        break;
                    case 8:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking08;
                        iSquelette1++;
                        break;
                    case 9:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking09;
                        iSquelette1++;
                        break;
                    case 10:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking10;
                        iSquelette1++;
                        break;
                    case 11:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking11;
                        iSquelette1++;
                        break;
                    case 12:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking12;
                        iSquelette1++;
                        break;
                    case 13:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking13;
                        iSquelette1++;
                        break;
                    case 14:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking14;
                        iSquelette1++;
                        break;
                    case 15:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking15;
                        iSquelette1++;
                        break;
                    case 16:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking16;
                        iSquelette1++;
                        break;
                    case 17:
                        pbSquelette1.Image = Properties.Resources.E_Right_Walking17;
                        iSquelette1 = 0;
                        iCompteurSquelette++;
                        break;
                }
            }
        }

        private void tmSquelette1MarcheGauche_Tick(object sender, EventArgs e)
        {
            if (iCompteurSquelette == 3)
            {
                iCompteurSquelette = 0;
                iSquelette1 = 0;
                tmSquelette1MarcheGauche.Enabled = false;
                S1left = false;
                S1right = true;
                tmSquelette1MarcheDroit.Enabled = true; 
            }
            else
            {
                switch (iSquelette1)
                {
                    case 0:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking00;
                        iSquelette1++;
                        break;
                    case 1:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking01;
                        iSquelette1++;
                        break;
                    case 2:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking02;
                        iSquelette1++;
                        break;
                    case 3:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking03;
                        iSquelette1++;
                        break;
                    case 4:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking04;
                        iSquelette1++;
                        break;
                    case 5:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking05;
                        iSquelette1++;
                        break;
                    case 6:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking06;
                        iSquelette1++;
                        break;
                    case 7:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking07;
                        iSquelette1++;
                        break;
                    case 8:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking08;
                        iSquelette1++;
                        break;
                    case 9:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking09;
                        iSquelette1++;
                        break;
                    case 10:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking10;
                        iSquelette1++;
                        break;
                    case 11:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking11;
                        iSquelette1++;
                        break;
                    case 12:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking12;
                        iSquelette1++;
                        break;
                    case 13:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking13;
                        iSquelette1++;
                        break;
                    case 14:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking14;
                        iSquelette1++;
                        break;
                    case 15:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking15;
                        iSquelette1++;
                        break;
                    case 16:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking16;
                        iSquelette1++;
                        break;
                    case 17:
                        pbSquelette1.Image = Properties.Resources.E_Left_Walking17;
                        iSquelette1 = 0;
                        iCompteurSquelette++;
                        break;
                }
            }
        }
    }
}
