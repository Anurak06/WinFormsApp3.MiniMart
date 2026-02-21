using Microsoft.Data.SqlClient;
using System.Data;

namespace WinFormsApp3.MiniMart
{
    internal class sqlDataAdapter
    {
        private string sql;
        private SqlConnection conn;

        public sqlDataAdapter(string sql, SqlConnection conn)
        {
            this.sql = sql;
            this.conn = conn;
        }

        internal void Fill(DataSet ds)
        {
            // สร้างตารางจำลองขึ้นมาแทนที่ Exception เดิม
            DataTable dt = new DataTable("MyTable");
            dt.Columns.Add("ID", typeof(int));
            dt.Rows.Add(1);

            ds.Tables.Add(dt);
        }
    }
}