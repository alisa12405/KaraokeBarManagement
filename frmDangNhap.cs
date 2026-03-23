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
    public partial class frmDangNhap : Form
    {
        public frmDangNhap()
        {
            InitializeComponent();
        }
        
        private void cmdDangNhap_Click(object sender, EventArgs e)
        {
            string un = txtTaiKhoan.Text.Trim();
            string pw = txtMatKhau.Text.Trim();
            string sql = "Select * from NhanVien Where TenDangNhap='" + un + "' and MatKhau='" + pw + "'";
            DataTable daTaiKhoan = Public.LayDuLieu(sql);
            if (daTaiKhoan.Rows.Count > 0 )
            {
                Public.TenDangNhap = daTaiKhoan.Rows[0]["TenDangNhap"].ToString();
                Public.MatKhau = daTaiKhoan.Rows[0]["MatKhau"].ToString();
                Public.HoTen = daTaiKhoan.Rows[0]["HoTen"].ToString();
                
                if (chkLuuMK.Checked == true)
                {
                    Properties.Settings.Default.UName = txtTaiKhoan.Text;
                    Properties.Settings.Default.PWord = txtMatKhau.Text;
                    Properties.Settings.Default.SaveUS = true;
                }
                else
                {
                    Properties.Settings.Default.UName = "";
                    Properties.Settings.Default.PWord = "";
                    Properties.Settings.Default.SaveUS = false;
                }
                Properties.Settings.Default.Save();
                this.Hide();
                MDIQLKaraoke frm = new MDIQLKaraoke();
                frm.Show();
            }

            else
            {
                MessageBox.Show("Bạn nhập sai tên tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTaiKhoan.Focus();
            }


        }

        private void cmdThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            txtTaiKhoan.Text = Properties.Settings.Default.UName;
            txtMatKhau.Text = Properties.Settings.Default.PWord;
            chkLuuMK.Checked = Properties.Settings.Default.SaveUS;
        }

        private void lblHideShow_MouseDown(object sender, MouseEventArgs e)
        {
            txtMatKhau.PasswordChar = '\0';
        }

        private void lblHideShow_MouseUp(object sender, MouseEventArgs e)
        {
            txtMatKhau.PasswordChar = '*';
        }

        private void txtMatKhau_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                cmdDangNhap_Click(sender, e);
            }
        }
    }
}
