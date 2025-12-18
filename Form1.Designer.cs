namespace Memory_game
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            btn6 = new Button();
            btn5 = new Button();
            btn3 = new Button();
            btn2 = new Button();
            query = new Label();
            score2 = new Label();
            score1 = new Label();
            label6 = new Label();
            label5 = new Label();
            btn10 = new Button();
            btn9 = new Button();
            btn7 = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            label2 = new Label();
            btn1 = new Button();
            panel1 = new Panel();
            btn16 = new Button();
            btn15 = new Button();
            btn14 = new Button();
            btn13 = new Button();
            btn12 = new Button();
            btn8 = new Button();
            btn4 = new Button();
            btn11 = new Button();
            exit = new Button();
            reset = new Button();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(79, 73);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn6.Location = new Point(103, 102);
            btn6.Name = "btn6";
            btn6.Size = new Size(60, 60);
            btn6.TabIndex = 30;
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn5.Location = new Point(25, 102);
            btn5.Name = "btn5";
            btn5.Size = new Size(60, 60);
            btn5.TabIndex = 29;
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn3.Location = new Point(181, 26);
            btn3.Name = "btn3";
            btn3.Size = new Size(60, 60);
            btn3.TabIndex = 28;
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn2.Location = new Point(103, 26);
            btn2.Name = "btn2";
            btn2.Size = new Size(60, 60);
            btn2.TabIndex = 27;
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn_Click;
            // 
            // query
            // 
            query.AutoSize = true;
            query.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            query.ForeColor = Color.White;
            query.Location = new Point(160, 61);
            query.Name = "query";
            query.Size = new Size(123, 32);
            query.TabIndex = 19;
            query.Text = "Oyunçu 1";
            // 
            // score2
            // 
            score2.BackColor = Color.White;
            score2.Font = new Font("Segoe UI", 14F);
            score2.ForeColor = Color.Black;
            score2.Location = new Point(216, 273);
            score2.Name = "score2";
            score2.Size = new Size(45, 28);
            score2.TabIndex = 18;
            score2.Text = "0";
            score2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // score1
            // 
            score1.BackColor = Color.White;
            score1.Font = new Font("Segoe UI", 14F);
            score1.ForeColor = Color.Black;
            score1.Location = new Point(216, 204);
            score1.Name = "score1";
            score1.Size = new Size(45, 28);
            score1.TabIndex = 17;
            score1.Text = "0";
            score1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label6.ForeColor = Color.White;
            label6.Location = new Point(66, 269);
            label6.Name = "label6";
            label6.Size = new Size(130, 32);
            label6.TabIndex = 15;
            label6.Text = "Oyunçu 2:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label5.ForeColor = Color.White;
            label5.Location = new Point(66, 200);
            label5.Name = "label5";
            label5.Size = new Size(130, 32);
            label5.TabIndex = 14;
            label5.Text = "Oyunçu 1:";
            // 
            // btn10
            // 
            btn10.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn10.Location = new Point(103, 178);
            btn10.Name = "btn10";
            btn10.Size = new Size(60, 60);
            btn10.TabIndex = 33;
            btn10.UseVisualStyleBackColor = true;
            btn10.Click += btn_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn9.Location = new Point(25, 178);
            btn9.Name = "btn9";
            btn9.Size = new Size(60, 60);
            btn9.TabIndex = 32;
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn7.Location = new Point(181, 102);
            btn7.Name = "btn7";
            btn7.Size = new Size(60, 60);
            btn7.TabIndex = 31;
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(31, 61);
            label1.Name = "label1";
            label1.Size = new Size(96, 32);
            label1.TabIndex = 11;
            label1.Text = "Növbə:";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Green;
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(query);
            groupBox1.Controls.Add(score2);
            groupBox1.Controls.Add(score1);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label1);
            groupBox1.Font = new Font("Segoe UI", 12F);
            groupBox1.ForeColor = Color.White;
            groupBox1.Location = new Point(343, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(306, 371);
            groupBox1.TabIndex = 35;
            groupBox1.TabStop = false;
            groupBox1.Text = "Məlumat";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.ForeColor = Color.White;
            label2.Location = new Point(31, 137);
            label2.Name = "label2";
            label2.Size = new Size(207, 32);
            label2.TabIndex = 20;
            label2.Text = "Yığdığınız xallar:";
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn1.Location = new Point(25, 26);
            btn1.Name = "btn1";
            btn1.Size = new Size(60, 60);
            btn1.TabIndex = 26;
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Green;
            panel1.Controls.Add(btn16);
            panel1.Controls.Add(btn15);
            panel1.Controls.Add(btn14);
            panel1.Controls.Add(btn13);
            panel1.Controls.Add(btn12);
            panel1.Controls.Add(btn8);
            panel1.Controls.Add(btn4);
            panel1.Controls.Add(groupBox1);
            panel1.Controls.Add(btn11);
            panel1.Controls.Add(btn10);
            panel1.Controls.Add(btn9);
            panel1.Controls.Add(btn7);
            panel1.Controls.Add(btn6);
            panel1.Controls.Add(btn5);
            panel1.Controls.Add(btn3);
            panel1.Controls.Add(btn2);
            panel1.Controls.Add(btn1);
            panel1.Controls.Add(exit);
            panel1.Controls.Add(reset);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(674, 410);
            panel1.TabIndex = 18;
            // 
            // btn16
            // 
            btn16.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn16.Location = new Point(261, 254);
            btn16.Name = "btn16";
            btn16.Size = new Size(60, 60);
            btn16.TabIndex = 42;
            btn16.UseVisualStyleBackColor = true;
            btn16.Click += btn_Click;
            // 
            // btn15
            // 
            btn15.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn15.Location = new Point(182, 254);
            btn15.Name = "btn15";
            btn15.Size = new Size(60, 60);
            btn15.TabIndex = 41;
            btn15.UseVisualStyleBackColor = true;
            btn15.Click += btn_Click;
            // 
            // btn14
            // 
            btn14.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn14.Location = new Point(104, 254);
            btn14.Name = "btn14";
            btn14.Size = new Size(60, 60);
            btn14.TabIndex = 40;
            btn14.UseVisualStyleBackColor = true;
            btn14.Click += btn_Click;
            // 
            // btn13
            // 
            btn13.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn13.Location = new Point(26, 254);
            btn13.Name = "btn13";
            btn13.Size = new Size(60, 60);
            btn13.TabIndex = 39;
            btn13.UseVisualStyleBackColor = true;
            btn13.Click += btn_Click;
            // 
            // btn12
            // 
            btn12.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn12.Location = new Point(260, 178);
            btn12.Name = "btn12";
            btn12.Size = new Size(60, 60);
            btn12.TabIndex = 38;
            btn12.UseVisualStyleBackColor = true;
            btn12.Click += btn_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn8.Location = new Point(260, 102);
            btn8.Name = "btn8";
            btn8.Size = new Size(60, 60);
            btn8.TabIndex = 37;
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btn_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn4.Location = new Point(260, 26);
            btn4.Name = "btn4";
            btn4.Size = new Size(60, 60);
            btn4.TabIndex = 36;
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn_Click;
            // 
            // btn11
            // 
            btn11.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold);
            btn11.Location = new Point(181, 178);
            btn11.Name = "btn11";
            btn11.Size = new Size(60, 60);
            btn11.TabIndex = 34;
            btn11.UseVisualStyleBackColor = true;
            btn11.Click += btn_Click;
            // 
            // exit
            // 
            exit.BackColor = Color.DarkRed;
            exit.Cursor = Cursors.Hand;
            exit.FlatStyle = FlatStyle.Popup;
            exit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.White;
            exit.Location = new Point(25, 336);
            exit.Margin = new Padding(4);
            exit.Name = "exit";
            exit.Size = new Size(125, 50);
            exit.TabIndex = 0;
            exit.Text = "ÇIXIŞ";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // reset
            // 
            reset.BackColor = Color.Blue;
            reset.Cursor = Cursors.Hand;
            reset.FlatStyle = FlatStyle.Popup;
            reset.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            reset.ForeColor = Color.White;
            reset.Location = new Point(196, 336);
            reset.Margin = new Padding(4);
            reset.Name = "reset";
            reset.Size = new Size(125, 50);
            reset.TabIndex = 10;
            reset.Text = "SIFIRLA";
            reset.UseVisualStyleBackColor = false;
            reset.Click += reset_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(210, 17);
            label3.Name = "label3";
            label3.Size = new Size(253, 46);
            label3.TabIndex = 17;
            label3.Text = "Memory Game";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 0);
            ClientSize = new Size(674, 490);
            Controls.Add(pictureBox1);
            Controls.Add(panel1);
            Controls.Add(label3);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Button btn6;
        private Button btn5;
        private Button btn3;
        private Button btn2;
        private Label query;
        private Label score2;
        private Label score1;
        private Label label6;
        private Label label5;
        private Button btn10;
        private Button btn9;
        private Button btn7;
        private Label label1;
        private GroupBox groupBox1;
        private Button btn1;
        private Panel panel1;
        private Button btn11;
        private Button exit;
        private Button reset;
        private Label label3;
        private Button btn12;
        private Button btn8;
        private Button btn4;
        private Button btn16;
        private Button btn15;
        private Button btn14;
        private Button btn13;
        private Label label2;
    }
}
