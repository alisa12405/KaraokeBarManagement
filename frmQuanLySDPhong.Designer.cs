namespace QuanLyQuanKaraoke
{
    partial class frmQuanLySDPhong
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQuanLySDPhong));
            this.tclPhong = new System.Windows.Forms.TabControl();
            this.pnlControl = new System.Windows.Forms.Panel();
            this.lblTenPhong = new System.Windows.Forms.Label();
            this.dgDanhSachMH = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.cmdBatDau = new System.Windows.Forms.Button();
            this.dgDanhSachMHSD = new System.Windows.Forms.DataGridView();
            this.cmdLamMoiDG = new System.Windows.Forms.Button();
            this.cmdKetThuc = new System.Windows.Forms.Button();
            this.dtpKetThuc = new System.Windows.Forms.DateTimePicker();
            this.dtpBatDau = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pdHoaDon = new System.Drawing.Printing.PrintDocument();
            this.ppdHoaDon = new System.Windows.Forms.PrintPreviewDialog();
            this.pnlControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDanhSachMH)).BeginInit();
            this.pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDanhSachMHSD)).BeginInit();
            this.SuspendLayout();
            // 
            // tclPhong
            // 
            this.tclPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tclPhong.Location = new System.Drawing.Point(0, 0);
            this.tclPhong.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tclPhong.Name = "tclPhong";
            this.tclPhong.SelectedIndex = 0;
            this.tclPhong.Size = new System.Drawing.Size(1370, 749);
            this.tclPhong.TabIndex = 0;
            // 
            // pnlControl
            // 
            this.pnlControl.Controls.Add(this.lblTenPhong);
            this.pnlControl.Controls.Add(this.dgDanhSachMH);
            this.pnlControl.Controls.Add(this.label1);
            this.pnlControl.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlControl.Location = new System.Drawing.Point(896, 0);
            this.pnlControl.Name = "pnlControl";
            this.pnlControl.Size = new System.Drawing.Size(474, 749);
            this.pnlControl.TabIndex = 1;
            // 
            // lblTenPhong
            // 
            this.lblTenPhong.AutoSize = true;
            this.lblTenPhong.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTenPhong.ForeColor = System.Drawing.Color.Red;
            this.lblTenPhong.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblTenPhong.Location = new System.Drawing.Point(2, 34);
            this.lblTenPhong.Name = "lblTenPhong";
            this.lblTenPhong.Size = new System.Drawing.Size(0, 22);
            this.lblTenPhong.TabIndex = 2;
            this.lblTenPhong.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // dgDanhSachMH
            // 
            this.dgDanhSachMH.AllowUserToAddRows = false;
            this.dgDanhSachMH.AllowUserToDeleteRows = false;
            this.dgDanhSachMH.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgDanhSachMH.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDanhSachMH.Location = new System.Drawing.Point(0, 60);
            this.dgDanhSachMH.MultiSelect = false;
            this.dgDanhSachMH.Name = "dgDanhSachMH";
            this.dgDanhSachMH.ReadOnly = true;
            this.dgDanhSachMH.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDanhSachMH.Size = new System.Drawing.Size(480, 688);
            this.dgDanhSachMH.TabIndex = 1;
            this.dgDanhSachMH.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgDanhSachMH_CellMouseDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(230, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(240, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "DANH SÁCH MẶT HÀNG";
            // 
            // pnlOrder
            // 
            this.pnlOrder.Controls.Add(this.cmdBatDau);
            this.pnlOrder.Controls.Add(this.dgDanhSachMHSD);
            this.pnlOrder.Controls.Add(this.cmdLamMoiDG);
            this.pnlOrder.Controls.Add(this.cmdKetThuc);
            this.pnlOrder.Controls.Add(this.dtpKetThuc);
            this.pnlOrder.Controls.Add(this.dtpBatDau);
            this.pnlOrder.Controls.Add(this.label4);
            this.pnlOrder.Controls.Add(this.label3);
            this.pnlOrder.Controls.Add(this.label5);
            this.pnlOrder.Controls.Add(this.label2);
            this.pnlOrder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlOrder.Location = new System.Drawing.Point(0, 528);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Size = new System.Drawing.Size(896, 221);
            this.pnlOrder.TabIndex = 2;
            // 
            // cmdBatDau
            // 
            this.cmdBatDau.Enabled = false;
            this.cmdBatDau.Location = new System.Drawing.Point(10, 150);
            this.cmdBatDau.Name = "cmdBatDau";
            this.cmdBatDau.Size = new System.Drawing.Size(90, 30);
            this.cmdBatDau.TabIndex = 3;
            this.cmdBatDau.Text = "Bắt đầu";
            this.cmdBatDau.UseVisualStyleBackColor = true;
            this.cmdBatDau.Click += new System.EventHandler(this.cmdBatDau_Click);
            // 
            // dgDanhSachMHSD
            // 
            this.dgDanhSachMHSD.AllowUserToAddRows = false;
            this.dgDanhSachMHSD.AllowUserToDeleteRows = false;
            this.dgDanhSachMHSD.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgDanhSachMHSD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDanhSachMHSD.Location = new System.Drawing.Point(260, 50);
            this.dgDanhSachMHSD.MultiSelect = false;
            this.dgDanhSachMHSD.Name = "dgDanhSachMHSD";
            this.dgDanhSachMHSD.ReadOnly = true;
            this.dgDanhSachMHSD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDanhSachMHSD.Size = new System.Drawing.Size(616, 160);
            this.dgDanhSachMHSD.TabIndex = 1;
            // 
            // cmdLamMoiDG
            // 
            this.cmdLamMoiDG.Location = new System.Drawing.Point(260, 10);
            this.cmdLamMoiDG.Name = "cmdLamMoiDG";
            this.cmdLamMoiDG.Size = new System.Drawing.Size(90, 30);
            this.cmdLamMoiDG.TabIndex = 3;
            this.cmdLamMoiDG.Text = "Làm mới";
            this.cmdLamMoiDG.UseVisualStyleBackColor = true;
            this.cmdLamMoiDG.Click += new System.EventHandler(this.cmdLamMoiDG_Click);
            // 
            // cmdKetThuc
            // 
            this.cmdKetThuc.Enabled = false;
            this.cmdKetThuc.Location = new System.Drawing.Point(120, 150);
            this.cmdKetThuc.Name = "cmdKetThuc";
            this.cmdKetThuc.Size = new System.Drawing.Size(90, 30);
            this.cmdKetThuc.TabIndex = 3;
            this.cmdKetThuc.Text = "Kết thúc";
            this.cmdKetThuc.UseVisualStyleBackColor = true;
            this.cmdKetThuc.Click += new System.EventHandler(this.cmdKetThuc_Click);
            // 
            // dtpKetThuc
            // 
            this.dtpKetThuc.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpKetThuc.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpKetThuc.Location = new System.Drawing.Point(80, 110);
            this.dtpKetThuc.Name = "dtpKetThuc";
            this.dtpKetThuc.Size = new System.Drawing.Size(130, 22);
            this.dtpKetThuc.TabIndex = 2;
            // 
            // dtpBatDau
            // 
            this.dtpBatDau.CustomFormat = "dd/MM/yyyy HH:mm";
            this.dtpBatDau.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpBatDau.Location = new System.Drawing.Point(80, 60);
            this.dtpBatDau.Name = "dtpBatDau";
            this.dtpBatDau.Size = new System.Drawing.Size(130, 22);
            this.dtpBatDau.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 19);
            this.label4.TabIndex = 1;
            this.label4.Text = "Kết thúc:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 19);
            this.label3.TabIndex = 1;
            this.label3.Text = "Bắt đầu:";
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(516, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(360, 19);
            this.label5.TabIndex = 0;
            this.label5.Text = "DANH SÁCH MẶT HÀNG PHÒNG ĐÃ SỬ DỤNG";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(171, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "THỜI GIAN SỬ DỤNG";
            // 
            // pdHoaDon
            // 
            this.pdHoaDon.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.pdHoaDon_PrintPage);
            // 
            // ppdHoaDon
            // 
            this.ppdHoaDon.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.ppdHoaDon.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.ppdHoaDon.ClientSize = new System.Drawing.Size(400, 300);
            this.ppdHoaDon.Enabled = true;
            this.ppdHoaDon.Icon = ((System.Drawing.Icon)(resources.GetObject("ppdHoaDon.Icon")));
            this.ppdHoaDon.Name = "ppdHoaDon";
            this.ppdHoaDon.Visible = false;
            // 
            // frmQuanLySDPhong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.pnlOrder);
            this.Controls.Add(this.pnlControl);
            this.Controls.Add(this.tclPhong);
            this.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmQuanLySDPhong";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Sử Dụng Phòng";
            this.Load += new System.EventHandler(this.frmSuDungDV_Load);
            this.pnlControl.ResumeLayout(false);
            this.pnlControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDanhSachMH)).EndInit();
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDanhSachMHSD)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tclPhong;
        private System.Windows.Forms.Panel pnlControl;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.DataGridView dgDanhSachMH;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpKetThuc;
        private System.Windows.Forms.DateTimePicker dtpBatDau;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button cmdKetThuc;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button cmdBatDau;
        private System.Windows.Forms.Label lblTenPhong;
        private System.Windows.Forms.DataGridView dgDanhSachMHSD;
        private System.Windows.Forms.Button cmdLamMoiDG;
        private System.Drawing.Printing.PrintDocument pdHoaDon;
        private System.Windows.Forms.PrintPreviewDialog ppdHoaDon;
    }
}