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
    public partial class MDIQLKaraoke : Form
    {
        bool ktDangXuat = false;
        public MDIQLKaraoke()
        {
            InitializeComponent();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ktDangXuat = true;
                this.Close();
                frmDangNhap frm = new frmDangNhap();
                frm.Show();
            } 
        }

        private void MDIQLSV_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ktDangXuat == false)
            {
                if (MessageBox.Show("Bạn có muốn kết thúc chương trình không?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void mnuKetThuc_Click(object sender, EventArgs e)
        {
            ktDangXuat = false;
            this.Close();
        }

        private void mnuDoiMK_Click(object sender, EventArgs e)
        {
            frmDoiMK frm = new frmDoiMK();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuQuanLyTK_Click(object sender, EventArgs e)
        {
            frmQLNhanVien frm = new frmQLNhanVien();
            frm.MdiParent = this;
            frm.Show();
        }


        private void mnuDonViTinh_Click(object sender, EventArgs e)
        {
            frmDonViTinh frm = new frmDonViTinh();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuMatHang_Click(object sender, EventArgs e)
        {
            frmMatHang frm = new frmMatHang();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuNhaCungCap_Click(object sender, EventArgs e)
        {
            frmNhaCungCap frm = new frmNhaCungCap();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuTKDoanhThu_Click(object sender, EventArgs e)
        {
            frmThongKeDoanhThu frm = new frmThongKeDoanhThu();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuLoaiPhong_Click(object sender, EventArgs e)
        {
            frmLoaiPhong frm = new frmLoaiPhong();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuPhong_Click(object sender, EventArgs e)
        {
            frmPhong frm = new frmPhong();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuHoaDonNhap_Click(object sender, EventArgs e)
        {
            frmNhapHang frm = new frmNhapHang();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuSDDichVu_Click(object sender, EventArgs e)
        {
            frmQuanLySDPhong frm = new frmQuanLySDPhong();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuGiaoDich_Click(object sender, EventArgs e)
        {
            frmGiaoDich frm = new frmGiaoDich();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuCongNo_Click(object sender, EventArgs e)
        {
            frmCongNo frm = new frmCongNo();
            frm.MdiParent = this;
            frm.Show();
        }

        private void MDIQLKaraoke_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (ktDangXuat == false)
            {
                Application.Exit();
            }
        }

        private void mnuTKTonKho_Click(object sender, EventArgs e)
        {
            frmTKTonKho frm = new frmTKTonKho();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
