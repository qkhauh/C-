using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ql_nhan_su
{
    public partial class Main : Form
    {
        QLTo to = null;
        QLBan ban = null;
        SuKien suKien = null;
        ChiTietSK chiTietSK = null;
        TinhNguyenVien tinhNguyenVien = null;
        AboutBox aboutBox = null;
        TaiKhoan taiKhoan = null;
        DangNhap dangNhap = null;
        string HovaTen = "";
        public Main()
        {
            Flash fas = new Flash();
            fas.ShowDialog();

            InitializeComponent();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void toolStripStatusLabel3_Click(object sender, EventArgs e)
        {
            ProcessStartInfo psi = new ProcessStartInfo();
            psi.FileName = "chrome.exe";
            psi.Arguments = "https://www.facebook.com/hanhtrinhxanhangiang";
            Process.Start(psi);
        }

        private void mnuTo_Click(object sender, EventArgs e)
        {
            if(to == null || to.IsDisposed)
            {
                to = new QLTo();
                to.MdiParent = this;
                to.Show();
            }
            else
            {
                to.Activate();
            }
        }

        private void mnuBan_Click(object sender, EventArgs e)
        {
            if (ban == null || ban.IsDisposed)
            {
                ban = new QLBan();
                ban.MdiParent = this;
                ban.Show();
            }
            else
            {
                ban.Activate();
            }
        }

        private void mnuSuKien_Click(object sender, EventArgs e)
        {
            if( suKien == null || suKien.IsDisposed)
            {
                suKien = new SuKien();
                suKien.MdiParent = this;
                suKien.Show();
            }
            else
            {
                suKien.Activate();
            }
        }

        private void mnuChiTietSK_Click(object sender, EventArgs e)
        {
            if (chiTietSK == null || chiTietSK.IsDisposed)
            {
                chiTietSK = new ChiTietSK("MaTNV");
                chiTietSK.MdiParent = this;
                chiTietSK.Show();
            }
            else
            {
                chiTietSK.Activate();
            }
        }

        private void mnuTinhNguyenVien_Click(object sender, EventArgs e)
        {
            if (tinhNguyenVien == null || tinhNguyenVien.IsDisposed)
            {
                tinhNguyenVien = new TinhNguyenVien();
                tinhNguyenVien.MdiParent = this;
                tinhNguyenVien.Show();
            }
            else
            {
                tinhNguyenVien.Activate();
            }
        }

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            if (aboutBox == null || aboutBox.IsDisposed)
            {
                aboutBox = new AboutBox();
                aboutBox.MdiParent = this;
                aboutBox.Show();
            }
            else
            {
                aboutBox.Activate();
            }
        }

        private void mnuTaiKhoan_Click(object sender, EventArgs e)
        {
            if (taiKhoan == null || taiKhoan.IsDisposed)
            {
                taiKhoan = new TaiKhoan();
                taiKhoan.MdiParent = this;
                taiKhoan.Show();
            }
            else
            {
                taiKhoan.Activate();
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất không?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ChuaDangNhap();
            }
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }


        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            mnuDangXuat_Click(sender, e);
        }

        private void btnTo_Click(object sender, EventArgs e)
        {
            mnuTo_Click(sender, e);
        }

        private void btnBan_Click(object sender, EventArgs e)
        {
            mnuBan_Click(sender, e);
        }

        private void btnSuKien_Click(object sender, EventArgs e)
        {
            mnuSuKien_Click(sender, e);
        }

        private void btnChiTietSK_Click(object sender, EventArgs e)
        {
            mnuChiTietSK_Click(sender, e);
        }

        private void btnTinhNguyenVien_Click(object sender, EventArgs e)
        {
            mnuTinhNguyenVien_Click(sender, e);
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            mnuTaiKhoan_Click(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            mnuThoat_Click(sender, e);
        }
        public void ChuaDangNhap()
        {
            btnDangNhap.Enabled = true;

            btnDangXuat.Enabled = false;
            btnTo.Enabled = false;
            btnBan.Enabled = false;
            btnSuKien.Enabled = false;
            btnChiTietSK.Enabled = false;
            btnTinhNguyenVien.Enabled = false;
            btnTaiKhoan.Enabled = false;

            mnuDangXuat.Enabled = false;
            mnuTo.Enabled = false;
            mnuBan.Enabled = false;
            mnuSuKien.Enabled = false;
            mnuChiTietSK.Enabled = false;
            mnuTinhNguyenVien.Enabled = false;
            mnuTaiKhoan.Enabled = false;
        }
        public void QuanTriVien()
        {

            btnDangNhap.Enabled = false;

            btnDangXuat.Enabled = true;
            btnTo.Enabled = true;
            btnBan.Enabled = true;
            btnSuKien.Enabled = true;
            btnChiTietSK.Enabled = true;
            btnTinhNguyenVien.Enabled = true;
            btnTaiKhoan.Enabled = true;

            mnuDangXuat.Enabled = true;
            mnuTo.Enabled = false;
            mnuBan.Enabled = false;
            mnuSuKien.Enabled = false;
            mnuChiTietSK.Enabled = false;
            mnuTinhNguyenVien.Enabled = false;
            mnuTaiKhoan.Enabled = true;
        }

        public void NguoiDung()
        {

            btnDangNhap.Enabled = false;

            btnDangXuat.Enabled = true;
            btnTo.Enabled = true;
            btnBan.Enabled = true;
            btnSuKien.Enabled = true;
            btnChiTietSK.Enabled = true;
            btnTinhNguyenVien.Enabled = true;
            btnTaiKhoan.Enabled = false;

            mnuDangXuat.Enabled = true;
            mnuTo.Enabled = true;
            mnuBan.Enabled = true;
            mnuSuKien.Enabled = true;
            mnuChiTietSK.Enabled = true;
            mnuTinhNguyenVien.Enabled = true;
            mnuTaiKhoan.Enabled = false;
        }

        private void DangNhap()
        {
            if (dangNhap != null && !dangNhap.IsDisposed)
                dangNhap.Close();

            dangNhap = new DangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDN = dangNhap.txtTenDangNhap.Text.Trim();
                string matKhau = dangNhap.txtMatKhau.Text.Trim();

                if (tenDN == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DangNhap(); 
                    return;
                }

                if (matKhau == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DangNhap();
                    return;
                }

                MyDataTable dataTable = new MyDataTable();
                dataTable.OpenConnection();

                SqlCommand cmd = new SqlCommand(@"
                SELECT HoVaTen, QuyenHan
                FROM TaiKhoan
                WHERE TenDangNhap = @TDN AND MatKhau = @MK", dataTable.conn);

                cmd.Parameters.Add("@TDN", SqlDbType.NVarChar, 20).Value = tenDN;
                cmd.Parameters.Add("@MK", SqlDbType.NVarChar, 100).Value = matKhau;

                dataTable.Fill(cmd);

                if (dataTable.Rows.Count > 0)
                {
                    HovaTen = dataTable.Rows[0]["HoVaTen"].ToString();
                    string quyenHan = dataTable.Rows[0]["QuyenHan"].ToString();

                    if (quyenHan == "admin")
                        QuanTriVien();
                    else
                        NguoiDung();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    DangNhap();
                }
            }
        }

        private void Main_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }
    }
}
