using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyHocSinh
{
    public class Ketnoi
    {
        private SqlConnection conn;
        private string connectionString;
        public Ketnoi()
        {
            // Thay YOURSERVERNAME = tên SQL Server của bạn
            connectionString = @"Data Source=LAPTOP-5B1PTQKL\SQLEXPRESS;Initial Catalog=QLHOCSINH_1_0;Integrated Security=True;";
            conn = new SqlConnection(connectionString);
        }

        public SqlConnection GetConnection()
        {
            return conn;
        }

        public void Open()
        {
            if (conn.State == ConnectionState.Closed)
                conn.Open();
        }

        public void Close()
        {
            if (conn.State == ConnectionState.Open)
                conn.Close();
        }

        public DataTable LayDuLieu(string query)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(query, conn);
            da.Fill(dt);
            return dt;
        }

        public void ThucThi(string query)
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            Open();
            cmd.ExecuteNonQuery();
            Close();
        }
        public void ThucThi(string sql, string[] paramNames, object[] paramValues)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    for (int i = 0; i < paramNames.Length; i++)
                    {
                        cmd.Parameters.AddWithValue(paramNames[i], paramValues[i] ?? DBNull.Value);
                    }
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataTable LayDuLieu(string sql, string[] paramNames, object[] paramValues)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(this.connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    if (paramNames != null && paramValues != null)
                    {
                        for (int i = 0; i < paramNames.Length; i++)
                        {
                            cmd.Parameters.AddWithValue(paramNames[i], paramValues[i] ?? DBNull.Value);
                        }
                    }
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }




    }
}
