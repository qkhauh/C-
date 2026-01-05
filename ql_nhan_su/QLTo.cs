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
    public partial class QLTo : Form
    {
        MyDataTable dataTable = new MyDataTable();
        string maTo = "";
        public QLTo()
        {
            InitializeComponent();
            dataTable.OpenConnection(); 
        }
        public void EnableButton(bool value)
        {
            btnThem.Enabled = value;
            btnSua.Enabled = value;
            btnXoa.Enabled = value;

            btnLuu.Enabled = !value;
            btnHuyBo.Enabled = !value;

            txtMaTo.Enabled = !value;
            txtTenTo.Enabled = !value;
        }
        private void LayDuLieu()
        {
            SqlCommand cmd = new SqlCommand(@"SELECT t.MaTo, t.TenTo, COUNT(tnv.MaTNV) AS TongSoLuong 
                                                FROM QLTo t
                                                JOIN TinhNguyenVien tnv ON t.MaTo = tnv.MaTo 
                                                GROUP BY t.MaTo, t.TenTo;");
            dataTable.Fill(cmd);
            BindingSource binding = new BindingSource();
            binding.DataSource = dataTable;
            // Hiển thị dữ liệu vào DataGridView
            dataGridView.DataSource = binding;

            txtMaTo.DataBindings.Clear();
            txtTenTo.DataBindings.Clear();
            txtMaTo.DataBindings.Add("Text", binding, "MaTo");
            txtTenTo.DataBindings.Add("Text", binding, "TenTo");
        }

        private void QLTo_Load(object sender, EventArgs e)
        {
            LayDuLieu();
            EnableButton(true);
            dataGridView.AutoGenerateColumns = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            maTo = "";

            txtMaTo.Text = "";
            txtTenTo.Text = "";

            txtMaTo.Focus();
            EnableButton(false);
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            maTo = txtMaTo.Text;
            EnableButton(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaTo.Text.Trim() == "")
            {
                MessageBox.Show("Mã tổ không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtTenTo.Text.Trim() == "")
            {
                MessageBox.Show("Tên tổ không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    if (maTo == "")
                    {
                        string sql = @"INSERT INTO QLTo (MaTo,TenTo) VALUES(@MaTo,@TenTo)";
                        SqlCommand cmd = new SqlCommand(sql);

                        cmd.Parameters.Add("@MaTo", SqlDbType.NVarChar, 2).Value = txtMaTo.Text;
                        cmd.Parameters.Add("@TenTo", SqlDbType.NVarChar, 50).Value = txtTenTo.Text;

                        dataTable.Update(cmd);
                    }
                    else
                    {
                        string sql = @"UPDATE QLTo 
                                        SET MaTo=@MaToMoi, TenTo=@TenTo
                                        WHERE MaTo=@MaToCu";
                        SqlCommand cmd = new SqlCommand(sql);
                        cmd.Parameters.Add("@MaToMoi", SqlDbType.NVarChar, 2).Value = txtMaTo.Text;
                        cmd.Parameters.Add("@TenTo", SqlDbType.NVarChar, 50).Value = txtTenTo.Text;
                        cmd.Parameters.Add("@MaToCu", SqlDbType.NVarChar, 2).Value = maTo;
                        dataTable.Update(cmd);
                    }
                    QLTo_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa tổ này không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM QLTo WHERE MaTo=@MaTo";
                    SqlCommand cmd = new SqlCommand(sql);
                    cmd.Parameters.Add("@MaTo", SqlDbType.NVarChar, 2).Value = txtMaTo.Text;
                    dataTable.Update(cmd);
                    QLTo_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            QLTo_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "XemChiTiet" && e.RowIndex >= 0)
            {
                string maTo = dataGridView.Rows[e.RowIndex].Cells["MaToo"].Value.ToString();
                ChiTietTo f = new ChiTietTo(maTo);
                f.ShowDialog();
            }
        }
    }
}
