namespace lab_9_243585
{
    partial class Update : Form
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
            textBox2 = new TextBox();
            label12 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            label1 = new Label();
            textBox3 = new TextBox();
            comboBox1 = new ComboBox();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            textBox2.Location = new Point(280, 255);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(397, 37);
            textBox2.TabIndex = 56;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Gold;
            label12.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label12.Location = new Point(432, 34);
            label12.Name = "label12";
            label12.Size = new Size(145, 30);
            label12.TabIndex = 55;
            label12.Text = "Update Book";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            textBox1.Location = new Point(281, 110);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(396, 37);
            textBox1.TabIndex = 53;
            // 
            // button1
            // 
            button1.BackColor = Color.Gold;
            button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.Location = new Point(796, 186);
            button1.Name = "button1";
            button1.Size = new Size(164, 51);
            button1.TabIndex = 52;
            button1.Text = "UpdateBook";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Gold;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label8.Location = new Point(196, 332);
            label8.Name = "label8";
            label8.Size = new Size(65, 30);
            label8.TabIndex = 51;
            label8.Text = "Price";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Gold;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.Location = new Point(157, 255);
            label7.Name = "label7";
            label7.Size = new Size(104, 30);
            label7.TabIndex = 50;
            label7.Text = "Quantity";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Gold;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.Location = new Point(157, 179);
            label5.Name = "label5";
            label5.Size = new Size(109, 30);
            label5.TabIndex = 49;
            label5.Text = "Category";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Gold;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.Location = new Point(180, 110);
            label1.Name = "label1";
            label1.Size = new Size(88, 30);
            label1.TabIndex = 48;
            label1.Text = "BookID";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            textBox3.Location = new Point(280, 325);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(397, 37);
            textBox3.TabIndex = 57;
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(281, 179);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(396, 38);
            comboBox1.TabIndex = 58;
            // 
            // Update
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1094, 450);
            Controls.Add(comboBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(label12);
            Controls.Add(textBox1);
            Controls.Add(button1);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label1);
            Name = "Update";
            Text = "Update";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox2;
        private Label label12;
        private TextBox textBox1;
        private Button button1;
        private Label label8;
        private Label label7;
        private Label label5;
        private Label label1;
        private TextBox textBox3;
        private ComboBox comboBox1;
    }
}