using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanKaraoke
{
    public partial class frmPhong : Form
    {
        public frmPhong()
        {
            InitializeComponent();
        }

        string macu;

        void LayNguon()
        {
            Public.sql = $"select IDPhong, LoaiPhong.TenLoaiPhong, TenPhong, SucChua, LoaiPhong.DonGia, LoaiPhong.IDLoaiPhong " +
                $"from Phong inner join LoaiPhong on Phong.IDLoaiPhong = LoaiPhong.IDLoaiPhong";
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        void LayNguonCBO()
        {
            Public.sql = $"select TenLoaiPhong, IDLoaiPhong From LoaiPhong";
            cboLoaiPhong.DataSource = Public.LayDuLieu(Public.sql);
            cboLoaiPhong.DisplayMember = "TenLoaiPhong";
            cboLoaiPhong.ValueMember = "IDLoaiPhong";
        }

        private void frmPhong_Load(object sender, EventArgs e)
        {
            LayNguon();
            LayNguonCBO();
            cboLoaiPhong.SelectedIndex = -1;
            lblTong.Text = $"Danh sách có {dgDanhSach.RowCount} dòng.";
        }

        private void dgDanhSach_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgDanhSach.RowCount <= 0) return;
            if (e == null) return;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                cboLoaiPhong.SelectedValue = int.Parse(row.Cells[5].Value.ToString());
                txtTenPhong.Text = row.Cells[2].Value.ToString();
                txtSucChua.Text = row.Cells[3].Value.ToString();
                macu = txtTenPhong.Text;
            }
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {
            if (txtTenPhong.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenPhong.Focus(); return;
            }
            else if (txtSucChua.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSucChua.Focus(); return;
            }
            else if (cboLoaiPhong.SelectedIndex == -1) 
            {
                MessageBox.Show("Bạn chưa chọn loại phòng", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Public.ktTrungMa("TenPhong", "Phong", true, txtTenPhong.Text, macu) == true)
            {
                MessageBox.Show("Phòng đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); txtTenPhong.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn thêm phòng {txtTenPhong.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Insert Into Phong(TenPhong, IDLoaiPhong, SucChua, NguoiTao) " +
                $"VALUES (N'{txtTenPhong.Text}', '{cboLoaiPhong.SelectedValue}', N'{txtSucChua.Text}', N'{Public.TenDangNhap}')";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Thêm phòng {txtTenPhong.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenPhong.Text = "";
            txtSucChua.Text = "";
            cboLoaiPhong.SelectedIndex = -1;
            txtTenPhong.Focus();
        }

        private void cmdCapNhat_Click(object sender, EventArgs e)
        {
            if (txtTenPhong.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenPhong.Focus(); return;
            }
            else if (txtSucChua.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSucChua.Focus(); return;
            }
            else if (cboLoaiPhong.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn loại phòng", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Public.ktTrungMa("TenPhong", "Phong", false, txtTenPhong.Text, macu) == true)
            {
                MessageBox.Show("Phòng đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); txtTenPhong.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn cập nhật phòng {macu} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"update Phong set TenPhong = N'{txtTenPhong.Text}', IDLoaiPhong = '{cboLoaiPhong.SelectedValue}', SucChua = '{txtSucChua.Text}'," +
                $" NguoiCapNhat = N'{Public.TenDangNhap}', NgayCapNhat = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where TenPhong = N'{macu}'";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Cập nhật phòng {txtTenPhong.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenPhong.Text = "";
            txtSucChua.Text = "";
            cboLoaiPhong.SelectedIndex = -1;
            txtTenPhong.Focus();
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (macu == "") return;
            if (txtTenPhong.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn phòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"Bạn có muốn xóa phòng {macu} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Delete From Phong Where TenPhong = N'{macu}'";
            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Xóa phòng {txtTenPhong.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenPhong.Text = "";
            txtSucChua.Text = "";
            cboLoaiPhong.SelectedIndex = -1;
            txtTenPhong.Focus();
        }

        private void txtSucChua_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) //Chỉ cho phép nhập số tự nhiên
            {
                e.Handled = true;
            }
        }
    }
}
