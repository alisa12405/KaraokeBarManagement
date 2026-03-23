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
    public partial class frmQuanLySDPhong : Form
    {
        ListView lv;
        int selectedIDPhong;
        string selectedTenPhong;
        int batdau;
        int idHoaDon;
        int idLoaiPhong;
        int DonGiaPhong;
        string loaiPhong;
        DataGridViewRow row;

        public frmQuanLySDPhong()
        {
            InitializeComponent();
        }

        void LayNguonMatHang()
        {
            try
            {
                // Truy vấn dữ liệu
                Public.sql = $@"
                -- Tính tổng nhập mặt hàng cha
                WITH TongNhapCha AS (
                    SELECT 
                        mh.IDMatHang,
                        mh.TenMatHang,
                        dvt.TenDVT,
                        mh.DonGiaNhap,
                        SUM(cthn.SoLuong) AS TongNhap
                    FROM ChiTietHoaDonNhap cthn
                    INNER JOIN HoaDonNhap hdn ON cthn.IDHoaDon = hdn.IDHoaDon
                    INNER JOIN MatHang mh ON cthn.IDMatHang = mh.IDMatHang
                    INNER JOIN DonViTinh dvt ON mh.DVT = dvt.IDMatHang
                    WHERE hdn.DaNhap = 1 AND mh.IDCha = 0
                    GROUP BY mh.IDMatHang, mh.TenMatHang, dvt.TenDVT, mh.DonGiaNhap
                ),

                -- Tính tổng bán mặt hàng cha
                TongBanCha AS (
                    SELECT 
                        mh.IDMatHang,
                        SUM(cthb.SoLuong) AS TongBan
                    FROM ChiTietHoaDonBan cthb
                    INNER JOIN MatHang mh ON cthb.IDMatHang = mh.IDMatHang
                    WHERE mh.IDCha = 0
                    GROUP BY mh.IDMatHang
                ),

                -- Tính tổng bán quy đổi từ mặt hàng con sang mặt hàng cha
                TongQuyDoiCon AS (
                    SELECT 
                        mh.IDCha AS IDMatHangCha,
                        SUM(CASE 
                            WHEN cthb.SoLuong % mh.TiLe = 0 THEN cthb.SoLuong / mh.TiLe
                            ELSE cthb.SoLuong / mh.TiLe + 1
                        END) AS TongQuyDoi
                    FROM ChiTietHoaDonBan cthb
                    INNER JOIN MatHang mh ON cthb.IDMatHang = mh.IDMatHang
                    WHERE mh.IDCha != 0
                    GROUP BY mh.IDCha
                ),

                -- Tính tồn kho mặt hàng cha
                TonKhoCha AS (
                    SELECT 
                        tn.IDMatHang,
                        tn.TenMatHang,
                        tn.TenDVT,
                        tn.DonGiaNhap,
                        tn.TongNhap,
                        COALESCE(tb.TongBan, 0) + COALESCE(tq.TongQuyDoi, 0) AS TongBan,
                        tn.TongNhap - (COALESCE(tb.TongBan, 0) + COALESCE(tq.TongQuyDoi, 0)) AS TonKho
                    FROM TongNhapCha tn
                    LEFT JOIN TongBanCha tb ON tn.IDMatHang = tb.IDMatHang
                    LEFT JOIN TongQuyDoiCon tq ON tn.IDMatHang = tq.IDMatHangCha
                ),

                -- Tính tồn kho mặt hàng con (bao gồm quy đổi từ cha)
                TonKhoCon AS (
                    SELECT 
                        mh.IDMatHang,
                        mh.TenMatHang,
                        dvt.TenDVT,
                        mh.DonGiaNhap,
                        (tn.TongNhap * mh.TiLe) AS TongNhapCon,
                        COALESCE(SUM(cthb.SoLuong), 0) AS TongBanCon,
                        (tn.TongNhap * mh.TiLe) - COALESCE(SUM(cthb.SoLuong), 0) AS TonKho
                    FROM MatHang mh
                    INNER JOIN DonViTinh dvt ON mh.DVT = dvt.IDMatHang
                    INNER JOIN TonKhoCha tn ON mh.IDCha = tn.IDMatHang
                    LEFT JOIN ChiTietHoaDonBan cthb ON cthb.IDMatHang = mh.IDMatHang
                    WHERE mh.IDCha != 0
                    GROUP BY mh.IDMatHang, mh.TenMatHang, dvt.TenDVT, mh.DonGiaNhap, tn.TongNhap, mh.TiLe
                ),

                -- Kết quả cuối cùng: Hợp nhất tồn kho cha và con
                KetQua AS (
                    SELECT 
                        tkc.IDMatHang,
                        tkc.TenMatHang,
                        tkc.TenDVT,
                        tkc.DonGiaNhap,
                        tkc.TonKho AS TonKhoCha,
                        NULL AS TonKhoCon
                    FROM TonKhoCha tkc
                    UNION ALL
                    SELECT 
                        tkcon.IDMatHang,
                        tkcon.TenMatHang,
                        tkcon.TenDVT,
                        tkcon.DonGiaNhap,
                        NULL AS TonKhoCha,
                        tkcon.TonKho AS TonKhoCon
                    FROM TonKhoCon tkcon
                )

                -- Xuất dữ liệu
                SELECT *
                FROM KetQua
                ORDER BY IDMatHang";


                Public.GanNguonDataGridView(dgDanhSachMH, Public.sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        void LayNguonTabPage()
        {
            
            DataTable dtLoaiPhong = Public.LayDuLieu($"Select IDLoaiPhong, TenLoaiPhong, DonGia From LoaiPhong");
            DataTable dtPhong = Public.LayDuLieu($"Select IDPhong, TenPhong, Phong.IDLoaiPhong, TrangThai From Phong inner join LoaiPhong on Phong.IDLoaiPhong = LoaiPhong.IDLoaiPhong");

            foreach (DataRow dr in dtLoaiPhong.Rows)
            {
                loaiPhong = dr["TenLoaiPhong"].ToString();
                idLoaiPhong = int.Parse(dr["IDLoaiPhong"].ToString());

                // Tạo TabPage và gắn tên
                TabPage tp = new TabPage(loaiPhong);
                tp.Name = loaiPhong;
                tclPhong.Controls.Add(tp);

                lv = new ListView();
                lv.Dock = DockStyle.Fill;
                lv.AutoArrange = true;



                ImageList image = new ImageList();
                image.ImageSize = new Size(192, 192);
                image.Images.Add(Properties.Resources.free_room);
                image.Images.Add(Properties.Resources.on_room);
                lv.LargeImageList = image;

                var phongTheoLoai = dtPhong.Select($"IDLoaiPhong = {idLoaiPhong}");
                foreach (DataRow dr2 in phongTheoLoai)
                {
                    int trangthai = int.Parse(dr2["TrangThai"].ToString());
                    string tenphong = dr2["TenPhong"].ToString();
                    int idphong = int.Parse(dr2["IDPhong"].ToString());

                    var item = new ListViewItem 
                    {
                        ImageIndex = trangthai == 1 ? 1 : 0,
                        Text = tenphong,
                        Tag = idphong,
                        
                    };
                    
                    lv.Items.Add(item);

                }

                lv.ItemSelectionChanged += Lv_ItemSelectionChanged;

                tp.Controls.Add(lv);
            }
        }

        void LayNguonDVSD()
        {
            Public.sql = $@"SELECT 
                        HoaDonBanHang.IDHoaDon,
                        MatHang.TenMatHang,
                        DonViTinh.TenDVT,
                        ChiTietHoaDonBan.SoLuong,
                        ChiTietHoaDonBan.DonGiaNhap,
                        ChiTietHoaDonBan.SoLuong * ChiTietHoaDonBan.DonGiaNhap AS ThanhTien
                    FROM 
                        ChiTietHoaDonBan
                    JOIN 
                        MatHang ON ChiTietHoaDonBan.IDMatHang = MatHang.IDMatHang
                    JOIN 
                        DonViTinh ON MatHang.DVT = DonViTinh.IDMatHang
                    JOIN
                        HoaDonBanHang ON ChiTietHoaDonBan.IDHoaDon = HoaDonBanHang.IDHoaDon
                    WHERE HoaDonBanHang.IDHoaDon = '{idHoaDon}'";

            Public.GanNguonDataGridView(dgDanhSachMHSD, Public.sql);
        }

        private void frmSuDungDV_Load(object sender, EventArgs e)
        {
            
            LayNguonTabPage();
            LayNguonMatHang();
            #region dgDanhSachMH_HienThi
            dgDanhSachMH.Columns["IDMatHang"].Visible = false;
            dgDanhSachMH.Columns["TenMatHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSachMH.Columns["TenMatHang"].HeaderText = "Mặt hàng";
            dgDanhSachMH.Columns["TenDVT"].HeaderText = "ĐVT";
            dgDanhSachMH.Columns["TenDVT"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSachMH.Columns["DonGiaNhap"].HeaderText = "Đơn giá";
            dgDanhSachMH.Columns["DonGiaNhap"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSachMH.Columns["TonKhoCha"].HeaderText = "Tồn MH cha";
            dgDanhSachMH.Columns["TonKhoCha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSachMH.Columns["TonKhoCon"].HeaderText = "Tồn MH con";
            dgDanhSachMH.Columns["TonKhoCon"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            #endregion

            string tencuahang = Public.LayCauHinh("TenCuaHang");
            string diachi = Public.LayCauHinh("DiaChi");
            string phone = Public.LayCauHinh("Phone");
        }

        private void Lv_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.IsSelected)
            {
                selectedTenPhong = e.Item.Text; // Lấy TenPhong
                selectedIDPhong = (int)e.Item.Tag; // Lấy IDPhong từ Tag
                lblTenPhong.Text = selectedTenPhong.ToUpper();
                batdau = (int)e.Item.ImageIndex; //Nếu ImageIndex đang chọn là 1 tức là phòng đang có khách
                DonGiaPhong = int.Parse(Public.LayDuLieu($"Select DonGia from LoaiPhong inner join Phong on Phong.IDLoaiPhong = LoaiPhong.IDLoaiPhong where IDPhong = '{selectedIDPhong}'").Rows[0]["DonGia"].ToString());

                if (batdau == 1) 
                {
                    DataTable dt = Public.LayDuLieu($"Select IDHoaDon, TGBatDau From HoaDonBanHang where IDPhong = '{selectedIDPhong}' And ThanhToan is NULL");
                    foreach (DataRow dr in dt.Rows)
                    {
                        idHoaDon = int.Parse(dr[0].ToString());
                        dtpBatDau.Value = DateTime.Parse(dr[1].ToString());
                    }
                    //Hiển thị các mặt hàng và dịch vụ đang sử dụng
                    LayNguonDVSD();
                    #region HienThiDataGridView
                    dgDanhSachMHSD.Columns["IDHoaDon"].HeaderText = "ID";
                    dgDanhSachMHSD.Columns["TenMatHang"].HeaderText = "Tên Mặt Hàng";
                    dgDanhSachMHSD.Columns["TenDVT"].HeaderText = "ĐVT";
                    dgDanhSachMHSD.Columns["SoLuong"].HeaderText = "SL";
                    dgDanhSachMHSD.Columns["DonGiaNhap"].HeaderText = "Đơn Giá";
                    dgDanhSachMHSD.Columns["ThanhTien"].HeaderText = "Thành Tiền";
                    dgDanhSachMHSD.Columns["TenMatHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgDanhSachMHSD.Columns["IDHoaDon"].Visible = false;
                    dgDanhSachMHSD.Columns["TenDVT"].FillWeight = 100;
                    dgDanhSachMHSD.Columns["SoLuong"].FillWeight = 50;
                    dgDanhSachMHSD.Columns["DonGiaNhap"].FillWeight = 70;
                    dgDanhSachMHSD.Columns["ThanhTien"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    #endregion

                    dtpBatDau.Enabled = false;
                    dtpKetThuc.Value = DateTime.Now;
                    cmdBatDau.Enabled = false;
                    cmdKetThuc.Enabled = true;

                }
                else
                {
                    // Xóa dữ liệu trong DataGridView
                    dgDanhSachMHSD.DataSource = null;

                    dtpBatDau.Value = DateTime.Now;
                    cmdBatDau.Enabled = true;
                    cmdKetThuc.Enabled = false;
                }
            }
        }

        private void dgDanhSachMH_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            else
            row = dgDanhSachMH.Rows[e.RowIndex];
            if (selectedIDPhong == 0 || batdau == 0)
            {
                MessageBox.Show("Vui lòng chọn lại phòng để tiếp tục!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                frmChiTietHoaDonBan frm = new frmChiTietHoaDonBan(idHoaDon, selectedTenPhong, row);
                frm.Show();
                
            }
        }

        private void cmdKetThuc_Click(object sender, EventArgs e)
        {
            if (batdau == 0)
            {
                MessageBox.Show("Phòng chưa được sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                if (MessageBox.Show($"Xác nhận kết thúc {selectedTenPhong}?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if(Public.ThucHienSQL($"Update Phong set TrangThai = 0 where IDPhong = {selectedIDPhong}") == true && 
                        Public.ThucHienSQL($"Update HoaDonBanHang set TGKetThuc = '{dtpKetThuc.Value.ToString("yyyy-MM-dd HH:mm")}' where IDHoaDon = '{idHoaDon}'"))
                    {
                        if (MessageBox.Show($"Đã kết thúc {lblTenPhong.Text}. Xác nhận xuất hóa đơn?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information)  == DialogResult.Yes)
                        {
                            //In hóa đơn nếu chọn yes
                            InHoaDon();
                            //Cập nhật trạng thái cho HoaDonBanHang là 1 nếu in hóa đơn, mặc định là 0
                            Public.LayDuLieu($"Update HoaDonBanHang set ThanhToan = 1 where IDHoaDon = '{idHoaDon}'");
                        }
                        else
                        {
                            Public.LayDuLieu($"Update HoaDonBanHang set ThanhToan = 0 where IDHoaDon = '{idHoaDon}'");
                        }
                    }
                    LamMoiTabPage();
                }
                
            }
        }

        void LamMoiTabPage()
        {
            tclPhong.TabPages.Clear();
            LayNguonTabPage();
        }

        private void cmdBatDau_Click(object sender, EventArgs e)
        {
            if (selectedIDPhong == 0)
            {
                MessageBox.Show("Vui lòng chọn phòng trước khi bắt đầu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (batdau == 1)
            {
                MessageBox.Show("Phòng đã được sử dụng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Cập nhật trạng thái phòng, hóa đơn bán hàng
            Public.LayDuLieu($"UPDATE Phong SET TrangThai = 1 WHERE IDPhong = {selectedIDPhong}");
            Public.LayDuLieu($@"Insert into HoaDonBanHang(IDPhong, TGBatDau, DonGiaPhong, NguoiBan, NgayTao, NguoiTao) Values 
('{selectedIDPhong}', '{dtpBatDau.Value.ToString("yyyy-MM-dd HH:mm")}', '{DonGiaPhong}', N'{Public.HoTen}', '{DateTime.Now.ToString("yyyy-MM-dd HH:mm")}', N'{Public.TenDangNhap}')");


            LamMoiTabPage();
            LayNguonDVSD();
            // Cập nhật trạng thái giao diện
            MessageBox.Show($"Đã bắt đầu sử dụng phòng {selectedTenPhong}!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            batdau = 1; // Đặt trạng thái "đang sử dụng"
            cmdBatDau.Enabled = false;
            cmdKetThuc.Enabled = true;
        }

        private void cmdLamMoiDG_Click(object sender, EventArgs e)
        {
            LayNguonMatHang();
            dgDanhSachMHSD.DataSource = null;
        }

        void InHoaDon()
        {
            ppdHoaDon.Document = pdHoaDon;
            ppdHoaDon.ShowDialog();
        }

        private void pdHoaDon_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            //Lấy thông tin cấu hình
            string tencuahang = Public.LayCauHinh("TenCuaHang");
            string diachi = Public.LayCauHinh("DiaChi");
            string phone = Public.LayCauHinh("Phone");

            //Lấy bề rộng khổ in
            var w = pdHoaDon.DefaultPageSettings.PaperSize.Width;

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
            e.Graphics.DrawString(String.Format("Giờ bắt đầu: {0}", dtpBatDau.Value.ToString("dd/MM/yyyy HH:mm")), 
                new Font("Times New Roman", 12, FontStyle.Bold),
                Brushes.Black, 
                new Point(10, y));

            e.Graphics.DrawString(String.Format("Giờ kết thúc: {0}", dtpKetThuc.Value.ToString("dd/MM/yyyy HH:mm")),
                new Font("Times New Roman", 12, FontStyle.Bold),
                Brushes.Black,
                new Point(w / 2, y));

            y += 20;
            //Tổng tiền = tiền phòng + tiền dịch vụ
            int sum = 0;
            //Tính tổng thời gian sd phòng
            var tgsd = (dtpKetThuc.Value - dtpBatDau.Value).TotalMinutes;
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
    }
}
