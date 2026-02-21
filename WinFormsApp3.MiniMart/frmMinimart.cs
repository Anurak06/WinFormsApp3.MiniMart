using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3.MiniMart
{
    public partial class frmMinimart : Form
    {
        public frmMinimart()
        {
            InitializeComponent();
        }

        int employeeID = 0; // เพิ่มตัวแปรนี้เพื่อเก็บ EmployeeID ที่เลือก
        string employeeName = string.Empty;
        string Position = string.Empty;
        private object menuStripl;

        private void mnuProduct_Click(object sender, EventArgs e)
        {
            frmProducts frmProducts = new frmProducts();
            frmProducts.MdiParent = this;
            frmProducts.Show();
        }

        private void mnuEmployee_Click(object sender, EventArgs e)
        {
            frmEmployees frmEmployees = new frmEmployees();
            frmEmployees.MdiParent = this;
            frmEmployees.Show();
        }

        private void mnuCategory_Click(object sender, EventArgs e)
        {
            frmcategory frmCategory = new frmcategory();
            frmCategory.MdiParent = this;
            frmCategory.Show();
        }

        private void mnuProduct_by_Category_Click(object sender, EventArgs e)
        {
            frmProducts frmProducts = new frmProducts();
            frmProducts.MdiParent = this;
            frmProducts.Show();
        }

        private void mnuEmployee_Sales_Click(object sender, EventArgs e)
        {
            frmEmployees_Sales frmEmployees_Sales = new frmEmployees_Sales();
            frmEmployees_Sales.MdiParent = this;
            frmEmployees_Sales.Show();
        }

        private void mnuPOS_Click(object sender, EventArgs e)
        {
            frmPOS frmPOS = new frmPOS();
            frmPOS.MdiParent = this;
            frmPOS.Show();
        }

        private void frmMinimart_Load(object sender, EventArgs e)
        {
            //showMenuManager(false);
            //showMenuSalale(false);
            showMenuStart(true);
        }

        private void showMenuStart(bool v)
        {
            //SetMenuVisible(MenuLogin);
            mnuCRUD.Visible = false;
            mnuReport.Visible = false;
            mnuPOS.Visible = false;
            mnuLogin.Visible = true;
            mnuLogout.Visible = false;
        }



        //private void SetMenuVisible(params ToolStripMenuItem[] menus)
        //{
        //    foreach (ToolStripMenuItem m in menuStripl.Items)
        //        m.Visible = menus.Contains(m);

        //    foreach (var m in menus)
        //        m.Visible = true;
        //}

        private void showMenuSalale()// พนักงานขายจะเห็นเมนู POS และรายงานพนักงานขาย
        {

            mnuCRUD.Visible = false;
            mnuReport.Visible = false;
            mnuProduct_by_Category.Visible = false;
            mnuEmployee_Sales.Visible = false;
            mnuPOS.Visible = false;
            mnuLogin.Visible = true;
            mnuLogout.Visible = false;
        }

        private void showMenuManager()// ผู้จัดการจะเห็นเมนูทั้งหมด
        {
            mnuCRUD.Visible = true;
            mnuReport.Visible = true;
            mnuProduct_by_Category.Visible = true;
            mnuEmployee_Sales.Visible = true;
            mnuPOS.Visible = true;
            mnuLogin.Visible = false;
            mnuLogout.Visible = true;
        }

        private void mnuLogin_Click(object sender, EventArgs e)
        {
            //employeeID = 0; // รีเซ็ต EmployeeID เมื่อคลิก Login
            //employeeName = "A"; // ตัวอย่างชื่อพนักงาน
            //Position = "Sale Manager"; // ตัวอย่างตำแหน่งพนักงาน

            frmLogin frmLogin = new frmLogin();
            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                employeeID = frmLogin.EmployeeID; // รับค่า EmployeeID จาก frmLogin
                employeeName = frmLogin.EmployeeName; // รับค่าชื่อพนักงานจาก frmLogin
                Position = frmLogin.position; // รับค่าตำแหน่งพนักงานจาก frmLogin
            }

            if (Position == "Sale Repersentative")
            {
                showMenuSalale();
                this.Text += $" - ผู้ปฏิบัติงาน: {employeeName} (ตำแหน่ง : {Position})";
            }
            else if (Position == "Sale Repersentative")
            {
                showMenuManager();
                this.Text += $" - ผู้ปฏิบัติงาน: {employeeName} (ตำแหน่ง : {Position})";
            }
            else
            {
                MessageBox.Show("ตำแหน่งไม่ถูกต้อง");
            }
        }

        private void mnuLogout_Click(object sender, EventArgs e)
        {
            employeeID = 0; // รีเซ็ต EmployeeID เมื่อคลิก Logout
            employeeName = string.Empty; // รีเซ็ตชื่อพนักงาน
            Position = string.Empty; // รีเซ็ตตำแหน่งพนักงาน
            ShowMenuStart(true);
        }

        private void ShowMenuStart(bool v)
        {
            throw new NotImplementedException();
        }

    }
}
