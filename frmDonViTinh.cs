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
    public partial class frmDonViTinh : Form
    {
        private DataGridViewCellMouseEventArgs vt;
        private string macu;

        public frmDonViTinh()
        {
            InitializeComponent();
        }


        void LayNguon()
        {
            Public.sql = $"Select * From DonViTinh";
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        private void frmDonViTinh_Load(object sender, EventArgs e)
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
                vt = e;
                DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                txtDonViTinh.Text = row.Cells[1].Value.ToString();
                macu = txtDonViTinh.Text;
            }
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {
            if (txtDonViTinh.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDonViTinh.Focus(); return;
            }

            if (Public.ktTrungMa("TenDVT", "DonViTinh", true, txtDonViTinh.Text, macu) == true)
            {
                MessageBox.Show("Đơn vị tính đã tồn tại!", "Thông báo" ,MessageBoxButtons.OK, MessageBoxIcon.Error); txtDonViTinh.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn thêm đơn vị tính {txtDonViTinh.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Insert Into DonViTinh(TenDVT, NguoiTao) VALUES (N'{txtDonViTinh.Text}', N'{Public.TenDangNhap}')";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Thêm đơn vị tính {txtDonViTinh.Text} thành công!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                LayNguon();
            }
            txtDonViTinh.Text = "";
            txtDonViTinh.Focus();
        }

        private void cmdCapNhat_Click(object sender, EventArgs e)
        {
            if (macu == "") return;
            if (txtDonViTinh.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn đơn vị tính cần sửa", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDonViTinh.Focus(); return;
            }
            if (Public.ktTrungMa("TenDVT", "DonViTinh", false, txtDonViTinh.Text, macu) == true)
            {
                MessageBox.Show("Đơn vị tính đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); txtDonViTinh.Focus(); return;
            }
            if (MessageBox.Show($"Bạn có muốn cập nhật đơn vị tính {macu} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Update DonViTinh set TenDVT=N'{txtDonViTinh.Text}', NguoiCapNhat = N'{Public.TenDangNhap}', NgayCapNhat = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where TenDVT=N'{macu}'";
            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Cập nhật đơn vị tính {macu} thành {txtDonViTinh.Text} thành công!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                LayNguon();
            }
            txtDonViTinh.Text = "";
            txtDonViTinh.Focus();
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (macu == "") return;
            if (txtDonViTinh.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn đơn vị tính cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"Bạn có muốn xóa đơn vị tính {macu} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Delete From DonViTinh Where TenDVT = N'{macu}'";
            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Xóa đơn vị tính {txtDonViTinh.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
            }
            txtDonViTinh.Text = "";
            txtDonViTinh.Focus();
        }

        public void XuatExcel(DataTable dataTable, string sheetName, string title)
        {
            Microsoft.Office.Interop.Excel.Application oExcel = new Microsoft.Office.Interop.Excel.Application();
        }

        private void cmdXuatExcel_Click(object sender, EventArgs e)
        {
            Public.XuatFileExcel(dgDanhSach, "DonViTinh");
        }
    }
}
