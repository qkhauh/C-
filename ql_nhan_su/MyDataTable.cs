using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ql_nhan_su
{
    internal class MyDataTable : DataTable
    {
        //Biến toàn cục để kết nối dataBase, lấy dữ liệu, thực thi câu lệnh
        SqlConnection connection;
        SqlDataAdapter adapter;
        SqlCommand command;

        public SqlConnection conn => connection;
        // Lấy chuỗi kết nối
        public string ConnectionString()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = "DESKTOP-AOUU2CI\\SQLEXPRESS";
            builder.InitialCatalog = "QLTNV";
            builder["Integrated Security"] = "True";
            return builder.ConnectionString;
        }

        // Mở kết nối
        public bool OpenConnection()
        {
            try
            {
                if (connection == null)
                    connection = new SqlConnection(ConnectionString());
                if (connection.State == ConnectionState.Closed)
                    connection.Open();
                return true;
            }
            catch
            {
                if (connection != null && connection.State != ConnectionState.Closed)
                    connection.Close();
                return false;
            }
        }

        // Thực thi câu lệnh Select
        public void Fill(SqlCommand selectCommand)
        {
            command = selectCommand;
            try
            {
                command.Connection = connection;
                adapter = new SqlDataAdapter();
                adapter.SelectCommand = command;
                this.Clear();
                adapter.Fill(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thực thi câu lệnh Insert, Update, Delete
        public int Update(SqlCommand insertUpdateDeleteCommand)
        {
            int result = 0;
            SqlTransaction transaction = null;
            try
            {
                transaction = connection.BeginTransaction();
                insertUpdateDeleteCommand.Connection = connection;
                insertUpdateDeleteCommand.Transaction = transaction;
                result = insertUpdateDeleteCommand.ExecuteNonQuery();
                this.AcceptChanges();
                transaction.Commit();
            }
            catch (Exception e)
            {
                if (transaction != null)
                    transaction.Rollback();
                MessageBox.Show("Lỗi: " + e.Message, "Lỗi truy vấn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return result;
        }
        public bool CheckKeyExit(SqlCommand cmd)
        {
            DataTable dt = new DataTable();

            cmd.Connection = this.conn;  // gán kết nối
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            return dt.Rows.Count > 0;  // có dòng → khóa đã tồn tại
        }
    }
}

