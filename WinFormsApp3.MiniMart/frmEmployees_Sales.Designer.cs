namespace WinFormsApp3.MiniMart
{
    partial class frmEmployees_Sales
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
            dgvCategory = new DataGridView();
            dgvReceipt = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvCategory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceipt).BeginInit();
            SuspendLayout();
            // 
            // dgvCategory
            // 
            dgvCategory.AllowUserToAddRows = false;
            dgvCategory.AllowUserToDeleteRows = false;
            dgvCategory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvCategory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategory.Location = new Point(636, 12);
            dgvCategory.Name = "dgvCategory";
            dgvCategory.ReadOnly = true;
            dgvCategory.RowHeadersWidth = 51;
            dgvCategory.Size = new Size(541, 688);
            dgvCategory.TabIndex = 0;
            dgvCategory.CellMouseUp += dgvCategory_CellMouseUp;
            // 
            // dgvReceipt
            // 
            dgvReceipt.AllowUserToAddRows = false;
            dgvReceipt.AllowUserToDeleteRows = false;
            dgvReceipt.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvReceipt.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReceipt.Location = new Point(12, 12);
            dgvReceipt.Name = "dgvReceipt";
            dgvReceipt.ReadOnly = true;
            dgvReceipt.RowHeadersWidth = 51;
            dgvReceipt.Size = new Size(618, 688);
            dgvReceipt.TabIndex = 1;
            // 
            // frmEmployees_Sales
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1189, 712);
            Controls.Add(dgvReceipt);
            Controls.Add(dgvCategory);
            Name = "frmEmployees_Sales";
            Text = "frmEmployees_Sales";
            Load += frmEmployees_Sales_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCategory).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvReceipt).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvCategory;
        private DataGridView dgvReceipt;
    }
}