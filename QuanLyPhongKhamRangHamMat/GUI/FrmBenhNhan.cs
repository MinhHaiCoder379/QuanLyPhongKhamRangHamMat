using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhongKhamRangHamMat.DTO;
using QuanLyPhongKhamRangHamMat.BLL;

namespace QuanLyPhongKhamRangHamMat.GUI
{
    public partial class FrmBenhNhan : Form
    {
        private BenhNhanBLL bll = new BenhNhanBLL();
        private int selectedId = 0;

        public FrmBenhNhan()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Form Load: Khởi tạo dữ liệu
        /// </summary>
        private void FrmBenhNhan_Load(object sender, EventArgs e)
        {
            LoadDanhSachBenhNhan();
            ResetForm();
        }

        /// <summary>
        /// Tải danh sách bệnh nhân vào DataGridView
        /// </summary>
        private void LoadDanhSachBenhNhan()
        {
            try
            {
                List<BenhNhanDTO> list = bll.GetAllBenhNhan();

                dgvBenhNhan.DataSource = null;
                dgvBenhNhan.DataSource = list;

                if (dgvBenhNhan.Columns.Count > 0)
                {
                    dgvBenhNhan.Columns["Id"].HeaderText = "ID";
                    dgvBenhNhan.Columns["TenBenhNhan"].HeaderText = "Tên Bệnh Nhân";
                    dgvBenhNhan.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                    dgvBenhNhan.Columns["GioiTinh"].HeaderText = "Giới Tính";
                    dgvBenhNhan.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                    dgvBenhNhan.Columns["DiaChi"].HeaderText = "Địa Chỉ";
                    dgvBenhNhan.Columns["NgayTao"].HeaderText = "Ngày Tạo";

                    dgvBenhNhan.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    dgvBenhNhan.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    dgvBenhNhan.AutoResizeColumns();
                }

                HienThongBao($"Tải thành công {list.Count} bệnh nhân", Color.Green);
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi khi tải danh sách: " + ex.Message, Color.Red);
            }
        }

        /// <summary>
        /// Khi click vào một dòng trong DataGridView
        /// </summary>
        private void dgvBenhNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return;

                DataGridViewRow row = dgvBenhNhan.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtTenBenhNhan.Text = row.Cells["TenBenhNhan"].Value.ToString();

                if (row.Cells["NgaySinh"].Value != null && row.Cells["NgaySinh"].Value != DBNull.Value)
                {
                    dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
                }

                cbGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString() ?? "";
                txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";

                HienThongBao($"Đã chọn bệnh nhân ID: {selectedId}", Color.Blue);
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi: " + ex.Message, Color.Red);
            }
        }

        /// <summary>
        /// Button Thêm: Thêm bệnh nhân mới
        /// </summary>
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTenBenhNhan.Text))
                {
                    HienThongBao("Vui lòng nhập tên bệnh nhân!", Color.Red);
                    return;
                }

                BenhNhanDTO dto = new BenhNhanDTO
                {
                    TenBenhNhan = txtTenBenhNhan.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Checked ? (DateTime?)dtpNgaySinh.Value : null,
                    GioiTinh = cbGioiTinh.SelectedItem?.ToString() ?? "",
                    SoDienThoai = txtSoDienThoai.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim()
                };

                string result = bll.ThemBenhNhan(dto);

                if (result == "OK")
                {
                    HienThongBao("Thêm bệnh nhân thành công!", Color.Green);
                    LoadDanhSachBenhNhan();
                    ResetForm();
                }
                else
                {
                    HienThongBao(result, Color.Red);
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi: " + ex.Message, Color.Red);
            }
        }

        /// <summary>
        /// Button Sửa: Sửa thông tin bệnh nhân đã chọn
        /// </summary>
        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId <= 0)
                {
                    HienThongBao("Vui lòng chọn bệnh nhân để sửa!", Color.Red);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTenBenhNhan.Text))
                {
                    HienThongBao("Vui lòng nhập tên bệnh nhân!", Color.Red);
                    return;
                }

                BenhNhanDTO dto = new BenhNhanDTO
                {
                    Id = selectedId,
                    TenBenhNhan = txtTenBenhNhan.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Checked ? (DateTime?)dtpNgaySinh.Value : null,
                    GioiTinh = cbGioiTinh.SelectedItem?.ToString() ?? "",
                    SoDienThoai = txtSoDienThoai.Text.Trim(),
                    DiaChi = txtDiaChi.Text.Trim()
                };

                string result = bll.SuaBenhNhan(dto);

                if (result == "OK")
                {
                    HienThongBao("Sửa bệnh nhân thành công!", Color.Green);
                    LoadDanhSachBenhNhan();
                    ResetForm();
                }
                else
                {
                    HienThongBao(result, Color.Red);
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi: " + ex.Message, Color.Red);
            }
        }

        /// <summary>
        /// Button Xóa: Xóa bệnh nhân đã chọn
        /// </summary>
        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedId <= 0)
                {
                    HienThongBao("Vui lòng chọn bệnh nhân để xóa!", Color.Red);
                    return;
                }

                DialogResult confirmResult = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa bệnh nhân ID: {selectedId}?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    string result = bll.XoaBenhNhan(selectedId);

                    if (result == "OK")
                    {
                        HienThongBao("Xóa bệnh nhân thành công!", Color.Green);
                        LoadDanhSachBenhNhan();
                        ResetForm();
                    }
                    else
                    {
                        HienThongBao(result, Color.Red);
                    }
                }
            }
            catch (Exception ex)
            {
                HienThongBao("Lỗi: " + ex.Message, Color.Red);
            }
        }

        /// <summary>
        /// Button Reset: Xóa toàn bộ dữ liệu nhập liệu
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
            HienThongBao("Đã xóa dữ liệu nhập liệu!", Color.Blue);
        }

        /// <summary>
        /// Helper: Reset form
        /// </summary>
        private void ResetForm()
        {
            txtTenBenhNhan.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            cbGioiTinh.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;
            dtpNgaySinh.Checked = false;
            selectedId = 0;
            lblThongBao.Text = "";
        }

        /// <summary>
        /// Helper: Hiển thị thông báo
        /// </summary>
        private void HienThongBao(string message, Color color)
        {
            lblThongBao.Text = message;
            lblThongBao.ForeColor = color;
        }
    }
}
