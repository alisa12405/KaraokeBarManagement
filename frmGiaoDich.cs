using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanKaraoke
{
    public partial class frmGiaoDich : Form
    {
        DataGridViewCellMouseEventArgs vt;
        string sql;
        string TenCuaHang, DiaChi, Phone;
        int idHoaDon; //Lấy id hóa đơn để truy vấn
        int DonGiaPhong;
        DataGridViewRow row;
        // Khai báo các đối tượng cần thiết cho hóa đơn
        DataTable dt;  // Chứa thông tin chi tiết hóa đơn
        public frmGiaoDich()
        {
            InitializeComponent();
        }

        private void cmdThongKeGiaoDich_Click(object sender, EventArgs e)
        {
            sql = " SELECT HoaDonBanHang.IDHoaDon, Phong.TenPhong, HoaDonBanHang.TGBatDau, HoaDonBanHang.TGKetThuc, (DATEDIFF(HOUR, HoaDonBanHang.TGBatDau, HoaDonBanHang.TGKetThuc) * HoaDonBanHang.DonGiaPhong) +" +
               "(SELECT SUM(ct.SoLuong * ct.DonGiaNhap) FROM ChiTietHoaDonBan ct WHERE ct.IDHoaDon = HoaDonBanHang.IDHoaDon) AS SoTien FROM HoaDonBanHang JOIN Phong ON HoaDonBanHang.IDPhong = Phong.IDPhong WHERE HoaDonBanHang.TGKetThuc IS NOT NULL";
            Public.GanNguonDataGridView(dgvGiaoDich, sql);
            
            //ct là bí danh cho bảng con ChiTietHoaDonBan
            //DATEDIFF(HOUR, start_date, end_date) là một hàm trong SQL Server dùng để tính toán sự chênh lệch giữa hai ngày (hoặc hai giá trị thời gian) theo đơn vị chỉ định.
        }
        // Hàm xử lý in hóa đơn
        private void InHoaDon()
        {
            prHoaDon.Document = prdHoaDon;
            prHoaDon.ShowDialog();
        }

        private void frmGiaoDich_Load(object sender, EventArgs e)
        {

        }

        private void prdHoaDon_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //Lấy thông tin cấu hình
            string tencuahang = Public.LayCauHinh("TenCuaHang");
            string diachi = Public.LayCauHinh("DiaChi");
            string phone = Public.LayCauHinh("Phone");

            dt = Public.LayDuLieu($"Select DonGiaPhong From HoaDonBanHang where IDHoaDon = {idHoaDon}");
            foreach(DataRow dr in dt.Rows) DonGiaPhong = int.Parse(dr[0].ToString());

            //Lấy bề rộng khổ in
            var w = prdHoaDon.DefaultPageSettings.PaperSize.Width;

            #region Header

            //Vẽ header của bill
            e.Graphics.DrawString(tencuahang.ToUpper(), new Font("Times New Roman", 12, FontStyle.Bold), Brushes.Black, new Point(120, 20));

            //Thời gian in hóa đơn
            //1.ID hóa đơn
            e.Graphics.DrawString(String.Format("HĐ{0}", idHoaDon), new Font("Times New Roman", 12, FontStyle.Bold), Brushes.Black, new Point(w / 2 + 200, 20));

            //2.Địa chỉ và sdt
            e.Graphics.DrawString(String.Format("{0} - {1}", diachi, phone), new Font("Times New Roman", 12, FontStyle.Bold), Brushes.Black, new Point(100, 45));

            //3.Ngày giờ xuất hóa đơn
            e.Graphics.DrawString(String.Format("{0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
                new Font("Times New Roman", 12, FontStyle.Bold), Brushes.Black, new Point(w / 2 + 200, 45));

            //Định dạng bút vẽ
            Pen blackPen = new Pen(Color.Black, 1);

            //Tọa độ theo chiều dọc
            var y = 70;

            //Định nghĩa 2 điểm để vẽ đường thẳng
            //Cách lề trái 10, cách lề phải 10
            Point p1 = new Point(10, y);
            Point p2 = new Point(w - 10, y);
            //Kẻ đường thẳng thứ nhất
            e.Graphics.DrawLine(blackPen, p1, p2);

            y += 10;
            e.Graphics.DrawString(String.Format("Giờ bắt đầu: {0}", row.Cells[2].Value.ToString()),
                new Font("Times New Roman", 12, FontStyle.Bold),
                Brushes.Black,
                new Point(10, y));

            e.Graphics.DrawString(String.Format("Giờ kết thúc: {0}", row.Cells[3].Value.ToString()),
                new Font("Times New Roman", 12, FontStyle.Bold),
                Brushes.Black,
                new Point(w / 2, y));

            y += 20;
            //Tổng tiền = tiền phòng + tiền dịch vụ
            int sum = 0;
            //Tính tổng thời gian sd phòng
            var tgsd = (DateTime.Parse(row.Cells[3].Value.ToString()) - DateTime.Parse(row.Cells[2].Value.ToString())).TotalMinutes;
            int gio = (int)(tgsd / 60);
            int phut = (int)(tgsd % 60);

            //Tiền sử dụng phòng
            var tienphong = (int)Math.Round((double)((tgsd / 60) * DonGiaPhong) / 1000, 3) * 1000;
            sum += tienphong;

            //Hiển thị thời gian sử dụng phòng
            e.Graphics.DrawString(String.Format("Thời gian sử dụng: {0}:{1}", gio, phut),
                new Font("Times New Roman", 12, FontStyle.Bold),
                Brushes.Black,
                new Point(10, y));

            //Hiển thị tiền phòng
            e.Graphics.DrawString(String.Format("Thành tiền: {0:N0} VNĐ", tienphong),
                new Font("Times New Roman", 12, FontStyle.Bold),
                Brushes.Black,
                new Point(w / 2, y));

            //Set lại tọa độ cho 2 điểm để vẽ đường thẳng thứ 2
            y += 20;
            p1 = new Point(10, y);
            p2 = new Point(w - 10, y);
            e.Graphics.DrawLine(blackPen, p1, p2);

            #endregion

            #region Body

            y += 10;
            e.Graphics.DrawString("STT", new Font("Times New Roman", 10, FontStyle.Bold), Brushes.Black, new Point(10, y));
            e.Graphics.DrawString("Mặt hàng/Dịch vụ", new Font("Times New Roman", 10, FontStyle.Bold), Brushes.Black, new Point(50, y));
            e.Graphics.DrawString("SL", new Font("Times New Roman", 10, FontStyle.Bold), Brushes.Black, new Point(w / 2, y));
            e.Graphics.DrawString("Đơn giá", new Font("Times New Roman", 10, FontStyle.Bold), Brushes.Black, new Point(w / 2 + 100, y));
            e.Graphics.DrawString("Thành tiền", new Font("Times New Roman", 10, FontStyle.Bold), Brushes.Black, new Point(w - 200, y));

            //Lấy dữ liệu hóa đơn dựa vào IDHoaDon
            DataTable da = Public.LayDuLieu($@"select TenMatHang, TenDVT, SoLuong, ChiTietHoaDonBan.DonGiaNhap, SoLuong * ChiTietHoaDonBan.DonGiaNhap As ThanhTien
              from ChiTietHoaDonBan 
              inner join HoaDonBanHang on ChiTietHoaDonBan.IDHoaDon = HoaDonBanHang.IDHoaDon
              inner join MatHang on MatHang.IDMatHang = ChiTietHoaDonBan.IDMatHang
              inner join DonViTinh on DonViTinh.IDMatHang = MatHang.DVT
              where HoaDonBanHang.IDHoaDon = '{idHoaDon}'");


            //Lặp các phần tử của mảng
            //Mỗi phần tử lấy 1 mảng trên bill
            int i = 1;
            y += 20;

            foreach (DataRow r in da.Rows)
            {
                sum += int.Parse(r[2].ToString()) * int.Parse(r[3].ToString());

                e.Graphics.DrawString(string.Format("{0}", i++), new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(10, y));
                e.Graphics.DrawString($"{r[0].ToString()} - {r[1].ToString()}", new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(50, y));
                e.Graphics.DrawString(string.Format("{0:N0}", r[2].ToString()), new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(w / 2, y));
                e.Graphics.DrawString(string.Format("{0:N0}", r[3].ToString()), new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(w / 2 + 100, y));
                e.Graphics.DrawString(string.Format("{0:N0}", r[4].ToString()), new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(w - 200, y));

                y += 20;
            }

            #endregion

            #region Footer

            y += 40;
            //Set lại tọa độ cho 2 điểm để vẽ đường thẳng thứ 3
            p1 = new Point(10, y);
            p2 = new Point(w - 10, y);
            e.Graphics.DrawLine(blackPen, p1, p2);

            //Tổng tiền thanh toán
            y += 20;
            e.Graphics.DrawString(string.Format("Tổng tiền: {0:N0} VNĐ", sum), new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(w - 200, y));

            //Chuyển số thành chữ 
            y += 30;
            e.Graphics.DrawString(string.Format("Thành chữ: {0}", (string)Public.ChuyenSoThanhChu(sum)), new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(10, y));

            y += 40;
            e.Graphics.DrawString(string.Format("Cảm ơn quý khách đã sử dụng dịch vụ!"), new Font("Times New Roman", 8, FontStyle.Bold), Brushes.Black, new Point(w / 2, y));

            #endregion

        }
        private void dgvGiaoDich_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            row = dgvGiaoDich.Rows[e.RowIndex];
            idHoaDon = int.Parse(row.Cells[0].Value.ToString());
            if (e.RowIndex >= 0)
            {
                InHoaDon();
            }
        }
        
    }
}
