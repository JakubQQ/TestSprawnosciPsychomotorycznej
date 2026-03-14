namespace TestSprawnosciPsychomotorycznej
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                Form2 f2 = new Form2();
                f2.Show();
            }
            if (checkBox1.Checked)
            {
                Form3 f3 = new Form3();
                f3.Show();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (x == 0)
            {
                this.BackgroundImage = Image.FromFile("E:\\Users\\kkuku\\Desktop\\gamba tree\\TestSprawnosciPsychomotorycznej\\tlo1.jpg");
            }
            else if (x == 1)
            {
                this.BackgroundImage = Image.FromFile("E:\\Users\\kkuku\\Desktop\\gamba tree\\TestSprawnosciPsychomotorycznej\\tlo2.jpg");
            }
            else if (x == 3)
            {
                this.BackgroundImage = Image.FromFile("E:\\Users\\kkuku\\Desktop\\gamba tree\\TestSprawnosciPsychomotorycznej\\tlo3.jpg");
            }
            else if (x == 4)
            {
                this.BackgroundImage = Image.FromFile("E:\\Users\\kkuku\\Desktop\\gamba tree\\TestSprawnosciPsychomotorycznej\\tlo4.jpg");
                x = 0;
            }
            x++;
        }
    }
}
