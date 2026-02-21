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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        public int EmployeeID { get; set; }
        public string EmployeeName { get; set; }
        public string position { get; set; }

        SqlConnection conn = null;

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text.Trim();
            conn = connectDB.ConnectMinimart();
            if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
            string sql = "select EmployeeID, SaleName=title+firstname+space(2)+lastname,Position"
                + " from Employee"
                + " where username = @usr and Password = @pwd";
            SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@usr", username);
            cmd.Parameters.AddWithValue("@pwd", password);
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                EmployeeID = reader.GetInt32(0);
                EmployeeName = reader.GetString(1);
                position = reader.GetString(2);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("ไม่พบผู้ใช้งานนี้ในระบบ กรุณาตรวจสอบชื่อผู้ใช้งานและรหัสผ่านอีกครั้ง", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
