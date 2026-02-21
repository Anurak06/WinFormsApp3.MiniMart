namespace WinFormsApp3.MiniMart
{
    partial class frmPOS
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
            lsvProduct = new ListView();
            label5 = new Label();
            txtTotal = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtQuantity = new TextBox();
            txtUnitPrice = new TextBox();
            txtProductName = new TextBox();
            label1 = new Label();
            txtProductID = new TextBox();
            txtEmployeeID = new TextBox();
            txtEmployeeName = new TextBox();
            label6 = new Label();
            label7 = new Label();
            btnAdd = new Button();
            btnClear = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            lblNetPrice = new Label();
            label8 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 192);
            groupBox1.Controls.Add(lsvProduct);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTotal);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtQuantity);
            groupBox1.Controls.Add(txtUnitPrice);
            groupBox1.Controls.Add(txtProductName);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtProductID);
            groupBox1.Location = new Point(12, 190);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(853, 401);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "รายการสั่งซื้อ";
            // 
            // lsvProduct
            // 
            lsvProduct.Location = new Point(6, 107);
            lsvProduct.Name = "lsvProduct";
            lsvProduct.Size = new Size(841, 288);
            lsvProduct.TabIndex = 17;
            lsvProduct.UseCompatibleStateImageBehavior = false;
            lsvProduct.DoubleClick += lsvProduct_DoubleClick;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(584, 51);
            label5.Name = "label5";
            label5.Size = new Size(71, 20);
            label5.TabIndex = 16;
            label5.Text = "รวมเป็นเงิน";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(584, 74);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(101, 27);
            txtTotal.TabIndex = 15;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(477, 51);
            label4.Name = "label4";
            label4.Size = new Size(49, 20);
            label4.TabIndex = 14;
            label4.Text = "จำนวน";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(375, 51);
            label3.Name = "label3";
            label3.Size = new Size(38, 20);
            label3.TabIndex = 13;
            label3.Text = "ราคา";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(162, 51);
            label2.Name = "label2";
            label2.Size = new Size(59, 20);
            label2.TabIndex = 12;
            label2.Text = "ชื่อสินค้า";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(477, 74);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(101, 27);
            txtQuantity.TabIndex = 11;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(375, 74);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.ReadOnly = true;
            txtUnitPrice.Size = new Size(96, 27);
            txtUnitPrice.TabIndex = 10;
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(162, 74);
            txtProductName.Name = "txtProductName";
            txtProductName.ReadOnly = true;
            txtProductName.Size = new Size(207, 27);
            txtProductName.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 51);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 7;
            label1.Text = "รหัสสินค้า";
            // 
            // txtProductID
            // 
            txtProductID.Location = new Point(22, 74);
            txtProductID.Name = "txtProductID";
            txtProductID.Size = new Size(134, 27);
            txtProductID.TabIndex = 6;
            txtProductID.KeyDown += txtProductID_KeyDown;
            // 
            // txtEmployeeID
            // 
            txtEmployeeID.Location = new Point(174, 49);
            txtEmployeeID.Name = "txtEmployeeID";
            txtEmployeeID.Size = new Size(207, 27);
            txtEmployeeID.TabIndex = 1;
            txtEmployeeID.TextChanged += txtEmployeeID_TextChanged;
            txtEmployeeID.KeyDown += txtEmployeeID_KeyDown_1;
            // 
            // txtEmployeeName
            // 
            txtEmployeeName.Location = new Point(489, 49);
            txtEmployeeName.Name = "txtEmployeeName";
            txtEmployeeName.ReadOnly = true;
            txtEmployeeName.Size = new Size(281, 27);
            txtEmployeeName.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(86, 52);
            label6.Name = "label6";
            label6.Size = new Size(82, 20);
            label6.TabIndex = 3;
            label6.Text = "รหัสพนักงาน";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(426, 52);
            label7.Name = "label7";
            label7.Size = new Size(57, 20);
            label7.TabIndex = 4;
            label7.Text = "ชื่อ-สกุล";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(902, 296);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(124, 58);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "เพิ่มรายการ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(902, 360);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(124, 58);
            btnClear.TabIndex = 6;
            btnClear.Text = "clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.Enabled = false;
            btnSave.Location = new Point(902, 424);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(124, 58);
            btnSave.TabIndex = 7;
            btnSave.Text = "บันทึก";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(902, 488);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(159, 58);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "ยกเลิกรายการสั่งซื้อ";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblNetPrice
            // 
            lblNetPrice.BackColor = Color.FromArgb(192, 255, 255);
            lblNetPrice.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNetPrice.Location = new Point(872, 9);
            lblNetPrice.Name = "lblNetPrice";
            lblNetPrice.Size = new Size(234, 166);
            lblNetPrice.TabIndex = 9;
            lblNetPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(807, 52);
            label8.Name = "label8";
            label8.Size = new Size(52, 20);
            label8.TabIndex = 10;
            label8.Text = "รวมเป็น";
            // 
            // frmPOS
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(1118, 603);
            Controls.Add(label8);
            Controls.Add(lblNetPrice);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtEmployeeName);
            Controls.Add(txtEmployeeID);
            Controls.Add(groupBox1);
            Name = "frmPOS";
            Text = "จัดการการจำหน่ายสินค้า";
            Load += frmPOS_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtProductID;
        private ListView lsvProduct;
        private Label label5;
        private TextBox txtTotal;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtQuantity;
        private TextBox txtUnitPrice;
        private TextBox txtProductName;
        private TextBox txtEmployeeID;
        private TextBox txtEmployeeName;
        private Label label6;
        private Label label7;
        private Button btnAdd;
        private Button btnClear;
        private Button btnSave;
        private Button btnCancel;
        private Label lblNetPrice;
        private Label label8;
    }
}