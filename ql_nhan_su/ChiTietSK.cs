using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ql_nhan_su
{
    public partial class ChiTietSK : Form
    {
        string mask;
        MyDataTable dataTable = new MyDataTable();
        bool isAdding = false;

        public ChiTietSK(string _mask)
        {
            InitializeComponent();
            mask = _mask;
            dataTable.OpenConnection();
        }

        private void LayDuLieu()
        {
            SqlCommand cmd = new SqlCommand(@"SELECT c.MaSK, c.MaTNV, tnv.HoTen, t.TenTo, b.TenBan
                                                FROM ChiTietSK c
                                                JOIN TinhNguyenVien tnv ON c.MaTNV = tnv.MaTNV
                                                JOIN QLTo t ON tnv.MaTo = t.MaTo
                                                JOIN QLBan b ON tnv.MaBan = b.MaBan
                                            WHERE c.MaSK = @MaSK", dataTable.conn);

            cmd.Parameters.Add("@MaSK", SqlDbType.NVarChar).Value = mask;

            dataTable.Fill(cmd);

            BindingSource binding = new BindingSource();
            binding.DataSource = dataTable;

            dataGridView.DataSource = binding;

            cboTenSuKien.DataBindings.Clear();
            cboHoTen.DataBindings.Clear();

            cboTenSuKien.DataBindings.Add("SelectedValue", binding, "MaSK");
            cboHoTen.DataBindings.Add("SelectedValue", binding, "MaTNV");
        }


        private void ChiTietSK_Load(object sender, EventArgs e)
        {
            LoadSuKien();
            LoadTNV();
            LayDuLieu();

            cboTenSuKien.SelectedValue = mask;

            EnableButton(true);
            dataGridView.AutoGenerateColumns = false;
            EnableButton(true);
        }

        private void LoadSuKien()
        {
            MyDataTable sk = new MyDataTable();
            sk.OpenConnection();   

            SqlCommand cmd = new SqlCommand("SELECT MaSK, TenSK FROM SuKien", sk.conn);
            sk.Fill(cmd);

            cboTenSuKien.DataSource = sk;
            cboTenSuKien.DisplayMember = "TenSK";
            cboTenSuKien.ValueMember = "MaSK";
        } 
        private void LoadTNV()
        {
            MyDataTable tnv = new MyDataTable();
            tnv.OpenConnection();

            SqlCommand cmd = new SqlCommand("SELECT MaTNV, HoTen FROM TinhNguyenVien", tnv.conn);
            tnv.Fill(cmd);

            Console.WriteLine(cmd);
            cboHoTen.DataSource = tnv;
            cboHoTen.DisplayMember = "HoTen";
            cboHoTen.ValueMember = "MaTNV";
        }
        public void EnableButton(bool value)
        {
            btnThem.Enabled = value;
            btnXoa.Enabled = value;

            btnLuu.Enabled = !value;
            btnHuyBo.Enabled = !value;

            cboTenSuKien.Enabled = !value;
            cboHoTen.Enabled = !value;

        }

        private bool KiemTraDuSoLuong()
        {
            SqlCommand cmdMax = new SqlCommand("SELECT SoLuong FROM SuKien WHERE MaSK = @MaSK", dataTable.conn);
            cmdMax.Parameters.Add("@MaSK", SqlDbType.NVarChar).Value = mask;

            object Max = cmdMax.ExecuteScalar();
            if (Max == null) return false;

            int TongsoLuong = Convert.ToInt32(Max);

            SqlCommand cmdCount = new SqlCommand("SELECT COUNT(*) FROM ChiTietSK WHERE MaSK = @MaSK", dataTable.conn);
            cmdCount.Parameters.Add("@MaSK", SqlDbType.NVarChar).Value = mask;

            int soLuongHienTai = (int)cmdCount.ExecuteScalar();

            return soLuongHienTai < TongsoLuong;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboTenSuKien.SelectedValue == null || cboHoTen.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sự kiện và tình nguyện viên!");
                return;
            }

            SqlCommand cmd;

            if (isAdding)
            {

                if (!KiemTraDuSoLuong())
                {
                    MessageBox.Show("Sự kiện đã đủ số lượng tình nguyện viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                cmd = new SqlCommand(@"INSERT INTO ChiTietSK(MaSK, MaTNV)
                                        VALUES(@MaSK, @MaTNV)", dataTable.conn);
            }
            else
            {
                cmd = new SqlCommand(@"UPDATE ChiTietSK SET MaTNV = @MaTNV
                                        WHERE MaSK = @MaSK AND MaTNV = @MaTNVcu", dataTable.conn);

                cmd.Parameters.Add("@MaTNVcu", SqlDbType.NVarChar).Value =((DataRowView)dataGridView.CurrentRow.DataBoundItem)["MaTNV"];
            }

            cmd.Parameters.Add("@MaSK", SqlDbType.NVarChar).Value = cboTenSuKien.SelectedValue;
            cmd.Parameters.Add("@MaTNV", SqlDbType.NVarChar).Value = cboHoTen.SelectedValue;

            dataTable.Update(cmd);

            MessageBox.Show("Lưu thành công!");

            isAdding = false;
            ChiTietSK_Load(sender, e);

        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            EnableButton(false);

            cboTenSuKien.SelectedIndex = -1;
            cboHoTen.SelectedIndex = -1;

            cboTenSuKien.SelectedValue = mask;
            cboHoTen.Focus();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            isAdding = false;
            ChiTietSK_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Không có dòng nào để xoá!");
                return;
            }

            string maTNV = ((DataRowView)dataGridView.CurrentRow.DataBoundItem)["MaTNV"].ToString();
            string maSK = ((DataRowView)dataGridView.CurrentRow.DataBoundItem)["MaSK"].ToString();

            DialogResult kq = MessageBox.Show($"Bạn có muốn xoá tình nguyện viên '{maTNV}' khỏi sự kiện không?", "Xoá", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                SqlCommand cmd = new SqlCommand(@"DELETE FROM ChiTietSK WHERE MaSK = @MaSK AND MaTNV = @MaTNV", dataTable.conn);

                cmd.Parameters.Add("@MaSK", SqlDbType.NVarChar).Value = maSK;
                cmd.Parameters.Add("@MaTNV", SqlDbType.NVarChar).Value = maTNV;

                dataTable.Update(cmd);
                ChiTietSK_Load(sender, e);
            }
        }
    }
}
