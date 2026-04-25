namespace QuanLyPhongKhamRangHamMat.GUI
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMenu      = new System.Windows.Forms.Panel();
            this.panelLogo      = new System.Windows.Forms.Panel();
            this.lblLogo        = new System.Windows.Forms.Label();
            this.btnMenu        = new System.Windows.Forms.Button();
            this.btnBenhNhan    = new System.Windows.Forms.Button();
            this.btnBacSi       = new System.Windows.Forms.Button();
            this.btnLichHen     = new System.Windows.Forms.Button();
            this.btnDichVu      = new System.Windows.Forms.Button();
            this.btnHoaDon      = new System.Windows.Forms.Button();
            this.btnBaoCao      = new System.Windows.Forms.Button();
            this.btnDangXuat    = new System.Windows.Forms.Button();
            this.panelTop       = new System.Windows.Forms.Panel();
            this.lblTitle       = new System.Windows.Forms.Label();
            this.lblUserInfo    = new System.Windows.Forms.Label();
            this.btnMinimize    = new System.Windows.Forms.Button();
            this.btnMaximize    = new System.Windows.Forms.Button();
            this.btnClose       = new System.Windows.Forms.Button();
            this.panelDesktop   = new System.Windows.Forms.Panel();
            this.panelMenu.SuspendLayout();
            this.panelLogo.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.FromArgb(22, 160, 133);
            this.panelMenu.Controls.Add(this.btnDangXuat);
            this.panelMenu.Controls.Add(this.btnBaoCao);
            this.panelMenu.Controls.Add(this.btnHoaDon);
            this.panelMenu.Controls.Add(this.btnDichVu);
            this.panelMenu.Controls.Add(this.btnLichHen);
            this.panelMenu.Controls.Add(this.btnBacSi);
            this.panelMenu.Controls.Add(this.btnBenhNhan);
            this.panelMenu.Controls.Add(this.btnMenu);
            this.panelMenu.Controls.Add(this.panelLogo);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(230, 700);
            this.panelMenu.TabIndex = 0;
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.panelLogo.Controls.Add(this.lblLogo);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(230, 80);
            this.panelLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.White;
            this.lblLogo.Location = new System.Drawing.Point(0, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(230, 80);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "🦷 PHÒNG KHÁM\nRĂNG HÀM MẶT";
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnMenu
            // 
            this.btnMenu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Location = new System.Drawing.Point(0, 80);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(230, 45);
            this.btnMenu.TabIndex = 1;
            this.btnMenu.Tag = "≡  Menu";
            this.btnMenu.Text = "≡  Menu";
            this.btnMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnBenhNhan
            // 
            this.btnBenhNhan.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBenhNhan.FlatAppearance.BorderSize = 0;
            this.btnBenhNhan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.btnBenhNhan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBenhNhan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBenhNhan.ForeColor = System.Drawing.Color.White;
            this.btnBenhNhan.Location = new System.Drawing.Point(0, 125);
            this.btnBenhNhan.Name = "btnBenhNhan";
            this.btnBenhNhan.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnBenhNhan.Size = new System.Drawing.Size(230, 55);
            this.btnBenhNhan.TabIndex = 2;
            this.btnBenhNhan.Tag = "Quản Lý Bệnh Nhân";
            this.btnBenhNhan.Text = "👤  Bệnh Nhân";
            this.btnBenhNhan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBenhNhan.UseVisualStyleBackColor = false;
            this.btnBenhNhan.Click += new System.EventHandler(this.btnBenhNhan_Click);
            // 
            // btnBacSi
            // 
            this.btnBacSi.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBacSi.FlatAppearance.BorderSize = 0;
            this.btnBacSi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.btnBacSi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBacSi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBacSi.ForeColor = System.Drawing.Color.White;
            this.btnBacSi.Location = new System.Drawing.Point(0, 180);
            this.btnBacSi.Name = "btnBacSi";
            this.btnBacSi.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnBacSi.Size = new System.Drawing.Size(230, 55);
            this.btnBacSi.TabIndex = 3;
            this.btnBacSi.Tag = "Quản Lý Bác Sĩ";
            this.btnBacSi.Text = "⚕  Bác Sĩ";
            this.btnBacSi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBacSi.UseVisualStyleBackColor = false;
            this.btnBacSi.Click += new System.EventHandler(this.btnBacSi_Click);
            // 
            // btnLichHen
            // 
            this.btnLichHen.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLichHen.FlatAppearance.BorderSize = 0;
            this.btnLichHen.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.btnLichHen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLichHen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLichHen.ForeColor = System.Drawing.Color.White;
            this.btnLichHen.Location = new System.Drawing.Point(0, 235);
            this.btnLichHen.Name = "btnLichHen";
            this.btnLichHen.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnLichHen.Size = new System.Drawing.Size(230, 55);
            this.btnLichHen.TabIndex = 4;
            this.btnLichHen.Tag = "Quản Lý Lịch Hẹn";
            this.btnLichHen.Text = "📅  Lịch Hẹn";
            this.btnLichHen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLichHen.UseVisualStyleBackColor = false;
            this.btnLichHen.Click += new System.EventHandler(this.btnLichHen_Click);
            // 
            // btnDichVu
            // 
            this.btnDichVu.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDichVu.FlatAppearance.BorderSize = 0;
            this.btnDichVu.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.btnDichVu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDichVu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDichVu.ForeColor = System.Drawing.Color.White;
            this.btnDichVu.Location = new System.Drawing.Point(0, 290);
            this.btnDichVu.Name = "btnDichVu";
            this.btnDichVu.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnDichVu.Size = new System.Drawing.Size(230, 55);
            this.btnDichVu.TabIndex = 5;
            this.btnDichVu.Tag = "Quản Lý Dịch Vụ";
            this.btnDichVu.Text = "🦷  Dịch Vụ";
            this.btnDichVu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDichVu.UseVisualStyleBackColor = false;
            this.btnDichVu.Click += new System.EventHandler(this.btnDichVu_Click);
            // 
            // btnHoaDon
            // 
            this.btnHoaDon.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHoaDon.FlatAppearance.BorderSize = 0;
            this.btnHoaDon.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.btnHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHoaDon.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnHoaDon.ForeColor = System.Drawing.Color.White;
            this.btnHoaDon.Location = new System.Drawing.Point(0, 345);
            this.btnHoaDon.Name = "btnHoaDon";
            this.btnHoaDon.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnHoaDon.Size = new System.Drawing.Size(230, 55);
            this.btnHoaDon.TabIndex = 6;
            this.btnHoaDon.Tag = "Quản Lý Hóa Đơn";
            this.btnHoaDon.Text = "🧾  Hóa Đơn";
            this.btnHoaDon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHoaDon.UseVisualStyleBackColor = false;
            this.btnHoaDon.Click += new System.EventHandler(this.btnHoaDon_Click);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBaoCao.FlatAppearance.BorderSize = 0;
            this.btnBaoCao.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(17, 122, 101);
            this.btnBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnBaoCao.Location = new System.Drawing.Point(0, 400);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnBaoCao.Size = new System.Drawing.Size(230, 55);
            this.btnBaoCao.TabIndex = 7;
            this.btnBaoCao.Tag = "Báo Cáo Thống Kê";
            this.btnBaoCao.Text = "📊  Báo Cáo";
            this.btnBaoCao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBaoCao.UseVisualStyleBackColor = false;
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(0, 645);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnDangXuat.Size = new System.Drawing.Size(230, 55);
            this.btnDangXuat.TabIndex = 8;
            this.btnDangXuat.Tag = "Đăng Xuất";
            this.btnDangXuat.Text = "🚪  Đăng Xuất";
            this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelTop.Controls.Add(this.btnClose);
            this.panelTop.Controls.Add(this.btnMaximize);
            this.panelTop.Controls.Add(this.btnMinimize);
            this.panelTop.Controls.Add(this.lblUserInfo);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(230, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(970, 70);
            this.panelTop.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 160, 133);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(500, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HỆ THỐNG QUẢN LÝ PHÒNG KHÁM";
            // 
            // lblUserInfo
            // 
            this.lblUserInfo.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.lblUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblUserInfo.Location = new System.Drawing.Point(680, 20);
            this.lblUserInfo.Name = "lblUserInfo";
            this.lblUserInfo.Size = new System.Drawing.Size(200, 30);
            this.lblUserInfo.TabIndex = 1;
            this.lblUserInfo.Text = "Xin chào, Guest";
            this.lblUserInfo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnMinimize.FlatAppearance.BorderSize = 0;
            this.btnMinimize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.Font = new System.Drawing.Font("Webdings", 10F);
            this.btnMinimize.Location = new System.Drawing.Point(880, 0);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(30, 30);
            this.btnMinimize.TabIndex = 2;
            this.btnMinimize.Text = "0";
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnMaximize
            // 
            this.btnMaximize.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnMaximize.FlatAppearance.BorderSize = 0;
            this.btnMaximize.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMaximize.Font = new System.Drawing.Font("Webdings", 10F);
            this.btnMaximize.Location = new System.Drawing.Point(910, 0);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(30, 30);
            this.btnMaximize.TabIndex = 3;
            this.btnMaximize.Text = "1";
            this.btnMaximize.UseVisualStyleBackColor = true;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)(System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right));
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Red;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Webdings", 10F);
            this.btnClose.ForeColor = System.Drawing.Color.Red;
            this.btnClose.Location = new System.Drawing.Point(940, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(30, 30);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "r";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // panelDesktop
            // 
            this.panelDesktop.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);
            this.panelDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktop.Location = new System.Drawing.Point(230, 70);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(970, 630);
            this.panelDesktop.TabIndex = 2;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelMenu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hệ Thống Quản Lý Phòng Khám Răng Hàm Mặt";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.panelMenu.ResumeLayout(false);
            this.panelLogo.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Button btnBenhNhan;
        private System.Windows.Forms.Button btnBacSi;
        private System.Windows.Forms.Button btnLichHen;
        private System.Windows.Forms.Button btnDichVu;
        private System.Windows.Forms.Button btnHoaDon;
        private System.Windows.Forms.Button btnBaoCao;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserInfo;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panelDesktop;
    }
}
