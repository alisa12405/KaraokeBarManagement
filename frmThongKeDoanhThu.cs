using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanKaraoke
{
    public partial class frmThongKeDoanhThu : Form
    {
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }


        private void rbtDichVu_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtTatCa.Checked == true)
            {
                cboLayGiaTri.Enabled = false;
                cboLayGiaTri.SelectedIndex = -1;
            }
            else
            {
                cboLayGiaTri.Enabled = true;

                if (rbtMatHang.Checked == true)
                {
                    Public.sql = $"Select DVT, TenMatHang + ' - [' + DonViTinh.TenDVT + ']' AS HienThi, isDichVu, MatHang.IDMatHang " +
                        $"From MatHang Inner join DonViTinh on MatHang.DVT = DonViTinh.IDMatHang where isDichVu = 0";
                    cboLayGiaTri.DataSource = Public.LayDuLieu(Public.sql);
                    cboLayGiaTri.DisplayMember = "HienThi";
                    cboLayGiaTri.ValueMember = "MatHang.IDMatHang";
                }
                
                if (rbtDichVu.Checked == true)
                {
                    Public.sql = $"Select DVT, TenMatHang + ' - [' + DonViTinh.TenDVT + ']' AS HienThi, isDichVu, MatHang.IDMatHang " +
                        $"From MatHang Inner join DonViTinh on MatHang.DVT = DonViTinh.IDMatHang where isDichVu = 1";
                    cboLayGiaTri.DataSource = Public.LayDuLieu(Public.sql);
                    cboLayGiaTri.DisplayMember = "HienThi";
                    cboLayGiaTri.ValueMember = "MatHang.IDMatHang";
                }

                if (rbtPhong.Checked == true)
                {
                    Public.sql = $"Select TenPhong + ' - [' + LoaiPhong.TenLoaiPhong + ']' AS HienThi, SucChua, TrangThai, IDPhong  " +
                        $"From Phong Inner join LoaiPhong on Phong.IDLoaiPhong = LoaiPhong.IDLoaiPhong";
                    cboLayGiaTri.DataSource = Public.LayDuLieu(Public.sql);
                    cboLayGiaTri.DisplayMember = "HienThi";
                    cboLayGiaTri.ValueMember = "IDPhong";
                }
                cboLayGiaTri.SelectedIndex = -1;
            }
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            

            dtpTuNgay.Value = DateTime.Now;
            dtpDenNgay.Value = DateTime.Now;

        }

        private void dtpTuNgay_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cmdThongKe_Click(object sender, EventArgs e)
        {
            if (rbtPhong.Checked == true)
            {
                LayNguonPhong();
                #region HienThiDG
                dgDanhSach.Columns["NgayGD"].HeaderText = "Ngày giao dịch";
                dgDanhSach.Columns["NgayGD"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["MatHang"].HeaderText = "Mặt hàng";
                dgDanhSach.Columns["MatHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DVT"].HeaderText = "ĐVT";
                dgDanhSach.Columns["DVT"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DonGia"].HeaderText = "Đơn giá";
                dgDanhSach.Columns["DonGia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["SL"].HeaderText = "Số lượng";
                dgDanhSach.Columns["SL"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgDanhSach.Columns["ThanhTien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                #endregion
                cboLayGiaTri.SelectedIndex = -1;
                return;
            }

            if (rbtDichVu.Checked == true)
            {
                LayNguonDichVu();
                #region HienThiDG
                dgDanhSach.Columns["NgayGD"].HeaderText = "Ngày giao dịch";
                dgDanhSach.Columns["NgayGD"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["MatHang"].HeaderText = "Mặt hàng";
                dgDanhSach.Columns["MatHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DVT"].HeaderText = "ĐVT";
                dgDanhSach.Columns["DVT"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DonGia"].HeaderText = "Đơn giá";
                dgDanhSach.Columns["DonGia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["SL"].HeaderText = "Số lượng";
                dgDanhSach.Columns["SL"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgDanhSach.Columns["ThanhTien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                #endregion
                cboLayGiaTri.SelectedIndex = -1;
                return;
            }

            if (rbtMatHang.Checked == true)
            {
                LayNguonMatHang();
                #region HienThiDG
                dgDanhSach.Columns["NgayGD"].HeaderText = "Ngày giao dịch";
                dgDanhSach.Columns["NgayGD"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["MatHang"].HeaderText = "Mặt hàng";
                dgDanhSach.Columns["MatHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DVT"].HeaderText = "ĐVT";
                dgDanhSach.Columns["DVT"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DonGia"].HeaderText = "Đơn giá";
                dgDanhSach.Columns["DonGia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["SL"].HeaderText = "Số lượng";
                dgDanhSach.Columns["SL"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgDanhSach.Columns["ThanhTien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                #endregion
                cboLayGiaTri.SelectedIndex = -1;
                return;
            }
            if (rbtTatCa.Checked == true)
            {
                LayNguonToanBo();
                #region HienThiDG
                dgDanhSach.Columns["NgayGD"].HeaderText = "Ngày giao dịch";
                dgDanhSach.Columns["NgayGD"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["MatHang"].HeaderText = "Mặt hàng";
                dgDanhSach.Columns["MatHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DVT"].HeaderText = "ĐVT";
                dgDanhSach.Columns["DVT"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["DonGia"].HeaderText = "Đơn giá";
                dgDanhSach.Columns["DonGia"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["SL"].HeaderText = "Số lượng";
                dgDanhSach.Columns["SL"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgDanhSach.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgDanhSach.Columns["ThanhTien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                #endregion
                return;
            }
            
        }

        private void LayNguonToanBo()
        {
            Public.sql = $@"Select 
                TGBatDau As NgayGD,
                TenPhong As MatHang,
                N'Giờ' As DVT,
                DonGiaPhong As DonGia, 
                CAST(ROUND(DATEDIFF(SECOND, TGBatDau, TGKetThuc) / 3600.0, 1) As numeric(10,1)) As SL,
                CAST(ROUND(DATEDIFF(SECOND, TGBatDau, TGKetThuc) / 3600.0, 1) As numeric(10,1)) * DonGia As ThanhTien 
                From HoaDonBanHang 
                inner join Phong on HoaDonBanHang.IDPhong = Phong.IDPhong 
                inner join LoaiPhong on LoaiPhong.IDLoaiPhong = Phong.IDLoaiPhong 
                where TGKetThuc is not null And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')
            UNION All
            Select
                TGBatDau As NgayGD,
                TenMatHang As MatHang,
                TenDVT As DVT,
                ChiTietHoaDonBan.DonGiaNhap As DonGia,
                ChiTietHoaDonBan.SoLuong As SL,
                ChiTietHoaDonBan.DonGiaNhap * ChiTietHoaDonBan.SoLuong As ThanhTien
                From ChiTietHoaDonBan
                inner join HoaDonBanHang on HoaDonBanHang.IDHoaDon = ChiTietHoaDonBan.IDHoaDon
                inner join MatHang on ChiTietHoaDonBan.IDMatHang = MatHang.IDMatHang
                inner join DonViTinh on DonViTinh.IDMatHang = MatHang.DVT
                Where TGKetThuc is not null And isDichVu = 0 And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')
            UNION All
            Select
                TGBatDau As NgayGD,
                TenMatHang As MatHang,
                TenDVT As DVT,
                ChiTietHoaDonBan.DonGiaNhap As DonGia,
                ChiTietHoaDonBan.SoLuong As SL,
                ChiTietHoaDonBan.DonGiaNhap * ChiTietHoaDonBan.SoLuong As ThanhTien
                From ChiTietHoaDonBan
                inner join HoaDonBanHang on HoaDonBanHang.IDHoaDon = ChiTietHoaDonBan.IDHoaDon
                inner join MatHang on ChiTietHoaDonBan.IDMatHang = MatHang.IDMatHang
                inner join DonViTinh on DonViTinh.IDMatHang = MatHang.DVT
                Where TGKetThuc is not null And isDichVu = 1 And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')";

            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        private void LayNguonPhong()
        {
            if (cboLayGiaTri.SelectedIndex >= 0)
            {
                Public.sql = $@"Select 
                TGBatDau As NgayGD,
                TenPhong As MatHang,
                N'Giờ' As DVT,
                DonGiaPhong As DonGia, 
                CAST(ROUND(DATEDIFF(SECOND, TGBatDau, TGKetThuc) / 3600.0, 1) As numeric(10,1)) As SL,
                CAST(ROUND(DATEDIFF(SECOND, TGBatDau, TGKetThuc) / 3600.0, 1) As numeric(10,1)) * DonGia As ThanhTien 
                From HoaDonBanHang 
                inner join Phong on HoaDonBanHang.IDPhong = Phong.IDPhong 
                inner join LoaiPhong on LoaiPhong.IDLoaiPhong = Phong.IDLoaiPhong 
                where TGKetThuc is not null and Phong.IDPhong = '{cboLayGiaTri.SelectedValue}' 
                And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')";
            }
            else
            {
                //nếu cbo ko chọn giá trị nào thì thống kê toàn bộ
                Public.sql = $@"Select 
                TGBatDau As NgayGD,
                TenPhong As MatHang,
                N'Giờ' As DVT,
                DonGiaPhong As DonGia, 
                CAST(ROUND(DATEDIFF(SECOND, TGBatDau, TGKetThuc) / 3600.0, 1) As numeric(10,1)) As SL,
                CAST(ROUND(DATEDIFF(SECOND, TGBatDau, TGKetThuc) / 3600.0, 1) As numeric(10,1)) * DonGia As ThanhTien 
                From HoaDonBanHang 
                inner join Phong on HoaDonBanHang.IDPhong = Phong.IDPhong 
                inner join LoaiPhong on LoaiPhong.IDLoaiPhong = Phong.IDLoaiPhong 
                where TGKetThuc is not null 
                And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')" ;

            }
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        private void LayNguonMatHang()
        {
            if (cboLayGiaTri.SelectedIndex >= 0)
            {
                Public.sql = $@"Select
                TGBatDau As NgayGD,
                TenMatHang As MatHang,
                TenDVT As DVT,
                ChiTietHoaDonBan.DonGiaNhap As DonGia,
                ChiTietHoaDonBan.SoLuong As SL,
                ChiTietHoaDonBan.DonGiaNhap * ChiTietHoaDonBan.SoLuong As ThanhTien
                From ChiTietHoaDonBan
                inner join HoaDonBanHang on HoaDonBanHang.IDHoaDon = ChiTietHoaDonBan.IDHoaDon
                inner join MatHang on ChiTietHoaDonBan.IDMatHang = MatHang.IDMatHang
                inner join DonViTinh on DonViTinh.IDMatHang = MatHang.DVT
                Where TGKetThuc is not null And isDichVu = 0 and MatHang.IDMatHang = '{cboLayGiaTri.SelectedValue}'
                And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')";
            }
            else
            {
                Public.sql = $@"Select
                TGBatDau As NgayGD,
                TenMatHang As MatHang,
                TenDVT As DVT,
                ChiTietHoaDonBan.DonGiaNhap As DonGia,
                ChiTietHoaDonBan.SoLuong As SL,
                ChiTietHoaDonBan.DonGiaNhap * ChiTietHoaDonBan.SoLuong As ThanhTien
                From ChiTietHoaDonBan
                inner join HoaDonBanHang on HoaDonBanHang.IDHoaDon = ChiTietHoaDonBan.IDHoaDon
                inner join MatHang on ChiTietHoaDonBan.IDMatHang = MatHang.IDMatHang
                inner join DonViTinh on DonViTinh.IDMatHang = MatHang.DVT
                Where TGKetThuc is not null And isDichVu = 0 
                And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')";
            }
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        private void LayNguonDichVu()
        {
            if (cboLayGiaTri.SelectedIndex >= 0)
            {
                Public.sql = $@"Select
                TGBatDau As NgayGD,
                TenMatHang As MatHang,
                TenDVT As DVT,
                ChiTietHoaDonBan.DonGiaNhap As DonGia,
                ChiTietHoaDonBan.SoLuong As SL,
                ChiTietHoaDonBan.DonGiaNhap * ChiTietHoaDonBan.SoLuong As ThanhTien
                From ChiTietHoaDonBan
                inner join HoaDonBanHang on HoaDonBanHang.IDHoaDon = ChiTietHoaDonBan.IDHoaDon
                inner join MatHang on ChiTietHoaDonBan.IDMatHang = MatHang.IDMatHang
                inner join DonViTinh on DonViTinh.IDMatHang = MatHang.DVT
                Where TGKetThuc is not null And isDichVu = 1 and MatHang.IDMatHang = '{cboLayGiaTri.SelectedValue}' 
                And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')";
            }
            else
            {
                Public.sql = $@"Select
                TGBatDau As NgayGD,
                TenMatHang As MatHang,
                TenDVT As DVT,
                ChiTietHoaDonBan.DonGiaNhap As DonGia,
                ChiTietHoaDonBan.SoLuong As SL,
                ChiTietHoaDonBan.DonGiaNhap * ChiTietHoaDonBan.SoLuong As ThanhTien
                From ChiTietHoaDonBan
                inner join HoaDonBanHang on HoaDonBanHang.IDHoaDon = ChiTietHoaDonBan.IDHoaDon
                inner join MatHang on ChiTietHoaDonBan.IDMatHang = MatHang.IDMatHang
                inner join DonViTinh on DonViTinh.IDMatHang = MatHang.DVT
                Where TGKetThuc is not null And isDichVu = 1 
                And (TGBatDau >= '{dtpTuNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}' and TGBatDau <= '{dtpDenNgay.Value.ToString("yyyy-MM-dd HH:mm:ss")}')";
            }
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
        }

        private void cmdXuatExcel_Click(object sender, EventArgs e)
        {
            if (rbtTatCa.Checked == true)
            {
                Public.XuatFileExcel(dgDanhSach, "ThongKeDoanhThu");
                return;
            }
            if (rbtMatHang.Checked == true)
            {
                Public.XuatFileExcel(dgDanhSach, "ThongKeDoanhThuMatHang");
                return;
            }
            if (rbtDichVu.Checked == true)
            {
                Public.XuatFileExcel(dgDanhSach, "ThongKeDoanhThuDichVu");
                return;
            }
            if (rbtPhong.Checked == true)
            {
                Public.XuatFileExcel(dgDanhSach, "ThongKeDoanhThuPhong");
                return;
            } 
        }
    }
}
