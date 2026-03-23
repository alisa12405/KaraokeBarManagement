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
    public partial class frmNhaCungCap : Form
    {
        public frmNhaCungCap()
        {
            InitializeComponent();
        }

        string macu;

        void LayNguon()
        {
            Public.sql = $"Select IDNCC, TenNCC, SDT, DiaChi, Email From NhaCungCap";
            Public.GanNguonDataGridView(dgDanhSach,Public.sql);
        }

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            LayNguon();
        }

        private void dgDanhSach_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgDanhSach.RowCount <= 0) return;
            if (e == null) return;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                txtTenNCC.Text = row.Cells[1].Value.ToString();
                txtSDT.Text = row.Cells[2].Value.ToString();
                txtDiaChi.Text = row.Cells[3].Value.ToString();
                txtEmail.Text = row.Cells[4].Value.ToString();
                macu = txtTenNCC.Text;
            }
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) || !char.IsControl(e.KeyChar) && txtSDT.Text.Length > 9) //Chỉ cho phép nhập số tự nhiên
            {
                e.Handled = true;
            }
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {
            if (txtTenNCC.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenNCC.Focus(); return;
            }
            else if (txtSDT.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDT.Focus(); return;
            }
            else if (txtDiaChi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn loại phòng", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDiaChi.Focus();
                return;
            }
            else if (txtEmail.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus(); return;
            }

                if (Public.ktTrungMa("TenNCC", "NhaCungCap", true, txtTenNCC.Text, macu) == true)
            {
                MessageBox.Show("Nhà cung cấp đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); txtTenNCC.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn thêm nhà cung cấp {txtTenNCC.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Insert Into NhaCungCap(TenNCC, SDT, DiaChi, Email, NguoiTao) " +
                $"VALUES (N'{txtTenNCC.Text}', '{txtSDT.Text}', N'{txtDiaChi.Text}', '{txtEmail.Text}', N'{Public.TenDangNhap}')";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Thêm nhà cung cấp {txtTenNCC.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenNCC.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtEmail.Text = "";
            txtTenNCC.Focus();
        }

        private void cmdCapNhat_Click(object sender, EventArgs e)
        {
            if (txtTenNCC.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenNCC.Focus(); return;
            }
            else if (txtSDT.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSDT.Focus(); return;
            }
            else if (txtDiaChi.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn loại phòng", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDiaChi.Focus();
                return;
            }
            else if (txtEmail.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtEmail.Focus(); return;
            }

            if (Public.ktTrungMa("TenNCC", "NhaCungCap", false, txtTenNCC.Text, macu) == true)
            {
                MessageBox.Show("Nhà cung cấp đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); txtTenNCC.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn cập nhật nhà cung cấp {macu} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"update NhaCungCap set TenNCC = N'{txtTenNCC.Text}', SDT = '{txtSDT.Text}', DiaChi = N'{txtDiaChi.Text}', Email = '{txtEmail.Text}'," +
                $" NguoiCapNhat = N'{Public.TenDangNhap}', NgayCapNhat = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where TenNCC = N'{macu}'";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Cập nhật nhà cung cấp {txtTenNCC.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenNCC.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtEmail.Text = "";
            txtTenNCC.Focus();
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (macu == "") return;
            if (txtTenNCC.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn nhà cung cấp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"Bạn có muốn xóa nhà cung cấp {macu} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Delete From NhaCungCap Where TenNCC = N'{macu}'";
            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Xóa nhà cung cấp {txtTenNCC.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtTenNCC.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
            txtEmail.Text = "";
            txtTenNCC.Focus();
        }
    }
}
