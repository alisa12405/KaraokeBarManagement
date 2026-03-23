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
    public partial class frmNhapHang : Form
    {
        public frmNhapHang()
        {
            InitializeComponent();
        }

        string macu;
        


        void LayNguon()
        {
            Public.sql = $"Select IDHoaDon, NgayNhap, NhaCungCap.IDNCC,  Case when DaNhap = 0 Then N'Yêu cầu' when DaNhap = 1 then N'Đã nhập' end as TrangThai, " +
                $" NhaCungCap.TenNCC, NhanVienNhap, DaNhap ,TienThanhToan, ThanhTien " +
                $"From HoaDonNhap inner join NhaCungCap on HoaDonNhap.IDNCC = NhaCungCap.IDNCC ";
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
            lblTong.Text = $"Danh sách có {dgDanhSach.RowCount} dòng. Click đúp vào các phiếu để xem chi tiết hóa đơn.";
        }

        void LayNguonCBO()
        {
            Public.sql = $"Select HoTen, TenDangNhap From NhanVien";
            cboNhanVien.DataSource = Public.LayDuLieu(Public.sql);
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "HoTen";

            Public.sql = $"Select TenNCC, IDNCC From NhaCungCap";
            cboNCC.DataSource = Public.LayDuLieu(Public.sql);
            cboNCC.DisplayMember = "TenNCC";
            cboNCC.ValueMember = "IDNCC";
        }

        public void frmNhapHang_Load(object sender, EventArgs e)
        {
            LayNguon();
            LayNguonCBO();
            cboNhanVien.SelectedIndex = -1;
            cboNCC.SelectedIndex = -1;
            dgDanhSach.Columns["NhanVienNhap"].Visible = false;
            dgDanhSach.Columns["IDNCC"].Visible = false;
            dgDanhSach.Columns["DaNhap"].Visible = false;
            dtpNgayNhap.Value = DateTime.Now;
        }

        private void dgDanhSach_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgDanhSach.RowCount <= 0) return;
                if (e == null) return;
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                    dtpNgayNhap.Value = DateTime.Parse(row.Cells[1].Value.ToString());
                    cboNCC.SelectedValue = int.Parse(row.Cells[2].Value.ToString());
                    cboNhanVien.SelectedValue = row.Cells[5].Value.ToString();
                    macu = row.Cells[0].Value.ToString();
                    //foreach (DataGridViewCell cell in row.Cells)
                    //{
                        //MessageBox.Show($"Cột: {cell.OwningColumn.Name}, Giá trị: {cell.Value}");
                    //}
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK);
            }
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {

            if (cboNhanVien.SelectedIndex == -1 || cboNCC.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có muốn thêm phiếu hóa đơn mới không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {

                Public.sql = $"Insert into HoaDonNhap(NhanVienNhap, IDNCC, NgayNhap, NguoiTao) values (N'{cboNhanVien.SelectedValue}', '{cboNCC.SelectedValue}', " +
                    $"'{dtpNgayNhap.Value}', '{Public.TenDangNhap}')";

                if (Public.ThucHienSQL(Public.sql) == true)
                {
                    MessageBox.Show("Thêm phiếu hóa đơn thành công. Vui lòng click đúp vào phiếu hóa đơn để thêm chi tiết hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LayNguon();
                    LayNguonCBO();
                    cboNCC.SelectedIndex = -1;
                    cboNhanVien.SelectedIndex = -1;
                }
            }
        }

        private void cmdCapNhat_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedIndex == -1 || cboNCC.SelectedIndex == -1)
            {
                MessageBox.Show("Chưa chọn đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có cập nhật phiếu hóa đơn không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Public.sql = $@"Update HoaDonNhap set NhanVienNhap = N'{cboNhanVien.SelectedValue}', IDNCC = '{cboNCC.SelectedValue}', NgayNhap = '{dtpNgayNhap.Value}'," +
                    $" NgayCapNhat = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', NguoiCapNhat = '{Public.TenDangNhap}' where IDHoaDon = '{macu}'";

                if (Public.ThucHienSQL(Public.sql) == true)
                {
                    MessageBox.Show("Cập nhật phiếu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LayNguon();
                    LayNguonCBO();
                    cboNCC.SelectedIndex = -1;
                    cboNhanVien.SelectedIndex = -1;
                }
            }
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn xóa phiếu hóa đơn đang chọn không?", "Thông báo", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Public.sql = $"Delete from HoaDonNhap where IDHoaDon = '{macu}'";

                if (Public.ThucHienSQL(Public.sql) == true)
                {
                    MessageBox.Show("Xóa phiếu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LayNguon();
                    LayNguonCBO();
                    cboNCC.SelectedIndex = -1;
                    cboNhanVien.SelectedIndex = -1;
                }
            }
        }

        private void dgDanhSach_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            try
            {
                if (dgDanhSach.RowCount <= 0) return;
                if (e == null) return;
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                    new frmChiTietHoaDonNhap(int.Parse(row.Cells[0].Value.ToString()), byte.Parse(row.Cells["DaNhap"].Value.ToString())).Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK);
            }
        }

        private void cmdLamMoi_Click(object sender, EventArgs e)
        {
            LayNguon();
        }

        private void dgDanhSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
