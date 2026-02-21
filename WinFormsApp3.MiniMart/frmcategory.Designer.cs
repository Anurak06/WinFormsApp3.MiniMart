namespace WinFormsApp3.MiniMart
{
    partial class frmcategory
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
            dgvProducts.Location = new Point(12, 128);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.Size = new Size(926, 425);
            dgvProducts.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(208, 93);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 8;
            label1.Text = "ค้นหาสินค้า";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(299, 90);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(336, 27);
            txtSearch.TabIndex = 7;
            // 
            // btnDel
            // 
            btnDel.Location = new Point(733, 84);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(71, 38);
            btnDel.TabIndex = 6;
            btnDel.Text = "ลบ";
            btnDel.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(641, 84);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(71, 38);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "เพิ่ม";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // frmcategory
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(950, 565);
            Controls.Add(dgvProducts);
            Controls.Add(label1);
            Controls.Add(txtSearch);
            Controls.Add(btnDel);
            Controls.Add(btnAdd);
            Name = "frmcategory";
            Text = "frmcategory";
            Load += frmcategory_Load;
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