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
    public partial class frmDoiMK : Form
    {
        string sql;
        public frmDoiMK()
        {
            InitializeComponent();
        }


        private void cmdHuyBo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmDoiMK_Load(object sender, EventArgs e)
        {
            sql = "Select TenDangNhap, MatKhau From NhanVien";
            Public.LayDuLieu(sql);
        }


        private void cmdDoiMK_Click(object sender, EventArgs e)
        {
            if (txtTenDangNhap.Text == "" || txtMatKhauCu.Text == "" || txtMatKhauMoi.Text == "")
            {
                MessageBox.Show("Không được để trống các ô nhập liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenDangNhap.Focus();
                return;
            }
            sql = $"Update NhanVien SET MatKhau='{txtMatKhauMoi.Text}' WHERE TenDangNhap='{txtTenDangNhap.Text}' AND MatKhau='{txtMatKhauCu.Text}'";
            if (Public.ThucHienSQL(sql) == true)
            {
                txtTenDangNhap.Text = "";
                txtMatKhauCu.Text = "";
                txtMatKhauMoi.Text = "";
                txtTenDangNhap.Focus();
                MessageBox.Show("Đôi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Public.LayDuLieu(sql);
            }

        }
    }
}
