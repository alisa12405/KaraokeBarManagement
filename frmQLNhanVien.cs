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
    public partial class frmQLNhanVien : Form
    {
        bool ktThem;
        string macu = "";
        DataGridViewCellMouseEventArgs vt;
        string f0 = "NhanVien", f1 = "TenDangNhap", f2 = "HoTen", f3 = "MatKhau";


        public frmQLNhanVien()
        {
            InitializeComponent();
        }

        private void cmdKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmQLTaiKhoan_Load(object sender, EventArgs e)
        {
            KhoaMo(true);
            LayNguon();
        }

        void LayNguon()
        {
            Public.GanNguonDataGridView(dgDanhSach, "Select TenDangNhap, HoTen, MatKhau, SDT, DiaChi From " + f0 + " Order By " + f1);
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {
            ktThem = true;
            KhoaMo(false);
            XoaTrang();
            ctl1.Focus();
        }

        private void dgDanhSach_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
               if (dgDanhSach.Rows.Count <= 0) return;
               if (e == null) return;
               if (e.RowIndex >= 0)
                {
                    vt = e;
                    DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                    ctl1.Text = row.Cells[0].Value.ToString();
                    ctl2.Text = row.Cells[1].Value.ToString();
                    ctl3.Text = row.Cells[2].Value.ToString();
                    txtSDT.Text = row.Cells[3].Value.ToString();
                    txtDiaChi.Text = row.Cells[4].Value.ToString();
                    macu = ctl1.Text;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK);
            }
        }

        private void cmdSua_Click(object sender, EventArgs e)
        {
            if (ctl1.Text == "") return;
            ktThem = false;
            macu = ctl1.Text;
            KhoaMo(false);
            if (macu.ToUpper().Equals("ADMIN") == true)
            {
                ctl1.ReadOnly = true;
                ctl2.Focus();
            }
            else
            {
                ctl1.Focus();
            }

        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (ctl1.Text == "") return;
            macu = ctl1.Text;
            if (macu.ToUpper().Equals("ADMIN") == true)
            {
                MessageBox.Show("Bạn không được phép xóa tài khoản này", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ctl1.Focus();
                return;
            }
            if (MessageBox.Show("Bạn có muốn xóa tài khoản đang chọn không?", "Thông Báo"
                , MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Public.sql = "Delete from " + f0 + " Where " + f1 + "='" + macu + "'";
                if (Public.ThucHienSQL(Public.sql) == true)
                {
                    MessageBox.Show("Thực hiện xóa thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaTrang();
                    LayNguon();
                }
            }
        }

        private void cmdKhong_Click(object sender, EventArgs e)
        {
            try
            {
                XoaTrang();
                KhoaMo(true);
                dgDanhSach_CellMouseClick(sender, vt);
            }
            catch (Exception ex) { Console.WriteLine("Error : " + ex.Message.ToString()); }
        }

        private void txtSDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) || !char.IsControl(e.KeyChar) && txtSDT.Text.Length > 9) //Chỉ cho phép nhập số tự nhiên
            {
                e.Handled = true;
            }
        }

        private void cmdGhi_Click(object sender, EventArgs e)
        {
            if (ctl1.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập tên đăng nhập.", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ctl1.Focus();
                return;
            }
            if (ctl2.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập họ tên.", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ctl2.Focus();
                return;
            }
            if (ctl3.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu.", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ctl3.Focus();
                return;
            }
            if (txtSDT.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu.", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return;
            }
            if (txtDiaChi.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập mật khẩu.", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiaChi.Focus();
                return;
            }

            if (Public.ktTrungMa(f1, f0, ktThem, ctl1.Text, macu) == true)
            {
                MessageBox.Show("Bạn cập nhật tài khoản trùng với tài khoản đã tồn tại.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ctl1.Focus();
                return;
            }
            if (MessageBox.Show("Bạn có muốn cập nhật tài khoản không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (ktThem == true)
                {
                    Public.sql = $"Insert into {f0}({f1}, {f2}, {f3}, SDT, DiaChi) values ('{ctl1.Text}', N'{ctl2.Text}', '{ctl3.Text}', '{txtSDT.Text}', N'{txtDiaChi.Text}')";
                }
                else
                {
                    Public.sql = $"Update {f0} set {f1} = '{ctl1.Text}', {f2} = N'{ctl2.Text}', {f3} = '{ctl3.Text}', SDT = '{txtSDT.Text}', DiaChi = N'{txtDiaChi.Text}'" +
                        $" where {f1} = '{macu}'";
                }
                if (Public.ThucHienSQL(Public.sql) == true)
                {
                    MessageBox.Show("Bạn cập nhật tài khoản thành công.", "Thông báo",
                         MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaTrang();
                    KhoaMo(true);
                    LayNguon();
                    try
                    {
                        dgDanhSach_CellMouseClick(sender, vt);
                    }
                    catch (Exception ex) { Console.WriteLine("Error : " + ex.Message.ToString()); }
                }
            }
        }

        void KhoaMo(bool b)
        {
            dgDanhSach.Enabled = b;
            ctl1.ReadOnly = b; ctl2.ReadOnly = b; ctl3.ReadOnly = b; txtSDT.ReadOnly = b; txtDiaChi.ReadOnly = b;
            cmdThem.Enabled = b; cmdSua.Enabled = b;
            cmdXoa.Enabled = b; cmdKetThuc.Enabled = b;
            cmdGhi.Enabled = !b; cmdKhong.Enabled = !b;
        }

        void XoaTrang()
        {
            ctl1.Text = ""; ctl2.Text = ""; ctl3.Text = ""; txtSDT.Text = ""; txtDiaChi.Text = "";
        }
    }
}
