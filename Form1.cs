using Microsoft.VisualBasic;
using SpacE_InvaderS.Properties;
using System;
using System.Diagnostics;
using System.Web;
using System.Windows.Forms;

namespace SpacE_InvaderS
{
    public partial class Form1 : Form
    {
        Panel pS = new Panel();

        Label bThelP = new Label();

        Label bTclosE = new Label();

        Label lBscorE1 = new Label();

        Label lBjGscorE1 = new Label();

        Label lBhIscorE = new Label();

        Label lBjGhIscorE = new Label();

        Label lBscorE2 = new Label();

        Label lBjGscorE2 = new Label();

        Label lBinserTcoiN = new Label();

        System.Windows.Forms.Timer tR_aniM01 = new System.Windows.Forms.Timer();

        int conTinsertcoiN;

        Label lB1oR2playerS = new Label();

        int conT1oR2playeRs;

        string txT1oR2playerS;

        int lG1oR2playerS;

        System.Windows.Forms.Timer tR_aniM02 = new System.Windows.Forms.Timer();

        Label lB1playeR1coiN = new Label();

        int conT1playeR1coiN;

        string txT1playeR1coiN;

        int lG1playeR1coiN;

        System.Windows.Forms.Timer tR_aniM03 = new System.Windows.Forms.Timer();

        Label lB2playerS2coinS = new Label();

        int conT2playerS2coinS;

        string txT2playerS2coinS;

        int lG2playerS2coinS;

        System.Windows.Forms.Timer tR_aniM04 = new System.Windows.Forms.Timer();

        Label lBvidaS = new Label();

        Label lBcrediT = new Label();

        Boolean aniMI01terminadA;

        System.Media.SoundPlayer sN_inserTcoiN = new System.Media.SoundPlayer(Resources.S_InsertarM);

        Label lBplaY = new Label();

        int conTplaY;

        string txTplaY;

        int lGplaY;

        System.Windows.Forms.Timer tR_aniM05 = new System.Windows.Forms.Timer();

        Label lBspacEinvaderS = new Label();

        int conTspacEinvaderS;

        string txTspacEinvaderS;

        int lGspacEinvaderS;

        System.Windows.Forms.Timer tR_aniM06 = new System.Windows.Forms.Timer();

        Label lBscorEatablE = new Label();

        PictureBox pBIunO = new PictureBox();

        PictureBox pBIdoS = new PictureBox();

        PictureBox pBItreS = new PictureBox();

        PictureBox pBIcuatrO = new PictureBox();

        Label lBtIunO = new Label();

        int conTtIunO;

        string txTtIunO;

        int lGtIunO;

        System.Windows.Forms.Timer tR_aniM07 = new System.Windows.Forms.Timer();

        Label lBtIdoS = new Label();

        int conTtIdoS;

        string txTtIdoS;

        int lGtIdoS;

        System.Windows.Forms.Timer tR_aniM08 = new System.Windows.Forms.Timer();

        Label lBtItreS = new Label();

        int conTtItreS;

        string txTtItreS;

        int lGtItreS;

        System.Windows.Forms.Timer tR_aniM09 = new System.Windows.Forms.Timer();

        Label lBtIcuatrO = new Label();

        int conTtIcuatrO;

        string txTtIcuatrO;

        int lGtIcuatrO;

        System.Windows.Forms.Timer tR_aniM10 = new System.Windows.Forms.Timer();

        int conTdesPanimS;

        System.Windows.Forms.Timer tR_aniM11 = new System.Windows.Forms.Timer();

        PictureBox[] pBeneMl01;

        PictureBox[] pBeneMl02;

        PictureBox[] pBeneMl03;

        PictureBox[] pBeneMl04;

        PictureBox[] pBeneMl05;

        int conTaPeneM01 = 0;

        System.Windows.Forms.Timer tR_aPeneM01 = new System.Windows.Forms.Timer();

        Label[] lBmurO01;

        Label[] lBmurO02;

        Label[] lBmurO03;

        Label[] lBmurO04;

        Panel pI = new Panel();

        PictureBox[] pBvidaS;

        Label lBpusH = new Label();

        Label lBonlY1playeRbuttoN = new Label();

        Label lBplaYplayeR1 = new Label();

        System.Windows.Forms.Timer tR_lBscorE1parP = new System.Windows.Forms.Timer();

        int conTaPeneM02 = 0;

        System.Windows.Forms.Timer tR_aPeneM02 = new System.Windows.Forms.Timer();

        Boolean moVeneMDI;

        System.Windows.Forms.Timer tR_aPeneMmoV_DI = new System.Windows.Forms.Timer();

        PictureBox pBnavE = new PictureBox();

        System.Windows.Forms.Timer tR_pBmoVnavE = new System.Windows.Forms.Timer();

        Boolean moVnavE;

        Label lBbalaSnavE = new Label();

        System.Windows.Forms.Timer tR_balAdisPnavE = new System.Windows.Forms.Timer();

        System.Media.SoundPlayer sN_disparOnavE = new System.Media.SoundPlayer(Resources.S_NaveD);

        PictureBox pBeneMexplotA;

        System.Windows.Forms.Timer tR_eneMexplotA = new System.Windows.Forms.Timer();

        int conTeneMexplotA;

        System.Media.SoundPlayer sN_eneMexplotA = new System.Media.SoundPlayer(Resources.S_EnemigoE);

        int punTscorE1 = 0;

        Label lBbalaSenemigoS = new Label();

        System.Windows.Forms.Timer tR_geNnAbaLeneM = new System.Windows.Forms.Timer();

        int conTgeNnAenemiG = 50;

        int nAenemigoS;

        Random rnDenemigoS = new Random();

        int vidaS = 3;

        System.Media.SoundPlayer sN_navEexplotA = new System.Media.SoundPlayer(Resources.S_ExplosionN);

        int sEeliminO55eneM = 0;

        PictureBox pBmysterY = new PictureBox();

        System.Windows.Forms.Timer tR_pBmysterY = new System.Windows.Forms.Timer();

        int conTeneMfrM = 55;

        Boolean moVmysterY;

        Label lBjGganadOsC1 = new Label();

        Label lBjGperdidOsC1 = new Label();

        Boolean reseteaR;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Icon = Resources.InV_ICO;

            this.BackColor = Color.Black;

            paneL_superioR();

            labeL_scorE1();

            labeL_jGscorE1();

            labeL_hIscorE();

            labeL_jGhIscorE();

            labeL_scorE2();

            labeL_jGscorE2();

            timeR_aniM01();

            labeL_inserTcoiN();

            labeL_1oR2playerS();

            txT1oR2playerS = lB1oR2playerS.Text;

            lG1oR2playerS = txT1oR2playerS.Length;

            lB1oR2playerS.Text = "";

            labeL_1playeR1coiN();

            txT1playeR1coiN = lB1playeR1coiN.Text;

            lG1playeR1coiN = txT1playeR1coiN.Length;

            lB1playeR1coiN.Text = "";

            labeL_2playerS2coinS();

            txT2playerS2coinS = lB2playerS2coinS.Text;

            lG2playerS2coinS = txT2playerS2coinS.Length;

            lB2playerS2coinS.Text = "";

            labeL_vidaS();

            labeL_crediT();

            this.KeyDown += Form1_KeyDown;

            pB_eneMl05();

            pB_eneMl04();

            pB_eneMl03();

            pB_eneMl02();

            pB_eneMl01();
        }

        private void paneL_superioR()
        {
            pS.Location = new Point(0, 0);

            pS.Size = new Size(1029, 35);

            pS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            pS.BackColor = Color.FromArgb(255, 252, 127);

            this.Controls.Add(pS);


            bThelP.Location = new Point(986, 0);

            bThelP.Size = new Size(20, 35);

            bThelP.Text = "?";

            bThelP.Font = new Font("SimSun-ExtB", 14);

            bThelP.TextAlign = ContentAlignment.MiddleLeft;

            bThelP.ForeColor = Color.White;

            bThelP.BackColor = Color.LightGray;

            bThelP.Cursor = Cursors.Hand;

            bThelP.MouseHover += BThelP_MouseHover;

            bThelP.MouseLeave += BThelP_MouseLeave;

            bThelP.Click += BThelP_Click;


            bTclosE.Location = new Point(1007, 0);

            bTclosE.Size = new Size(20, 35);

            bTclosE.Text = "X";

            bTclosE.Font = new Font("SimSun-ExtB", 14);

            bTclosE.TextAlign = ContentAlignment.MiddleLeft;

            bTclosE.ForeColor = Color.White;

            bTclosE.BackColor = Color.Red;

            bTclosE.Cursor = Cursors.Hand;

            bTclosE.MouseHover += BTclosE_MouseHover;

            bTclosE.MouseLeave += BTclosE_MouseLeave;

            bTclosE.Click += BTclosE_Click;


            pS.Controls.Add(bThelP);

            pS.Controls.Add(bTclosE);
        }

        private void BThelP_MouseHover(object? sender, EventArgs e)
        {
            bThelP.ForeColor = Color.Black;

            bThelP.BackColor = Color.White;
        }

        private void BThelP_MouseLeave(object? sender, EventArgs e)
        {
            bThelP.ForeColor = Color.White;

            bThelP.BackColor = Color.LightGray;
        }

        private void BThelP_Click(object? sender, EventArgs e)
        {
            Form frMinsTJ = new Form2();

            frMinsTJ.Show();

            this.Hide();
        }

        private void BTclosE_MouseHover(object? sender, EventArgs e)
        {
            bTclosE.ForeColor = Color.Black;

            bTclosE.BackColor = Color.White;
        }

        private void BTclosE_MouseLeave(object? sender, EventArgs e)
        {
            bTclosE.ForeColor = Color.White;

            bTclosE.BackColor = Color.Red;
        }

        private void BTclosE_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }

        private void labeL_scorE1()
        {
            lBscorE1.Location = new Point(5, 40);

            lBscorE1.Size = new Size(170, 35);

            lBscorE1.Text = "SCORE < 1 >";

            lBscorE1.Font = new Font("SimSun-ExtB", 16);

            lBscorE1.TextAlign = ContentAlignment.MiddleCenter;

            lBscorE1.ForeColor = Color.Cyan;

            lBscorE1.BackColor = Color.LightGray;

            this.Controls.Add(lBscorE1);
        }

        private void labeL_jGscorE1()
        {
            lBjGscorE1.Location = new Point(75, 85);

            lBjGscorE1.Size = new Size(100, 35);

            lBjGscorE1.Text = "0000";

            lBjGscorE1.Font = new Font("SimSun-ExtB", 16);

            lBjGscorE1.TextAlign = ContentAlignment.MiddleCenter;

            lBjGscorE1.ForeColor = Color.White;

            lBjGscorE1.BackColor = Color.LightGray;

            this.Controls.Add(lBjGscorE1);
        }

        private void labeL_hIscorE()
        {
            lBhIscorE.Location = new Point(450, 40);

            lBhIscorE.Size = new Size(130, 35);

            lBhIscorE.Text = "HI-SCORE";

            lBhIscorE.Font = new Font("SimSun-ExtB", 16);

            lBhIscorE.TextAlign = ContentAlignment.MiddleCenter;

            lBhIscorE.ForeColor = Color.White;

            lBhIscorE.BackColor = Color.LightGray;

            this.Controls.Add(lBhIscorE);
        }

        private void labeL_jGhIscorE()
        {
            lBjGhIscorE.Location = new Point(450, 85);

            lBjGhIscorE.Size = new Size(130, 35);

            lBjGhIscorE.Text = "0000";

            lBjGhIscorE.Font = new Font("SimSun-ExtB", 16);

            lBjGhIscorE.TextAlign = ContentAlignment.MiddleCenter;

            lBjGhIscorE.ForeColor = Color.White;

            lBjGhIscorE.BackColor = Color.LightGray;

            this.Controls.Add(lBjGhIscorE);
        }

        private void labeL_scorE2()
        {
            lBscorE2.Location = new Point(855, 40);

            lBscorE2.Size = new Size(170, 35);

            lBscorE2.Text = "SCORE < 2 >";

            lBscorE2.Font = new Font("SimSun-ExtB", 16);

            lBscorE2.TextAlign = ContentAlignment.MiddleCenter;

            lBscorE2.ForeColor = Color.Yellow;

            lBscorE2.BackColor = Color.LightGray;

            this.Controls.Add(lBscorE2);
        }

        private void labeL_jGscorE2()
        {
            lBjGscorE2.Location = new Point(925, 85);

            lBjGscorE2.Size = new Size(100, 35);

            lBjGscorE2.Text = "0000";

            lBjGscorE2.Font = new Font("SimSun-ExtB", 16);

            lBjGscorE2.TextAlign = ContentAlignment.MiddleCenter;

            lBjGscorE2.ForeColor = Color.White;

            lBjGscorE2.BackColor = Color.LightGray;

            this.Controls.Add(lBjGscorE2);
        }

        private void labeL_inserTcoiN()
        {
            lBinserTcoiN.Location = new Point(370, 260);

            lBinserTcoiN.Size = new Size(280, 35);

            lBinserTcoiN.Text = "INSERT COIN";

            lBinserTcoiN.Font = new Font("SimSun-ExtB", 16);

            lBinserTcoiN.TextAlign = ContentAlignment.MiddleCenter;

            lBinserTcoiN.ForeColor = Color.White;

            lBinserTcoiN.BackColor = Color.RebeccaPurple;

            this.Controls.Add(lBinserTcoiN);
        }

        private void timeR_aniM01()
        {
            tR_aniM01.Tick += TR_aniM01_Tick;

            tR_aniM01.Interval = 1000;

            tR_aniM01.Start();
        }

        private void TR_aniM01_Tick(object? sender, EventArgs e)
        {
            conTinsertcoiN++;

            if (conTinsertcoiN == 1)
            {
                labeL_inserTcoiN();
            }

            if (conTinsertcoiN > 1)
            {
                tR_aniM01.Stop();

                conT1oR2playeRs = 0;

                timeR_aniM02();
            }
        }

        private void labeL_1oR2playerS()
        {
            lB1oR2playerS.Location = new Point(295, 350);

            lB1oR2playerS.Size = new Size(420, 35);

            lB1oR2playerS.Text = "< 1 OR 2 PLAYERS >";

            lB1oR2playerS.Font = new Font("SimSun-ExtB", 16);

            lB1oR2playerS.TextAlign = ContentAlignment.MiddleCenter;

            lB1oR2playerS.ForeColor = Color.White;

            this.Controls.Add(lB1oR2playerS);
        }

        private void timeR_aniM02()
        {
            tR_aniM02.Tick += TR_aniM02_Tick;

            tR_aniM02.Interval = 100;

            tR_aniM02.Start();
        }

        private void TR_aniM02_Tick(object? sender, EventArgs e)
        {
            conT1oR2playeRs++;

            lB1oR2playerS.BackColor = Color.MediumPurple;

            lB1oR2playerS.Text = txT1oR2playerS.Substring(0, conT1oR2playeRs);

            if (conT1oR2playeRs == lG1oR2playerS)
            {
                tR_aniM02.Stop();

                conT1playeR1coiN = 0;

                timeR_aniM03();
            }
        }

        private void labeL_1playeR1coiN()
        {
            lB1playeR1coiN.Location = new Point(370, 430);

            lB1playeR1coiN.Size = new Size(280, 35);

            lB1playeR1coiN.Text = "* 1 PLAYER  1 COIN";

            lB1playeR1coiN.Font = new Font("SimSun-ExtB", 16);

            lB1playeR1coiN.TextAlign = ContentAlignment.MiddleLeft;

            lB1playeR1coiN.ForeColor = Color.White;

            this.Controls.Add(lB1playeR1coiN);
        }

        private void timeR_aniM03()
        {
            tR_aniM03.Tick += TR_aniM03_Tick;

            tR_aniM03.Interval = 100;

            tR_aniM03.Start();
        }

        private void TR_aniM03_Tick(object? sender, EventArgs e)
        {
            conT1playeR1coiN++;

            lB1playeR1coiN.BackColor = Color.MediumPurple;

            lB1playeR1coiN.Text = txT1playeR1coiN.Substring(0, conT1playeR1coiN);

            if (conT1playeR1coiN == lG1playeR1coiN)
            {
                tR_aniM03.Stop();

                conT2playerS2coinS = 0;

                timeR_aniM04();
            }
        }

        private void labeL_2playerS2coinS()
        {
            lB2playerS2coinS.Location = new Point(370, 490);

            lB2playerS2coinS.Size = new Size(280, 35);

            lB2playerS2coinS.Text = "* 2 PLAYERS 2 COINS";

            lB2playerS2coinS.Font = new Font("SimSun-ExtB", 16);

            lB2playerS2coinS.TextAlign = ContentAlignment.MiddleLeft;

            lB2playerS2coinS.ForeColor = Color.Lime;

            this.Controls.Add(lB2playerS2coinS);
        }

        private void timeR_aniM04()
        {
            tR_aniM04.Tick += TR_aniM04_Tick;

            tR_aniM04.Interval = 100;

            tR_aniM04.Start();
        }

        private void TR_aniM04_Tick(object? sender, EventArgs e)
        {
            conT2playerS2coinS++;

            lB2playerS2coinS.BackColor = Color.MediumPurple;

            lB2playerS2coinS.Text = txT2playerS2coinS.Substring(0, conT2playerS2coinS);

            if (conT2playerS2coinS == lG2playerS2coinS)
            {
                tR_aniM04.Stop();

                aniMI01terminadA = true;
            }
        }

        private void labeL_vidaS()
        {
            lBvidaS.Location = new Point(75, 620);

            lBvidaS.Size = new Size(40, 35);

            lBvidaS.Text = "00";

            lBvidaS.Font = new Font("SimSun-ExtB", 14);

            lBvidaS.TextAlign = ContentAlignment.MiddleCenter;

            lBvidaS.ForeColor = Color.White;

            lBvidaS.BackColor = Color.LightGray;

            this.Controls.Add(lBvidaS);
        }

        private void labeL_crediT()
        {
            lBcrediT.Location = new Point(817, 620);

            lBcrediT.Size = new Size(130, 35);

            lBcrediT.Text = "CREDIT 00";

            lBcrediT.Font = new Font("SimSun-ExtB", 14);

            lBcrediT.TextAlign = ContentAlignment.MiddleCenter;

            lBcrediT.ForeColor = Color.White;

            lBcrediT.BackColor = Color.LightGray;

            this.Controls.Add(lBcrediT);
        }

        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (aniMI01terminadA == true && e.KeyCode == Keys.Z)
            {
                bThelP.Enabled = false;

                sN_inserTcoiN.Play();

                lBinserTcoiN.Visible = false;

                lB1oR2playerS.Visible = false;

                lB1playeR1coiN.Visible = false;

                lB2playerS2coinS.Visible = false;

                lBvidaS.Visible = false;

                conTplaY = 0;

                timeR_aniM05();
            }

            if (aniMI01terminadA == true && e.KeyCode == Keys.X)
            {
                bThelP.Enabled = false;

                sN_inserTcoiN.Play();

                MessageBox.Show("¡Modo 2 PLAYERS EN CONSTRUCCIÓN!", "Mensaje . . .", MessageBoxButtons.OK, MessageBoxIcon.Information);

                bThelP.Enabled = true;
            }

            if (moVnavE == true && e.KeyCode == Keys.Right)
            {
                if (pBnavE.Left <= 910)
                {
                    pBnavE.Left = pBnavE.Left + 5;
                }
            }

            if (moVnavE == true && e.KeyCode == Keys.Left)
            {
                if (pBnavE.Left >= 76)
                {
                    pBnavE.Left = pBnavE.Left - 5;
                }
            }

            if (moVnavE == true && e.KeyCode == Keys.Space)
            {
                labeL_balAnavE();

                timeR_balAdisPnavE();

                sN_disparOnavE.Play();
            }

            if (reseteaR == true && e.KeyCode == Keys.R)
            {
                this.Hide();

                Form reseteaRfrM = new Form1();

                reseteaRfrM.Show();
            }
        }

        private void labeL_plaY()
        {
            lBplaY.Location = new Point(460, 210);

            lBplaY.Size = new Size(100, 35);

            lBplaY.Text = "PLAY";

            lBplaY.Font = new Font("SimSun-ExtB", 16);

            lBplaY.TextAlign = ContentAlignment.MiddleCenter;

            lBplaY.ForeColor = Color.White;

            lBplaY.BackColor = Color.Red;

            this.Controls.Add(lBplaY);
        }

        private void timeR_aniM05()
        {
            aniMI01terminadA = false;

            tR_aniM05.Tick += TR_aniM05_Tick;

            tR_aniM05.Interval = 100;

            tR_aniM05.Start();

            labeL_plaY();

            txTplaY = lBplaY.Text;

            lGplaY = txTplaY.Length;

            lBplaY.Text = "";
        }

        private void TR_aniM05_Tick(object? sender, EventArgs e)
        {
            conTplaY++;

            lBplaY.Text = txTplaY.Substring(0, conTplaY);

            if (conTplaY == lGplaY)
            {
                tR_aniM05.Stop();

                conTspacEinvaderS = 0;

                timeR_spacEinvaderS();
            }
        }

        private void labeL_spacEinvaderS()
        {
            lBspacEinvaderS.Location = new Point(370, 280);

            lBspacEinvaderS.Size = new Size(280, 35);

            lBspacEinvaderS.Text = "SPACE INVADERS";

            lBspacEinvaderS.Font = new Font("SimSun-ExtB", 16);

            lBspacEinvaderS.TextAlign = ContentAlignment.MiddleCenter;

            lBspacEinvaderS.ForeColor = Color.White;

            lBspacEinvaderS.BackColor = Color.RebeccaPurple;

            this.Controls.Add(lBspacEinvaderS);
        }

        private void timeR_spacEinvaderS()
        {
            tR_aniM06.Tick += TR_aniM06_Tick;

            tR_aniM06.Interval = 100;

            tR_aniM06.Start();

            labeL_spacEinvaderS();

            txTspacEinvaderS = lBspacEinvaderS.Text;

            lGspacEinvaderS = txTspacEinvaderS.Length;

            lBspacEinvaderS.Text = "";
        }

        private void TR_aniM06_Tick(object? sender, EventArgs e)
        {
            conTspacEinvaderS++;

            lBspacEinvaderS.Text = txTspacEinvaderS.Substring(0, conTspacEinvaderS);

            if (conTspacEinvaderS == lGspacEinvaderS)
            {
                tR_aniM06.Stop();

                labeL_scorEatablE();

                pictureBox_IunO();

                pictureBox_IdoS();

                pictureBox_ItreS();

                pictureBox_IcuatrO();

                conTtIunO = 0;

                timeR_aniM07();
            }
        }

        private void labeL_scorEatablE()
        {
            lBscorEatablE.Location = new Point(298, 360);

            lBscorEatablE.Size = new Size(420, 35);

            lBscorEatablE.Text = "*SCORE ADVANCE TABLE*";

            lBscorEatablE.Font = new Font("SimSun-ExtB", 16);

            lBscorEatablE.TextAlign = ContentAlignment.MiddleCenter;

            lBscorEatablE.ForeColor = Color.White;

            lBscorEatablE.BackColor = Color.DeepPink;

            this.Controls.Add(lBscorEatablE);
        }

        private void pictureBox_IunO()
        {
            pBIunO.Location = new Point(409, 430);

            pBIunO.Size = new Size(33, 30);

            pBIunO.Image = Resources.InV_Mystery;

            pBIunO.SizeMode = PictureBoxSizeMode.StretchImage;

            pBIunO.Tag = "sCaDTimGeneM";

            this.Controls.Add(pBIunO);
        }

        private void pictureBox_IdoS()
        {
            pBIdoS.Location = new Point(409, 470);

            pBIdoS.Size = new Size(33, 30);

            pBIdoS.Image = Resources.InV_Verde;

            pBIdoS.SizeMode = PictureBoxSizeMode.StretchImage;

            pBIdoS.Tag = "sCaDTimGeneM";

            this.Controls.Add(pBIdoS);
        }

        private void pictureBox_ItreS()
        {
            pBItreS.Location = new Point(409, 510);

            pBItreS.Size = new Size(33, 30);

            pBItreS.Image = Resources.InV_Morado;

            pBItreS.SizeMode = PictureBoxSizeMode.StretchImage;

            pBItreS.Tag = "sCaDTimGeneM";

            this.Controls.Add(pBItreS);
        }

        private void pictureBox_IcuatrO()
        {
            pBIcuatrO.Location = new Point(409, 550);

            pBIcuatrO.Size = new Size(33, 30);

            pBIcuatrO.Image = Resources.InV_Amarillo;

            pBIcuatrO.SizeMode = PictureBoxSizeMode.StretchImage;

            pBIcuatrO.Tag = "sCaDTimGeneM";

            this.Controls.Add(pBIcuatrO);
        }

        private void labeL_tIunO()
        {
            lBtIunO.Location = new Point(460, 430);

            lBtIunO.Size = new Size(258, 30);

            lBtIunO.Text = "= ? MYSTERY";

            lBtIunO.Font = new Font("SimSun-ExtB", 14);

            lBtIunO.TextAlign = ContentAlignment.MiddleLeft;

            lBtIunO.ForeColor = Color.White;

            this.Controls.Add(lBtIunO);
        }

        private void timeR_aniM07()
        {
            tR_aniM07.Tick += TR_aniM07_Tick;

            tR_aniM07.Interval = 100;

            tR_aniM07.Start();

            labeL_tIunO();

            txTtIunO = lBtIunO.Text;

            lGtIunO = txTtIunO.Length;

            lBtIunO.Text = "";
        }

        private void TR_aniM07_Tick(object? sender, EventArgs e)
        {
            conTtIunO++;

            lBtIunO.Text = txTtIunO.Substring(0, conTtIunO);

            if (conTtIunO == lGtIunO)
            {
                tR_aniM07.Stop();

                conTtIdoS = 0;

                timeR_aniM08();
            }
        }

        private void labeL_tIdoS()
        {
            lBtIdoS.Location = new Point(460, 470);

            lBtIdoS.Size = new Size(258, 30);

            lBtIdoS.Text = "= 30 POINTS";

            lBtIdoS.Font = new Font("SimSun-ExtB", 14);

            lBtIdoS.TextAlign = ContentAlignment.MiddleLeft;

            lBtIdoS.ForeColor = Color.White;

            this.Controls.Add(lBtIdoS);
        }

        private void timeR_aniM08()
        {
            tR_aniM08.Tick += TR_aniM08_Tick;

            tR_aniM08.Interval = 100;

            tR_aniM08.Start();

            labeL_tIdoS();

            txTtIdoS = lBtIdoS.Text;

            lGtIdoS = txTtIdoS.Length;

            lBtIdoS.Text = "";
        }

        private void TR_aniM08_Tick(object? sender, EventArgs e)
        {
            conTtIdoS++;

            lBtIdoS.Text = txTtIdoS.Substring(0, conTtIdoS);

            if (conTtIdoS == lGtIdoS)
            {
                tR_aniM08.Stop();

                conTtItreS = 0;

                timeR_aniM09();
            }
        }

        private void labeL_tItreS()
        {
            lBtItreS.Location = new Point(460, 510);

            lBtItreS.Size = new Size(258, 30);

            lBtItreS.Text = "= 20 POINTS";

            lBtItreS.Font = new Font("SimSun-ExtB", 14);

            lBtItreS.TextAlign = ContentAlignment.MiddleLeft;

            lBtItreS.ForeColor = Color.White;

            this.Controls.Add(lBtItreS);
        }

        private void timeR_aniM09()
        {
            tR_aniM09.Tick += TR_aniM09_Tick;

            tR_aniM09.Interval = 100;

            tR_aniM09.Start();

            labeL_tItreS();

            txTtItreS = lBtItreS.Text;

            lGtItreS = txTtItreS.Length;

            lBtItreS.Text = "";
        }

        private void TR_aniM09_Tick(object? sender, EventArgs e)
        {
            conTtItreS++;

            lBtItreS.Text = txTtItreS.Substring(0, conTtItreS);

            if (conTtItreS == lGtItreS)
            {
                tR_aniM09.Stop();

                conTtIcuatrO = 0;

                timeR_aniM10();
            }
        }

        private void labeL_tIcuatrO()
        {
            lBtIcuatrO.Location = new Point(460, 550);

            lBtIcuatrO.Size = new Size(258, 30);

            lBtIcuatrO.Text = "= 10 POINTS";

            lBtIcuatrO.Font = new Font("SimSun-ExtB", 14);

            lBtIcuatrO.TextAlign = ContentAlignment.MiddleLeft;

            lBtIcuatrO.ForeColor = Color.LimeGreen;

            this.Controls.Add(lBtIcuatrO);
        }

        private void timeR_aniM10()
        {
            tR_aniM10.Tick += TR_aniM10_Tick;

            tR_aniM10.Interval = 100;

            tR_aniM10.Start();

            labeL_tIcuatrO();

            txTtIcuatrO = lBtIcuatrO.Text;

            lGtIcuatrO = txTtIcuatrO.Length;

            lBtIcuatrO.Text = "";
        }

        private void TR_aniM10_Tick(object? sender, EventArgs e)
        {
            conTtIcuatrO++;

            lBtIcuatrO.Text = txTtIcuatrO.Substring(0, conTtIcuatrO);

            if (conTtIcuatrO == lGtIcuatrO)
            {
                tR_aniM10.Stop();

                conTdesPanimS = 0;

                timeR_aniM11();
            }
        }

        private void timeR_aniM11()
        {
            tR_aniM11.Tick += TR_aniM11_Tick;

            tR_aniM11.Interval = 1000;

            tR_aniM11.Start();
        }

        private void TR_aniM11_Tick(object? sender, EventArgs e)
        {
            conTdesPanimS++;

            if (conTdesPanimS == 3)
            {
                tR_aniM11.Stop();

                lBplaY.Visible = false;

                lBspacEinvaderS.Visible = false;

                lBscorEatablE.Visible = false;

                pBIunO.Visible = false;

                pBIdoS.Visible = false;

                pBItreS.Visible = false;

                pBIcuatrO.Visible = false;

                lBtIunO.Visible = false;

                lBtIdoS.Visible = false;

                lBtItreS.Visible = false;

                lBtIcuatrO.Visible = false;

                timeR_aPeneM();

                apaR_muroS();

                labeL_murO01();

                labeL_murO02();

                labeL_murO03();

                labeL_murO04();

                paneL_inferioR();

                lBvidaS.Visible = true;

                lBvidaS.Text = "03";

                pB_vidaS();

                labeL_crediT();
            }
        }

        private void pB_eneMl01()
        {
            pBeneMl01 = new PictureBox[11];

            int h;

            int x01 = 240;

            for (h = 0; h < 11; h++)
            {
                pBeneMl01[h] = new PictureBox();

                pBeneMl01[h].Location = new Point(x01, 200);

                pBeneMl01[h].Size = new Size(33, 30);

                pBeneMl01[h].Image = Resources.InV_Verde;

                pBeneMl01[h].SizeMode = PictureBoxSizeMode.StretchImage;

                pBeneMl01[h].Tag = h + 45;

                int hl01 = 300;

                pBeneMl01[h].TabIndex = hl01++;

                pBeneMl01[h].Visible = false;

                this.Controls.Add(pBeneMl01[h]);

                x01 = x01 + 50;
            }
        }

        private void pB_eneMl02()
        {
            pBeneMl02 = new PictureBox[11];

            int j;

            int x02 = 240;

            for (j = 0; j < 11; j++)
            {
                pBeneMl02[j] = new PictureBox();

                pBeneMl02[j].Location = new Point(x02, 250);

                pBeneMl02[j].Size = new Size(33, 30);

                pBeneMl02[j].Image = Resources.InV_Morado;

                pBeneMl02[j].SizeMode = PictureBoxSizeMode.StretchImage;

                pBeneMl02[j].Tag = j + 34;

                int jl02 = 211;

                pBeneMl02[j].TabIndex = jl02++;

                pBeneMl02[j].Visible = false;

                this.Controls.Add(pBeneMl02[j]);

                x02 = x02 + 50;
            }
        }

        private void pB_eneMl03()
        {
            pBeneMl03 = new PictureBox[11];

            int k;

            int x03 = 240;

            for (k = 0; k < 11; k++)
            {
                pBeneMl03[k] = new PictureBox();

                pBeneMl03[k].Location = new Point(x03, 300);

                pBeneMl03[k].Size = new Size(33, 30);

                pBeneMl03[k].Image = Resources.InV_Morado;

                pBeneMl03[k].SizeMode = PictureBoxSizeMode.StretchImage;

                pBeneMl03[k].Tag = k + 23;

                int kl03 = 200;

                pBeneMl03[k].TabIndex = kl03++;

                pBeneMl03[k].Visible = false;

                this.Controls.Add(pBeneMl03[k]);

                x03 = x03 + 50;
            }
        }

        private void pB_eneMl04()
        {
            pBeneMl04 = new PictureBox[11];

            int l;

            int x04 = 240;

            for (l = 0; l < 11; l++)
            {
                pBeneMl04[l] = new PictureBox();

                pBeneMl04[l].Location = new Point(x04, 350);

                pBeneMl04[l].Size = new Size(33, 30);

                pBeneMl04[l].Image = Resources.InV_Amarillo;

                pBeneMl04[l].SizeMode = PictureBoxSizeMode.StretchImage;

                pBeneMl04[l].Tag = l + 12;

                int ll04 = 111;

                pBeneMl04[l].TabIndex = ll04++;

                pBeneMl04[l].Visible = false;

                this.Controls.Add(pBeneMl04[l]);

                x04 = x04 + 50;
            }
        }

        private void pB_eneMl05()
        {
            pBeneMl05 = new PictureBox[11];

            int ñ;

            int x05 = 240;

            for (ñ = 0; ñ < 11; ñ++)
            {
                pBeneMl05[ñ] = new PictureBox();

                pBeneMl05[ñ].Location = new Point(x05, 400);

                pBeneMl05[ñ].Size = new Size(33, 30);

                pBeneMl05[ñ].Image = Resources.InV_Amarillo;

                pBeneMl05[ñ].SizeMode = PictureBoxSizeMode.StretchImage;

                pBeneMl05[ñ].Tag = ñ + 1;

                int ñl05 = 100;

                pBeneMl05[ñ].TabIndex = ñl05++;

                pBeneMl05[ñ].Visible = false;

                this.Controls.Add(pBeneMl05[ñ]);

                x05 = x05 + 50;
            }
        }

        private void timeR_aPeneM()
        {
            tR_aPeneM01.Tick += TR_aPeneM_Tick;

            tR_aPeneM01.Interval = 10;

            tR_aPeneM01.Start();
        }

        private void TR_aPeneM_Tick(object? sender, EventArgs e)
        {
            conTaPeneM01++;

            foreach (PictureBox aPeneM01 in this.Controls.OfType<PictureBox>())
            {
                if (aPeneM01.Tag != "sCaDTimGeneM" && aPeneM01.Tag != "vidaS" && aPeneM01.Tag != "navE" && aPeneM01.Tag != "balaSnavE" && aPeneM01.Tag != "eneMexplotA" && aPeneM01.Tag != "mysterY")
                {
                    if (Convert.ToInt32(aPeneM01.Tag) == conTaPeneM01)
                    {
                        aPeneM01.Visible = true;
                    }
                }
            }

            if (conTaPeneM01 == 90)
            {
                desP_enemigoS();

                desP_muroS();

                pI.Visible = false;

                lBcrediT.Text = "CREDIT 01";

                labeL_pusH();

                labeL_onlY1playeRbuttoN();
            }

            if (conTaPeneM01 == 150)
            {
                lBjGscorE2.Visible = false;

                lBpusH.Visible = false;

                lBonlY1playeRbuttoN.Visible = false;

                labeL_plaYplayeR1();

                timeR_lBscorE1parP();

                lBcrediT.Text = "CREDIT 00";
            }

            if (conTaPeneM01 == 350)
            {
                lBplaYplayeR1.Visible = false;

                tR_lBscorE1parP.Stop();

                labeL_jGscorE1();

                timeR_apaReneM02();

                apaR_muroS();

                pI.Visible = true;
            }
        }

        private void labeL_murO01()
        {
            lBmurO01 = new Label[59];

            int u01, u02, u03, u04, u05, u06, u07, u08, u09, u10, u11;

            int xu01 = 255;

            int xu02 = 247;

            int xu03 = 240;

            int xu04 = 240;

            int xu05 = 280;

            int xu06 = 240;

            int xu07 = 280;

            int xu08 = 240;

            int xu09 = 280;

            int xu10 = 240;

            int xu11 = 280;

            int m01;

            for (u01 = 0; u01 < 6; u01++)
            {
                lBmurO01[u01] = new Label();

                lBmurO01[u01].Location = new Point(xu01, 490);

                lBmurO01[u01].Size = new Size(5, 5);

                lBmurO01[u01].BackColor = Color.Green;

                lBmurO01[u01].Tag = "muroS01";

                m01 = 0;

                lBmurO01[u01].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u01]);

                xu01 = xu01 + 5;
            }

            for (u02 = 0; u02 < 9; u02++)
            {
                lBmurO01[u02] = new Label();

                lBmurO01[u02].Location = new Point(xu02, 495);

                lBmurO01[u02].Size = new Size(5, 5);

                lBmurO01[u02].BackColor = Color.Green;

                lBmurO01[u02].Tag = "muroS01";

                m01 = 6;

                lBmurO01[u02].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u02]);

                xu02 = xu02 + 5;
            }

            for (u03 = 0; u03 < 12; u03++)
            {
                lBmurO01[u03] = new Label();

                lBmurO01[u03].Location = new Point(xu03, 500);

                lBmurO01[u03].Size = new Size(5, 5);

                lBmurO01[u03].BackColor = Color.Green;

                lBmurO01[u03].Tag = "muroS01";

                m01 = 14;

                lBmurO01[u03].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u03]);

                xu03 = xu03 + 5;
            }

            for (u04 = 0; u04 < 4; u04++)
            {
                lBmurO01[u04] = new Label();

                lBmurO01[u04].Location = new Point(xu04, 505);

                lBmurO01[u04].Size = new Size(5, 5);

                lBmurO01[u04].BackColor = Color.Green;

                lBmurO01[u04].Tag = "muroS01";

                m01 = 25;

                lBmurO01[u04].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u04]);

                xu04 = xu04 + 5;
            }

            for (u05 = 0; u05 < 4; u05++)
            {
                lBmurO01[u05] = new Label();

                lBmurO01[u05].Location = new Point(xu05, 505);

                lBmurO01[u05].Size = new Size(5, 5);

                lBmurO01[u05].BackColor = Color.Green;

                lBmurO01[u05].Tag = "muroS01";

                m01 = 28;

                lBmurO01[u05].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u05]);

                xu05 = xu05 + 5;
            }

            for (u06 = 0; u06 < 4; u06++)
            {
                lBmurO01[u06] = new Label();

                lBmurO01[u06].Location = new Point(xu06, 510);

                lBmurO01[u06].Size = new Size(5, 5);

                lBmurO01[u06].BackColor = Color.Green;

                lBmurO01[u06].Tag = "muroS01";

                m01 = 31;

                lBmurO01[u06].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u06]);

                xu06 = xu06 + 5;
            }

            for (u07 = 0; u07 < 4; u07++)
            {
                lBmurO01[u07] = new Label();

                lBmurO01[u07].Location = new Point(xu07, 510);

                lBmurO01[u07].Size = new Size(5, 5);

                lBmurO01[u07].BackColor = Color.Green;

                lBmurO01[u07].Tag = "muroS01";

                m01 = 34;

                lBmurO01[u07].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u07]);

                xu07 = xu07 + 5;
            }

            for (u08 = 0; u08 < 4; u08++)
            {
                lBmurO01[u08] = new Label();

                lBmurO01[u08].Location = new Point(xu08, 515);

                lBmurO01[u08].Size = new Size(5, 5);

                lBmurO01[u08].BackColor = Color.Green;

                lBmurO01[u08].Tag = "muroS01";

                m01 = 37;

                lBmurO01[u08].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u08]);

                xu08 = xu08 + 5;
            }

            for (u09 = 0; u09 < 4; u09++)
            {
                lBmurO01[u09] = new Label();

                lBmurO01[u09].Location = new Point(xu09, 515);

                lBmurO01[u09].Size = new Size(5, 5);

                lBmurO01[u09].BackColor = Color.Green;

                lBmurO01[u09].Tag = "muroS01";

                m01 = 40;

                lBmurO01[u09].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u09]);

                xu09 = xu09 + 5;
            }

            for (u10 = 0; u10 < 4; u10++)
            {
                lBmurO01[u10] = new Label();

                lBmurO01[u10].Location = new Point(xu10, 520);

                lBmurO01[u10].Size = new Size(5, 5);

                lBmurO01[u10].BackColor = Color.Green;

                lBmurO01[u10].Tag = "muroS01";

                m01 = 43;

                lBmurO01[u10].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u10]);

                xu10 = xu10 + 5;
            }

            for (u11 = 0; u11 < 4; u11++)
            {
                lBmurO01[u11] = new Label();

                lBmurO01[u11].Location = new Point(xu11, 520);

                lBmurO01[u11].Size = new Size(5, 5);

                lBmurO01[u11].BackColor = Color.Green;

                lBmurO01[u11].Tag = "muroS01";

                m01 = 46;

                lBmurO01[u11].TabIndex = m01++;

                this.Controls.Add(lBmurO01[u11]);

                xu11 = xu11 + 5;
            }
        }

        private void labeL_murO02()
        {
            lBmurO02 = new Label[59];

            int i01, i02, i03, i04, i05, i06, i07, i08, i09, i10, i11;

            int xi01 = 410;

            int xi02 = 402;

            int xi03 = 395;

            int xi04 = 395;

            int xi05 = 435;

            int xi06 = 395;

            int xi07 = 435;

            int xi08 = 395;

            int xi09 = 435;

            int xi10 = 395;

            int xi11 = 435;

            int m02;

            for (i01 = 0; i01 < 6; i01++)
            {
                lBmurO02[i01] = new Label();

                lBmurO02[i01].Location = new Point(xi01, 490);

                lBmurO02[i01].Size = new Size(5, 5);

                lBmurO02[i01].BackColor = Color.Green;

                lBmurO02[i01].Tag = "muroS02";

                m02 = 0;

                lBmurO02[i01].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i01]);

                xi01 = xi01 + 5;
            }

            for (i02 = 0; i02 < 9; i02++)
            {
                lBmurO02[i02] = new Label();

                lBmurO02[i02].Location = new Point(xi02, 495);

                lBmurO02[i02].Size = new Size(5, 5);

                lBmurO02[i02].BackColor = Color.Green;

                lBmurO02[i02].Tag = "muroS02";

                m02 = 6;

                lBmurO02[i02].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i02]);

                xi02 = xi02 + 5;
            }

            for (i03 = 0; i03 < 12; i03++)
            {
                lBmurO02[i03] = new Label();

                lBmurO02[i03].Location = new Point(xi03, 500);

                lBmurO02[i03].Size = new Size(5, 5);

                lBmurO02[i03].BackColor = Color.Green;

                lBmurO02[i03].Tag = "muroS02";

                m02 = 14;

                lBmurO02[i03].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i03]);

                xi03 = xi03 + 5;
            }

            for (i04 = 0; i04 < 4; i04++)
            {
                lBmurO02[i04] = new Label();

                lBmurO02[i04].Location = new Point(xi04, 505);

                lBmurO02[i04].Size = new Size(5, 5);

                lBmurO02[i04].BackColor = Color.Green;

                lBmurO02[i04].Tag = "muroS02";

                m02 = 25;

                lBmurO02[i04].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i04]);

                xi04 = xi04 + 5;
            }

            for (i05 = 0; i05 < 4; i05++)
            {
                lBmurO02[i05] = new Label();

                lBmurO02[i05].Location = new Point(xi05, 505);

                lBmurO02[i05].Size = new Size(5, 5);

                lBmurO02[i05].BackColor = Color.Green;

                lBmurO02[i05].Tag = "muroS02";

                m02 = 28;

                lBmurO02[i05].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i05]);

                xi05 = xi05 + 5;
            }

            for (i06 = 0; i06 < 4; i06++)
            {
                lBmurO02[i06] = new Label();

                lBmurO02[i06].Location = new Point(xi06, 510);

                lBmurO02[i06].Size = new Size(5, 5);

                lBmurO02[i06].BackColor = Color.Green;

                lBmurO02[i06].Tag = "muroS02";

                m02 = 31;

                lBmurO02[i06].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i06]);

                xi06 = xi06 + 5;
            }

            for (i07 = 0; i07 < 4; i07++)
            {
                lBmurO02[i07] = new Label();

                lBmurO02[i07].Location = new Point(xi07, 510);

                lBmurO02[i07].Size = new Size(5, 5);

                lBmurO02[i07].BackColor = Color.Green;

                lBmurO02[i07].Tag = "muroS02";

                m02 = 34;

                lBmurO02[i07].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i07]);

                xi07 = xi07 + 5;
            }

            for (i08 = 0; i08 < 4; i08++)
            {
                lBmurO02[i08] = new Label();

                lBmurO02[i08].Location = new Point(xi08, 515);

                lBmurO02[i08].Size = new Size(5, 5);

                lBmurO02[i08].BackColor = Color.Green;

                lBmurO02[i08].Tag = "muroS02";

                m02 = 37;

                lBmurO02[i08].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i08]);

                xi08 = xi08 + 5;
            }

            for (i09 = 0; i09 < 4; i09++)
            {
                lBmurO02[i09] = new Label();

                lBmurO02[i09].Location = new Point(xi09, 515);

                lBmurO02[i09].Size = new Size(5, 5);

                lBmurO02[i09].BackColor = Color.Green;

                lBmurO02[i09].Tag = "muroS02";

                m02 = 40;

                lBmurO02[i09].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i09]);

                xi09 = xi09 + 5;
            }

            for (i10 = 0; i10 < 4; i10++)
            {
                lBmurO02[i10] = new Label();

                lBmurO02[i10].Location = new Point(xi10, 520);

                lBmurO02[i10].Size = new Size(5, 5);

                lBmurO02[i10].BackColor = Color.Green;

                lBmurO02[i10].Tag = "muroS02";

                m02 = 43;

                lBmurO02[i10].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i10]);

                xi10 = xi10 + 5;
            }

            for (i11 = 0; i11 < 4; i11++)
            {
                lBmurO02[i11] = new Label();

                lBmurO02[i11].Location = new Point(xi11, 520);

                lBmurO02[i11].Size = new Size(5, 5);

                lBmurO02[i11].BackColor = Color.Green;

                lBmurO02[i11].Tag = "muroS02";

                m02 = 46;

                lBmurO02[i11].TabIndex = m02++;

                this.Controls.Add(lBmurO02[i11]);

                xi11 = xi11 + 5;
            }
        }

        private void labeL_murO03()
        {
            lBmurO03 = new Label[59];

            int o01, o02, o03, o04, o05, o06, o07, o08, o09, o10, o11;

            int xo01 = 573;

            int xo02 = 565;

            int xo03 = 558;

            int xo04 = 558;

            int xo05 = 598;

            int xo06 = 558;

            int xo07 = 598;

            int xo08 = 558;

            int xo09 = 598;

            int xo10 = 558;

            int xo11 = 598;

            int m03;

            for (o01 = 0; o01 < 6; o01++)
            {
                lBmurO03[o01] = new Label();

                lBmurO03[o01].Location = new Point(xo01, 490);

                lBmurO03[o01].Size = new Size(5, 5);

                lBmurO03[o01].BackColor = Color.Green;

                lBmurO03[o01].Tag = "muroS03";

                m03 = 0;

                lBmurO03[o01].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o01]);

                xo01 = xo01 + 5;
            }

            for (o02 = 0; o02 < 9; o02++)
            {
                lBmurO03[o02] = new Label();

                lBmurO03[o02].Location = new Point(xo02, 495);

                lBmurO03[o02].Size = new Size(5, 5);

                lBmurO03[o02].BackColor = Color.Green;

                lBmurO03[o02].Tag = "muroS03";

                m03 = 6;

                lBmurO03[o02].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o02]);

                xo02 = xo02 + 5;
            }

            for (o03 = 0; o03 < 12; o03++)
            {
                lBmurO03[o03] = new Label();

                lBmurO03[o03].Location = new Point(xo03, 500);

                lBmurO03[o03].Size = new Size(5, 5);

                lBmurO03[o03].BackColor = Color.Green;

                lBmurO03[o03].Tag = "muroS03";

                m03 = 14;

                lBmurO03[o03].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o03]);

                xo03 = xo03 + 5;
            }

            for (o04 = 0; o04 < 4; o04++)
            {
                lBmurO03[o04] = new Label();

                lBmurO03[o04].Location = new Point(xo04, 505);

                lBmurO03[o04].Size = new Size(5, 5);

                lBmurO03[o04].BackColor = Color.Green;

                lBmurO03[o04].Tag = "muroS03";

                m03 = 25;

                lBmurO03[o04].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o04]);

                xo04 = xo04 + 5;
            }

            for (o05 = 0; o05 < 4; o05++)
            {
                lBmurO03[o05] = new Label();

                lBmurO03[o05].Location = new Point(xo05, 505);

                lBmurO03[o05].Size = new Size(5, 5);

                lBmurO03[o05].BackColor = Color.Green;

                lBmurO03[o05].Tag = "muroS03";

                m03 = 28;

                lBmurO03[o05].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o05]);

                xo05 = xo05 + 5;
            }

            for (o06 = 0; o06 < 4; o06++)
            {
                lBmurO03[o06] = new Label();

                lBmurO03[o06].Location = new Point(xo06, 510);

                lBmurO03[o06].Size = new Size(5, 5);

                lBmurO03[o06].BackColor = Color.Green;

                lBmurO03[o06].Tag = "muroS03";

                m03 = 31;

                lBmurO03[o06].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o06]);

                xo06 = xo06 + 5;
            }

            for (o07 = 0; o07 < 4; o07++)
            {
                lBmurO03[o07] = new Label();

                lBmurO03[o07].Location = new Point(xo07, 510);

                lBmurO03[o07].Size = new Size(5, 5);

                lBmurO03[o07].BackColor = Color.Green;

                lBmurO03[o07].Tag = "muroS03";

                m03 = 34;

                lBmurO03[o07].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o07]);

                xo07 = xo07 + 5;
            }

            for (o08 = 0; o08 < 4; o08++)
            {
                lBmurO03[o08] = new Label();

                lBmurO03[o08].Location = new Point(xo08, 515);

                lBmurO03[o08].Size = new Size(5, 5);

                lBmurO03[o08].BackColor = Color.Green;

                lBmurO03[o08].Tag = "muroS03";

                m03 = 37;

                lBmurO03[o08].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o08]);

                xo08 = xo08 + 5;
            }

            for (o09 = 0; o09 < 4; o09++)
            {
                lBmurO03[o09] = new Label();

                lBmurO03[o09].Location = new Point(xo09, 515);

                lBmurO03[o09].Size = new Size(5, 5);

                lBmurO03[o09].BackColor = Color.Green;

                lBmurO03[o09].Tag = "muroS03";

                m03 = 40;

                lBmurO03[o09].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o09]);

                xo09 = xo09 + 5;
            }

            for (o10 = 0; o10 < 4; o10++)
            {
                lBmurO03[o10] = new Label();

                lBmurO03[o10].Location = new Point(xo10, 520);

                lBmurO03[o10].Size = new Size(5, 5);

                lBmurO03[o10].BackColor = Color.Green;

                lBmurO03[o10].Tag = "muroS03";

                m03 = 43;

                lBmurO03[o10].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o10]);

                xo10 = xo10 + 5;
            }

            for (o11 = 0; o11 < 4; o11++)
            {
                lBmurO03[o11] = new Label();

                lBmurO03[o11].Location = new Point(xo11, 520);

                lBmurO03[o11].Size = new Size(5, 5);

                lBmurO03[o11].BackColor = Color.Green;

                lBmurO03[o11].Tag = "muroS03";

                m03 = 46;

                lBmurO03[o11].TabIndex = m03++;

                this.Controls.Add(lBmurO03[o11]);

                xo11 = xo11 + 5;
            }
        }

        private void labeL_murO04()
        {
            lBmurO04 = new Label[59];

            int p01, p02, p03, p04, p05, p06, p07, p08, p09, p10, p11;

            int xp01 = 726;

            int xp02 = 718;

            int xp03 = 711;

            int xp04 = 711;

            int xp05 = 751;

            int xp06 = 711;

            int xp07 = 751;

            int xp08 = 711;

            int xp09 = 751;

            int xp10 = 711;

            int xp11 = 751;

            int m04;

            for (p01 = 0; p01 < 6; p01++)
            {
                lBmurO04[p01] = new Label();

                lBmurO04[p01].Location = new Point(xp01, 490);

                lBmurO04[p01].Size = new Size(5, 5);

                lBmurO04[p01].BackColor = Color.Green;

                lBmurO04[p01].Tag = "muroS04";

                m04 = 0;

                lBmurO04[p01].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p01]);

                xp01 = xp01 + 5;
            }

            for (p02 = 0; p02 < 9; p02++)
            {
                lBmurO04[p02] = new Label();

                lBmurO04[p02].Location = new Point(xp02, 495);

                lBmurO04[p02].Size = new Size(5, 5);

                lBmurO04[p02].BackColor = Color.Green;

                lBmurO04[p02].Tag = "muroS04";

                m04 = 6;

                lBmurO04[p02].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p02]);

                xp02 = xp02 + 5;
            }

            for (p03 = 0; p03 < 12; p03++)
            {
                lBmurO04[p03] = new Label();

                lBmurO04[p03].Location = new Point(xp03, 500);

                lBmurO04[p03].Size = new Size(5, 5);

                lBmurO04[p03].BackColor = Color.Green;

                lBmurO04[p03].Tag = "muroS04";

                m04 = 14;

                lBmurO04[p03].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p03]);

                xp03 = xp03 + 5;
            }

            for (p04 = 0; p04 < 4; p04++)
            {
                lBmurO04[p04] = new Label();

                lBmurO04[p04].Location = new Point(xp04, 505);

                lBmurO04[p04].Size = new Size(5, 5);

                lBmurO04[p04].BackColor = Color.Green;

                lBmurO04[p04].Tag = "muroS04";

                m04 = 25;

                lBmurO04[p04].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p04]);

                xp04 = xp04 + 5;
            }

            for (p05 = 0; p05 < 4; p05++)
            {
                lBmurO04[p05] = new Label();

                lBmurO04[p05].Location = new Point(xp05, 505);

                lBmurO04[p05].Size = new Size(5, 5);

                lBmurO04[p05].BackColor = Color.Green;

                lBmurO04[p05].Tag = "muroS04";

                m04 = 28;

                lBmurO04[p05].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p05]);

                xp05 = xp05 + 5;
            }

            for (p06 = 0; p06 < 4; p06++)
            {
                lBmurO04[p06] = new Label();

                lBmurO04[p06].Location = new Point(xp06, 510);

                lBmurO04[p06].Size = new Size(5, 5);

                lBmurO04[p06].BackColor = Color.Green;

                lBmurO04[p06].Tag = "muroS04";

                m04 = 31;

                lBmurO04[p06].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p06]);

                xp06 = xp06 + 5;
            }

            for (p07 = 0; p07 < 4; p07++)
            {
                lBmurO04[p07] = new Label();

                lBmurO04[p07].Location = new Point(xp07, 510);

                lBmurO04[p07].Size = new Size(5, 5);

                lBmurO04[p07].BackColor = Color.Green;

                lBmurO04[p07].Tag = "muroS04";

                m04 = 34;

                lBmurO04[p07].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p07]);

                xp07 = xp07 + 5;
            }

            for (p08 = 0; p08 < 4; p08++)
            {
                lBmurO04[p08] = new Label();

                lBmurO04[p08].Location = new Point(xp08, 515);

                lBmurO04[p08].Size = new Size(5, 5);

                lBmurO04[p08].BackColor = Color.Green;

                lBmurO04[p08].Tag = "muroS04";

                m04 = 37;

                lBmurO04[p08].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p08]);

                xp08 = xp08 + 5;
            }

            for (p09 = 0; p09 < 4; p09++)
            {
                lBmurO04[p09] = new Label();

                lBmurO04[p09].Location = new Point(xp09, 515);

                lBmurO04[p09].Size = new Size(5, 5);

                lBmurO04[p09].BackColor = Color.Green;

                lBmurO04[p09].Tag = "muroS04";

                m04 = 40;

                lBmurO04[p09].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p09]);

                xp09 = xp09 + 5;
            }

            for (p10 = 0; p10 < 4; p10++)
            {
                lBmurO04[p10] = new Label();

                lBmurO04[p10].Location = new Point(xp10, 520);

                lBmurO04[p10].Size = new Size(5, 5);

                lBmurO04[p10].BackColor = Color.Green;

                lBmurO04[p10].Tag = "muroS04";

                m04 = 43;

                lBmurO04[p10].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p10]);

                xp10 = xp10 + 5;
            }

            for (p11 = 0; p11 < 4; p11++)
            {
                lBmurO04[p11] = new Label();

                lBmurO04[p11].Location = new Point(xp11, 520);

                lBmurO04[p11].Size = new Size(5, 5);

                lBmurO04[p11].BackColor = Color.Green;

                lBmurO04[p11].Tag = "muroS04";

                m04 = 46;

                lBmurO04[p11].TabIndex = m04++;

                this.Controls.Add(lBmurO04[p11]);

                xp11 = xp11 + 5;
            }
        }

        private void paneL_inferioR()
        {
            pI.Location = new Point(75, 600);

            pI.Size = new Size(873, 10);

            pI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            pI.BackColor = Color.GreenYellow;

            this.Controls.Add(pI);
        }

        private void pB_vidaS()
        {
            pBvidaS = new PictureBox[2];

            int v;

            int xv = 140;

            for (v = 0; v < 2; v++)
            {
                pBvidaS[v] = new PictureBox();

                pBvidaS[v].Location = new Point(xv, 620);

                pBvidaS[v].Size = new Size(33, 35);

                pBvidaS[v].Image = Resources.Nave_00;

                pBvidaS[v].SizeMode = PictureBoxSizeMode.StretchImage;

                pBvidaS[v].Tag = "vidaS";

                this.Controls.Add(pBvidaS[v]);

                xv = xv + 50;
            }
        }

        private void desP_enemigoS()
        {
            foreach (PictureBox desPeneM in this.Controls.OfType<PictureBox>())
            {
                if (desPeneM.Tag != "sCaDTimGeneM" && desPeneM.Tag != "vidaS")
                {
                    desPeneM.Visible = false;
                }
            }
        }

        private void desP_muroS()
        {
            foreach (Label desPmuroS in this.Controls.OfType<Label>())
            {
                if (desPmuroS.Tag == "muroS01" || desPmuroS.Tag == "muroS02" || desPmuroS.Tag == "muroS03" || desPmuroS.Tag == "muroS04")
                {
                    desPmuroS.Visible = false;
                }
            }
        }

        private void labeL_pusH()
        {
            lBpusH.Location = new Point(461, 260);

            lBpusH.Size = new Size(100, 35);

            lBpusH.Text = "PUSH";

            lBpusH.Font = new Font("SimSun-ExtB", 16);

            lBpusH.TextAlign = ContentAlignment.MiddleCenter;

            lBpusH.ForeColor = Color.White;

            lBpusH.BackColor = Color.LightGray;

            this.Controls.Add(lBpusH);
        }

        private void labeL_onlY1playeRbuttoN()
        {
            lBonlY1playeRbuttoN.Location = new Point(370, 350);

            lBonlY1playeRbuttoN.Size = new Size(280, 35);

            lBonlY1playeRbuttoN.Text = "ONLY 1PLAYER BUTTON";

            lBonlY1playeRbuttoN.Font = new Font("SimSun-ExtB", 16);

            lBonlY1playeRbuttoN.TextAlign = ContentAlignment.MiddleCenter;

            lBonlY1playeRbuttoN.ForeColor = Color.White;

            lBonlY1playeRbuttoN.BackColor = Color.LightGray;

            this.Controls.Add(lBonlY1playeRbuttoN);
        }

        private void labeL_plaYplayeR1()
        {
            lBplaYplayeR1.Location = new Point(385, 330);

            lBplaYplayeR1.Size = new Size(250, 35);

            lBplaYplayeR1.Text = "PLAY PLAYER <1>";

            lBplaYplayeR1.Font = new Font("SimSun-ExtB", 16);

            lBplaYplayeR1.TextAlign = ContentAlignment.MiddleCenter;

            lBplaYplayeR1.ForeColor = Color.White;

            lBplaYplayeR1.BackColor = Color.LightGray;

            this.Controls.Add(lBplaYplayeR1);
        }

        private void timeR_lBscorE1parP()
        {
            tR_lBscorE1parP.Tick += TR_lBscorE1parP_Tick;

            tR_lBscorE1parP.Interval = 100;

            tR_lBscorE1parP.Start();
        }

        private void TR_lBscorE1parP_Tick(object? sender, EventArgs e)
        {
            if (lBjGscorE1.ForeColor == Color.White) lBjGscorE1.ForeColor = Color.LightGray;

            else lBjGscorE1.ForeColor = Color.White;
        }

        private void timeR_apaReneM02()
        {
            tR_aPeneM02.Tick += TR_aPeneM02_Tick;

            tR_aPeneM02.Interval = 10;

            tR_aPeneM02.Start();
        }

        private void TR_aPeneM02_Tick(object? sender, EventArgs e)
        {
            conTaPeneM02++;

            foreach (PictureBox apaReneMmovI in this.Controls.OfType<PictureBox>())
            {
                if (apaReneMmovI.Tag != "sCaDTimGeneM" && apaReneMmovI.Tag != "vidaS" && apaReneMmovI.Tag != "navE" && apaReneMmovI.Tag != "balaSnavE" && apaReneMmovI.Tag != "eneMexplotA" && apaReneMmovI.Tag != "mysterY")
                {
                    if (Convert.ToInt32(apaReneMmovI.Tag) == conTaPeneM02)
                    {
                        apaReneMmovI.Visible = true;
                    }
                }
            }

            if (conTaPeneM02 == 56)
            {
                moVeneMDI = true;

                timeR_aPeneMmoVDI();
            }

            if (conTaPeneM02 == 59)
            {
                tR_aPeneM02.Stop();

                conTaPeneM02 = 59;

                pB_navE();

                timeR_moVnavE();

                timeR_geNnAbaLeneM();
            }
        }

        private void timeR_aPeneMmoVDI()
        {
            tR_aPeneMmoV_DI.Tick += TR_aPeneMmoV_DI_Tick;

            tR_aPeneMmoV_DI.Interval = 1;

            tR_aPeneMmoV_DI.Start();
        }

        private void TR_aPeneMmoV_DI_Tick(object? sender, EventArgs e)
        {
            if (moVeneMDI == true)
            {
                foreach (PictureBox aPeneMmoV_D in this.Controls.OfType<PictureBox>())
                {
                    if (aPeneMmoV_D.Tag != "sCaDTimGeneM" && aPeneMmoV_D.Tag != "vidaS" && aPeneMmoV_D.Tag != "navE" && aPeneMmoV_D.Tag != "balaSnavE" && aPeneMmoV_D.Tag != "exPsuperioR" && aPeneMmoV_D.Tag != "eneMexplotA" && aPeneMmoV_D.Tag != "mysterY")
                    {
                        if (aPeneMmoV_D.Left <= 925)
                        {
                            aPeneMmoV_D.Left = aPeneMmoV_D.Left + 1;
                        }

                        else
                        {
                            moVeneMDI = false;
                        }
                    }
                }
            }

            if (moVeneMDI == false)
            {
                foreach (PictureBox aPeneMmoV_I in this.Controls.OfType<PictureBox>())
                {
                    if (aPeneMmoV_I.Tag != "sCaDTimGeneM" && aPeneMmoV_I.Tag != "vidaS" & aPeneMmoV_I.Tag != "navE" && aPeneMmoV_I.Tag != "balaSnavE" && aPeneMmoV_I.Tag != "exPsuperioR" && aPeneMmoV_I.Tag != "eneMexplotA" && aPeneMmoV_I.Tag != "mysterY")
                    {
                        if (aPeneMmoV_I.Left >= 76)
                        {
                            aPeneMmoV_I.Left = aPeneMmoV_I.Left - 1;
                        }

                        else
                        {
                            moVeneMDI = true;
                        }
                    }
                }
            }
        }

        private void apaR_muroS()
        {
            foreach (Label apaRmuroS in this.Controls.OfType<Label>())
            {
                if (apaRmuroS.Tag == "muroS01" || apaRmuroS.Tag == "muroS02" || apaRmuroS.Tag == "muroS03" || apaRmuroS.Tag == "muroS04")
                {
                    apaRmuroS.Visible = true;
                }
            }
        }

        private void pB_navE()
        {
            pBnavE.Location = new Point(75, 540);

            pBnavE.Size = new Size(33, 30);

            pBnavE.Image = Resources.Nave_00;

            pBnavE.SizeMode = PictureBoxSizeMode.StretchImage;

            pBnavE.Tag = "navE";

            this.Controls.Add(pBnavE);
        }

        private void timeR_moVnavE()
        {
            tR_pBmoVnavE.Tick += TR_moVnavE_Tick;

            tR_pBmoVnavE.Interval = 5;

            tR_pBmoVnavE.Start();
        }

        private void TR_moVnavE_Tick(object? sender, EventArgs e)
        {
            pBnavE.Left = pBnavE.Left + 5;

            if (pBnavE.Left >= 303)
            {
                tR_pBmoVnavE.Stop();

                moVnavE = true;
            }
        }

        private void labeL_balAnavE()
        {
            lBbalaSnavE.Location = new Point(pBnavE.Location.X, pBnavE.Location.Y);

            lBbalaSnavE.Size = new Size(33, 30);

            lBbalaSnavE.Visible = true;

            lBbalaSnavE.Text = "¡";

            lBbalaSnavE.Font = new Font("SimSun-ExtB", 14);

            lBbalaSnavE.TextAlign = ContentAlignment.MiddleCenter;

            lBbalaSnavE.ForeColor = Color.LimeGreen;

            this.Controls.Add(lBbalaSnavE);
        }

        private void timeR_balAdisPnavE()
        {
            tR_balAdisPnavE.Tick += TR_balAdisPnavE_Tick;

            tR_balAdisPnavE.Interval = 10;

            tR_balAdisPnavE.Start();
        }

        private void TR_balAdisPnavE_Tick(object? sender, EventArgs e)
        {
            lBbalaSnavE.Top = lBbalaSnavE.Top - 5;

            if (lBbalaSnavE.Top <= 490) eliminaR_enemigoS();

            if (lBbalaSnavE.Top < 128) lBbalaSnavE.Visible = false;

            deS_muroS01navE();

            deS_muroS02navE();

            deS_muroS03navE();

            deS_muroS04navE();
        }

        private void eliminaR_enemigoS()
        {
            foreach (Control eliMenemigoS in this.Controls)
            {
                if (eliMenemigoS is PictureBox && eliMenemigoS.Tag != "navE" && eliMenemigoS.Tag != "eneMexplotA")
                {
                    if (lBbalaSnavE.Bounds.IntersectsWith(eliMenemigoS.Bounds))
                    {
                        Controls.Remove(eliMenemigoS);

                        tR_balAdisPnavE.Stop();

                        lBbalaSnavE.Visible = false;

                        lBbalaSnavE.Location = new Point(pBnavE.Location.X, pBnavE.Location.Y);

                        if (eliMenemigoS.TabIndex >= 100 && eliMenemigoS.TabIndex <= 121)
                        {
                            punTscorE1 = punTscorE1 + 10;

                            sEeliminO55eneM = sEeliminO55eneM + 10;

                            conTeneMfrM--;
                        }

                        if (eliMenemigoS.TabIndex >= 200 && eliMenemigoS.TabIndex <= 221)
                        {
                            punTscorE1 = punTscorE1 + 20;

                            sEeliminO55eneM = sEeliminO55eneM + 20;

                            conTeneMfrM--;
                        }

                        if (eliMenemigoS.TabIndex >= 300 && eliMenemigoS.TabIndex <= 311)
                        {
                            punTscorE1 = punTscorE1 + 30;

                            sEeliminO55eneM = sEeliminO55eneM + 30;

                            conTeneMfrM--;
                        }

                        if (eliMenemigoS.TabIndex == 400)
                        {
                            punTscorE1 = punTscorE1 + 100;

                            conTeneMfrM = conTeneMfrM - 1;
                        }

                        if (punTscorE1 < 100)
                        {
                            lBjGscorE1.Text = "00" + punTscorE1.ToString();
                        }

                        else if (punTscorE1 >= 100)
                        {
                            lBjGscorE1.Text = "0" + punTscorE1.ToString();
                        }

                        else if (punTscorE1 > 900)
                        {
                            lBjGscorE1.Text = punTscorE1.ToString();
                        }

                        pB_eneMexplotA();

                        conTeneMexplotA = 2;

                        timeR_eneMexplotA();

                        pBeneMexplotA.Location = new Point(eliMenemigoS.Location.X, eliMenemigoS.Location.Y);

                        sN_eneMexplotA.Play();


                        if (conTeneMfrM == 27)
                        {
                            moVmysterY = true;

                            pB_mysterY();

                            tR_mysterY();
                        }

                        juegO_ganadOsC1();
                    }
                }
            }
        }

        private void juegO_ganadOsC1()
        {
            if (sEeliminO55eneM == 990)
            {
                lBjGhIscorE.Text = lBjGscorE1.Text.ToString();

                desP_muroS();

                pBnavE.Visible = false;

                moVnavE = false;

                eliM_imGeNexplotA();

                labeL_jGganadOsC1();

                reseteaR = true;
            }
        }

        private void pB_eneMexplotA()
        {
            pBeneMexplotA = new PictureBox();

            pBeneMexplotA.Size = new Size(33, 30);

            pBeneMexplotA.Image = Resources.Img_EE;

            pBeneMexplotA.SizeMode = PictureBoxSizeMode.StretchImage;

            pBeneMexplotA.Tag = "eneMexplotA";

            this.Controls.Add(pBeneMexplotA);
        }

        private void timeR_eneMexplotA()
        {
            tR_eneMexplotA.Tick += TR_eneMexplotA_Tick;

            tR_eneMexplotA.Interval = 100;

            tR_eneMexplotA.Start();
        }

        private void TR_eneMexplotA_Tick(object? sender, EventArgs e)
        {
            conTeneMexplotA--;

            if (conTeneMexplotA == 1)
            {
                tR_eneMexplotA.Stop();

                pBeneMexplotA.Visible = false;

                conTeneMexplotA = 2;
            }
        }

        private void eliM_imGeNexplotA()
        {
            foreach (Control eliMimGeNexplotA in this.Controls)
            {
                if (eliMimGeNexplotA is PictureBox && eliMimGeNexplotA.Tag == "eneMexplotA")
                {
                    Controls.Remove(eliMimGeNexplotA);
                }
            }
        }

        private void labeL_balaSenemigoS()
        {
            lBbalaSenemigoS.Size = new Size(33, 30);

            lBbalaSenemigoS.Visible = true;

            lBbalaSenemigoS.Text = "!";

            lBbalaSenemigoS.Font = new Font("SimSun-ExtB", 14);

            lBbalaSenemigoS.TextAlign = ContentAlignment.MiddleCenter;

            lBbalaSenemigoS.ForeColor = Color.White;

            this.Controls.Add(lBbalaSenemigoS);
        }

        private void timeR_geNnAbaLeneM()
        {
            tR_geNnAbaLeneM.Tick += TR_geNnAbaLeneM_Tick;

            tR_geNnAbaLeneM.Interval = 10;

            tR_geNnAbaLeneM.Start();
        }

        private void TR_geNnAbaLeneM_Tick(object? sender, EventArgs e)
        {
            conTgeNnAenemiG--;

            if (conTgeNnAenemiG == 0)
            {
                nAenemigoS = rnDenemigoS.Next(1, 56);

                nAsEpoSeneM();

                conTgeNnAenemiG = 50;
            }

            lBbalaSenemigoS.Top = lBbalaSenemigoS.Top + 10;

            eneMmaTnavE();

            if (lBbalaSenemigoS.Top >= 580) lBbalaSenemigoS.Visible = false;

            deS_muroS01enemigoS();

            deS_muroS02enemigoS();

            deS_muroS03enemigoS();

            deS_muroS04enemigoS();
        }

        private void nAsEpoSeneM()
        {
            foreach (PictureBox enCpoSeneM in this.Controls.OfType<PictureBox>())
            {
                if (nAenemigoS.Equals(enCpoSeneM.Tag))
                {
                    labeL_balaSenemigoS();

                    lBbalaSenemigoS.Location = new Point(enCpoSeneM.Location.X, enCpoSeneM.Location.Y);

                    if (Convert.ToInt32(enCpoSeneM.Tag) >= 1 && Convert.ToInt32(enCpoSeneM.Tag) <= 22)
                    {
                        lBbalaSenemigoS.ForeColor = Color.Yellow;
                    }

                    if (Convert.ToInt32(enCpoSeneM.Tag) >= 23 && Convert.ToInt32(enCpoSeneM.Tag) <= 44)
                    {
                        lBbalaSenemigoS.ForeColor = Color.Purple;
                    }

                    if (Convert.ToInt32(enCpoSeneM.Tag) >= 45 && Convert.ToInt32(enCpoSeneM.Tag) <= 55)
                    {
                        lBbalaSenemigoS.ForeColor = Color.LightGreen;
                    }
                }
            }
        }

        private void eneMmaTnavE()
        {
            foreach (Control eneMmaTnavE in this.Controls)
            {
                if (eneMmaTnavE is PictureBox && eneMmaTnavE.Tag == "navE")
                {
                    if (lBbalaSenemigoS.Bounds.IntersectsWith(eneMmaTnavE.Bounds))
                    {
                        Controls.Remove(eneMmaTnavE);

                        vidaS = vidaS - 1;

                        lBvidaS.Text = "0" + vidaS.ToString();

                        if (vidaS == 2)
                        {
                            sN_navEexplotA.Play();

                            pBvidaS[1].Visible = false;

                            pB_navE();

                            timeR_moVnavE();
                        }

                        if (vidaS == 1)
                        {
                            sN_navEexplotA.Play();

                            pBvidaS[0].Visible = false;

                            pB_navE();

                            timeR_moVnavE();
                        }

                        if (vidaS == 0)
                        {
                            sN_navEexplotA.Play();

                            tR_geNnAbaLeneM.Stop();

                            lBbalaSenemigoS.Visible = false;

                            juegO_perdidOsC1();
                        }
                    }
                }
            }
        }

        private void juegO_perdidOsC1()
        {
            foreach (PictureBox desPeneM in this.Controls.OfType<PictureBox>())
            {
                desPeneM.Visible = false;
            }

            moVnavE = false;

            desP_muroS();

            eliM_imGeNexplotA();

            labeL_jGperdidOsC1();

            if (punTscorE1 < 100)
            {
                lBjGhIscorE.Text = "00" + punTscorE1.ToString();
            }

            if (punTscorE1 >= 100)
            {
                lBjGhIscorE.Text = "0" + punTscorE1.ToString();
            }

            if (punTscorE1 > 900)
            {
                lBjGhIscorE.Text = punTscorE1.ToString();
            }

            reseteaR = true;
        }

        private void deS_muroS01navE()
        {
            foreach (Control deSmuroS01navE in this.Controls)
            {
                if (deSmuroS01navE is Label && deSmuroS01navE.Tag == "muroS01")
                {
                    if (lBbalaSnavE.Bounds.IntersectsWith(deSmuroS01navE.Bounds))
                    {
                        tR_balAdisPnavE.Stop();

                        lBbalaSnavE.Visible = false;

                        lBbalaSnavE.Location = new Point(pBnavE.Location.X, pBnavE.Location.Y);

                        if (deSmuroS01navE.TabIndex >= 0 && deSmuroS01navE.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 6 && deSmuroS01navE.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 14 && deSmuroS01navE.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 25 && deSmuroS01navE.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 28 && deSmuroS01navE.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 31 && deSmuroS01navE.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 34 && deSmuroS01navE.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 37 && deSmuroS01navE.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 40 && deSmuroS01navE.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 43 && deSmuroS01navE.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }

                        if (deSmuroS01navE.TabIndex >= 46 && deSmuroS01navE.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS01navE);
                        }
                    }
                }
            }
        }

        private void deS_muroS01enemigoS()
        {
            foreach (Control deSmuroS01enemigoS in this.Controls)
            {
                if (deSmuroS01enemigoS is Label && deSmuroS01enemigoS.Tag == "muroS01")
                {
                    if (lBbalaSenemigoS.Bounds.IntersectsWith(deSmuroS01enemigoS.Bounds))
                    {
                        tR_geNnAbaLeneM.Stop();

                        lBbalaSenemigoS.Visible = false;

                        nAsEpoSeneM();

                        tR_geNnAbaLeneM.Start();

                        if (deSmuroS01enemigoS.TabIndex >= 0 && deSmuroS01enemigoS.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 6 && deSmuroS01enemigoS.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 14 && deSmuroS01enemigoS.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 25 && deSmuroS01enemigoS.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 28 && deSmuroS01enemigoS.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 31 && deSmuroS01enemigoS.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 34 && deSmuroS01enemigoS.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 37 && deSmuroS01enemigoS.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 40 && deSmuroS01enemigoS.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 43 && deSmuroS01enemigoS.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }

                        if (deSmuroS01enemigoS.TabIndex >= 46 && deSmuroS01enemigoS.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS01enemigoS);
                        }
                    }
                }
            }
        }

        private void deS_muroS02navE()
        {
            foreach (Control deSmuroS02navE in this.Controls)
            {
                if (deSmuroS02navE is Label && deSmuroS02navE.Tag == "muroS02")
                {
                    if (lBbalaSnavE.Bounds.IntersectsWith(deSmuroS02navE.Bounds))
                    {
                        tR_balAdisPnavE.Stop();

                        lBbalaSnavE.Visible = false;

                        lBbalaSnavE.Location = new Point(pBnavE.Location.X, pBnavE.Location.Y);

                        if (deSmuroS02navE.TabIndex >= 0 && deSmuroS02navE.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 6 && deSmuroS02navE.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 14 && deSmuroS02navE.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 25 && deSmuroS02navE.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 28 && deSmuroS02navE.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 31 && deSmuroS02navE.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 34 && deSmuroS02navE.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 37 && deSmuroS02navE.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 40 && deSmuroS02navE.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 43 && deSmuroS02navE.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }

                        if (deSmuroS02navE.TabIndex >= 46 && deSmuroS02navE.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS02navE);
                        }
                    }
                }
            }
        }

        private void deS_muroS02enemigoS()
        {
            foreach (Control deSmuroS02enemigoS in this.Controls)
            {
                if (deSmuroS02enemigoS is Label && deSmuroS02enemigoS.Tag == "muroS02")
                {
                    if (lBbalaSenemigoS.Bounds.IntersectsWith(deSmuroS02enemigoS.Bounds))
                    {
                        tR_geNnAbaLeneM.Stop();

                        lBbalaSenemigoS.Visible = false;

                        nAsEpoSeneM();

                        tR_geNnAbaLeneM.Start();

                        if (deSmuroS02enemigoS.TabIndex >= 0 && deSmuroS02enemigoS.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 6 && deSmuroS02enemigoS.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 14 && deSmuroS02enemigoS.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 25 && deSmuroS02enemigoS.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 28 && deSmuroS02enemigoS.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 31 && deSmuroS02enemigoS.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 34 && deSmuroS02enemigoS.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 37 && deSmuroS02enemigoS.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 40 && deSmuroS02enemigoS.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 43 && deSmuroS02enemigoS.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }

                        if (deSmuroS02enemigoS.TabIndex >= 46 && deSmuroS02enemigoS.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS02enemigoS);
                        }
                    }
                }
            }
        }

        private void deS_muroS03navE()
        {
            foreach (Control deSmuroS03navE in this.Controls)
            {
                if (deSmuroS03navE is Label && deSmuroS03navE.Tag == "muroS03")
                {
                    if (lBbalaSnavE.Bounds.IntersectsWith(deSmuroS03navE.Bounds))
                    {
                        tR_balAdisPnavE.Stop();

                        lBbalaSnavE.Visible = false;

                        lBbalaSnavE.Location = new Point(pBnavE.Location.X, pBnavE.Location.Y);

                        if (deSmuroS03navE.TabIndex >= 0 && deSmuroS03navE.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 6 && deSmuroS03navE.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 14 && deSmuroS03navE.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 25 && deSmuroS03navE.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 28 && deSmuroS03navE.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 31 && deSmuroS03navE.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 34 && deSmuroS03navE.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 37 && deSmuroS03navE.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 40 && deSmuroS03navE.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 43 && deSmuroS03navE.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }

                        if (deSmuroS03navE.TabIndex >= 46 && deSmuroS03navE.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS03navE);
                        }
                    }
                }
            }
        }

        private void deS_muroS03enemigoS()
        {
            foreach (Control deSmuroS03enemigoS in this.Controls)
            {
                if (deSmuroS03enemigoS is Label && deSmuroS03enemigoS.Tag == "muroS03")
                {
                    if (lBbalaSenemigoS.Bounds.IntersectsWith(deSmuroS03enemigoS.Bounds))
                    {
                        tR_geNnAbaLeneM.Stop();

                        lBbalaSenemigoS.Visible = false;

                        nAsEpoSeneM();

                        tR_geNnAbaLeneM.Start();

                        if (deSmuroS03enemigoS.TabIndex >= 0 && deSmuroS03enemigoS.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 6 && deSmuroS03enemigoS.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 14 && deSmuroS03enemigoS.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 25 && deSmuroS03enemigoS.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 28 && deSmuroS03enemigoS.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 31 && deSmuroS03enemigoS.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 34 && deSmuroS03enemigoS.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 37 && deSmuroS03enemigoS.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 40 && deSmuroS03enemigoS.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 43 && deSmuroS03enemigoS.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }

                        if (deSmuroS03enemigoS.TabIndex >= 46 && deSmuroS03enemigoS.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS03enemigoS);
                        }
                    }
                }
            }
        }

        private void deS_muroS04navE()
        {
            foreach (Control deSmuroS04navE in this.Controls)
            {
                if (deSmuroS04navE is Label && deSmuroS04navE.Tag == "muroS04")
                {
                    if (lBbalaSnavE.Bounds.IntersectsWith(deSmuroS04navE.Bounds))
                    {
                        tR_balAdisPnavE.Stop();

                        lBbalaSnavE.Visible = false;

                        lBbalaSnavE.Location = new Point(pBnavE.Location.X, pBnavE.Location.Y);

                        if (deSmuroS04navE.TabIndex >= 0 && deSmuroS04navE.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 6 && deSmuroS04navE.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 14 && deSmuroS04navE.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 25 && deSmuroS04navE.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 28 && deSmuroS04navE.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 31 && deSmuroS04navE.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 34 && deSmuroS04navE.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 37 && deSmuroS04navE.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 40 && deSmuroS04navE.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 43 && deSmuroS04navE.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }

                        if (deSmuroS04navE.TabIndex >= 46 && deSmuroS04navE.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS04navE);
                        }
                    }
                }
            }
        }

        private void deS_muroS04enemigoS()
        {
            foreach (Control deSmuroS04enemigoS in this.Controls)
            {
                if (deSmuroS04enemigoS is Label && deSmuroS04enemigoS.Tag == "muroS04")
                {
                    if (lBbalaSenemigoS.Bounds.IntersectsWith(deSmuroS04enemigoS.Bounds))
                    {
                        tR_geNnAbaLeneM.Stop();

                        lBbalaSenemigoS.Visible = false;

                        nAsEpoSeneM();

                        tR_geNnAbaLeneM.Start();

                        if (deSmuroS04enemigoS.TabIndex >= 0 && deSmuroS04enemigoS.TabIndex <= 5)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 6 && deSmuroS04enemigoS.TabIndex <= 13)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 14 && deSmuroS04enemigoS.TabIndex <= 24)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 25 && deSmuroS04enemigoS.TabIndex <= 27)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 28 && deSmuroS04enemigoS.TabIndex <= 30)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 31 && deSmuroS04enemigoS.TabIndex <= 33)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 34 && deSmuroS04enemigoS.TabIndex <= 36)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 37 && deSmuroS04enemigoS.TabIndex <= 39)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 40 && deSmuroS04enemigoS.TabIndex <= 42)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 43 && deSmuroS04enemigoS.TabIndex <= 45)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }

                        if (deSmuroS04enemigoS.TabIndex >= 46 && deSmuroS04enemigoS.TabIndex <= 48)
                        {
                            Controls.Remove(deSmuroS04enemigoS);
                        }
                    }
                }
            }
        }

        private void pB_mysterY()
        {
            pBmysterY.Location = new Point(-35, 150);

            pBmysterY.Size = new Size(33, 30);

            pBmysterY.Image = Resources.InV_Mystery;

            pBmysterY.SizeMode = PictureBoxSizeMode.StretchImage;

            pBmysterY.Tag = "mysterY";

            pBmysterY.TabIndex = 400;

            this.Controls.Add(pBmysterY);
        }

        private void tR_mysterY()
        {
            tR_pBmysterY.Tick += TR_pBmysterY_Tick;

            tR_pBmysterY.Interval = 5;

            tR_pBmysterY.Start();
        }

        private void TR_pBmysterY_Tick(object? sender, EventArgs e)
        {
            if (moVmysterY == true)
            {
                if (pBmysterY.Left <= 1030)
                {
                    pBmysterY.Left = pBmysterY.Left + 5;
                }

                if (pBmysterY.Left >= 1035)
                {
                    tR_pBmysterY.Stop();
                }
            }
        }

        private void labeL_jGganadOsC1()
        {
            lBjGganadOsC1.Location = new Point(295, 350);

            lBjGganadOsC1.Size = new Size(420, 35);

            lBjGganadOsC1.Text = "¡HAS GANADO!";

            lBjGganadOsC1.Font = new Font("SimSun-ExtB", 16);

            lBjGganadOsC1.TextAlign = ContentAlignment.MiddleCenter;

            lBjGganadOsC1.ForeColor = Color.White;

            lBjGganadOsC1.BackColor = Color.Lime;

            this.Controls.Add(lBjGganadOsC1);
        }

        private void labeL_jGperdidOsC1()
        {
            lBjGperdidOsC1.Location = new Point(295, 350);

            lBjGperdidOsC1.Size = new Size(420, 35);

            lBjGperdidOsC1.Text = "¡HAS PERDIDO!";

            lBjGperdidOsC1.Font = new Font("SimSun-ExtB", 16);

            lBjGperdidOsC1.TextAlign = ContentAlignment.MiddleCenter;

            lBjGperdidOsC1.ForeColor = Color.White;

            lBjGperdidOsC1.BackColor = Color.Red;

            this.Controls.Add(lBjGperdidOsC1);
        }
    }
}