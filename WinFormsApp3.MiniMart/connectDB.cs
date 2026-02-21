using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient; // สำหรับ SqlCommand, SqlDataAdapter, SqlDataReader
using System.Data;              // สำหรับ DataTable, DataSet
using System;

namespace WinFormsApp3.MiniMart
{
    
    internal class connectDB
    {
        public static SqlConnection ConnectMinimart()
        {
            // 1. กำหนดชื่อ Server เป็น localhost\SQLEXPRESS ตามที่คุณใช้งาน
            // แก้ไขจาก localhost\SQLEXPRESS เป็นชื่อเครื่องของคุณ
            string server = @"DESKTOP-8310PVF";

            // 2. ชื่อ Database ต้องตรงกับที่รันใน Script (MiniMart)
            string db = "MiniMart";

            // 3. สร้าง Connection String 
            // เพิ่ม TrustServerCertificate=True เพื่อแก้ปัญหา Error Encryption
            string strCon = string.Format("Data Source={0};Initial Catalog={1};"
                          + "Integrated Security=True;Encrypt=False;TrustServerCertificate=True", server, db);

            SqlConnection conn = new SqlConnection(strCon);
            conn.Open();

            return conn;
        }

        internal SqlConnection SqlStrCon()
        {
            // แก้ไข YOUR_SERVER_NAME เป็นชื่อเครื่องของคุณ และ YOUR_DATABASE เป็น MiniMart
            string strCon = @"Data Source=DESKTOP-8310PVF;Initial Catalog=MiniMart;Integrated Security=True;TrustServerCertificate=True";
            SqlConnection conn = new SqlConnection(strCon);
            return conn;
        }
    }
}
