using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestSprawnosciPsychomotorycznej
{
    public partial class Form2 : Form
    {
        private Stopwatch stoper = new Stopwatch();
        Random rnd = new Random();
        public Form2()
        {
            InitializeComponent();
            label4.Text = "Próba: " + proba.ToString();
            atak.Stop();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (x == 0 && atakszansa != 12)
            {
                this.BackgroundImage = Properties.Resources.Tlo1;
            }
            else if (x == 1 && atakszansa != 12)
            {
                this.BackgroundImage = Properties.Resources.Tlo2;
            }
            else if (x == 3 && atakszansa != 12)
            {
                this.BackgroundImage = Properties.Resources.Tlo3;
            }
            else if (x == 4 && atakszansa != 12)
            {
                this.BackgroundImage = Properties.Resources.Tlo4;
                x = 0;
            }
            x++;
        }

        private void atak_Tick(object sender, EventArgs e)
        {
            atakszansa = rnd.Next(1, 26);
            if (atakszansa == 12)
            {
                this.pictureBox1.Show();
                this.Strzal.Show();
                atak.Stop();
                atakszansa = 12;
                stoper.Restart();
                stoper.Start();
            }
        }

        private void wyjscieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Strzal_Click(object sender, EventArgs e)
        {
            stoper.Stop();
            label2.Show();
            label2.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms";
            if(proba > 2)
            {
                if (stoper.ElapsedMilliseconds < 180)
                {
                    label2.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms niesamowicie dobry pro gamer wynik";
                } else if (stoper.ElapsedMilliseconds < 230)
                {
                    label2.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms wynik odpowiadający reakcji młodego dorosłego (18-25)";
                } else if (stoper.ElapsedMilliseconds < 270)
                {
                    label2.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms wynik odpowiadający reakcji dorosłego (25-50 lat)";
                } else
                {
                    label2.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms wynik odpowiadający reakcji starucha";
                }
            }
            button1.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.atak.Start();
            this.label2.Hide();
            this.pictureBox1.Hide();
            this.Strzal.Hide();
            this.proba++;
            this.label4.Text = "Próba: " + proba.ToString();
            this.button1.Hide();
        }
    }
}
