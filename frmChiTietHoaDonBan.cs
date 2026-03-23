using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanKaraoke
{
    public partial class frmChiTietHoaDonBan : Form
    {
        int IDHoaDon;
        string TenPhong;
        DataGridViewRow row;
        int IDMatHang, DonGia;

        public frmChiTietHoaDonBan(int IDHoaDon, string tenPhong, DataGridViewRow row)
        {
            InitializeComponent();
            this.IDHoaDon = IDHoaDon;
            this.TenPhong = tenPhong;
            this.row = row;
        }

        private void cmdX_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmChiTietHoaDonBan_Load(object sender, EventArgs e)
        {
            txtSLYC.Focus();
            lblTenMatHangYC.Text = $@"Mặt hàng yêu cầu: {row.Cells["TenMatHang"].Value} - [ {row.Cells["TenDVT"].Value} ]";
            lblTenPhong.Text = TenPhong;
            IDMatHang = int.Parse(row.Cells[0].Value.ToString());
            DonGia = int.Parse(row.Cells[3].Value.ToString());
            //MessageBox.Show($@"IDMatHang: {row.Cells[0].Value}, {row.Cells[3].Value}");
        }

        private void txtSLYC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) //Chỉ cho phép nhập số tự nhiên
            {
                e.Handled = true;
            }
        }

        private void cmdXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                int slyc = int.Parse(txtSLYC.Text);
                if (slyc == 0)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSLYC.Focus();
                }
            }
            catch 
            {
                MessageBox.Show("Giá trị không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (ktTrungIDMatHang() == true)
            {
                if (Public.ThucHienSQL($@"Update ChiTietHoaDonBan set SoLuong = SoLuong + '{txtSLYC.Text}' where IDHoaDon = '{IDHoaDon}' And IDMatHang = '{IDMatHang}'") == true)
                {
                    MessageBox.Show("Mặt hàng đã được yêu cầu trước đó, thêm số lượng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Dispose();
                }
            }
            else
            {
                Public.sql = $@"Insert into ChiTietHoaDonBan(IDHoaDon, IDMatHang, SoLuong, DonGiaNhap) 
                    Values ('{IDHoaDon}', '{IDMatHang}', '{txtSLYC.Text}', '{DonGia}')";
                
                if (Public.ThucHienSQL(Public.sql) == true)
                {
                    MessageBox.Show("Yêu cầu mặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Dispose();
                    
                }
            }
        }

        bool ktTrungIDMatHang()
        {
            Public.sql = $"Select IDHoaDon, IDMatHang From ChiTietHoaDonBan where IDHoaDon = '{IDHoaDon}' And IDMatHang = '{IDMatHang}'";
            DataTable dt = Public.LayDuLieu(Public.sql);
            if (dt.Rows.Count > 0) return true;
            else return false;
        }
    }
}
