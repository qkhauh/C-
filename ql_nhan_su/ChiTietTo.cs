using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ql_nhan_su
{
    public partial class ChiTietTo : Form
    {
        MyDataTable dataTable = new MyDataTable();
        string _maTo = "";
        public ChiTietTo(string MaTo)
        {
            InitializeComponent();
            _maTo = MaTo;
            dataTable.OpenConnection();
        }
        private void LayDuLieu()
        {
            SqlCommand cmd = new SqlCommand(@"SELECT tnv.MaTNV, tnv.HoTen, tnv.MSSV, tnv.MaBan, b.TenBan, tnv.MaTo, t.TenTo
                                                FROM TinhNguyenVien tnv
                                                LEFT JOIN QLBan b ON tnv.MaBan = b.MaBan
                                                LEFT JOIN QLTo t ON tnv.MaTo = t.MaTo 
                                                WHERE tnv. MaTo=@maTo");
            cmd.Parameters.Add("@maTo", SqlDbType.NVarChar, 2).Value = _maTo;   
            dataTable.Fill(cmd);
            BindingSource binding = new BindingSource();
            binding.DataSource = dataTable;
            // Hiển thị dữ liệu vào DataGridView
            dataGridView.DataSource = binding;
        }
        private void ChiTietTo_Load(object sender, EventArgs e)
        {
            Console.WriteLine(_maTo);
            dataGridView.AutoGenerateColumns = false;
            LayDuLieu();
        }
    }
}
