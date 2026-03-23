namespace QuanLyQuanKaraoke
{
    partial class frmTKTonKho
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTKTonKho));
            this.label1 = new System.Windows.Forms.Label();
            this.rbtTatCa = new System.Windows.Forms.RadioButton();
            this.rbtGanHet = new System.Windows.Forms.RadioButton();
            this.rbtDaHet = new System.Windows.Forms.RadioButton();
            this.cmdThongKe = new System.Windows.Forms.Button();
            this.dgDanhSach = new System.Windows.Forms.DataGridView();
            this.lblTong = new System.Windows.Forms.Label();
            this.cmdXuatExcel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgDanhSach)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(330, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(245, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "THỐNG KÊ TỒN KHO";
            // 
            // rbtTatCa
            // 
            this.rbtTatCa.AutoSize = true;
            this.rbtTatCa.Checked = true;
            this.rbtTatCa.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtTatCa.Location = new System.Drawing.Point(430, 106);
            this.rbtTatCa.Name = "rbtTatCa";
            this.rbtTatCa.Size = new System.Drawing.Size(123, 23);
            this.rbtTatCa.TabIndex = 1;
            this.rbtTatCa.TabStop = true;
            this.rbtTatCa.Text = "Tất cả mặt hàng";
            this.rbtTatCa.UseVisualStyleBackColor = true;
            // 
            // rbtGanHet
            // 
            this.rbtGanHet.AutoSize = true;
            this.rbtGanHet.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtGanHet.Location = new System.Drawing.Point(560, 106);
            this.rbtGanHet.Name = "rbtGanHet";
            this.rbtGanHet.Size = new System.Drawing.Size(74, 23);
            this.rbtGanHet.TabIndex = 2;
            this.rbtGanHet.Text = "Gần hết";
            this.rbtGanHet.UseVisualStyleBackColor = true;
            // 
            // rbtDaHet
            // 
            this.rbtDaHet.AutoSize = true;
            this.rbtDaHet.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtDaHet.Location = new System.Drawing.Point(650, 106);
            this.rbtDaHet.Name = "rbtDaHet";
            this.rbtDaHet.Size = new System.Drawing.Size(67, 23);
            this.rbtDaHet.TabIndex = 3;
            this.rbtDaHet.Text = "Đã hết";
            this.rbtDaHet.UseVisualStyleBackColor = true;
            // 
            // cmdThongKe
            // 
            this.cmdThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.cmdThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdThongKe.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdThongKe.Location = new System.Drawing.Point(730, 100);
            this.cmdThongKe.Name = "cmdThongKe";
            this.cmdThongKe.Size = new System.Drawing.Size(90, 30);
            this.cmdThongKe.TabIndex = 4;
            this.cmdThongKe.Text = "Thống kê";
            this.cmdThongKe.UseVisualStyleBackColor = false;
            this.cmdThongKe.Click += new System.EventHandler(this.cmdThongKe_Click);
            // 
            // dgDanhSach
            // 
            this.dgDanhSach.AllowUserToAddRows = false;
            this.dgDanhSach.AllowUserToDeleteRows = false;
            this.dgDanhSach.BackgroundColor = System.Drawing.Color.Silver;
            this.dgDanhSach.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDanhSach.Location = new System.Drawing.Point(0, 140);
            this.dgDanhSach.MultiSelect = false;
            this.dgDanhSach.Name = "dgDanhSach";
            this.dgDanhSach.ReadOnly = true;
            this.dgDanhSach.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDanhSach.Size = new System.Drawing.Size(930, 380);
            this.dgDanhSach.TabIndex = 5;
            // 
            // lblTong
            // 
            this.lblTong.AutoSize = true;
            this.lblTong.Location = new System.Drawing.Point(0, 120);
            this.lblTong.Name = "lblTong";
            this.lblTong.Size = new System.Drawing.Size(10, 15);
            this.lblTong.TabIndex = 0;
            this.lblTong.Text = ".";
            // 
            // cmdXuatExcel
            // 
            this.cmdXuatExcel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmdXuatExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.cmdXuatExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmdXuatExcel.Location = new System.Drawing.Point(830, 100);
            this.cmdXuatExcel.Name = "cmdXuatExcel";
            this.cmdXuatExcel.Size = new System.Drawing.Size(90, 30);
            this.cmdXuatExcel.TabIndex = 6;
            this.cmdXuatExcel.Text = "Xuất Excel";
            this.cmdXuatExcel.UseVisualStyleBackColor = false;
            this.cmdXuatExcel.Click += new System.EventHandler(this.cmdXuatExcel_Click);
            // 
            // frmTKTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(930, 519);
            this.Controls.Add(this.cmdXuatExcel);
            this.Controls.Add(this.dgDanhSach);
            this.Controls.Add(this.cmdThongKe);
            this.Controls.Add(this.rbtDaHet);
            this.Controls.Add(this.rbtGanHet);
            this.Controls.Add(this.rbtTatCa);
            this.Controls.Add(this.lblTong);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmTKTonKho";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thống kê tồn kho";
            this.Load += new System.EventHandler(this.frmTKTonKho_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgDanhSach)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rbtTatCa;
        private System.Windows.Forms.RadioButton rbtGanHet;
        private System.Windows.Forms.RadioButton rbtDaHet;
        private System.Windows.Forms.Button cmdThongKe;
        private System.Windows.Forms.DataGridView dgDanhSach;
        private System.Windows.Forms.Label lblTong;
        private System.Windows.Forms.Button cmdXuatExcel;
    }
}