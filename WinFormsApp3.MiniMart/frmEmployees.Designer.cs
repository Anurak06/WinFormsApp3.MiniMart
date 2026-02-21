namespace WinFormsApp3.MiniMart
{
    partial class frmEmployees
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
            dgvProducts = new DataGridView();
            label1 = new Label();
            txtSearch = new TextBox();
            btnDel = new Button();
            btnAdd = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(12, 137);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.Size = new Size(926, 425);
            dgvProducts.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(208, 102);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 13;
            label1.Text = "ค้นหาสินค้า";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(299, 99);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(336, 27);
            txtSearch.TabIndex = 12;
            // 
            // btnDel
            // 
            btnDel.Location = new Point(733, 93);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(71, 38);
            btnDel.TabIndex = 11;
            btnDel.Text = "ลบ";
            btnDel.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(641, 93);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(71, 38);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "เพิ่ม";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // frmEmployees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 224, 192);
            ClientSize = new Size(949, 576);
            Controls.Add(dgvProducts);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Controls.Add(btnDel);
            Controls.Add(btnAdd);
            Name = "frmEmployees";
            Text = "frmEmployees";
            Load += frmEmployees_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProducts;
        private Label label1;
        private TextBox txtSearch;
        private Button btnDel;
        private Button btnAdd;
    }
}