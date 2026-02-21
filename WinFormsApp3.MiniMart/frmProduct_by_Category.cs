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
    public partial class frmProduct_by_Category : Form
    {
        private DataSet ds;
        private SqlConnection conn;
        private object cateID;
        private SqlCommand cmd;
        private int categoryID;

        public frmProduct_by_Category()
        {
            InitializeComponent();
        }

        private void frmProduct_by_Category_Load(object sender, EventArgs e)
        {
            conn = connectDB.ConnectMinimart();
            showCategory();
            showProducts(0);

        }

        private void showProducts(int cateID)
        {
            // แก้ไขชื่อคอลัมน์ให้ตรงกับ Table Products ในฐานข้อมูลของคุณ
            string sql = "";
            if (cateID == 0) // ใช้ตัวแปรพารามิเตอร์ที่รับมา
            {
                sql = "Select ProductID, ProductName, UnitPrice, UnitsInStock from Products";
                cmd = new SqlCommand(sql, conn);
            }
            else
            {
                sql = "Select ProductID, ProductName, UnitPrice, UnitsInStock from Products where CategoryID = @categoryID";
                cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@categoryID", cateID);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds); // บรรทัดนี้จะไม่ Error แล้วถ้าชื่อคอลัมน์ใน sql ถูกต้อง
            dgvProducts.DataSource = ds.Tables[0];
        }
        

        private void showCategory()
        {
            string sql = "Select categoryID,CategoryName from Categories";
            SqlCommand cmd = new SqlCommand(sql, conn);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            // จากเดิม DataSet dt = new DataSet(); ให้แก้เป็น:
            DataSet ds = new DataSet();
            da.Fill(ds);
            dgvCategory.DataSource = ds.Tables[0];

        }

        private void dgvCategory_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            
            if (e.RowIndex >= 0)
            {
                // ดึงค่า categoryID จากแถวที่ถูกคลิก 
                categoryID = Convert.ToInt32(dgvCategory.Rows[e.RowIndex].Cells["categoryID"].Value);
                showProducts(categoryID);
            }
        }

      
    }
}
