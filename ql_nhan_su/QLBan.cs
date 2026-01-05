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
    public partial class QLBan : Form
    {
        MyDataTable dataTable = new MyDataTable();
        string maBan = "";
        public QLBan()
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

            txtMaBan.Enabled = !value;
            txtTenBan.Enabled = !value;


        }
        private void LayDuLieu()
        {
            SqlCommand cmd = new SqlCommand(@"SELECT b.MaBan, b.TenBan, COUNT(tnv.MaTNV) AS TongSoLuong 
                                                FROM QLBan b
                                                JOIN TinhNguyenVien tnv ON b.MaBan = tnv.MaBan 
                                                GROUP BY b.MaBan, b.TenBan;");
            dataTable.Fill(cmd);
            BindingSource binding = new BindingSource();
            binding.DataSource = dataTable;
            // Hiển thị dữ liệu vào DataGridView
            dataGridView.DataSource = binding;

            txtMaBan.DataBindings.Clear();
            txtTenBan.DataBindings.Clear();
            txtMaBan.DataBindings.Add("Text", binding, "MaBan");
            txtTenBan.DataBindings.Add("Text", binding, "TenBan");
        }
        private void QLBan_Load(object sender, EventArgs e)
        {
            LayDuLieu();
            EnableButton(true);
            dataGridView.AutoGenerateColumns = false;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            maBan = "";

            txtMaBan.Text = "";
            txtTenBan.Text = "";

            txtMaBan.Focus();

            EnableButton(false);
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            maBan = txtMaBan.Text;
            EnableButton(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaBan.Text.Trim() == "")
            {
                MessageBox.Show("Mã ban không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtTenBan.Text.Trim() == "")
            {
                MessageBox.Show("Tên ban không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    if (maBan == "")
                    {
                        string sql = @"INSERT INTO QLBan VALUES(@MaBan,@TenBan)";
                        SqlCommand cmd = new SqlCommand(sql);

                        cmd.Parameters.Add("@MaBan", SqlDbType.NVarChar, 2).Value = txtMaBan.Text;
                        cmd.Parameters.Add("@TenBan", SqlDbType.NVarChar, 50).Value = txtTenBan.Text;

                        dataTable.Update(cmd);
                    }
                    else
                    {
                        string sql = @"UPDATE QLBan 
                                        SET MaBan=@MaBanMoi,TenBan=@TenBan
                                        WHERE MaBan=@MaBanCu";
                        SqlCommand cmd = new SqlCommand(sql);
                        cmd.Parameters.Add("@MaBanMoi", SqlDbType.NVarChar, 2).Value = txtMaBan.Text;
                        cmd.Parameters.Add("@TenBan", SqlDbType.NVarChar, 50).Value = txtTenBan.Text;
                        cmd.Parameters.Add("@MaBanCu", SqlDbType.NVarChar, 2).Value = maBan;
                        dataTable.Update(cmd);
                    }
                    QLBan_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult kq;
            kq = MessageBox.Show("Bạn có muốn xoá ban " + txtTenBan.Text + " không?", "Xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                string sql = @"DELETE FROM QLBan WHERE MaBan=@MaBan";
                SqlCommand cmd = new SqlCommand(sql);
                cmd.Parameters.Add("@MaBan", SqlDbType.NVarChar, 2).Value = txtMaBan.Text;

                dataTable.Update(cmd);
                QLBan_Load(sender, e);
            }
        }
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            QLBan_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra click đúng cột nút hay không
            if (dataGridView.Columns[e.ColumnIndex].Name == "XemChiTiet" && e.RowIndex >= 0)
            {
                // Lấy mã hóa đơn từ dòng đang chọn
                string maBan = dataGridView.Rows[e.RowIndex].Cells["MaBann"].Value.ToString();

                // Mở form xem chi tiết hóa đơn
                ChiTietBan f = new ChiTietBan(maBan);
                f.ShowDialog();
            }
        }
    }
}

