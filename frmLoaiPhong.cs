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
    public partial class frmLoaiPhong : Form
    {
        public frmLoaiPhong()
        {
            InitializeComponent();
        }

        string macu;

        void LayNguon()
        {
            Public.sql = $"Select IDLoaiPhong, TenLoaiPhong, DonGia From LoaiPhong";
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        private void frmLoaiPhong_Load(object sender, EventArgs e)
        {
            LayNguon();
            lblTong.Text = $"Danh sách có {dgDanhSach.RowCount} dòng";
        }

        private void dgDanhSach_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgDanhSach.RowCount <= 0) return;
            if (e == null) return;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                txtTenLoaiPhong.Text = row.Cells[1].Value.ToString();
                txtDonGia.Text = row.Cells[2].Value.ToString();
                macu = txtTenLoaiPhong.Text;
            }
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {
            if (txtTenLoaiPhong.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenLoaiPhong.Focus(); return;
            }
            else if (txtDonGia.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenLoaiPhong.Focus(); return;
            }

            if (Public.ktTrungMa("TenLoaiPhong", "LoaiPhong", true, txtTenLoaiPhong.Text, macu) == true)
            {
                MessageBox.Show("Loại phòng đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); txtTenLoaiPhong.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn thêm loại phòng {txtTenLoaiPhong.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Insert Into LoaiPhong(TenLoaiPhong, DonGia, NguoiTao) VALUES (N'{txtTenLoaiPhong.Text}', N'{txtDonGia.Text}', N'{Public.TenDangNhap}')";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Thêm loại phòng {txtTenLoaiPhong.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenLoaiPhong.Text = "";
            txtDonGia.Text = "";
            txtTenLoaiPhong.Focus();
        }

        private void cmdCapNhat_Click(object sender, EventArgs e)
        {
            if (txtTenLoaiPhong.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenLoaiPhong.Focus(); return;
            }
            else if (txtDonGia.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenLoaiPhong.Focus(); return;
            }

            if (Public.ktTrungMa("TenLoaiPhong", "LoaiPhong", false, txtTenLoaiPhong.Text, macu) == true)
            {
                MessageBox.Show("Loại phòng đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); txtTenLoaiPhong.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn cập nhật loại phòng {txtTenLoaiPhong.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"update LoaiPhong set TenLoaiPhong = N'{txtTenLoaiPhong.Text}', DonGia = N'{txtDonGia.Text}', NguoiCapNhat = N'{Public.TenDangNhap}', " +
                $"NgayCapNhat = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where TenLoaiPhong = N'{macu}'";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Cập nhật loại phòng {txtTenLoaiPhong.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenLoaiPhong.Text = "";
            txtDonGia.Text = "";
            txtTenLoaiPhong.Focus();
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (macu == "") return;
            if (txtTenLoaiPhong.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn loại phòng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"Bạn có muốn xóa loại phòng {macu} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Delete From LoaiPhong Where TenLoaiPhong = N'{macu}'";
            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Xóa loại phòng {txtTenLoaiPhong.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenLoaiPhong.Text = "";
            txtDonGia.Text = "";
            txtTenLoaiPhong.Focus();
        }

        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) //Chỉ cho phép nhập số tự nhiên
            {
                e.Handled = true;
            }
        }

        private void cmdXuatExcel_Click(object sender, EventArgs e)
        {
            Public.XuatFileExcel(dgDanhSach, "LoaiPhong");
        }
    }
}
