using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace WinFormsApp3.MiniMart
{
    public partial class frmEmployees_Sales : Form
    {
        SqlConnection conn;

        public frmEmployees_Sales()
        {
            InitializeComponent();
        }

        private void frmEmployees_Sales_Load(object sender, EventArgs e)
        {
            conn = connectDB.ConnectMinimart(); //
            showEmployees(); // แสดงรายชื่อพนักงานที่ฝั่งซ้าย
            showReceipt(0);  // โหลดรายการทั้งหมดขึ้นมาโชว์ก่อนในครั้งแรก
        }

        // แก้ไข: รวม showReceipt ให้เหลือเพียงอันเดียวเพื่อแก้ Error CS0111
        private void showReceipt(int empID)
        {
            if (conn.State == ConnectionState.Open) conn.Close(); //
            conn.Open();

            string sql = "";
            SqlCommand cmd;

            if (empID == 0) // กรณีดูพนักงานทุกคน
            {
                sql = "SELECT ReceiptID, "
                    + "FORMAT(ReceiptDate, 'dd/MM/yyyy HH:mm:ss') AS ReceiptDate, " // แสดงเวลาละเอียดระดับวินาที
                    + "FORMAT(TotalCash, 'N2') AS TotalCash, "
                    + "FirstName + ' ' + LastName AS EmployeeName "
                    + "FROM Receipts r JOIN Employees e ON r.EmployeeID = e.EmployeeID "
                    + "ORDER BY ReceiptID DESC"; // รายการล่าสุดอยู่บนสุด
                cmd = new SqlCommand(sql, conn);
            }
            else // กรณีดูเจาะจงรายบุคคล
            {
                sql = "SELECT ReceiptID, "
                    + "FORMAT(ReceiptDate, 'dd/MM/yyyy HH:mm:ss') AS ReceiptDate, "
                    + "FORMAT(TotalCash, 'N2') AS TotalCash "
                    + "FROM Receipts WHERE EmployeeID = @empID "
                    + "ORDER BY ReceiptID DESC";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@empID", empID);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvReceipt.DataSource = ds.Tables[0]; //

            conn.Close();
        }

        private void dgvCategory_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // ดึง EmployeeID จากแถวที่เลือกมาแสดงผลฝั่งขวา
                int empID = Convert.ToInt32(dgvCategory.Rows[e.RowIndex].Cells[0].Value);
                showReceipt(empID);
            }
        }

        private void showEmployees()
        {
            // ดึงรายชื่อพนักงานที่มีประวัติการขาย ไม่ให้ชื่อซ้ำกัน (DISTINCT)
            string sql = "SELECT DISTINCT e.EmployeeID, e.FirstName + ' ' + e.LastName AS EmployeeName " +
                         "FROM Employees e JOIN Receipts r ON e.EmployeeID = r.EmployeeID";

            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvCategory.DataSource = ds.Tables[0];
        }
    }
}