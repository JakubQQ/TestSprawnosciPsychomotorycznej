namespace TestSprawnosciPsychomotorycznej
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        public int x = 0;
        public int atakszansa = 0;
        public int reakcja = 0;
        public int proba = 0;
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            pictureBox1 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            atak = new System.Windows.Forms.Timer(components);
            Strzal = new Button();
            label1 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            wyjscieToolStripMenuItem = new ToolStripMenuItem();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = SystemColors.ControlDark;
            pictureBox1.BackgroundImage = Properties.Resources.Zlodziej;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(206, 144);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(385, 307);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Interval = 750;
            timer2.Tick += timer2_Tick;
            // 
            // atak
            // 
            atak.Enabled = true;
            atak.Tick += atak_Tick;
            // 
            // Strzal
            // 
            Strzal.Location = new Point(206, 78);
            Strzal.Name = "Strzal";
            Strzal.Size = new Size(385, 102);
            Strzal.TabIndex = 2;
            Strzal.Text = "STRZELAJ!";
            Strzal.UseVisualStyleBackColor = true;
            Strzal.Visible = false;
            Strzal.Click += Strzal_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(270, 26);
            label1.Name = "label1";
            label1.Size = new Size(281, 20);
            label1.TabIndex = 3;
            label1.Text = "Po wyskoczeniu rabusia kliknij na przycisk";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { wyjscieToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(129, 28);
            // 
            // wyjscieToolStripMenuItem
            // 
            wyjscieToolStripMenuItem.Name = "wyjscieToolStripMenuItem";
            wyjscieToolStripMenuItem.Size = new Size(128, 24);
            wyjscieToolStripMenuItem.Text = "Wyjscie";
            wyjscieToolStripMenuItem.Click += wyjscieToolStripMenuItem_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(177, 195);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 4;
            label2.Text = "label2";
            label2.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(270, 6);
            label3.Name = "label3";
            label3.Size = new Size(285, 20);
            label3.TabIndex = 7;
            label3.Text = "Po dwóch próbach wynik będzie oceniany";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(372, 46);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 8;
            label4.Text = "label4";
            // 
            // button1
            // 
            button1.Location = new Point(667, -3);
            button1.Name = "button1";
            button1.Size = new Size(126, 96);
            button1.TabIndex = 9;
            button1.Text = "Próba";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(791, 450);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Strzal);
            Controls.Add(pictureBox1);
            Name = "Form2";
            Text = "Test Optyczny";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer atak;
        private Button Strzal;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem wyjscieToolStripMenuItem;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button button1;
    }
}