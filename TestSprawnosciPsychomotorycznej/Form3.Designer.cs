namespace TestSprawnosciPsychomotorycznej
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        public int x = 0;
        public int atakszansa = 0;
        public int reakcja = 0;
        public int proba = 0;
        public bool spacja = false;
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
            timer1 = new System.Windows.Forms.Timer(components);
            timer2 = new System.Windows.Forms.Timer(components);
            atak = new System.Windows.Forms.Timer(components);
            label1 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            wyjscieToolStripMenuItem = new ToolStripMenuItem();
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(269, 36);
            label1.Name = "label1";
            label1.Size = new Size(243, 20);
            label1.TabIndex = 3;
            label1.Text = "Po usłyszeniu sygnału wciśnij spację";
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
            label2.Location = new Point(364, 75);
            label2.Name = "label2";
            label2.Size = new Size(48, 20);
            label2.TabIndex = 4;
            label2.Text = "Próba";
            label2.Visible = false;
            // 
            // button1
            // 
            button1.Location = new Point(694, 12);
            button1.Name = "button1";
            button1.Size = new Size(94, 69);
            button1.TabIndex = 5;
            button1.Text = "Próba";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(248, 9);
            label3.Name = "label3";
            label3.Size = new Size(285, 20);
            label3.TabIndex = 6;
            label3.Text = "Po dwóch próbach wynik będzie oceniany";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Tlo1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Test akustyczny";
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
        private System.Windows.Forms.Timer atak;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem wyjscieToolStripMenuItem;
        private Label label2;
        private Button button1;
        private Label label3;
    }
}