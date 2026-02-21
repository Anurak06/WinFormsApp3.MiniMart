namespace WinFormsApp3.MiniMart
{
    partial class frmMinimart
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
            menuStrip1 = new MenuStrip();
            mnuCRUD = new ToolStripMenuItem();
            mnuProduct = new ToolStripMenuItem();
            mnuEmployee = new ToolStripMenuItem();
            mnuCategory = new ToolStripMenuItem();
            mnuReport = new ToolStripMenuItem();
            mnuProduct_by_Category = new ToolStripMenuItem();
            mnuEmployee_Sales = new ToolStripMenuItem();
            mnuPOS = new ToolStripMenuItem();
            mnuLogout = new ToolStripMenuItem();
            mnuLogin = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuCRUD, mnuReport, mnuPOS, mnuLogout, mnuLogin });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(979, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuCRUD
            // 
            mnuCRUD.DropDownItems.AddRange(new ToolStripItem[] { mnuProduct, mnuEmployee, mnuCategory });
            mnuCRUD.Name = "mnuCRUD";
            mnuCRUD.Size = new Size(173, 24);
            mnuCRUD.Text = "จัดการข้อมูล(mnuCRUD)";
            // 
            // mnuProduct
            // 
            mnuProduct.Name = "mnuProduct";
            mnuProduct.Size = new Size(342, 26);
            mnuProduct.Text = "จัดการข้อมูลสินค้า (mnuProduct)";
            mnuProduct.Click += mnuProduct_Click;
            // 
            // mnuEmployee
            // 
            mnuEmployee.Name = "mnuEmployee";
            mnuEmployee.Size = new Size(342, 26);
            mnuEmployee.Text = "จัดการข้อมูลพนักงาน (mnuEmployee)";
            mnuEmployee.Click += mnuEmployee_Click;
            // 
            // mnuCategory
            // 
            mnuCategory.Name = "mnuCategory";
            mnuCategory.Size = new Size(342, 26);
            mnuCategory.Text = "จัดการข้อมูลประเภทสินค้า (mnuCategory)";
            mnuCategory.Click += mnuCategory_Click;
            // 
            // mnuReport
            // 
            mnuReport.DropDownItems.AddRange(new ToolStripItem[] { mnuProduct_by_Category, mnuEmployee_Sales });
            mnuReport.Name = "mnuReport";
            mnuReport.Size = new Size(170, 24);
            mnuReport.Text = "แสดงข้อมูล(mnuReport)";
            // 
            // mnuProduct_by_Category
            // 
            mnuProduct_by_Category.Name = "mnuProduct_by_Category";
            mnuProduct_by_Category.Size = new Size(248, 26);
            mnuProduct_by_Category.Text = "ข้อมูลสินค้าตามประเภท";
            mnuProduct_by_Category.Click += mnuProduct_by_Category_Click;
            // 
            // mnuEmployee_Sales
            // 
            mnuEmployee_Sales.Name = "mnuEmployee_Sales";
            mnuEmployee_Sales.Size = new Size(248, 26);
            mnuEmployee_Sales.Text = "ข้อมูลยอดขายตามพนักงาน";
            mnuEmployee_Sales.Click += mnuEmployee_Sales_Click;
            // 
            // mnuPOS
            // 
            mnuPOS.Name = "mnuPOS";
            mnuPOS.Size = new Size(104, 24);
            mnuPOS.Text = "จำหน่ายสินค้า";
            mnuPOS.Click += mnuPOS_Click;
            // 
            // mnuLogout
            // 
            mnuLogout.Name = "mnuLogout";
            mnuLogout.Size = new Size(101, 24);
            mnuLogout.Text = "ออกจากระบบ";
            mnuLogout.Click += mnuLogout_Click;
            // 
            // mnuLogin
            // 
            mnuLogin.Name = "mnuLogin";
            mnuLogin.Size = new Size(80, 24);
            mnuLogin.Text = "เข้าสู่ระบบ";
            mnuLogin.Click += mnuLogin_Click;
            // 
            // frmMinimart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 676);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "frmMinimart";
            Text = "ระบบงานร้านค้าขนาดเล็ก";
            Load += frmMinimart_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuCRUD;
        private ToolStripMenuItem mnuProduct;
        private ToolStripMenuItem mnuEmployee;
        private ToolStripMenuItem mnuCategory;
        private ToolStripMenuItem mnuReport;
        private ToolStripMenuItem mnuProduct_by_Category;
        private ToolStripMenuItem mnuEmployee_Sales;
        private ToolStripMenuItem mnuPOS;
        private ToolStripMenuItem mnuLogout;
        private ToolStripMenuItem mnuLogin;
    }
}