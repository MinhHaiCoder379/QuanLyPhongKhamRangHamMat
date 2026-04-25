using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using QuanLyPhongKhamRangHamMat.DTO;
using QuanLyPhongKhamRangHamMat.DAL;

namespace QuanLyPhongKhamRangHamMat.BLL
{
    /// <summary>
    /// Business Logic Layer cho Bệnh Nhân
    /// Xử lý logic validate, kiểm tra
    /// </summary>
    public class BenhNhanBLL
    {
        private BenhNhanDAL dal = new BenhNhanDAL();

        /// <summary>
        /// Lấy toàn bộ danh sách bệnh nhân
        /// </summary>
        public List<BenhNhanDTO> GetAllBenhNhan()
        {
            return dal.GetAllBenhNhan();
        }

        /// <summary>
        /// Lấy bệnh nhân theo ID
        /// </summary>
        public BenhNhanDTO GetBenhNhanById(int id)
        {
            return dal.GetBenhNhanById(id);
        }

        /// <summary>
        /// Thêm bệnh nhân mới (có validate)
        /// </summary>
        public string ThemBenhNhan(BenhNhanDTO dto)
        {
            // Validate tên bệnh nhân
            if (string.IsNullOrWhiteSpace(dto.TenBenhNhan))
                return "Tên bệnh nhân không được để trống!";

            if (dto.TenBenhNhan.Length > 200)
                return "Tên bệnh nhân không được vượt quá 200 ký tự!";

            // Validate tuổi
            if (dto.NgaySinh.HasValue)
            {
                int tuoi = TinhTuoi(dto.NgaySinh.Value);
                if (tuoi < 0 || tuoi > 120)
                    return "Tuổi bệnh nhân phải từ 0 đến 120 tuổi!";
            }

            // Validate giới tính
            if (!string.IsNullOrWhiteSpace(dto.GioiTinh))
            {
                if (dto.GioiTinh != "Nam" && dto.GioiTinh != "Nu" && dto.GioiTinh != "Khac")
                    return "Giới tính phải là Nam, Nu hoặc Khac!";
            }

            // Validate số điện thoại
            if (!string.IsNullOrWhiteSpace(dto.SoDienThoai))
            {
                if (!KiemTraFormatSoDienThoai(dto.SoDienThoai))
                    return "Số điện thoại phải là 11 số bắt đầu từ số 0!";

                if (dal.KiemTraSoDienThoaiTonTai(dto.SoDienThoai))
                    return "Số điện thoại này đã tồn tại trong hệ thống!";
            }

            // Validate địa chỉ
            if (dto.DiaChi != null && dto.DiaChi.Length > 300)
                return "Địa chỉ không được vượt quá 300 ký tự!";

            // Gọi DAL để thêm
            try
            {
                bool result = dal.ThemBenhNhan(dto);
                if (result)
                    return "OK";
                else
                    return "Thêm bệnh nhân thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }

        /// <summary>
        /// Sửa thông tin bệnh nhân (có validate)
        /// </summary>
        public string SuaBenhNhan(BenhNhanDTO dto)
        {
            // Validate ID
            if (dto.Id <= 0)
                return "ID bệnh nhân không hợp lệ!";

            if (!dal.KiemTraBenhNhanTonTai(dto.Id))
                return "Bệnh nhân không tồn tại!";

            // Validate tên bệnh nhân
            if (string.IsNullOrWhiteSpace(dto.TenBenhNhan))
                return "Tên bệnh nhân không được để trống!";

            if (dto.TenBenhNhan.Length > 200)
                return "Tên bệnh nhân không được vượt quá 200 ký tự!";

            // Validate tuổi
            if (dto.NgaySinh.HasValue)
            {
                int tuoi = TinhTuoi(dto.NgaySinh.Value);
                if (tuoi < 0 || tuoi > 120)
                    return "Tuổi bệnh nhân phải từ 0 đến 120 tuổi!";
            }

            // Validate giới tính
            if (!string.IsNullOrWhiteSpace(dto.GioiTinh))
            {
                if (dto.GioiTinh != "Nam" && dto.GioiTinh != "Nu" && dto.GioiTinh != "Khac")
                    return "Giới tính phải là Nam, Nu hoặc Khac!";
            }

            // Validate số điện thoại
            if (!string.IsNullOrWhiteSpace(dto.SoDienThoai))
            {
                if (!KiemTraFormatSoDienThoai(dto.SoDienThoai))
                    return "Số điện thoại phải là 11 số bắt đầu từ số 0!";

                if (dal.KiemTraSoDienThoaiTonTai(dto.SoDienThoai, dto.Id))
                    return "Số điện thoại này đã tồn tại trong hệ thống!";
            }

            // Validate địa chỉ
            if (dto.DiaChi != null && dto.DiaChi.Length > 300)
                return "Địa chỉ không được vượt quá 300 ký tự!";

            // Gọi DAL để sửa
            try
            {
                bool result = dal.SuaBenhNhan(dto);
                if (result)
                    return "OK";
                else
                    return "Sửa bệnh nhân thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }

        /// <summary>
        /// Xóa bệnh nhân (kiểm tra ràng buộc khóa ngoài)
        /// </summary>
        public string XoaBenhNhan(int id)
        {
            // Validate ID
            if (id <= 0)
                return "ID bệnh nhân không hợp lệ!";

            if (!dal.KiemTraBenhNhanTonTai(id))
                return "Bệnh nhân không tồn tại!";

            // Kiểm tra bệnh nhân có liên kết trong bảng khác không
            if (dal.KiemTraBenhNhanCoLienKet(id))
                return "Không thể xóa! Bệnh nhân này đang có liên kết trong lịch hẹn, hồ sơ khám hoặc hóa đơn.";

            // Gọi DAL để xóa
            try
            {
                bool result = dal.XoaBenhNhan(id);
                if (result)
                    return "OK";
                else
                    return "Xóa bệnh nhân thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }

        /// <summary>
        /// Tính tuổi từ ngày sinh
        /// </summary>
        private int TinhTuoi(DateTime ngaySinh)
        {
            DateTime now = DateTime.Now;
            int tuoi = now.Year - ngaySinh.Year;

            if (ngaySinh.Date > now.AddYears(-tuoi).Date)
            {
                tuoi--;
            }

            return tuoi;
        }

        /// <summary>
        /// Kiểm tra format số điện thoại (11 số bắt đầu từ 0)
        /// </summary>
        private bool KiemTraFormatSoDienThoai(string soDienThoai)
        {
            if (string.IsNullOrWhiteSpace(soDienThoai))
                return false;

            string pattern = @"^0\d{10}$";
            return Regex.IsMatch(soDienThoai, pattern);
        }
    }
}
