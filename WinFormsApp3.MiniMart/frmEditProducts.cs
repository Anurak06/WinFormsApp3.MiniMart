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
    public partial class frmEditProducts : Form
    {
        public frmEditProducts()
        {
            InitializeComponent();
        }

        public string productID { get; set; }
        public string productName { get; set; }
        public double unitPrice { get; set; }
        public int unitsInStock { get; set; }
        public int categoryID { get; set; }
        public string categoryName { get; set; }
        public int discontinued { get; set; }
        public string status { get; set; } // insert, update
        SqlConnection conn; //ประกาศตัวแปรเชอื่ มตอ่
        private object txtUnitsInStock;
        private object radContinued;

        private void frmEditProducts_Load(object sender, EventArgs e)
        {
            //conn = new connectDB().SqlStrConn(); //เชอื่ มต่อฐานขอ้ มลู
            conn = connectDB.ConnectMinimart();
            setCbo();
            //น าขอ้มูลทถี่ ูกสง่ มาไปแสดงผลในฟอรม์
            txtProductID.Text = productID;
            txtProductName.Text = productName;
            txtUnitPrice.Text = unitPrice.ToString();
            txtUnitsinStock.Text = unitsInStock.ToString();
            cboCategory.SelectedValue = categoryID; //ก าหนดให ้ ComboBox แสดงผล
            if (discontinued == 1)
            {
                radContinued1.Checked = true;
            }
            else
            {
                radContinued1.Checked = true;
            }
        }

        private void setCbo()
        {
            string sql = "Select CategoryID, CategoryName from Categories";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataSet ds = new DataSet();
            da.Fill(ds);
            cboCategory.DataSource = ds.Tables[0];
            cboCategory.DisplayMember = "CategoryName"; //แสดงชื่อประเภทสินค้า
            cboCategory.ValueMember = "CategoryID"; //เก็บค่า ID ของประเภทสินค้า
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //ปุ่ม Save
            if (status == "insert")
            {
                insertData();
            }
            else if (status == "update")
            {
                updateData();
            }
            this.Close(); //เมื่อเพิ่มหรือแก ้ไขแล้วควรปิดหน้าต่างฟอร์มออกไป
        }

        private void updateData()
        {
            //เขียนตรวจสอบข ้อมูล
            if (!checkInputData())
            {
                return; //หมายความว่า ถ ้า checkInputData() มีค่าเป็น False จะจบโค้ดตรงนี้
            }
            string sql = "update products set productName = @productName, UnitPrice= @unitPrice,"
            + " UnitsInStock =@UnitsInStock,CategoryID=@CategoryID,Discontinued = @Discontinued"
            + " where productID = @productID";
            SqlCommand comm = new SqlCommand(sql, conn);
            comm.Parameters.AddWithValue("@productID", txtProductID.Text.Trim());
            comm.Parameters.AddWithValue("@productName", txtProductName.Text.Trim());
            comm.Parameters.AddWithValue("@unitPrice", txtUnitPrice.Text);
            comm.Parameters.AddWithValue("@UnitsInStock", txtUnitsinStock.Text);

            comm.Parameters.AddWithValue("@CategoryID", cboCategory.SelectedValue); //เอาค่ารหัสที่ได้จากการเลือกใน comboBox
            if (radContinued1.Checked)
            {
                comm.Parameters.AddWithValue("@Discontinued", 0);
            }
            else if (radContinued1.Checked)
            {
                comm.Parameters.AddWithValue("@Discontinued", 1);
            }
            conn.Open(); //เปิดการเชอื่ มต่อเพอื่ จะเพมิ่ ขอ้มูล
            try
            {
                comm.ExecuteNonQuery(); //สงั่ ใหก้ ารเพมิ่ ขอมลู ท างาน
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                MessageBox.Show(msg, "เกิดข ้อผิดพลาด");
            }
            conn.Close(); //ปิดการเชอื่ มตอ่
        }
        private void insertData()
        {
            //เขียนตรวจสอบข ้อมูล
            if (!checkInputData())
            {
                return; //หมายความว่า ถ ้า checkInputData() มีค่าเป็น False จะจบโค้ดตรงนี้
            }
            string sql = "insert into products(productID, productName, UnitPrice, UnitsInStock, CategoryID, Discontinued)"
            + " values(@productID, @productName, @unitPrice, @UnitsInStock, @CategoryID, @Discontinued)";
            SqlCommand comm = new SqlCommand(sql, conn);
            comm.Parameters.AddWithValue("@productID", txtProductID.Text.Trim());
            comm.Parameters.AddWithValue("@productName", txtProductName.Text.Trim());
            comm.Parameters.AddWithValue("@unitPrice", txtUnitPrice.Text);
            comm.Parameters.AddWithValue("@UnitsInStock", txtUnitsinStock.Text);
            comm.Parameters.AddWithValue("@CategoryID", cboCategory.SelectedValue); //เอาค่ารหัสที่ได้จากการเลือกใน comboBox
            if (radContinued1.Checked)
            {
                comm.Parameters.AddWithValue("@Discontinued", 0);
            }
            else if (radContinued1.Checked)
            {
                comm.Parameters.AddWithValue("@Discontinued", 1);
            }
            conn.Open(); //เปิดการเชอื่ มต่อเพอื่ จะเพมิ่ ขอ้มูล
            try
            {
                comm.ExecuteNonQuery(); //สงั่ ใหก้ ารเพมิ่ ขอมลู ท างาน
            }
            catch (Exception ex)
            {
                string msg = ex.Message;
                MessageBox.Show(msg, "เกิดข้อผิดพลาด");
            }
            conn.Close(); //ปิดการเชอื่ มตอ่
        }

        private bool checkInputData() //ถ ้าคืนค่าเป็น true ท างานต่อ แต่ถ ้าคืนค่าเป็น False ข ้อมูลมีข ้อผิดพลาด
        {

            //ตรวจสอบรหัสสนิ คา้ ไมใ่ หเ้ป็นทวี่ า่ ง
            if (txtProductID.Text.Trim() == "")
            {
                MessageBox.Show("รหัสสินค้าต้องไม่ป็นที่ว่าง", "เกิดข้อผิดพลาด");
                return false;
            }
            //ตรวจสอบชอื่ สนิ คา้
            if (txtProductName.Text.Trim() == "")
            {
                MessageBox.Show("ชอื่ สนิ คา้ตอ้ งไมเ่ ป็นทวี่ ่าง", "เกิดข ้อผิดพลาด");
                return false;
            }
            //ตรวจสอบราคากรอกเป็นตัวเลขหรือไม่
            double x = 0.00;
            if (!double.TryParse(txtUnitPrice.Text, out x))
            {
                MessageBox.Show("ราคาสนิ คา้ผดิ พลาด", "เกิดข ้อผิดพลาด");
                return false;
            }
            //ตรวจสอบจ านวนว่าเป็นจ านวนเต็มหรือไม่
            int y = 0;
            if (!int.TryParse(txtUnitsinStock.Text, out y))
            {
                MessageBox.Show("จ านวนสนิ คา้ผดิ พลาด", "เกิดข ้อผิดพลาด");
                return false;
            }
            return true;
        }
    }
}
