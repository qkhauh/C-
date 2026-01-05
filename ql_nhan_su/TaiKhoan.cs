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
    public partial class TaiKhoan : Form
    {
        MyDataTable dataTable = new MyDataTable();
        string maTK = "";
        public TaiKhoan()
        {
            InitializeComponent();
            dataTable.OpenConnection();
        }
        public void LayDuLieu()
        {
            string sql = "SELECT * FROM TaiKhoan";
            SqlCommand cmd = new SqlCommand(sql);
            dataTable.Fill(cmd);

            BindingSource binding = new BindingSource();
            binding.DataSource = dataTable;
            dataGridView.DataSource = binding;

            // Xóa binding cũ
            txtMaTaiKhoan.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Clear();
            txtMatKhau.DataBindings.Clear();
            txtHoTen.DataBindings.Clear();
            txtGhiChu.DataBindings.Clear();
            cboQuyenHan.DataBindings.Clear();

            // Binding mới
            txtMaTaiKhoan.DataBindings.Add("Text", binding, "MaTaiKhoan");
            txtTenDangNhap.DataBindings.Add("Text", binding, "TenDangNhap");
            txtMatKhau.DataBindings.Add("Text", binding, "MatKhau");
            txtHoTen.DataBindings.Add("Text", binding, "HoVaTen");
            cboQuyenHan.DataBindings.Add("Text", binding, "QuyenHan");
            txtGhiChu.DataBindings.Add("Text", binding, "GhiChu");
        }
        public void EnableButton(bool value)
        {
            btnLuu.Enabled = !value;
            btnHuyBo.Enabled = !value;

            txtMaTaiKhoan.Enabled = !value;
            txtHoTen.Enabled = !value;
            txtTenDangNhap.Enabled = !value;
            txtGhiChu.Enabled = !value;
            txtMatKhau.Enabled = !value;
            cboQuyenHan.Enabled = !value;

            btnThem.Enabled = value;
            btnSua.Enabled = value;
            btnXoa.Enabled = value;
        }
        private void TaiKhoan_Load(object sender, EventArgs e)
        {
            LayDuLieu();
            EnableButton(true);
            dataGridView.AutoGenerateColumns = false;

            cboQuyenHan.Items.Add("admin");
            cboQuyenHan.Items.Add("user");
        }


        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "MatKhau")
            {
                e.Value = "••••••••••";
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            maTK = "";
            txtMaTaiKhoan.Clear();
            txtHoTen.Clear();
            txtTenDangNhap.Clear();
            txtGhiChu.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;

            txtMaTaiKhoan.Focus();
            EnableButton(false);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            maTK = txtMaTaiKhoan.Text;
            EnableButton(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaTaiKhoan.Text == "")
            {
                MessageBox.Show("Mã tài khoản không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtHoTen.Text == "")
            {
                MessageBox.Show("Họ tên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtTenDangNhap.Text == "")
            {
                MessageBox.Show("Tên đăng nhập không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtMatKhau.Text == "")
            {
                MessageBox.Show("Mật khẩu không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboQuyenHan.Text == "")
            {
                MessageBox.Show("Quyền hạn không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    if (maTK == "") // Thêm mới
                    {
                        string sql = "INSERT INTO TAIKHOAN (MaTaiKhoan, TenDangNhap, MatKhau, HoVaTen, QuyenHan, GhiChu) " +
                                     "VALUES (@MaTaiKhoan, @TenDangNhap, @MatKhau, @HoVaTen, @QuyenHan, @GhiChu)";
                        SqlCommand command = new SqlCommand(sql, dataTable.conn);
                        command.Parameters.AddWithValue("@MaTaiKhoan", txtMaTaiKhoan.Text);
                        command.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text);
                        command.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text);
                        command.Parameters.AddWithValue("@HoVaTen", txtHoTen.Text);
                        command.Parameters.AddWithValue("@QuyenHan", cboQuyenHan.Text);
                        command.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                        command.ExecuteNonQuery();
                    }
                    else // Cập nhật
                    {
                        string sql = "UPDATE TAIKHOAN SET TenDangNhap = @TenDangNhap, MatKhau = @MatKhau, HoVaTen = @HoVaTen, " +
                                     "QuyenHan = @QuyenHan, GhiChu = @GhiChu WHERE MaTaiKhoan = @MaTaiKhoan";
                        SqlCommand command = new SqlCommand(sql, dataTable.conn);
                        command.Parameters.AddWithValue("@MaTaiKhoan", txtMaTaiKhoan.Text);
                        command.Parameters.AddWithValue("@TenDangNhap", txtTenDangNhap.Text);
                        command.Parameters.AddWithValue("@MatKhau", txtMatKhau.Text);
                        command.Parameters.AddWithValue("@HoVaTen", txtHoTen.Text);
                        command.Parameters.AddWithValue("@QuyenHan", cboQuyenHan.Text);
                        command.Parameters.AddWithValue("@GhiChu", txtGhiChu.Text);
                        command.ExecuteNonQuery();
                    }
                    LayDuLieu();
                    EnableButton(true);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            TaiKhoan_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult kq;
            kq = MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(kq == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM TAIKHOAN WHERE MaTaiKhoan = @MaTaiKhoan";
                    SqlCommand command = new SqlCommand(sql, dataTable.conn);
                    command.Parameters.AddWithValue("@MaTaiKhoan", txtMaTaiKhoan.Text);
                    command.ExecuteNonQuery();
                    LayDuLieu();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
