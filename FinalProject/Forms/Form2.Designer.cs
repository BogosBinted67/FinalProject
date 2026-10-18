namespace FinalProject.Forms
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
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
            file1LBL = new Label();
            file2LBL = new Label();
            file3LBL = new Label();
            file1TXTBX = new TextBox();
            errorLBL = new Label();
            file2TXTBX = new TextBox();
            file3TXTBX = new TextBox();
            file1BUT = new Button();
            file2BUT = new Button();
            file3BUT = new Button();
            SuspendLayout();
            // 
            // file1LBL
            // 
            file1LBL.AutoSize = true;
            file1LBL.Font = new Font("Segoe UI", 30F);
            file1LBL.Location = new Point(161, 89);
            file1LBL.Name = "file1LBL";
            file1LBL.Size = new Size(169, 54);
            file1LBL.TabIndex = 0;
            file1LBL.Text = "No Data";
            file1LBL.TextAlign = ContentAlignment.MiddleCenter;
            file1LBL.Click += label1_Click;
            // 
            // file2LBL
            // 
            file2LBL.AutoSize = true;
            file2LBL.Font = new Font("Segoe UI", 30F, FontStyle.Regular, GraphicsUnit.Point, 0);
            file2LBL.Location = new Point(161, 172);
            file2LBL.Name = "file2LBL";
            file2LBL.Size = new Size(169, 54);
            file2LBL.TabIndex = 1;
            file2LBL.Text = "No Data";
            file2LBL.Click += label2_Click;
            // 
            // file3LBL
            // 
            file3LBL.AutoSize = true;
            file3LBL.Font = new Font("Segoe UI", 30F);
            file3LBL.Location = new Point(161, 260);
            file3LBL.Name = "file3LBL";
            file3LBL.Size = new Size(169, 54);
            file3LBL.TabIndex = 2;
            file3LBL.Text = "No Data";
            file3LBL.Click += label3_Click;
            // 
            // file1TXTBX
            // 
            file1TXTBX.Location = new Point(326, 108);
            file1TXTBX.Name = "file1TXTBX";
            file1TXTBX.Size = new Size(224, 23);
            file1TXTBX.TabIndex = 3;
            file1TXTBX.TextChanged += textBox1_TextChanged;
            file1TXTBX.KeyDown += textBox1_KeyDown;
            // 
            // errorLBL
            // 
            errorLBL.AutoSize = true;
            errorLBL.Location = new Point(368, 49);
            errorLBL.Name = "errorLBL";
            errorLBL.Size = new Size(0, 15);
            errorLBL.TabIndex = 4;
            // 
            // file2TXTBX
            // 
            file2TXTBX.Location = new Point(326, 191);
            file2TXTBX.Name = "file2TXTBX";
            file2TXTBX.Size = new Size(224, 23);
            file2TXTBX.TabIndex = 5;
            file2TXTBX.TextChanged += textBox2_TextChanged;
            file2TXTBX.KeyDown += textBox2_KeyDown;
            // 
            // file3TXTBX
            // 
            file3TXTBX.Location = new Point(326, 278);
            file3TXTBX.Name = "file3TXTBX";
            file3TXTBX.Size = new Size(224, 23);
            file3TXTBX.TabIndex = 6;
            file3TXTBX.TextChanged += textBox3_TextChanged;
            file3TXTBX.KeyDown += textBox3_KeyDown;
            // 
            // file1BUT
            // 
            file1BUT.Location = new Point(556, 108);
            file1BUT.Name = "file1BUT";
            file1BUT.Size = new Size(75, 23);
            file1BUT.TabIndex = 7;
            file1BUT.Text = "Submit";
            file1BUT.UseVisualStyleBackColor = true;
            file1BUT.Click += button1_Click;
            // 
            // file2BUT
            // 
            file2BUT.Location = new Point(556, 191);
            file2BUT.Name = "file2BUT";
            file2BUT.Size = new Size(75, 23);
            file2BUT.TabIndex = 8;
            file2BUT.Text = "Submit";
            file2BUT.UseVisualStyleBackColor = true;
            file2BUT.Click += button2_Click;
            // 
            // file3BUT
            // 
            file3BUT.Location = new Point(556, 278);
            file3BUT.Name = "file3BUT";
            file3BUT.Size = new Size(75, 23);
            file3BUT.TabIndex = 9;
            file3BUT.Text = "Submit";
            file3BUT.UseVisualStyleBackColor = true;
            file3BUT.Click += button3_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.BG;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(file3BUT);
            Controls.Add(file2BUT);
            Controls.Add(file1BUT);
            Controls.Add(file3TXTBX);
            Controls.Add(file2TXTBX);
            Controls.Add(errorLBL);
            Controls.Add(file1TXTBX);
            Controls.Add(file3LBL);
            Controls.Add(file2LBL);
            Controls.Add(file1LBL);
            DoubleBuffered = true;
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            KeyDown += textBox1_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label file1LBL;
        private Label file2LBL;
        private Label file3LBL;
        private TextBox file1TXTBX;
        private Label errorLBL;
        private TextBox file2TXTBX;
        private TextBox file3TXTBX;
        private Button file1BUT;
        private Button file2BUT;
        private Button file3BUT;
    }
}