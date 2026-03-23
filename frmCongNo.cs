using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QuanLyQuanKaraoke
{
    public partial class frmCongNo : Form
    {
        string sql;
        public frmCongNo()
        {
            InitializeComponent();
        }

        private void frmCongNo_Load(object sender, EventArgs e)
        {
            LayNguonCongNo();
        }
        public void LayNguonCongNo()
        {
            sql = $"Select IDNCC, TenNCC From NhaCungCap";
            Public.GanNguonComboBox(cbCongNo, "NhaCungCap", "TenNCC", "IDNCC");
            cbCongNo.SelectedIndex = -1;
        }

        private void cmdThongKe_Click(object sender, EventArgs e)
        {
            // Lấy giá trị ID của nhà cung cấp từ ComboBox
            int selectedID = Convert.ToInt32(cbCongNo.SelectedValue);
            sql = "SELECT NhaCungCap.TenNCC, NgayNhap AS NgayGD, " +
                "CONVERT(VARCHAR,SUM(ct.SoLuong * ct.DonGia),1) AS TongTien, CONVERT(VARCHAR,hd.TienThanhToan,1) AS DaThanhToan, " +
                "CONVERT(VARCHAR,SUM(ct.SoLuong * ct.DonGia) - hd.TienThanhToan,1) AS ConLai " +
                "FROM HoaDonNhap hd JOIN ChiTietHoaDonNhap ct ON hd.IDHoaDon = ct.IDHoaDon JOIN  NhaCungCap ON hd.IDNCC = NhaCungCap.IDNCC " +
               "WHERE hd.DaNhap = 1 AND hd.TienThanhToan < ( SELECT SUM(ct.SoLuong * ct.DonGia) FROM ChiTietHoaDonNhap ct WHERE ct.IDHoaDon = hd.IDHoaDon) GROUP BY NhaCungCap.TenNCC, hd.NgayNhap, hd.TienThanhToan ";
            /*
             if (cbCongNo.SelectedIndex >= 0)
             {
                 int SelectedID = Convert.ToInt32(cbCongNo.SelectedValue);
                 // Thêm điều kiện WHERE vào câu lệnh SQL, nối trực tiếp giá trị của SelectedValue
                 sql += " AND HoaDonNhap.IDNCC = @SelectedID " /*+ cbCongNo.SelectedValue.ToString();
                 Public.GanNguonDataGridView(dgvCongNo, sql);
             }*/
            // Lấy giá trị ID của nhà cung cấp từ ComboBox
            if (cbCongNo.SelectedIndex >= 0)
            {
                int SelectedID = Convert.ToInt32(cbCongNo.SelectedValue); // Lấy ID từ ComboBox

                // Lấy chuỗi kết nối từ phương thức KetNoi
                using (SqlConnection connection = Public.KetNoi()) // Sử dụng using để tự động đóng kết nối khi xong
                {
                    // Mở kết nối
                    connection.Open();

                    // Câu lệnh SQL
                    string sql = "SELECT NhaCungCap.TenNCC, " +
                                 "NgayNhap AS NgayGD, " +
                                 "CONVERT(VARCHAR, SUM(ct.SoLuong * ct.DonGia), 1) AS TongTien, " +
                                 "CONVERT(VARCHAR, hd.TienThanhToan, 1) AS DaThanhToan, " +
                                 "CONVERT(VARCHAR, SUM(ct.SoLuong * ct.DonGia) - hd.TienThanhToan, 1) AS ConLai " +
                                 "FROM HoaDonNhap hd " +
                                 "JOIN ChiTietHoaDonNhap ct ON hd.IDHoaDon = ct.IDHoaDon " +
                                 "JOIN NhaCungCap ON hd.IDNCC = NhaCungCap.IDNCC " +
                                 "WHERE hd.DaNhap = 1 " +
                                 "AND hd.TienThanhToan < (SELECT SUM(ct.SoLuong * ct.DonGia) FROM ChiTietHoaDonNhap ct WHERE ct.IDHoaDon = hd.IDHoaDon) " +
                                 "AND hd.IDNCC = @SelectedID " +
                                 "GROUP BY NhaCungCap.TenNCC, hd.NgayNhap, hd.TienThanhToan";

                    // Tạo command để thực thi câu lệnh SQL
                    SqlCommand cmd = new SqlCommand(sql, connection);

                    // Thêm tham số vào câu lệnh SQL
                    cmd.Parameters.Add(new SqlParameter("@SelectedID", SqlDbType.Int)).Value = selectedID;

                    // Thực thi câu lệnh và lưu kết quả vào DataTable
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Gán kết quả vào DataGridView
                    dgvCongNo.DataSource = dt;
                    // Kiểm tra nếu có dữ liệu và lấy tổng tiền
                    if (dt.Rows.Count > 0)
                    {
                        decimal tong = 0;// tong là tên biến 

                        // Lặp qua từng dòng trong DataTable để tính tổng tiền
                        foreach (DataRow row in dt.Rows)
                        {
                            // Kiểm tra và tính tổng nếu giá trị hợp lệ
                            if (row["TongTien"] != DBNull.Value)
                            {
                                tong += Convert.ToDecimal(row["TongTien"]);
                            }
                        }
                        // Cập nhật label Tổng Tiền
                        lblTongTien.Text = string.Format("Tổng tiền: {0:N0} VNĐ", tong);
                        lblThanhChu.Text = string.Format("Thành chữ: {0} ", ChuyenSoThanhChu(tong));

                    }
                    else
                    {
                        lblTongTien.Text = "Tổng tiền: 0 VNĐ"; // Trường hợp không có dữ liệu
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp.");
            }
        }
        //Hàm chuyển số thành chữ 
        public static string ChuyenSoThanhChu(decimal so)
        {
            string[] donVi = { "", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
            string[] chuc = { "", "mười", "hai mươi", "ba mươi", "bốn mươi", "năm mươi", "sáu mươi", "bảy mươi", "tám mươi", "chín mươi" };
            string[] hang = { "", "nghìn", "triệu", "tỷ" };

            if (so == 0) return "không đồng";

            string ketQua = "";
            int chiSoNhom = 0;

            // Làm việc với phần nguyên
            long phanNguyen = (long)so;
            string phanNguyenStr = phanNguyen.ToString();

            // Tách phần nguyên thành các nhóm ba chữ số
            while (phanNguyenStr.Length > 0)
            {
                int doDaiNhom = Math.Min(3, phanNguyenStr.Length);
                string nhom = phanNguyenStr.Substring(phanNguyenStr.Length - doDaiNhom);
                phanNguyenStr = phanNguyenStr.Substring(0, phanNguyenStr.Length - doDaiNhom);

                int soTrongNhom = int.Parse(nhom);
                string nhomThanhChu = ChuyenCacSoTrongNhomThanhChu(soTrongNhom, donVi, chuc);

                if (!string.IsNullOrEmpty(nhomThanhChu))
                {
                    ketQua = nhomThanhChu + " " + hang[chiSoNhom] + " " + ketQua;
                }

                chiSoNhom++;
            }

            ketQua = ketQua.Trim();

            // Làm việc với phần thập phân (nếu có)
            decimal phanThapPhan = so - Math.Floor(so);
            if (phanThapPhan > 0)
            {
                ketQua += " và " + ChuyenPhanThapPhanThanhChu(phanThapPhan);
            }

            return ketQua;
        }

        private static string ChuyenCacSoTrongNhomThanhChu(int so, string[] donVi, string[] chuc)
        {
            string ketQua = "";

            if (so >= 100)
            {
                ketQua += donVi[so / 100] + " trăm ";
                so %= 100;
            }

            if (so >= 20)
            {
                ketQua += chuc[so / 10] + " ";
                so %= 10;
            }
            else if (so >= 10)
            {
                ketQua += "mười ";
                so %= 10;
            }

            if (so > 0)
            {
                ketQua += donVi[so];
            }

            return ketQua.Trim();
        }

        private static string ChuyenPhanThapPhanThanhChu(decimal phanThapPhan)
        {
            int phanThapPhanInt = (int)(phanThapPhan * 100);
            return phanThapPhanInt + "/100";
        }
    }
    }

