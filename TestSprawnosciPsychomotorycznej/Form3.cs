using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestSprawnosciPsychomotorycznej
{
    public partial class Form3 : Form
    {
        private Stopwatch stoper = new Stopwatch();
        Random rnd = new Random();
        public Form3()
        {
            InitializeComponent();
            this.KeyPreview = true;
            this.KeyDown += Form3_KeyDown;
            label2.Show();
            label2.Text = "Próba: " + proba.ToString();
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

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                e.Handled = true;
                stoper.Stop();
                atak.Stop();
                label1.Show();
                label1.Text = "Spacja wciśnięta po " + stoper.ElapsedMilliseconds.ToString() + " ms";
                button1.Show();
                if (proba > 2)
                {
                    if (stoper.ElapsedMilliseconds < 180)
                    {
                        label1.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms niesamowicie dobry pro gamer wynik";
                    }
                    else if (stoper.ElapsedMilliseconds < 230)
                    {
                        label1.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms wynik odpowiadający reakcji młodego dorosłego (18-25)";
                    }
                    else if (stoper.ElapsedMilliseconds < 270)
                    {
                        label1.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms wynik odpowiadający reakcji dorosłego (25-50 lat)";
                    }
                    else
                    {
                        label1.Text = "Osiągniety wynik: " + stoper.ElapsedMilliseconds.ToString() + " ms wynik odpowiadający reakcji starucha";
                    }
                }
            }
        }
        private void atak_Tick(object sender, EventArgs e)
        {
            atakszansa = rnd.Next(1, 26);
            if (atakszansa == 12)
            {
                atak.Stop();
                atakszansa = 12;
                stoper.Restart();
                stoper.Start();
                SoundPlayer traba = new SoundPlayer(Properties.Resources.hype_traba);
                traba.Play();
            }
        }
        private void wyjscieToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.atak.Start();
            this.proba++;
            this.label2.Text = "Próba: " + proba.ToString();
            this.button1.Hide();
            label1.Hide();
            this.Focus();
        }
    }
}
