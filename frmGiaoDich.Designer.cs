namespace QuanLyQuanKaraoke
{
    partial class frmGiaoDich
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGiaoDich));
            this.dgvGiaoDich = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmdThongKeGiaoDich = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.prHoaDon = new System.Windows.Forms.PrintPreviewDialog();
            this.prdHoaDon = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvGiaoDich
            // 
            this.dgvGiaoDich.AllowUserToAddRows = false;
            this.dgvGiaoDich.AllowUserToDeleteRows = false;
            this.dgvGiaoDich.BackgroundColor = System.Drawing.Color.Silver;
            this.dgvGiaoDich.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvGiaoDich.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dgvGiaoDich.Location = new System.Drawing.Point(84, 121);
            this.dgvGiaoDich.MultiSelect = false;
            this.dgvGiaoDich.Name = "dgvGiaoDich";
            this.dgvGiaoDich.ReadOnly = true;
            this.dgvGiaoDich.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGiaoDich.Size = new System.Drawing.Size(722, 333);
            this.dgvGiaoDich.TabIndex = 0;
            this.dgvGiaoDich.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvGiaoDich_CellMouseClick);
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "IDHoaDon";
            this.Column1.HeaderText = "ID Hóa Đơn";
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            // 
            // Column2
            // 
            this.Column2.DataPropertyName = "TenPhong";
            this.Column2.HeaderText = "Tên Phòng";
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 150;
            // 
            // Column3
            // 
            this.Column3.DataPropertyName = "TGBatDau";
            this.Column3.HeaderText = "Thời gian bắt đầu";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 118;
            // 
            // Column4
            // 
            this.Column4.DataPropertyName = "TGKetThuc";
            this.Column4.HeaderText = "Thời gian kết thúc";
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 118;
            // 
            // Column5
            // 
            this.Column5.DataPropertyName = "SoTien";
            this.Column5.HeaderText = "Số Tiền";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 190;
            // 
            // cmdThongKeGiaoDich
            // 
            this.cmdThongKeGiaoDich.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.cmdThongKeGiaoDich.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdThongKeGiaoDich.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdThongKeGiaoDich.Location = new System.Drawing.Point(84, 60);
            this.cmdThongKeGiaoDich.Name = "cmdThongKeGiaoDich";
            this.cmdThongKeGiaoDich.Size = new System.Drawing.Size(115, 43);
            this.cmdThongKeGiaoDich.TabIndex = 5;
            this.cmdThongKeGiaoDich.Text = "Thống kê";
            this.cmdThongKeGiaoDich.UseVisualStyleBackColor = false;
            this.cmdThongKeGiaoDich.Click += new System.EventHandler(this.cmdThongKeGiaoDich_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(317, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 36);
            this.label1.TabIndex = 6;
            this.label1.Text = "Thống kê Hóa Đơn";
            // 
            // prHoaDon
            // 
            this.prHoaDon.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.prHoaDon.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.prHoaDon.ClientSize = new System.Drawing.Size(400, 300);
            this.prHoaDon.Enabled = true;
            this.prHoaDon.Icon = ((System.Drawing.Icon)(resources.GetObject("prHoaDon.Icon")));
            this.prHoaDon.Name = "prHoaDon";
            this.prHoaDon.Visible = false;
            // 
            // prdHoaDon
            // 
            this.prdHoaDon.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.prdHoaDon_PrintPage);
            // 
            // frmGiaoDich
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(897, 466);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmdThongKeGiaoDich);
            this.Controls.Add(this.dgvGiaoDich);
            this.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmGiaoDich";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thống kê Hóa Đơn";
            this.Load += new System.EventHandler(this.frmGiaoDich_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGiaoDich)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvGiaoDich;
        private System.Windows.Forms.Button cmdThongKeGiaoDich;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PrintPreviewDialog prHoaDon;
        private System.Drawing.Printing.PrintDocument prdHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}