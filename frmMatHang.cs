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
    public partial class frmMatHang : Form
    {
        private DataGridViewCellMouseEventArgs vt;
        string macu = "";

        public frmMatHang()
        {
            InitializeComponent();
        }

        void LayNguon()
        {
            Public.sql = $"Select MatHang.IDMatHang, TenMatHang, DonViTinh.TenDVT, DonGiaNhap, DVT, IDCha, Tile, isDichVu" +
                $" From MatHang Inner Join DonViTinh on MatHang.DVT = DonViTinh.IDMatHang";
            //Lấy tên đơn vị tính trong bảng DonViTinh để hiển thị vì DVT là kiểu int để liên kết với key IDMatHang của bảng MatHang
            Public.GanNguonDataGridView(dgDanhSach, Public.sql);
            
        }  

        void LayNguonCBO()
        {
            Public.GanNguonComboBox(cboDonViTinh, "DonViTinh", "TenDVT", "IDMatHang");
            //Gắn nguồn Combobox Đơn vị tính
            Public.sql = $"Select IDMatHang, TenMatHang From MatHang Where IDCha = 1 Or IDCha = 0";
            cboIDCha.DataSource = Public.LayDuLieu(Public.sql);
            cboIDCha.DisplayMember = "TenMatHang";
            cboIDCha.ValueMember = "IDMatHang";
            //Gắn nguồn Cobobox Cho mặt hàng con (ví dụ Cocacola thùng là cha còn Cocacola lon là con
        }

        private void frmMatHang_Load(object sender, EventArgs e)
        {
            LayNguon();
            LayNguonCBO();
            lblTong.Text = $"Danh sách có {dgDanhSach.RowCount} dòng";  //Hiển thị số dòng ở dưới DataGridView
            cboDonViTinh.SelectedIndex = -1;
            cboIDCha.SelectedIndex = -1;
            dgDanhSach.ClearSelection();
        }

        private void dgDanhSach_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgDanhSach.RowCount <= 0) return;
            if (e == null) return;
            if (e.RowIndex >= 0)
            {
                vt = e;
                //Lưu ý thứ tự 0,1,2,... Theo thứ tự gọi trong câu truy vấn sql ở phần LayNguon()
                DataGridViewRow row = dgDanhSach.Rows[e.RowIndex];
                txtTenMatHang.Text = row.Cells[1].Value.ToString();
                cboDonViTinh.SelectedValue = int.Parse(row.Cells[4].Value.ToString());
                txtDonGia.Text = row.Cells[3].Value.ToString();
                txtTile.Text = row.Cells[6].Value.ToString();
                if (int.Parse(row.Cells[5].Value.ToString()) == 1 || int.Parse(row.Cells[5].Value.ToString()) == 0)
                {
                    cboIDCha.SelectedIndex = dgDanhSach.CurrentCell.RowIndex;
                    //Cái này cột 5 là cột IDCha. Nếu IDCha = 1 hoặc = 0 (cha và con) thì Combobox dưới sẽ lấy dữ liệu của dòng đang chọn trong DataGridView
                }
                if (int.Parse(row.Cells[7].Value.ToString()) == 1)
                {
                    cboIDCha.Enabled = false;
                    txtTile.Enabled = false;
                    cboIDCha.SelectedIndex = -1;
                    rbtDichVu.Checked = true;
                }
                else
                {
                    cboIDCha.Enabled = true;
                    txtTile.Enabled = true;
                    rbtMatHang.Checked = true;
                }
                macu = row.Cells[0].Value.ToString();
                //Gắn ID cho macu để truy vấn sql vì mỗi mặt hàng có duy nhất 1 ID. ID được chọn này sẽ dùng để cập nhật và xóa...
            }
        }

        private void cmdThem_Click(object sender, EventArgs e)
        {
            //DBCC CHECKIDENT ('TenBang', RESEED, GiaTriMoi) Đặt lại giá trị cho các ID Is Identity

            int Tile = int.Parse(txtTile.Text);

            if (txtDonGia.Text.Length > 6)
            {
                MessageBox.Show("Đơn giá phải ít hơn 7 chữ số!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtDonGia.Focus();
                return;
            }

            if (txtTenMatHang.Text == "" || txtDonGia.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập đầy đủ thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenMatHang.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn thêm mặt hàng {txtTenMatHang.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            if (rbtDichVu.Checked == true)
            {
                Public.sql = $"Insert Into MatHang(TenMatHang, DVT, DonGiaNhap, Tile, isDichVu) " +
                $"VALUES (N'{txtTenMatHang.Text}',N'{cboDonViTinh.SelectedValue.ToString()}', N'{txtDonGia.Text}', {int.Parse(txtTile.Text)}, 1)";
            }
            else
            {
                if (int.Parse(txtTile.Text) != 0)
                {
                    Public.sql = $"Insert Into MatHang(TenMatHang, DVT, DonGiaNhap, Tile, IDCha) " +
                $"VALUES (N'{txtTenMatHang.Text}',N'{cboDonViTinh.SelectedValue.ToString()}', N'{txtDonGia.Text}', {int.Parse(txtTile.Text)}, {1})";
                }
                else
                {
                    Public.sql = $"Insert Into MatHang(TenMatHang, DVT, DonGiaNhap, Tile) " +
                $"VALUES (N'{txtTenMatHang.Text}',N'{cboDonViTinh.SelectedValue.ToString()}', N'{txtDonGia.Text}', {int.Parse(txtTile.Text)})";
                }
            }

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                Public.LayDuLieu($"Update MatHang set NguoiTao = '{Public.TenDangNhap}' where TenMatHang = N'{txtTenMatHang.Text}'");
                MessageBox.Show($"Thêm mặt hàng {txtTenMatHang.Text} thành công!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                LayNguon();
                LayNguonCBO();
            }
            txtTenMatHang.Text = ""; txtDonGia.Text = ""; txtTile.Text = "0";
            cboDonViTinh.SelectedIndex = -1;
            cboIDCha.SelectedIndex = -1;
            txtTenMatHang.Focus();
        }

        private void txtDonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) //Chỉ cho phép nhập số tự nhiên
            {
                e.Handled = true;
            }
        }

        private void cmdCapNhat_Click(object sender, EventArgs e)
        {
            if(txtTenMatHang.Text == "" || txtDonGia.Text == "")
            {
                MessageBox.Show("Bạn chưa nhập đầy đủ thông tin", "Thông Báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTenMatHang.Focus(); return;
            }

            if (MessageBox.Show($"Bạn có muốn cập nhật mặt hàng {txtTenMatHang.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"update MatHang set TenMatHang = N'{txtTenMatHang.Text}', DVT = {int.Parse(cboDonViTinh.SelectedValue.ToString())}" +
                $", DonGiaNhap = N'{txtDonGia.Text}' where IDMatHang = N'{macu}'";

            if (Public.ThucHienSQL(Public.sql) == true)
            {
                if (int.Parse(txtTile.Text) != 0)
                {
                    Public.sql = $"Update MatHang set IDCha = 0 where IDMatHang = {macu}";
                    Public.LayDuLieu(Public.sql);
                }
                if (rbtDichVu.Checked == true)
                {
                    Public.sql = $"Update MatHang set isDichVu = 1 where IDMatHang = {macu}";
                    Public.LayDuLieu(Public.sql);
                }
                Public.LayDuLieu($"Update MatHang set NguoiCapNhat = '{Public.TenDangNhap}', NgayCapNhat = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' where IDMatHang = N'{macu}'");
                MessageBox.Show($"Cập nhật mặt hàng {txtTenMatHang.Text} thành công!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                LayNguon();
                LayNguonCBO();
            }
            txtTenMatHang.Text = ""; txtDonGia.Text = ""; txtTile.Text = "0";
            cboDonViTinh.SelectedIndex = -1;
            cboIDCha.SelectedIndex = -1;
            txtTenMatHang.Focus();
        }

        private void cmdXoa_Click(object sender, EventArgs e)
        {
            if (macu == "") return;
            if (txtTenMatHang.Text == "" || txtDonGia.Text == "")
            {
                MessageBox.Show("Bạn chưa chọn mặt hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (MessageBox.Show($"Bạn có muốn xóa mặt hàng {txtTenMatHang.Text} không?", "Thông Báo",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No) return;
            Public.sql = $"Delete From MatHang Where IDMatHang = N'{macu}'";
            if (Public.ThucHienSQL(Public.sql) == true)
            {
                MessageBox.Show($"Xóa mặt hàng {txtTenMatHang.Text} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LayNguon();
                LayNguonCBO();
            }
            txtTenMatHang.Text = ""; txtDonGia.Text = ""; txtTile.Text = "0";
            cboDonViTinh.SelectedIndex = -1;
            cboIDCha.SelectedIndex = -1;
            txtTenMatHang.Focus();
        }

        private void rbtMatHang_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtMatHang.Checked == true)
            {
                cboIDCha.Enabled = true;
                txtTile.Enabled = true;
            }
            else
            {
                cboIDCha.Enabled = false;
                txtTile.Enabled = false;
                cboIDCha.SelectedItem = null;
                txtTile.Text = "0";
            }
        }

        private void cmdXuatExcel_Click(object sender, EventArgs e)
        {
            Public.XuatFileExcel(dgDanhSach, "DSMatHang");
        }

        private void txtDonGia_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
