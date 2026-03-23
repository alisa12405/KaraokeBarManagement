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
    public partial class frmChiTietHoaDonNhap : Form
    {
        int IDHoaDon;
        byte DaNhap;
        string macu;
        public frmChiTietHoaDonNhap(int IDHoaDon, byte DaNhap)
        {
            InitializeComponent();
            this.IDHoaDon = IDHoaDon;
            this.DaNhap = DaNhap;
        }

        void GanNguon()
        {
            Public.sql = $@"Select ChiTietHoaDonNhap.IDHoaDon, MatHang.TenMatHang, DonViTinh.TenDVT, ChiTietHoaDonNhap.IDMatHang, SoLuong, DonGia, SoLuong * DonGia AS ThanhTien 
                    From ChiTietHoaDonNhap inner join MatHang on MatHang.IDMatHang = ChiTietHoaDonNhap.IDMatHang inner join DonViTinh on MatHang.DVT = DonViTinh.IDMatHang 
                    where IDHoaDon = '{IDHoaDon}'";
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        void GanNguonCBO()
        {
            Public.sql = $"Select DVT, TenMatHang + ' - [' + DonViTinh.TenDVT + ']' AS HienThi, isDichVu, MatHang.IDMatHang " +
                        $"From MatHang Inner join DonViTinh on MatHang.DVT = DonViTinh.IDMatHang";
            cboMatHang.DataSource = Public.LayDuLieu(Public.sql);
            cboMatHang.DisplayMember = "HienThi";
            cboMatHang.ValueMember = "MatHang.IDMatHang";
        }

        private void frmChiTietHoaDonNhap_Load(object sender, EventArgs e)
        {
            GanNguonCBO();
            GanNguon();
            lblTong.Text = $"Danh sách có {dgDanhSach.RowCount} dòng.";
            lblTongTien.Text = $"Thành tiền: {TongThanhTien(dgDanhSach, 6)}";
            cboMatHang.SelectedIndex = -1;
            dgDanhSach.ClearSelection();
            dgDanhSach.Columns["IDHoaDon"].Visible = false;
            dgDanhSach.Columns["IDMatHang"].Visible = false;

            if (DaNhap == 1)
            {
                txtDonGia.Enabled = false;
                txtSL.Enabled = false;
                cmdThem.Enabled = false;
                cmdXoa.Enabled = false;
                rbtNhapHang.Checked = true;
                txtThanhToan.Text = "Đã thanh toán.";
                txtThanhToan.Enabled = false;
                cboMatHang.Enabled = false;
            }
        }

        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) //Chỉ cho phép nhập số tự nhiên
            {
                e.Handled = true;
            }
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
                    cboMatHang.SelectedValue = int.Parse(row.Cells[3].Value.ToString());
                    txtDonGia.Text = row.Cells[5].Value.ToString();
                    txtSL.Text = row.Cells[4].Value.ToString();
                    macu = row.Cells[3].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK);
            }
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {
            if (cboMatHang.SelectedIndex == -1)
            {
                MessageBox.Show("Bạn chưa chọn mặt hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtDonGia.Text == "" || txtSL.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDonGia.Focus();
                return;
            }

            if (MessageBox.Show("Bạn có muốn thêm mặt hàng mới không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (macu != cboMatHang.SelectedValue.ToString())
                {
                    Public.sql = $@"insert into ChiTietHoaDonNhap(IDHoaDon, IDMatHang, SoLuong, DonGia) 
                    values ('{IDHoaDon}', '{cboMatHang.SelectedValue}', '{txtSL.Text}', '{txtDonGia.Text}')";

                    if (Public.ThucHienSQL(Public.sql) == true)
                    {
                        MessageBox.Show("Thêm mặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        GanNguon();
                        cboMatHang.SelectedIndex = -1;
                        txtDonGia.Text = "";
                        txtSL.Text = "";
                    }
                }
                else
                {
                    Public.sql = $@"Update ChiTietHoaDonNhap set SoLuong = {txtSL.Text}, DonGia = {txtDonGia.Text} where IDMatHang = {cboMatHang.SelectedValue}";

                    if (Public.ThucHienSQL(Public.sql) == true)
                    {
                        MessageBox.Show("Mặt hàng đã tồn tại, cập nhật lại số lượng và đơn giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        GanNguon();
                        cboMatHang.SelectedIndex = -1;
                        txtDonGia.Text = "";
                        txtSL.Text = "";
                    }
                }
                lblTongTien.Text = $"Thành tiền: {TongThanhTien(dgDanhSach, 6)}";

            }
        }


        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (dgDanhSach.Rows.Count < 0)
            {
                MessageBox.Show("Bạn chưa chọn phiếu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (MessageBox.Show("Bạn có muốn xóa mặt hàng không?", "Thông báo", MessageBoxButtons.YesNo,MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Public.sql = $@"delete from ChiTietHoaDonNhap where IDMatHang = '{macu}'";

                    if (Public.ThucHienSQL(Public.sql) == true)
                    {
                        MessageBox.Show("Xoá mặt hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        GanNguon();
                        cboMatHang.SelectedIndex = -1;
                        txtDonGia.Text = "";
                        txtSL.Text = "";
                    }
                }
            }
            lblTongTien.Text = $"Thành tiền: {TongThanhTien(dgDanhSach, 6)}";
        }


        private void rbtYeuCau_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtYeuCau.Checked == true)
            {
                txtThanhToan.Enabled = false;
                txtThanhToan.Text = "0";
            }
        }

        private void cmdXacNhan_Click(object sender, EventArgs e)
        {
            if (rbtNhapHang.Checked == true && txtThanhToan.Text == "Đã thanh toán.")
            {
                this.Close();
                return;
            }
            if (rbtYeuCau.Checked == true)
            {
                if (MessageBox.Show("Xác nhận chi tiết hóa đơn này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Public.sql = $@"Update HoaDonNhap set ThanhTien = '{TongThanhTien(dgDanhSach, 6)}' where IDHoaDon = {IDHoaDon}";
                    if (Public.ThucHienSQL(Public.sql) == true)
                    {
                        MessageBox.Show("Xác nhận nhập hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Dispose();
                    }
                }
            }
            else if (rbtNhapHang.Checked == true)
            {
                if (MessageBox.Show("Xác nhận chi tiết hóa đơn này?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Public.sql = $@"Update HoaDonNhap set DaNhap = '1', ThanhTien = '{TongThanhTien(dgDanhSach, 6)}', TienThanhToan = '{txtThanhToan.Text}' where IDHoaDon = {IDHoaDon}";
                    if (Public.ThucHienSQL(Public.sql) == true)
                    {
                        MessageBox.Show("Nhập hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        this.Dispose();
                    }
                }
            }
            
        }

        int TongThanhTien(DataGridView dgName, int columnName)
        {
            int sum = 0;
            foreach (DataGridViewRow row in dgName.Rows)
            {
                // Bỏ qua dòng mới nếu có (dòng trống cuối cùng trong DataGridView)
                if (row.IsNewRow) continue;

                // Lấy giá trị từ cột và kiểm tra nếu là số nguyên
                if (row.Cells[columnName].Value != null && int.TryParse(row.Cells[columnName].Value.ToString(), out int value))
                {
                    sum += value; // Cộng giá trị vào tổng
                }
            }
            return sum;
        }

        private void rbtNhapHang_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtNhapHang.Checked == true)
            {
                txtThanhToan.Enabled = true;
                txtThanhToan.Clear();
                txtThanhToan.Focus();
            }
        }
    }
}
