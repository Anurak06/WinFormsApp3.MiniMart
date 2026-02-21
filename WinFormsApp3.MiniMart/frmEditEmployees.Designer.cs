namespace WinFormsApp3.MiniMart
{
    partial class frmEditEmployees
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            textBox6 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnSave = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(214, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(337, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(214, 167);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(337, 27);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(214, 222);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(337, 27);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(214, 319);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(337, 27);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(214, 374);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(337, 27);
            textBox5.TabIndex = 4;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(214, 120);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(337, 28);
            comboBox1.TabIndex = 5;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Location = new Point(214, 271);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(337, 28);
            comboBox2.TabIndex = 6;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(214, 426);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(337, 27);
            textBox6.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(123, 71);
            label1.Name = "label1";
            label1.Size = new Size(82, 20);
            label1.TabIndex = 8;
            label1.Text = "รหัสพนักงาน";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(123, 123);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 9;
            label2.Text = "คำนำหน้า";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(123, 170);
            label3.Name = "label3";
            label3.Size = new Size(26, 20);
            label3.TabIndex = 10;
            label3.Text = "ชื่อ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(123, 225);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 11;
            label4.Text = "นาสกุล";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(123, 274);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 12;
            label5.Text = "ตำแหน่ง";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(123, 322);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 13;
            label6.Text = "ชื่อผู้ใช้";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(123, 377);
            label7.Name = "label7";
            label7.Size = new Size(57, 20);
            label7.TabIndex = 14;
            label7.Text = "รหัสผ่าน";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(123, 429);
            label8.Name = "label8";
            label8.Size = new Size(91, 20);
            label8.TabIndex = 15;
            label8.Text = "ยืนยันรหัสผ่าน";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(214, 500);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(123, 53);
            btnSave.TabIndex = 16;
            btnSave.Text = "บันทึก";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(428, 500);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(123, 53);
            btnClear.TabIndex = 17;
            btnClear.Text = "ล้างฟอร์ม";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // frmEditEmployees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(745, 607);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox6);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "frmEditEmployees";
            Text = "frmEditEmployees";
            Load += frmEditEmployees_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private TextBox textBox6;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Button btnSave;
        private Button btnClear;
    }
}