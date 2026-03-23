namespace QuanLyQuanKaraoke
{
    partial class frmChiTietHoaDonBan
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
            this.pnlTren = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.cmdX = new System.Windows.Forms.Button();
            this.pnlDuoi = new System.Windows.Forms.Panel();
            this.pnlTrai = new System.Windows.Forms.Panel();
            this.pnlPhai = new System.Windows.Forms.Panel();
            this.lblTenMatHangYC = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSLYC = new System.Windows.Forms.TextBox();
            this.cmdXacNhan = new System.Windows.Forms.Button();
            this.lblTenPhong = new System.Windows.Forms.Label();
            this.pnlTren.SuspendLayout();
            this.pnlDuoi.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTren
            // 
            this.pnlTren.Controls.Add(this.label1);
            this.pnlTren.Controls.Add(this.cmdX);
            this.pnlTren.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTren.Location = new System.Drawing.Point(0, 0);
            this.pnlTren.Name = "pnlTren";
            this.pnlTren.Size = new System.Drawing.Size(415, 30);
            this.pnlTren.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(10, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Yêu cầu phục vụ";
            // 
            // cmdX
            // 
            this.cmdX.Location = new System.Drawing.Point(387, 4);
            this.cmdX.Name = "cmdX";
            this.cmdX.Size = new System.Drawing.Size(25, 23);
            this.cmdX.TabIndex = 0;
            this.cmdX.Text = "X";
            this.cmdX.UseVisualStyleBackColor = true;
            this.cmdX.Click += new System.EventHandler(this.cmdX_Click);
            // 
            // pnlDuoi
            // 
            this.pnlDuoi.Controls.Add(this.lblTenPhong);
            this.pnlDuoi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDuoi.Location = new System.Drawing.Point(0, 108);
            this.pnlDuoi.Name = "pnlDuoi";
            this.pnlDuoi.Size = new System.Drawing.Size(415, 21);
            this.pnlDuoi.TabIndex = 0;
            // 
            // pnlTrai
            // 
            this.pnlTrai.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlTrai.Location = new System.Drawing.Point(0, 30);
            this.pnlTrai.Name = "pnlTrai";
            this.pnlTrai.Size = new System.Drawing.Size(10, 78);
            this.pnlTrai.TabIndex = 0;
            // 
            // pnlPhai
            // 
            this.pnlPhai.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlPhai.Location = new System.Drawing.Point(400, 30);
            this.pnlPhai.Name = "pnlPhai";
            this.pnlPhai.Size = new System.Drawing.Size(15, 78);
            this.pnlPhai.TabIndex = 0;
            // 
            // lblTenMatHangYC
            // 
            this.lblTenMatHangYC.AutoSize = true;
            this.lblTenMatHangYC.Location = new System.Drawing.Point(20, 40);
            this.lblTenMatHangYC.Name = "lblTenMatHangYC";
            this.lblTenMatHangYC.Size = new System.Drawing.Size(38, 15);
            this.lblTenMatHangYC.TabIndex = 1;
            this.lblTenMatHangYC.Text = "label2";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Số lượng yêu cầu:";
            // 
            // txtSLYC
            // 
            this.txtSLYC.Location = new System.Drawing.Point(130, 67);
            this.txtSLYC.Name = "txtSLYC";
            this.txtSLYC.Size = new System.Drawing.Size(140, 22);
            this.txtSLYC.TabIndex = 0;
            this.txtSLYC.Text = "1";
            this.txtSLYC.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtSLYC.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSLYC_KeyPress);
            // 
            // cmdXacNhan
            // 
            this.cmdXacNhan.Location = new System.Drawing.Point(290, 66);
            this.cmdXacNhan.Name = "cmdXacNhan";
            this.cmdXacNhan.Size = new System.Drawing.Size(75, 23);
            this.cmdXacNhan.TabIndex = 3;
            this.cmdXacNhan.Text = "Xác nhận";
            this.cmdXacNhan.UseVisualStyleBackColor = true;
            this.cmdXacNhan.Click += new System.EventHandler(this.cmdXacNhan_Click);
            // 
            // lblTenPhong
            // 
            this.lblTenPhong.AutoSize = true;
            this.lblTenPhong.Location = new System.Drawing.Point(10, 2);
            this.lblTenPhong.Name = "lblTenPhong";
            this.lblTenPhong.Size = new System.Drawing.Size(38, 15);
            this.lblTenPhong.TabIndex = 1;
            this.lblTenPhong.Text = "label2";
            // 
            // frmChiTietHoaDonBan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(415, 129);
            this.Controls.Add(this.cmdXacNhan);
            this.Controls.Add(this.txtSLYC);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblTenMatHangYC);
            this.Controls.Add(this.pnlPhai);
            this.Controls.Add(this.pnlTrai);
            this.Controls.Add(this.pnlDuoi);
            this.Controls.Add(this.pnlTren);
            this.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmChiTietHoaDonBan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmChiTietHoaDonBan_Load);
            this.pnlTren.ResumeLayout(false);
            this.pnlTren.PerformLayout();
            this.pnlDuoi.ResumeLayout(false);
            this.pnlDuoi.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTren;
        private System.Windows.Forms.Button cmdX;
        private System.Windows.Forms.Panel pnlDuoi;
        private System.Windows.Forms.Panel pnlTrai;
        private System.Windows.Forms.Panel pnlPhai;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTenMatHangYC;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSLYC;
        private System.Windows.Forms.Button cmdXacNhan;
        private System.Windows.Forms.Label lblTenPhong;
    }
}