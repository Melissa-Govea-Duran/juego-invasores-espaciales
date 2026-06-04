using SpacE_InvaderS.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace SpacE_InvaderS
{
    public partial class Form2 : Form
    {
        Panel pLimaGS = new Panel();

        Label bTimaGclosE = new Label();

        Panel pLimageN;

        PictureBox pBimageN;

        Label[] lBestrellaS;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.Icon = Resources.InV_ICO;

            paneL_imaGinsTJ();
        }

        private void paneL_imaGinsTJ()
        {
            pLimaGS.Location = new Point(0, 0);

            pLimaGS.Size = new Size(1029, 35);

            pLimaGS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            pLimaGS.BackColor = Color.FromArgb(255, 255, 127);

            this.Controls.Add(pLimaGS);


            bTimaGclosE.Location = new Point(1007, 0);

            bTimaGclosE.Size = new Size(20, 35);

            bTimaGclosE.Text = "X";

            bTimaGclosE.Font = new Font("SimSun-ExtB", 14);

            bTimaGclosE.TextAlign = ContentAlignment.MiddleLeft;

            bTimaGclosE.ForeColor = Color.White;

            bTimaGclosE.BackColor = Color.Red;

            bTimaGclosE.Cursor = Cursors.Hand;

            bTimaGclosE.MouseHover += BTimaGclosE_MouseHover;

            bTimaGclosE.MouseLeave += BTimaGclosE_MouseLeave;

            bTimaGclosE.Click += BTimaGclosE_Click;


            pLimaGS.Controls.Add(bTimaGclosE);


            pLimageN = new Panel();

            pLimageN.Location = new Point(0, 36);

            pLimageN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            pLimageN.Dock = DockStyle.Fill;

            pLimageN.BackColor = Color.Black;

            this.Controls.Add(pLimageN);


            pBimageN = new PictureBox();

            pBimageN.Location = new Point(260, 200);

            pBimageN.Size = new Size(500, 300);

            pBimageN.Image = Resources.Img_ISI;

            pBimageN.SizeMode = PictureBoxSizeMode.StretchImage;


            pLimageN.Controls.Add(pBimageN);


            lBestrellaS = new Label[390];

            int e01;

            int e02;

            int e03;

            int e04;

            int e05;

            int e06;

            int e07;

            int e08;

            int e09;

            int e10;

            int e11;

            int e12;

            int e13;

            int e14;

            int e15;

            int e16;

            int e17;

            int e18;

            int e19;

            int e20;

            int e21;

            int xe01 = 3;

            int xe02 = 28;

            int xe03 = 3;

            int xe04 = 28;

            int xe05 = 3;

            int xe06 = 28;

            int xe07 = 3;

            int xe08 = 28;

            int xe09 = 3;

            int xe10 = 28;

            int xe11 = 3;

            int xe12 = 28;

            int xe13 = 3;

            int xe14 = 28;

            int xe15 = 3;

            int xe16 = 28;

            int xe17 = 3;

            int xe18 = 28;

            int xe19 = 3;

            int xe20 = 28;

            int xe21 = 3;

            for (e01 = 0; e01 < 21; e01++)
            {
                lBestrellaS[e01] = new Label();

                lBestrellaS[e01].Location = new Point(xe01, 40);

                lBestrellaS[e01].Size = new Size(20, 20);

                lBestrellaS[e01].Text = "·";

                lBestrellaS[e01].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e01].ForeColor = Color.White;

                //lBestrellaS[e01].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e01]);

                xe01 = xe01 + 50;
            }

            for (e02 = 0; e02 < 20; e02++)
            {
                lBestrellaS[e02] = new Label();

                lBestrellaS[e02].Location = new Point(xe02, 70);

                lBestrellaS[e02].Size = new Size(20, 20);

                lBestrellaS[e02].Text = "·";

                lBestrellaS[e02].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e02].ForeColor = Color.White;

                //lBestrellaS[e02].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e02]);

                xe02 = xe02 + 50;
            }

            for (e03 = 0; e03 < 21; e03++)
            {
                lBestrellaS[e03] = new Label();

                lBestrellaS[e03].Location = new Point(xe03, 100);

                lBestrellaS[e03].Size = new Size(20, 20);

                lBestrellaS[e03].Text = "·";

                lBestrellaS[e03].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e03].ForeColor = Color.White;

                //lBestrellaS[e03].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e03]);

                xe03 = xe03 + 50;
            }

            for (e04 = 0; e04 < 20; e04++)
            {
                lBestrellaS[e04] = new Label();

                lBestrellaS[e04].Location = new Point(xe04, 130);

                lBestrellaS[e04].Size = new Size(20, 20);

                lBestrellaS[e04].Text = "·";

                lBestrellaS[e04].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e04].ForeColor = Color.White;

                //lBestrellaS[e04].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e04]);

                xe04 = xe04 + 50;
            }

            for (e05 = 0; e05 < 21; e05++)
            {
                lBestrellaS[e05] = new Label();

                lBestrellaS[e05].Location = new Point(xe05, 160);

                lBestrellaS[e05].Size = new Size(20, 20);

                lBestrellaS[e05].Text = "·";

                lBestrellaS[e05].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e05].ForeColor = Color.White;

                //lBestrellaS[e05].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e05]);

                xe05 = xe05 + 50;
            }

            for (e06 = 0; e06 < 20; e06++)
            {
                lBestrellaS[e06] = new Label();

                lBestrellaS[e06].Location = new Point(xe06, 190);

                lBestrellaS[e06].Size = new Size(20, 20);

                lBestrellaS[e06].Text = "·";

                lBestrellaS[e06].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e06].ForeColor = Color.White;

                //lBestrellaS[e06].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e06]);

                xe06 = xe06 + 50;
            }

            for (e07 = 0; e07 < 21; e07++)
            {
                lBestrellaS[e07] = new Label();

                lBestrellaS[e07].Location = new Point(xe07, 220);

                lBestrellaS[e07].Size = new Size(20, 20);

                lBestrellaS[e07].Text = "·";

                lBestrellaS[e07].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e07].ForeColor = Color.White;

                //lBestrellaS[e07].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e07]);

                xe07 = xe07 + 50;
            }

            for (e08 = 0; e08 < 20; e08++)
            {
                lBestrellaS[e08] = new Label();

                lBestrellaS[e08].Location = new Point(xe08, 250);

                lBestrellaS[e08].Size = new Size(20, 20);

                lBestrellaS[e08].Text = "·";

                lBestrellaS[e08].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e08].ForeColor = Color.White;

                //lBestrellaS[e08].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e08]);

                xe08 = xe08 + 50;
            }

            for (e09 = 0; e09 < 21; e09++)
            {
                lBestrellaS[e09] = new Label();

                lBestrellaS[e09].Location = new Point(xe09, 280);

                lBestrellaS[e09].Size = new Size(20, 20);

                lBestrellaS[e09].Text = "·";

                lBestrellaS[e09].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e09].ForeColor = Color.White;

                //lBestrellaS[e09].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e09]);

                xe09 = xe09 + 50;
            }

            for (e10 = 0; e10 < 20; e10++)
            {
                lBestrellaS[e10] = new Label();

                lBestrellaS[e10].Location = new Point(xe10, 310);

                lBestrellaS[e10].Size = new Size(20, 20);

                lBestrellaS[e10].Text = "·";

                lBestrellaS[e10].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e10].ForeColor = Color.White;

                //lBestrellaS[e10].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e10]);

                xe10 = xe10 + 50;
            }

            for (e11 = 0; e11 < 21; e11++)
            {
                lBestrellaS[e11] = new Label();

                lBestrellaS[e11].Location = new Point(xe11, 340);

                lBestrellaS[e11].Size = new Size(20, 20);

                lBestrellaS[e11].Text = "·";

                lBestrellaS[e11].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e11].ForeColor = Color.White;

                //lBestrellaS[e11].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e11]);

                xe11 = xe11 + 50;
            }

            for (e12 = 0; e12 < 20; e12++)
            {
                lBestrellaS[e12] = new Label();

                lBestrellaS[e12].Location = new Point(xe12, 370);

                lBestrellaS[e12].Size = new Size(20, 20);

                lBestrellaS[e12].Text = "·";

                lBestrellaS[e12].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e12].ForeColor = Color.White;

                //lBestrellaS[e12].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e12]);

                xe12 = xe12 + 50;
            }

            for (e13 = 0; e13 < 21; e13++)
            {
                lBestrellaS[e13] = new Label();

                lBestrellaS[e13].Location = new Point(xe13, 400);

                lBestrellaS[e13].Size = new Size(20, 20);

                lBestrellaS[e13].Text = "·";

                lBestrellaS[e13].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e13].ForeColor = Color.White;

                //lBestrellaS[e13].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e13]);

                xe13 = xe13 + 50;
            }

            for (e14 = 0; e14 < 20; e14++)
            {
                lBestrellaS[e14] = new Label();

                lBestrellaS[e14].Location = new Point(xe14, 430);

                lBestrellaS[e14].Size = new Size(20, 20);

                lBestrellaS[e14].Text = "·";

                lBestrellaS[e14].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e14].ForeColor = Color.White;

                //lBestrellaS[e14].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e14]);

                xe14 = xe14 + 50;
            }

            for (e15 = 0; e15 < 21; e15++)
            {
                lBestrellaS[e15] = new Label();

                lBestrellaS[e15].Location = new Point(xe15, 460);

                lBestrellaS[e15].Size = new Size(20, 20);

                lBestrellaS[e15].Text = "·";

                lBestrellaS[e15].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e15].ForeColor = Color.White;

                //lBestrellaS[e15].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e15]);

                xe15 = xe15 + 50;
            }

            for (e16 = 0; e16 < 20; e16++)
            {
                lBestrellaS[e16] = new Label();

                lBestrellaS[e16].Location = new Point(xe16, 490);

                lBestrellaS[e16].Size = new Size(20, 20);

                lBestrellaS[e16].Text = "·";

                lBestrellaS[e16].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e16].ForeColor = Color.White;

                //lBestrellaS[e16].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e16]);

                xe16 = xe16 + 50;
            }

            for (e17 = 0; e17 < 21; e17++)
            {
                lBestrellaS[e17] = new Label();

                lBestrellaS[e17].Location = new Point(xe17, 520);

                lBestrellaS[e17].Size = new Size(20, 20);

                lBestrellaS[e17].Text = "·";

                lBestrellaS[e17].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e17].ForeColor = Color.White;

                //lBestrellaS[e17].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e17]);

                xe17 = xe17 + 50;
            }

            for (e18 = 0; e18 < 20; e18++)
            {
                lBestrellaS[e18] = new Label();

                lBestrellaS[e18].Location = new Point(xe18, 550);

                lBestrellaS[e18].Size = new Size(20, 20);

                lBestrellaS[e18].Text = "·";

                lBestrellaS[e18].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e18].ForeColor = Color.White;

                //lBestrellaS[e18].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e18]);

                xe18 = xe18 + 50;
            }

            for (e19 = 0; e19 < 21; e19++)
            {
                lBestrellaS[e19] = new Label();

                lBestrellaS[e19].Location = new Point(xe19, 580);

                lBestrellaS[e19].Size = new Size(20, 20);

                lBestrellaS[e19].Text = "·";

                lBestrellaS[e19].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e19].ForeColor = Color.White;

                //lBestrellaS[e19].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e19]);

                xe19 = xe19 + 50;
            }

            for (e20 = 0; e20 < 20; e20++)
            {
                lBestrellaS[e20] = new Label();

                lBestrellaS[e20].Location = new Point(xe20, 610);

                lBestrellaS[e20].Size = new Size(20, 20);

                lBestrellaS[e20].Text = "·";

                lBestrellaS[e20].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e20].ForeColor = Color.White;

                //lBestrellaS[e20].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e20]);

                xe20 = xe20 + 50;
            }

            for (e21 = 0; e21 < 21; e21++)
            {
                lBestrellaS[e21] = new Label();

                lBestrellaS[e21].Location = new Point(xe21, 640);

                lBestrellaS[e21].Size = new Size(20, 20);

                lBestrellaS[e21].Text = "·";

                lBestrellaS[e21].Font = new Font("SimSun-ExtB", 16);

                lBestrellaS[e21].ForeColor = Color.White;

                //lBestrellaS[e21].BackColor = Color.LightGray;

                pLimageN.Controls.Add(lBestrellaS[e21]);

                xe21 = xe21 + 50;
            }
        }

        private void BTimaGclosE_MouseHover(object? sender, EventArgs e)
        {
            bTimaGclosE.ForeColor = Color.Black;

            bTimaGclosE.BackColor = Color.White;
        }

        private void BTimaGclosE_MouseLeave(object? sender, EventArgs e)
        {
            bTimaGclosE.ForeColor = Color.White;

            bTimaGclosE.BackColor = Color.Red;
        }

        private void BTimaGclosE_Click(object? sender, EventArgs e)
        {
            this.Hide();

            Form frMjuegO = new Form1();

            frMjuegO.Show();
        }
    }
}