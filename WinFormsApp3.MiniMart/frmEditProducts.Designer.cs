namespace WinFormsApp3.MiniMart
{
    partial class frmEditProducts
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
            groupBox1 = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            cboCategory = new ComboBox();
            txtUnitsinStock = new TextBox();
            txtUnitPrice = new TextBox();
            txtProductName = new TextBox();
            txtProductID = new TextBox();
            groupBox2 = new GroupBox();
            radDiscontinued = new RadioButton();
            radContinued1 = new RadioButton();
            btnSave = new Button();
            btnClear = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cboCategory);
            groupBox1.Controls.Add(txtUnitsinStock);
            groupBox1.Controls.Add(txtUnitPrice);
            groupBox1.Controls.Add(txtProductName);
            groupBox1.Controls.Add(txtProductID);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(564, 312);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "จัดการข้อมูลสินค้า";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(53, 246);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 9;
            label5.Text = "ประเภทสินค้า";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(53, 194);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 8;
            label4.Text = "จำนวน";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(53, 147);
            label3.Name = "label3";
            label3.Size = new Size(38, 20);
            label3.TabIndex = 7;
            label3.Text = "ราคา";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 99);
            label2.Name = "label2";
            label2.Size = new Size(59, 20);
            label2.TabIndex = 6;
            label2.Text = "ชื่อสินค้า";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 49);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 5;
            label1.Text = "รหัสสินค้า";
            // 
            // cboCategory
            // 
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(187, 243);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(207, 28);
            cboCategory.TabIndex = 4;
            // 
            // txtUnitsinStock
            // 
            txtUnitsinStock.Location = new Point(187, 191);
            txtUnitsinStock.Name = "txtUnitsinStock";
            txtUnitsinStock.Size = new Size(207, 27);
            txtUnitsinStock.TabIndex = 3;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(187, 144);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(207, 27);
            txtUnitPrice.TabIndex = 2;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(187, 96);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(207, 27);
            txtProductName.TabIndex = 1;
            // 
            // txtProductID
            // 
            txtProductID.Location = new Point(187, 46);
            txtProductID.Name = "txtProductID";
            txtProductID.Size = new Size(207, 27);
            txtProductID.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radDiscontinued);
            groupBox2.Controls.Add(radContinued1);
            groupBox2.Location = new Point(301, 330);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(275, 145);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "สถานะสินค้า";
            // 
            // radDiscontinued
            // 
            radDiscontinued.AutoSize = true;
            radDiscontinued.Location = new Point(6, 88);
            radDiscontinued.Name = "radDiscontinued";
            radDiscontinued.Size = new Size(99, 24);
            radDiscontinued.TabIndex = 1;
            radDiscontinued.TabStop = true;
            radDiscontinued.Text = "เลิกจำหน่าย";
            radDiscontinued.UseVisualStyleBackColor = true;
            // 
            // radContinued1
            // 
            radContinued1.AutoSize = true;
            radContinued1.Location = new Point(6, 39);
            radContinued1.Name = "radContinued1";
            radContinued1.Size = new Size(105, 24);
            radContinued1.TabIndex = 0;
            radContinued1.TabStop = true;
            radContinued1.Text = "จำหน่ายปกติ";
            radContinued1.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(65, 518);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(141, 55);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(307, 518);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(141, 55);
            btnClear.TabIndex = 3;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // frmEditProducts
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(588, 627);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmEditProducts";
            Text = "แบบฟอร์มข้อมูลสินค้า";
            Load += frmEditProducts_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtUnitsinStock;
        private TextBox txtUnitPrice;
        private TextBox txtProductName;
        private TextBox txtProductID;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox cboCategory;
        private GroupBox groupBox2;
        private RadioButton radDiscontinued;
        private RadioButton radContinued1;
        private Button btnSave;
        private Button btnClear;
    }
}