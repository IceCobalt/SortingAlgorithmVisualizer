namespace SortingAlgorithmVisualizer {
    partial class Form1 {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing ) {
            if ( disposing && ( components != null ) ) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            muteToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            comboBox1 = new ComboBox();
            buttonReset = new Button();
            panel1 = new Panel();
            buttonStart = new Button();
            buttonPause = new Button();
            output1 = new RichTextBox();
            shuffleToggle = new CheckBox();
            toggleDelay = new CheckBox();
            numericDelay = new NumericUpDown();
            menuStrip1.SuspendLayout();
            ( ( System.ComponentModel.ISupportInitialize )numericDelay ).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1347, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { muteToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // muteToolStripMenuItem
            // 
            muteToolStripMenuItem.Name = "muteToolStripMenuItem";
            muteToolStripMenuItem.Size = new Size(102, 22);
            muteToolStripMenuItem.Text = "Mute";
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(102, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click +=  exitToolStripMenuItem_Click ;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 46);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 1;
            label1.Text = "Algorithm";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(116, 43);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(153, 23);
            comboBox1.TabIndex = 2;
            // 
            // buttonReset
            // 
            buttonReset.Location = new Point(293, 42);
            buttonReset.Name = "buttonReset";
            buttonReset.Size = new Size(75, 23);
            buttonReset.TabIndex = 3;
            buttonReset.Text = "Reset";
            buttonReset.UseVisualStyleBackColor = true;
            buttonReset.Click +=  buttonReset_Click ;
            // 
            // panel1
            // 
            panel1.Anchor =      AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Left   |  AnchorStyles.Right ;
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Location = new Point(20, 103);
            panel1.Name = "panel1";
            panel1.Size = new Size(1077, 517);
            panel1.TabIndex = 4;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(386, 42);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(75, 23);
            buttonStart.TabIndex = 5;
            buttonStart.Text = "Start";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click +=  buttonStart_Click ;
            // 
            // buttonPause
            // 
            buttonPause.Enabled = false;
            buttonPause.Location = new Point(499, 42);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new Size(180, 23);
            buttonPause.TabIndex = 6;
            buttonPause.Text = "Pause / Resume";
            buttonPause.UseVisualStyleBackColor = true;
            buttonPause.Click +=  buttonPause_Click ;
            // 
            // output1
            // 
            output1.Anchor =     AnchorStyles.Top  |  AnchorStyles.Bottom   |  AnchorStyles.Right ;
            output1.BackColor = SystemColors.Control;
            output1.Location = new Point(1118, 42);
            output1.Margin = new Padding(2);
            output1.Name = "output1";
            output1.ReadOnly = true;
            output1.ScrollBars = RichTextBoxScrollBars.Vertical;
            output1.ShortcutsEnabled = false;
            output1.Size = new Size(214, 579);
            output1.TabIndex = 7;
            output1.Text = "";
            // 
            // shuffleToggle
            // 
            shuffleToggle.AutoSize = true;
            shuffleToggle.Location = new Point(299, 66);
            shuffleToggle.Margin = new Padding(2);
            shuffleToggle.Name = "shuffleToggle";
            shuffleToggle.Size = new Size(63, 19);
            shuffleToggle.TabIndex = 8;
            shuffleToggle.Text = "Shuffle";
            shuffleToggle.UseVisualStyleBackColor = true;
            // 
            // toggleDelay
            // 
            toggleDelay.AutoSize = true;
            toggleDelay.Location = new Point(116, 69);
            toggleDelay.Name = "toggleDelay";
            toggleDelay.Size = new Size(55, 19);
            toggleDelay.TabIndex = 9;
            toggleDelay.Text = "Delay";
            toggleDelay.UseVisualStyleBackColor = true;
            // 
            // numericDelay
            // 
            numericDelay.Location = new Point(176, 68);
            numericDelay.Margin = new Padding(2);
            numericDelay.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericDelay.Name = "numericDelay";
            numericDelay.Size = new Size(45, 23);
            numericDelay.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1347, 628);
            Controls.Add(numericDelay);
            Controls.Add(toggleDelay);
            Controls.Add(shuffleToggle);
            Controls.Add(output1);
            Controls.Add(buttonPause);
            Controls.Add(buttonStart);
            Controls.Add(panel1);
            Controls.Add(buttonReset);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ( ( System.ComponentModel.ISupportInitialize )numericDelay ).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private Label label1;
        private ComboBox comboBox1;
        private Button buttonReset;
        private Panel panel1;
        private Button buttonStart;
        private Button buttonPause;
        private RichTextBox output1;
        private CheckBox shuffleToggle;
        private CheckBox toggleDelay;
        private NumericUpDown numericDelay;
        private ToolStripMenuItem muteToolStripMenuItem;
    }
}
