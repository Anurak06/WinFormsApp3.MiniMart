using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp3.MiniMart
{
    public partial class frmPOS : Form
    {
        public frmPOS()
        {
            InitializeComponent();
        }

        // 1. ประกาศตัวแปรเชื่อมต่อ (เหลือไว้ชุดเดียวพอครับ)
        SqlConnection conn;
        SqlTransaction tr;


        // 2. Property สำหรับรับข้อมูลพนักงาน
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int empID { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string empName { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string position { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string userName { get; set; }


        private void ListViewFormat()
        {

            //เพิ่มคอลัมน์ใน ListView
            lsvProduct.Columns.Add("รหัสสินค้า", 120, HorizontalAlignment.Left);
            lsvProduct.Columns.Add("สินค้า", 170, HorizontalAlignment.Left);
            lsvProduct.Columns.Add("ราคา", 120, HorizontalAlignment.Right);
            lsvProduct.Columns.Add("จำนวน", 75, HorizontalAlignment.Right);
            lsvProduct.Columns.Add("รวมเป็นเงิน", 100, HorizontalAlignment.Right);
            lsvProduct.View = View.Details; //แสดงผลแบบรายละเอียด
            lsvProduct.GridLines = true; //แสดงเส้นตาราง
            lsvProduct.FullRowSelect = true; //เลือกทั้งแถว

        }

        private void frmPOS_Load(object sender, EventArgs e)
        {
            conn = new connectDB().SqlStrCon();
            ListViewFormat();
            ClearProductData();
            txtEmployeeID.Text = this.empID.ToString();
            txtEmployeeName.Text = this.empName;
        }

        private void ClearProductData()
        {
            txtProductID.Text = "";
            txtProductName.Text = "";
            txtUnitPrice.Text = "0";
            txtQuantity.Text = "1";
            txtTotal.Text = "0";
        }

        private void ClearEmployeeData()
        {
            txtEmployeeID.Text = "";
            txtEmployeeName.Text = "";
        }

        private void CalculateTotal()
        {
            double total = Convert.ToDouble(txtUnitPrice.Text) * Convert.ToDouble(txtQuantity.Text);
            txtTotal.Text = total.ToString("#,##0.00");
            txtProductID.Focus();
            txtProductID.SelectAll();
        }

        private void CalculatNetPrice()
        {
            double tmpNetPeice = 0.0;
            for (int i = 0; i <= lsvProduct.Items.Count - 1; i++)
            {
                tmpNetPeice += Convert.ToDouble(lsvProduct.Items[i].SubItems[4].Text);
            }
            lblNetPrice.Text = tmpNetPeice.ToString("#,##0.00");
        }
        private void txtEmployeeID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)

            {
                string sql = "Select EmployeeID, Title+FirstName+space(2)+LastName EmpName, Position"
                + " from Employees"
                + " Where EmployeeID = @EmployeeID";
                SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text);
                conn.Open();
                SqlDataReader dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    txtEmployeeID.Text = dt.Rows[0][0].ToString();
                    txtEmployeeName.Text = dt.Rows[0][1].ToString();
                    txtProductID.Focus();
                }
                else
                {
                    ClearEmployeeData();
                    txtEmployeeID.Focus();
                }
                dr.Close();
                conn.Close();
            }
        }

        private void txtProductID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string sql = "Select ProductID, ProductName,UnitPrice,UnitsInStock"
                + " from Products where productID = @ProductID";
                SqlCommand comm = new SqlCommand(sql, conn);
                comm.Parameters.AddWithValue("@ProductID", txtProductID.Text);
                conn.Open();
                SqlDataReader dr = comm.ExecuteReader();
                if (dr.HasRows)
                {
                    DataTable dt = new DataTable();
                    dt.Load(dr);
                    txtProductID.Text = dt.Rows[0][0].ToString();
                    txtProductName.Text = dt.Rows[0][1].ToString();
                    txtUnitPrice.Text = dt.Rows[0][2].ToString();
                    CalculateTotal();
                    txtQuantity.Focus();
                    txtQuantity.SelectAll();
                }
                else
                {
                    MessageBox.Show("ไม่พบสินค้ารหัสนี้", "ผิดพลาด");
                    ClearProductData();
                    txtProductID.Focus();

                    txtProductID.SelectAll();
                }
                dr.Close();
                conn.Close();
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (txtQuantity.Text.Trim() == "") txtQuantity.Text = "1";
            if (Convert.ToInt16(txtQuantity.Text) == 0) txtQuantity.Text = "1";
            CalculateTotal();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("ต้องการบันทึกรายการขายสินค้า? ", "โปรดยืนยัน", MessageBoxButtons.YesNo) == DialogResult.No)
            {
                return;
            }
            int LastOrderID = 0; //เอาไว้เก็บรหัสที่เพิ่มล่าสุด
            if (lsvProduct.Items.Count > 0)
            {
                //ประกาศเริ่ม Transaction
                conn.Open();
                tr = conn.BeginTransaction();
                //เพิ่มข ้อมูล Receipt
                SqlCommand comm = new SqlCommand("InsertReceipts", conn, tr);
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("@ReceiptDate", DateTime.Now);
                comm.Parameters.AddWithValue("@EmployeeID", txtEmployeeID.Text);
                comm.Parameters.AddWithValue("@TotalCash", lblNetPrice.Text);
                comm.ExecuteNonQuery();
                //อ่านข ้อมูล รหัสของ Receipt รายการล่าสุดไว้ในตัวแปร LastOrderID
                string sql = "Select top 1 ReceiptID from Receipts Order by ReceiptID desc";
                SqlCommand comm1 = new SqlCommand(sql, conn, tr);
                SqlDataReader dr = comm1.ExecuteReader();
                if (dr.HasRows)

                {
                    dr.Read();
                    LastOrderID = dr.GetInt32(dr.GetOrdinal("ReceiptID"));
                }
                dr.Close();
                //เพมิ่ รายการสนิ คา้ใน Details โดยใชร้หัส LastOrderID
                string ls = "";
                for (int i = 0; i <= lsvProduct.Items.Count - 1; i++)
                {
                    SqlCommand comm3 = new SqlCommand("InsertDetails", conn, tr);
                    comm3.CommandType = CommandType.StoredProcedure;
                    comm3.Parameters.AddWithValue("@ReceiptID", LastOrderID);
                    comm3.Parameters.AddWithValue("@productID", lsvProduct.Items[i].SubItems[0].Text);
                    comm3.Parameters.AddWithValue("@UnitPrice", lsvProduct.Items[i].SubItems[2].Text);
                    comm3.Parameters.AddWithValue("@Quantity", lsvProduct.Items[i].SubItems[3].Text);
                    comm3.ExecuteNonQuery();
                    ls += lsvProduct.Items[i].SubItems[0].Text + "--";
                    ls += lsvProduct.Items[i].SubItems[1].Text + "--";
                    ls += lsvProduct.Items[i].SubItems[2].Text + "--";
                    ls += lsvProduct.Items[i].SubItems[3].Text + "--";
                    ls += lsvProduct.Items[i].SubItems[4].Text + Environment.NewLine;
                }
                tr.Commit();
                conn.Close();
                // ปรับปรุงการแสดงผล Messagebox ให้ดูเป็นระเบียบขึ้น
                string msg = "รหัสการขาย: " + LastOrderID.ToString() + Environment.NewLine
                           + "วันที่บันทึก: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + Environment.NewLine // แสดงเวลา Real-time
                           + "----------------------------" + Environment.NewLine
                           + ls
                           + "----------------------------" + Environment.NewLine
                           + "ยอดรวมสุทธิ: " + lblNetPrice.Text + " บาท";

                MessageBox.Show("บันทึกรายการขายสินค้าเรียบร้อยแล้ว" + Environment.NewLine + msg, "ผลการทำงาน");
            }
            btnCancel.PerformClick(); //ค าสงั่ นี้สงั่ ใหร้ะบบคลกิป่มุ btnCancel เพื่อเริ่มรายการใหม่
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearProductData();
        }

        private void lsvProduct_DoubleClick(object sender, EventArgs e)
        {
            for (int i = 0; i <= lsvProduct.SelectedItems.Count - 1; i++)
            {
                ListViewItem lvi = lsvProduct.SelectedItems[i];
                lsvProduct.Items.Remove(lvi);
            }

            CalculatNetPrice();
            txtProductID.Focus();
            txtProductID.SelectAll();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            lsvProduct.Clear();
            ClearProductData();
            ListViewFormat();
            lblNetPrice.Text = "0.00";
            txtProductID.Focus();
            txtProductID.SelectAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtProductID.Text.Trim() == "" || txtProductName.Text.Trim() == "")
            {
                txtProductID.Focus();
                txtProductID.SelectAll();
                return;
            }
            if (Convert.ToInt16(txtQuantity.Text) == 0)
            {
                txtProductID.Focus();
                txtProductID.SelectAll();
                return;
            }
            ListViewItem lvi;
            string tmpProductID = "";
            for (int i = 0; i <= lsvProduct.Items.Count - 1; i++)
            {
                tmpProductID = lsvProduct.Items[i].SubItems[0].Text;
                if (txtProductID.Text == tmpProductID)
                {
                    int qty = Convert.ToInt16(lsvProduct.Items[i].SubItems[3].Text)
                    + Convert.ToInt16(txtQuantity.Text);
                    double newTotal = Convert.ToDouble(lsvProduct.Items[i].SubItems[4].Text)
                    + Convert.ToDouble(txtTotal.Text);
                    lsvProduct.Items[i].SubItems[3].Text = qty.ToString();
                    lsvProduct.Items[i].SubItems[4].Text = newTotal.ToString("#,##0.00");
                    ClearProductData();
                    CalculateTotal();
                    CalculatNetPrice();
                    return;
                }
            }
            string[] anyData;
            anyData = new string[] { txtProductID.Text, txtProductName.Text, txtUnitPrice.Text, txtQuantity.Text, txtTotal.Text };
            lvi = new ListViewItem(anyData);
            lsvProduct.Items.Add(lvi);
            CalculatNetPrice(); ClearProductData(); btnSave.Enabled = true;
            txtProductID.Focus(); txtProductID.SelectAll();
        }

        private void txtEmployeeID_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmployeeID_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) // เมื่อกดปุ่ม Enter
            {
                if (string.IsNullOrEmpty(txtEmployeeID.Text)) return;

                // เปิดการเชื่อมต่อฐานข้อมูล
                if (conn.State == ConnectionState.Closed) conn.Open();

                // SQL ค้นหาชื่อ-นามสกุลพนักงาน
                string sql = "SELECT FirstName + ' ' + LastName AS EmpName FROM Employees WHERE EmployeeID = @eid";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@eid", txtEmployeeID.Text);

                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    // ถ้าพบข้อมูล ให้แสดงชื่อใน txtEmployeeName
                    txtEmployeeName.Text = dr["EmpName"].ToString();
                    // ย้าย Focus ไปที่ช่องรหัสสินค้า เพื่อเตรียมขายของต่อ
                    txtProductID.Focus();
                }
                else
                {
                    // ถ้าไม่พบข้อมูล
                    MessageBox.Show("ไม่พบรหัสพนักงานนี้", "ผิดพลาด");
                    txtEmployeeID.Clear();
                    txtEmployeeName.Clear();
                    txtEmployeeID.Focus();
                }
                dr.Close();
                conn.Close();
            }
        }
    }
}
