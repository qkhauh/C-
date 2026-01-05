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
    public partial class TinhNguyenVien : Form
    {
        MyDataTable dataTable = new MyDataTable();
        string maTNV = "";
        public TinhNguyenVien()
        {
            InitializeComponent();
            dataTable.OpenConnection();

        }
        public void LayDuLieu() 
        {
            //Lấy dữ liệu vào tổ
            MyDataTable qlto = new MyDataTable();
            qlto.OpenConnection();
            qlto.Fill(new SqlCommand("SELECT * FROM QLTo"));

            cboTo.DataSource = qlto;
            cboTo.DisplayMember = "TenTo";
            cboTo.ValueMember = "MaTo";

            //Lấy dữ liệu vào ban
            MyDataTable qlban = new MyDataTable();
            qlban.OpenConnection();
            qlban.Fill(new SqlCommand("SELECT * FROM QLBan"));

            cboBan.DataSource = qlban;
            cboBan.DisplayMember = "TenBan";
            cboBan.ValueMember = "MaBan";


            // Lấy dữ liệu vào DataGridView
            string tinhNguyenVienSql = @"SELECT V.*, T.TenTo, B.TenBan
                                         FROM TinhNguyenVien V
                                         JOIN QLTo T ON V.MaTo = T.MaTo
                                         JOIN QLBan B ON V.MaBan = B.MaBan
                                        ";
            SqlCommand tinhNguyenVienCmd = new SqlCommand(tinhNguyenVienSql);
            dataTable.Fill(tinhNguyenVienCmd);
            BindingSource binding = new BindingSource();
            binding.DataSource = dataTable;
            dataGridView.DataSource = binding;

            
            // Liên kết dữ liệu từ DataGridView lên các control
            txtMaTNV.DataBindings.Clear();
            txtHoTen.DataBindings.Clear();
            chkGioiTinhNu.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();
            dtpNgaySinh.DataBindings.Clear();
            txtSDT.DataBindings.Clear();
            txtLop.DataBindings.Clear();
            txtMssv.DataBindings.Clear();
            txtGmail.DataBindings.Clear();
            cboTo.DataBindings.Clear();
            cboBan.DataBindings.Clear();
            txtMaTNV.DataBindings.Add("Text", binding, "MaTNV");
            txtHoTen.DataBindings.Add("Text", binding, "HoTen");
            chkGioiTinhNu.DataBindings.Add("Checked", binding, "GioiTinh");
            txtDiaChi.DataBindings.Add("Text", binding, "DiaChi");
            dtpNgaySinh.DataBindings.Add("Value", binding, "NgaySinh");
            txtSDT.DataBindings.Add("Text", binding, "SDT");
            txtLop.DataBindings.Add("Text", binding, "Lop");
            txtMssv.DataBindings.Add("Text", binding, "MSSV");
            txtGmail.DataBindings.Add("Text", binding, "Gmail");
            cboTo.DataBindings.Add("SelectedValue", binding, "MaTo");
            cboBan.DataBindings.Add("SelectedValue", binding, "MaBan");
            
            
        }
        public void EnableButton(bool value)
        {
            btnLuu.Enabled = !value;
            btnHuyBo.Enabled = !value;

            txtMaTNV.Enabled = !value;
            txtHoTen.Enabled = !value;
            txtSDT.Enabled = !value;
            txtLop.Enabled = !value;
            txtMssv.Enabled = !value;
            dtpNgaySinh.Enabled = !value;
            txtDiaChi.Enabled = !value;
            txtGmail.Enabled = !value;
            chkGioiTinhNu.Enabled = !value;
            cboBan.Enabled = !value;
            cboTo.Enabled = !value;

            btnThem.Enabled = value;
            btnSua.Enabled = value;
            btnXoa.Enabled = value;
        }

        private void TinhNguyenVien_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            LayDuLieu();
            EnableButton(true);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            // Đánh dấu là Thêm mới
            maTNV = "";
            // Xóa trắng các trường
            txtMaTNV.Clear();
            txtHoTen.Clear();
            chkGioiTinhNu.Checked = false;
            txtDiaChi.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            txtSDT.Clear();
            txtLop.Clear();
            txtMssv.Clear();
            txtGmail.Clear();
            cboTo.Text = "";
            cboBan.Text = "";
            txtMaTNV.Focus();
            // Bật/Tắt các controls
            EnableButton(false);

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            maTNV = txtMaTNV.Text;
            EnableButton(false);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMaTNV.Text.Trim() == "")
            {
                MessageBox.Show("Mã tình nguyện viên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtHoTen.Text.Trim() == "")
            {
                MessageBox.Show("Họ tên tình nguyện viên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtSDT.Text.Trim() == "")
            {
                MessageBox.Show("Số điện thoại không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtMssv.Text.Trim() == "")
            {
                MessageBox.Show("MSSV không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtGmail.Text.Trim() == "")
            {
                MessageBox.Show("Gmail không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboTo.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tổ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (cboBan.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn ban!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtLop.Text.Trim() == "")
            {
                MessageBox.Show("Lớp không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (txtDiaChi.Text.Trim() == "")
            {
                MessageBox.Show("Địa chỉ không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    SqlCommand cmd;
                    if (maTNV == "") // Thêm mới
                    {
                        cmd = new SqlCommand(@"
                        INSERT INTO TinhNguyenVien(MaTNV, HoTen, GioiTinh, DiaChi, NgaySinh, SDT, Lop, MSSV, Gmail, MaTo, MaBan)
                        VALUES(@MaTNV, @HoTen, @GioiTinh, @DiaChi, @NgaySinh, @SDT, @Lop, @MSSV, @Gmail, @MaTo, @MaBan)", dataTable.conn);
                        cmd.Parameters.Add("@MaTNV", SqlDbType.NVarChar).Value = txtMaTNV.Text;
                        cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar).Value = txtHoTen.Text;
                        cmd.Parameters.Add("@GioiTinh", SqlDbType.TinyInt).Value = chkGioiTinhNu.Checked ? 1 : 0;
                        cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar).Value = txtDiaChi.Text;
                        cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtpNgaySinh.Value;
                        cmd.Parameters.Add("@SDT", SqlDbType.NVarChar).Value = txtSDT.Text;
                        cmd.Parameters.Add("@Lop", SqlDbType.NVarChar).Value = txtLop.Text;
                        cmd.Parameters.Add("@MSSV", SqlDbType.NVarChar).Value = txtMssv.Text;
                        cmd.Parameters.Add("@Gmail", SqlDbType.NVarChar).Value = txtGmail.Text;
                        cmd.Parameters.Add("@MaTo", SqlDbType.NVarChar).Value = cboTo.SelectedValue;
                        cmd.Parameters.Add("@MaBan", SqlDbType.NVarChar).Value = cboBan.SelectedValue;
                        dataTable.Update(cmd);
                    }
                    else // Cập nhật
                    {
                        cmd = new SqlCommand(@"
                        UPDATE TinhNguyenVien
                        SET HoTen = @HoTen,
                            GioiTinh = @GioiTinh,
                            DiaChi = @DiaChi,
                            NgaySinh = @NgaySinh,
                            SDT = @SDT,
                            Lop = @Lop,
                            MSSV = @MSSV,
                            Gmail = @Gmail,
                            MaTo = @MaTo,
                            MaBan = @MaBan
                        WHERE MaTNV = @MaTNV", dataTable.conn);
                        cmd.Parameters.Add("@MaTNV", SqlDbType.NVarChar).Value = txtMaTNV.Text;
                        cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar).Value = txtHoTen.Text;
                        cmd.Parameters.Add("@GioiTinh", SqlDbType.TinyInt).Value = chkGioiTinhNu.Checked ? 1 : 0;
                        cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar).Value = txtDiaChi.Text;
                        cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = dtpNgaySinh.Value;
                        cmd.Parameters.Add("@SDT", SqlDbType.NVarChar).Value = txtSDT.Text;
                        cmd.Parameters.Add("@Lop", SqlDbType.NVarChar).Value = txtLop.Text;
                        cmd.Parameters.Add("@MSSV", SqlDbType.NVarChar).Value = txtMssv.Text;
                        cmd.Parameters.Add("@Gmail", SqlDbType.NVarChar).Value = txtGmail.Text;
                        cmd.Parameters.Add("@MaTo", SqlDbType.NVarChar).Value = cboTo.SelectedValue;
                        cmd.Parameters.Add("@MaBan", SqlDbType.NVarChar).Value = cboBan.SelectedValue;
                        dataTable.Update(cmd);
                    }
                    TinhNguyenVien_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi lưu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            TinhNguyenVien_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult kq;
            kq= MessageBox.Show("Bạn có chắc chắn muốn xóa tình nguyện viên này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(kq == DialogResult.Yes)
            {
                string sql = @"DELETE FROM TinhNguyenVien WHERE MaTNV=@MaTNV";
                SqlCommand cmd = new SqlCommand(sql);
                cmd.Parameters.Add("@MaTNV", SqlDbType.NVarChar).Value = txtMaTNV.Text;
                dataTable.Update(cmd);

               TinhNguyenVien_Load(sender, e);
            }        
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
