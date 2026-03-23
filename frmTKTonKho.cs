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
    public partial class frmTKTonKho : Form
    {

        public frmTKTonKho()
        {
            InitializeComponent();
        }

        void LayNguon(int DieuKien)
        {
            if (DieuKien == -1)
            {
                //Lấy nguồn toàn bộ mặt hàng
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
                ORDER BY IDMatHang
                    ";
            }
            else if (DieuKien == 0)
            {
                //Lấy nguồn các mặt hàng gần hết
                Public.sql = $@"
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

            TongBanCha AS (
                SELECT 
                    mh.IDMatHang,
                    SUM(cthb.SoLuong) AS TongBan
                FROM ChiTietHoaDonBan cthb
                INNER JOIN MatHang mh ON cthb.IDMatHang = mh.IDMatHang
                WHERE mh.IDCha = 0
                GROUP BY mh.IDMatHang
            ),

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

            -- Lấy ra mặt hàng có tồn kho (cả cha và con) <= 10
            SELECT *
            FROM KetQua
            WHERE (TonKhoCha IS NOT NULL AND TonKhoCha <= 10)
               OR (TonKhoCon IS NOT NULL AND TonKhoCon <= 10)
            ORDER BY IDMatHang ";
            }
            else if (DieuKien == 1)
            {
                //Lấy nguồn các mặt hàng đã hết
                Public.sql = $@"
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

            TongBanCha AS (
                SELECT 
                    mh.IDMatHang,
                    SUM(cthb.SoLuong) AS TongBan
                FROM ChiTietHoaDonBan cthb
                INNER JOIN MatHang mh ON cthb.IDMatHang = mh.IDMatHang
                WHERE mh.IDCha = 0
                GROUP BY mh.IDMatHang
            ),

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

            -- Lấy ra mặt hàng có tồn kho (cả cha và con) = 0
            SELECT *
            FROM KetQua
            WHERE (TonKhoCha IS NOT NULL AND TonKhoCha = 0)
               OR (TonKhoCon IS NOT NULL AND TonKhoCon = 0)
            ORDER BY IDMatHang ";
            }

            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
            #region TieuDe_DataGridView
            dgDanhSach.Columns["IDMatHang"].Visible = false;
            dgDanhSach.Columns["TenMatHang"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSach.Columns["TenMatHang"].HeaderText = "Mặt hàng";
            dgDanhSach.Columns["TenDVT"].HeaderText = "ĐVT";
            dgDanhSach.Columns["TenDVT"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSach.Columns["DonGiaNhap"].HeaderText = "Đơn giá";
            dgDanhSach.Columns["DonGiaNhap"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSach.Columns["TonKhoCha"].HeaderText = "Tồn MH cha";
            dgDanhSach.Columns["TonKhoCha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgDanhSach.Columns["TonKhoCon"].HeaderText = "Tồn MH con";
            dgDanhSach.Columns["TonKhoCon"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            #endregion
        }

        private void frmTKTonKho_Load(object sender, EventArgs e)
        {
            LayNguon(-1);
            lblTong.Text = $"Danh sách có {dgDanhSach.Rows.Count} dòng";
        }

        private void cmdThongKe_Click(object sender, EventArgs e)
        {
            if (rbtTatCa.Checked)
            {
                LayNguon(-1);
                lblTong.Text = $"Danh sách có {dgDanhSach.Rows.Count} dòng";
                return;
            }
            else if (rbtGanHet.Checked)
            {
                LayNguon(0);
                lblTong.Text = $"Danh sách có {dgDanhSach.Rows.Count} dòng";
                return ;
            }
            else if (rbtDaHet.Checked)
            {
                LayNguon(1);
                lblTong.Text = $"Danh sách có {dgDanhSach.Rows.Count} dòng";
                return ;
            }
        }

        private void cmdXuatExcel_Click(object sender, EventArgs e)
        {
            Public.XuatFileExcel(dgDanhSach, "ThongKeTonKho");
        }
    }
}
