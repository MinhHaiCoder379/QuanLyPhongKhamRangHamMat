using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyPhongKhamRangHamMat.GUI
{
    public partial class FrmMain : Form
    {
        private Form activeForm = null;

        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Hiển thị thông tin người dùng
            if (!string.IsNullOrEmpty(GlobalSession.FullName))
                lblUserInfo.Text = "Xin chào, " + GlobalSession.FullName;
            else if (!string.IsNullOrEmpty(GlobalSession.Username))
                lblUserInfo.Text = "Xin chào, " + GlobalSession.Username;
        }

        // Mở form con vào panelDesktop
        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Clear();
            panelDesktop.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
        }

        // Highlight button đang active
        private void SetActiveButton(Button btn)
        {
            // Reset màu tất cả button
            foreach (Button b in panelMenu.Controls.OfType<Button>())
            {
                b.BackColor = System.Drawing.Color.FromArgb(22, 160, 133);
            }
            // Highlight button được chọn
            if (btn != btnDangXuat)
                btn.BackColor = System.Drawing.Color.FromArgb(17, 122, 101);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (panelMenu.Width > 150)
            {
                panelMenu.Width = 70;
                lblLogo.Text = "🦷";
                foreach (Button b in panelMenu.Controls.OfType<Button>())
                {
                    string tag = b.Tag?.ToString() ?? "";
                    b.Text = b.Text.Length > 2 ? b.Text.Substring(0, 2) : b.Text;
                    b.Padding = new Padding(0);
                    b.TextAlign = ContentAlignment.MiddleCenter;
                }
            }
            else
            {
                panelMenu.Width = 230;
                lblLogo.Text = "🦷 PHÒNG KHÁM\nRĂNG HÀM MẶT";
                btnBenhNhan.Text = "👤  Bệnh Nhân";
                btnBacSi.Text = "⚕  Bác Sĩ";
                btnLichHen.Text = "📅  Lịch Hẹn";
                btnDichVu.Text = "🦷  Dịch Vụ";
                btnHoaDon.Text = "🧾  Hóa Đơn";
                btnBaoCao.Text = "📊  Báo Cáo";
                btnDangXuat.Text = "🚪  Đăng Xuất";
                btnMenu.Text = "≡  Menu";

                foreach (Button b in panelMenu.Controls.OfType<Button>())
                {
                    b.Padding = new Padding(15, 0, 0, 0);
                    b.TextAlign = ContentAlignment.MiddleLeft;
                }
            }
        }

        private void btnBenhNhan_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnBenhNhan);
            OpenChildForm(new FrmBenhNhan());
        }

        private void btnBacSi_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnBacSi);
            // TODO: OpenChildForm(new FrmBacSi());
            HienThongBaoGiuaMH("Chức năng Quản Lý Bác Sĩ đang phát triển...");
        }

        private void btnLichHen_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnLichHen);
            // TODO: OpenChildForm(new FrmLichHen());
            HienThongBaoGiuaMH("Chức năng Quản Lý Lịch Hẹn đang phát triển...");
        }

        private void btnDichVu_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnDichVu);
            HienThongBaoGiuaMH("Chức năng Quản Lý Dịch Vụ đang phát triển...");
        }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnHoaDon);
            HienThongBaoGiuaMH("Chức năng Quản Lý Hóa Đơn đang phát triển...");
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            SetActiveButton(btnBaoCao);
            HienThongBaoGiuaMH("Chức năng Báo Cáo Thống Kê đang phát triển...");
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Hide();
                new FrmDangNhap().Show();
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            this.WindowState = this.WindowState == FormWindowState.Normal
                ? FormWindowState.Maximized
                : FormWindowState.Normal;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Hiển thị thông báo chính giữa màn hình desktop
        private void HienThongBaoGiuaMH(string message)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm = null;
            }

            panelDesktop.Controls.Clear();

            Label lbl = new Label
            {
                Text = message,
                Font = new Font("Segoe UI", 14F),
                ForeColor = Color.FromArgb(22, 160, 133),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            panelDesktop.Controls.Add(lbl);
        }
    }
}
