using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanKaraoke
{
    internal class Public
    {
        public static string sql, TenDangNhap, MatKhau, HoTen, PhanQuyen;
        public static SqlConnection conn;
        public static SqlCommand cmd;

        public static bool ktTrungMa(string FieldName, string Table, bool ktThem, string ValueNew, string ValueOld)
        {
            if (ktThem == true)
                sql = "Select " + FieldName + " From " + Table + " Where " + FieldName + " = N'" + ValueNew + " '";
            else
                sql = "Select " + FieldName + " From " + Table + " Where " + FieldName + " = N'" + ValueNew + " ' and " + FieldName + " <> N'" + ValueOld + " '";
            DataTable dt = LayDuLieu(sql);
            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        public static bool ThucHienSQL(string sql)
        {
            try
            {
                cmd = new SqlCommand(sql, KetNoi());
                if (conn.State != ConnectionState.Open) conn.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch (Exception ex) { MessageBox.Show($"Lỗi: {ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            return false;
        }

        public static SqlConnection KetNoi()
        {
            string strConn = @"Data Source=.;Initial Catalog=QuanLyQuanKaraoke;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
            conn = new SqlConnection(strConn);
            return conn;
        }

        public static DataTable LayDuLieu(string sql)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, KetNoi());
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public static void GanNguonDataGridView(DataGridView dgDanhSach,  string sql)
        {
            dgDanhSach.DataSource = LayDuLieu(sql);
        }

        public static void GanNguonComboBox(ComboBox cboName, string TableName, string DisplayField, string KeyField)
        {
            sql = $"Select {KeyField}, {DisplayField} From {TableName}";
            cboName.DataSource = LayDuLieu(sql);
            cboName.DisplayMember = DisplayField;
            cboName.ValueMember = KeyField;
        }

        public static string LayCauHinh(string TuKhoa)
        {
            string GiaTri = "";
            sql = $@"Select GiaTri From CauHinh Where TuKhoa = N'{TuKhoa}'";
            DataTable da = LayDuLieu(sql);
            if (da.Rows.Count > 0)
            {
                foreach (DataRow dr in da.Rows)
                {
                    GiaTri = dr[0].ToString();
                }
            }
            return GiaTri;
        }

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

        private static string ChuyenPhanThapPhanThanhChu(decimal phanThapPhan)
        {
            int phanThapPhanInt = (int)(phanThapPhan * 100);
            return phanThapPhanInt + "/100";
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

        public static void XuatFileExcel(DataGridView dataGridView1, string fileName)
        {
            /*khai báo thư viện hỗ trợ Microsoft.Office.Interop.Excel
                - vào menu Project / chọn add reference..
                - chọn mục COM
                - tìm và tích chọn Microsoft Excel [xx.x] Object Library
                - nếu trước cài bản office cao hơn và bị báo lỗi Unable to cast COM object of type 'Microsoft.Office.Interop.Excel.ApplicationClass' to interface type 'Microsoft.Office.Interop.Excel._Application'. This operation failed because the QueryInterface call on the COM component for the interface with IID '{000208D5-0000-0000-C000-000000000046}
                    + vào run, gõ regedit để mở thanh ghi
                    + Computer\HKEY_CLASSES_ROOT\TypeLib\{00020813-0000-0000-C000-000000000046} xóa thư mục 1.9 giữ lại mục có nội dung Microsoft Excel [xx.x] Object Library
                    + Computer\HKEY_CLASSES_ROOT\TypeLib\{00020905-0000-0000-C000-000000000046} giữ lại mục có nội dung Microsoft Word xx.x Object Library
            */
            Microsoft.Office.Interop.Excel.Application excel;
            Microsoft.Office.Interop.Excel.Workbook workbook;
            Microsoft.Office.Interop.Excel.Worksheet worksheet;
            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();
                excel.Visible = true;
                excel.DisplayAlerts = false;

                workbook = excel.Workbooks.Add(Type.Missing);//tạo mới một Workbooks bằng phương thức add()
                worksheet = null;
                worksheet = workbook.Sheets["Sheet1"];
                worksheet = workbook.ActiveSheet;
                //xuất danh sách tiêu đề cột
                for (int i = 0; i < dataGridView1.ColumnCount; i++)//tạo dòng tiêu đề từ cột trong DataGridView
                {
                    worksheet.Cells[1, i + 1] = dataGridView1.Columns[i].HeaderText;
                }
                //xuất danh sách nội dung dòng
                for (int i = 0; i < dataGridView1.RowCount; i++)//xuất nội dung các dòng tiếp theo
                {
                    for (int j = 0; j < dataGridView1.ColumnCount; j++)
                    {
                        worksheet.Cells[i + 2, j + 1] = "'" + dataGridView1.Rows[i].Cells[j].Value.ToString();
                    }
                }

                workbook.SaveAs(fileName);//lưu tập tin                
                //workbook.Close();//đóng tập tin
                //excel.Quit();//thoát khỏi excel
                //Process.Start("Explorer.exe", fileName);//mở tập tin trên máy qua đường dẫn
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                worksheet = null;
                workbook = null;
            }
        }

    }
}
