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

    public partial class SuKien : Form
    {
        MyDataTable dataTable = new MyDataTable();
        string maSK = "";
        public SuKien()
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

            txtMaSK.Enabled = !value;
            txtTenSK.Enabled = !value;
            txtSoLuong.Enabled = !value;
            txtDiaDiem.Enabled = !value;
            dtpNgayBatDau.Enabled = !value;
            dtpNgayKetThuc.Enabled = !value;
        }
        private void LayDuLieu()
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM SuKien");
            dataTable.Fill(cmd);
            BindingSource binding = new BindingSource();
            binding.DataSource = dataTable;
            // Hiển thị dữ liệu vào DataGridView
            dataGridView.DataSource = binding;

            txtMaSK.DataBindings.Clear();
            txtTenSK.DataBindings.Clear();
            txtSoLuong.DataBindings.Clear();
            txtDiaDiem.DataBindings.Clear();
            dtpNgayBatDau.DataBindings.Clear();
            dtpNgayKetThuc.DataBindings.Clear();
            txtMaSK.DataBindings.Add("Text", binding, "MaSK");
            txtTenSK.DataBindings.Add("Text", binding, "TenSK");
            txtSoLuong.DataBindings.Add("Text", binding, "SoLuong");
            txtDiaDiem.DataBindings.Add("Text", binding, "DiaDiem");
            dtpNgayBatDau.DataBindings.Add("Value", binding, "NgayBatDau");
            dtpNgayKetThuc.DataBindings.Add("Value", binding, "NgayKetThuc");
        }
        private void SuKien_Load(object sender, EventArgs e)
        {
            LayDuLieu();
            EnableButton(true);
            dataGridView.AutoGenerateColumns = false;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            maSK = "";

            EnableButton(false);
            txtMaSK.Text = "";
            txtTenSK.Text = "";
            txtSoLuong.Text = "";
            txtDiaDiem.Text = "";
            dtpNgayBatDau.Value = DateTime.Now;
            dtpNgayKetThuc.Value = DateTime.Now;

            txtMaSK.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            maSK = txtMaSK.Text;
            EnableButton(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaSK.Text.Trim() == "")
            {
                MessageBox.Show("Mã sự kiện không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtTenSK.Text.Trim() == "")
            {
                MessageBox.Show("Tên Sự kiện không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtSoLuong.Text.Trim() == "")
            {
                MessageBox.Show("Số lượng không được bỏ trống và phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (!int.TryParse(txtSoLuong.Text, out _))
            {
                MessageBox.Show("Số lượng phải là số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (txtDiaDiem.Text.Trim() == "")
            {
                MessageBox.Show("Địa điểm không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (dtpNgayKetThuc.Value < dtpNgayBatDau.Value)
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    if (maSK == "")
                    {
                        string sql = @"INSERT INTO SuKien(MaSK, TenSK, SoLuong, DiaDiem, NgayBatDau, NgayKetThuc)
                            VALUES(@MaSK, @TenSK, @SoLuong, @DiaDiem, @NgayBatDau, @NgayKetThuc)";
                        SqlCommand cmd = new SqlCommand(sql);

                        cmd.Parameters.Add("@MaSK", SqlDbType.NVarChar, 2).Value = txtMaSK.Text;
                        cmd.Parameters.Add("@TenSK", SqlDbType.NVarChar, 50).Value = txtTenSK.Text;
                        cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = int.Parse(txtSoLuong.Text);
                        cmd.Parameters.Add("@DiaDiem", SqlDbType.NVarChar, 100).Value = txtDiaDiem.Text;
                        cmd.Parameters.Add("@NgayBatDau", SqlDbType.Date).Value = dtpNgayBatDau.Value.Date;
                        cmd.Parameters.Add("@NgayKetThuc", SqlDbType.Date).Value = dtpNgayKetThuc.Value.Date;
                        dataTable.Update(cmd);
                    }
                    else
                    {
                        string sql = @"UPDATE SuKien SET MaSK=@MaSKMoi,
                                                         TenSK=@TenSK,
                                                         SoLuong=@SoLuong,
                                                         DiaDiem=@DiaDiem,
                                                         NgayBatDau=@NgayBatDau,
                                                         NgayKetThuc=@NgayKetThuc
                                                WHERE MaSK=@MaSKCu";
                        SqlCommand cmd = new SqlCommand(sql);
                        cmd.Parameters.Add("@MaSKMoi", SqlDbType.NVarChar, 2).Value = txtMaSK.Text;
                        cmd.Parameters.Add("@TenSK", SqlDbType.NVarChar, 50).Value = txtTenSK.Text;
                        cmd.Parameters.Add("@SoLuong", SqlDbType.Int).Value = int.Parse(txtSoLuong.Text);
                        cmd.Parameters.Add("@DiaDiem", SqlDbType.NVarChar, 100).Value = txtDiaDiem.Text;
                        cmd.Parameters.Add("@NgayBatDau", SqlDbType.Date).Value = dtpNgayBatDau.Value.Date;
                        cmd.Parameters.Add("@NgayKetThuc", SqlDbType.Date).Value = dtpNgayKetThuc.Value.Date;
                        cmd.Parameters.Add("@MaSKCu", SqlDbType.NVarChar, 2).Value = maSK;
                        dataTable.Update(cmd);
                    }
                    SuKien_Load(sender, e);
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
            kq = MessageBox.Show("Bạn có muốn xoá sự kiện " + txtTenSK.Text + " không?", "Xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (kq == DialogResult.Yes)
            {
                string sql = @"DELETE FROM SuKien WHERE MaSK=@MaSK";
                SqlCommand cmd = new SqlCommand(sql);
                cmd.Parameters.Add("@MaSK", SqlDbType.NVarChar, 2).Value = txtMaSK.Text;

                dataTable.Update(cmd);
                SuKien_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            SuKien_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXemChiTiet_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn 1 sự kiện!");
                return;
            }
            string Mask = dataGridView.CurrentRow.Cells["SKMa"].Value.ToString();
            ChiTietSK chiTietSuKienForm = new ChiTietSK(Mask);
            chiTietSuKienForm.ShowDialog();
        }
    }
}