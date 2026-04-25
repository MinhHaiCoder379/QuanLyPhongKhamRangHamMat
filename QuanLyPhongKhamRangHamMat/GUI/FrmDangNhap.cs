using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyPhongKhamRangHamMat.GUI
{
    public partial class FrmDangNhap : Form
    {
        private string connectionString = "Server=DESKTOP-NB03MF0\\CAOHAI;Database=QuanLyPhongKhamRangHamMat;User Id=admin;Password=caohai2606;";

        public FrmDangNhap()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblStatus.Text = "⚠ Vui lòng nhập đầy đủ thông tin!";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Đang xử lý...";
            lblStatus.Text = "";
            Application.DoEvents();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT Id, TenDangNhap, HoTen, VaiTro 
                                     FROM NguoiDung 
                                     WHERE TenDangNhap = @Username 
                                       AND MatKhau = @Password 
                                       AND TrangThai = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                GlobalSession.UserId    = (int)reader["Id"];
                                GlobalSession.Username  = reader["TenDangNhap"].ToString();
                                GlobalSession.FullName  = reader["HoTen"].ToString();
                                GlobalSession.Role      = reader["VaiTro"].ToString();

                                FrmMain mainForm = new FrmMain();
                                mainForm.Show();
                                this.Hide();
                            }
                            else
                            {
                                lblStatus.Text = "✗ Sai tên đăng nhập hoặc mật khẩu!";
                                lblStatus.ForeColor = Color.Red;
                                btnLogin.Enabled = true;
                                btnLogin.Text = "Đăng Nhập";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "✗ Lỗi: " + ex.Message;
                lblStatus.ForeColor = Color.Red;
                btnLogin.Enabled = true;
                btnLogin.Text = "Đăng Nhập";
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
