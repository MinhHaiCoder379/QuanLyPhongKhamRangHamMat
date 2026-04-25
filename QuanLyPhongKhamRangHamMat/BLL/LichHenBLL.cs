using System;
using System.Collections.Generic;
using QuanLyPhongKhamRangHamMat.DTO;
using QuanLyPhongKhamRangHamMat.DAL;

namespace QuanLyPhongKhamRangHamMat.BLL
{
    /// <summary>
    /// Business Logic Layer cho Lịch Hẹn
    /// Xử lý logic validate, kiểm tra
    /// </summary>
    public class LichHenBLL
    {
        private LichHenDAL dal = new LichHenDAL();

        /// <summary>
        /// Lấy toàn bộ danh sách lịch hẹn
        /// </summary>
        public List<LichHenDTO> GetAllLichHen()
        {
            return dal.GetAllLichHen();
        }

        /// <summary>
        /// Lấy lịch hẹn theo ID
        /// </summary>
        public LichHenDTO GetLichHenById(int id)
        {
            return dal.GetLichHenById(id);
        }

        /// <summary>
        /// Thêm lịch hẹn mới (có validate)
        /// </summary>
        public string ThemLichHen(LichHenDTO dto)
        {
            // Validate BenhNhanId
            if (dto.BenhNhanId <= 0)
                return "Vui lòng chọn bệnh nhân!";

            // Validate BacSiId
            if (dto.BacSiId <= 0)
                return "Vui lòng chọn bác sĩ!";

            // Validate NgayHen (không được là ngày trong quá khứ)
            if (dto.NgayHen.Date < DateTime.Now.Date)
                return "Ngày hẹn không được là ngày trong quá khứ!";

            // Validate GioHen (kiểm tra format giờ hợp lệ)
            if (dto.GioHen < TimeSpan.Zero || dto.GioHen >= TimeSpan.FromHours(24))
                return "Giờ hẹn không hợp lệ!";

            // Kiểm tra trùng lịch (bệnh nhân không được hẹn 2 lần cùng ngày + giờ)
            if (dal.KiemTraLichHenTrung(dto.BenhNhanId, dto.NgayHen, dto.GioHen))
                return "Bệnh nhân này đã có lịch hẹn vào ngày giờ này rồi!";

            // Validate TrangThai
            if (!string.IsNullOrWhiteSpace(dto.TrangThai))
            {
                if (dto.TrangThai != "ChoXacNhan" && dto.TrangThai != "DaXacNhan" && 
                    dto.TrangThai != "DaKham" && dto.TrangThai != "DaHuy")
                    return "Trạng thái không hợp lệ!";
            }
            else
            {
                dto.TrangThai = "ChoXacNhan";
            }

            // Validate GhiChu
            if (dto.GhiChu != null && dto.GhiChu.Length > 500)
                return "Ghi chú không được vượt quá 500 ký tự!";

            // Gọi DAL để thêm
            try
            {
                bool result = dal.ThemLichHen(dto);
                if (result)
                    return "OK";
                else
                    return "Thêm lịch hẹn thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }

        /// <summary>
        /// Sửa lịch hẹn (có validate)
        /// </summary>
        public string SuaLichHen(LichHenDTO dto)
        {
            // Validate ID
            if (dto.Id <= 0)
                return "ID lịch hẹn không hợp lệ!";

            if (!dal.KiemTraLichHenTonTai(dto.Id))
                return "Lịch hẹn không tồn tại!";

            // Validate BenhNhanId
            if (dto.BenhNhanId <= 0)
                return "Vui lòng chọn bệnh nhân!";

            // Validate BacSiId
            if (dto.BacSiId <= 0)
                return "Vui lòng chọn bác sĩ!";

            // Validate NgayHen
            if (dto.NgayHen.Date < DateTime.Now.Date)
                return "Ngày hẹn không được là ngày trong quá khứ!";

            // Validate GioHen
            if (dto.GioHen < TimeSpan.Zero || dto.GioHen >= TimeSpan.FromHours(24))
                return "Giờ hẹn không hợp lệ!";

            // Kiểm tra trùng lịch (ngoại trừ chính nó)
            if (dal.KiemTraLichHenTrung(dto.BenhNhanId, dto.NgayHen, dto.GioHen, dto.Id))
                return "Bệnh nhân này đã có lịch hẹn vào ngày giờ này rồi!";

            // Validate TrangThai
            if (!string.IsNullOrWhiteSpace(dto.TrangThai))
            {
                if (dto.TrangThai != "ChoXacNhan" && dto.TrangThai != "DaXacNhan" && 
                    dto.TrangThai != "DaKham" && dto.TrangThai != "DaHuy")
                    return "Trạng thái không hợp lệ!";
            }
            else
            {
                dto.TrangThai = "ChoXacNhan";
            }

            // Validate GhiChu
            if (dto.GhiChu != null && dto.GhiChu.Length > 500)
                return "Ghi chú không được vượt quá 500 ký tự!";

            // Gọi DAL để sửa
            try
            {
                bool result = dal.SuaLichHen(dto);
                if (result)
                    return "OK";
                else
                    return "Sửa lịch hẹn thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }

        /// <summary>
        /// Xóa lịch hẹn
        /// CHỈ cho phép xóa lịch hẹn có trạng thái "ChoXacNhan" hoặc "DaXacNhan"
        /// KHÔNG được xóa "DaKham" hoặc "DaHuy"
        /// </summary>
        public string XoaLichHen(int id)
        {
            // Validate ID
            if (id <= 0)
                return "ID lịch hẹn không hợp lệ!";

            if (!dal.KiemTraLichHenTonTai(id))
                return "Lịch hẹn không tồn tại!";

            // Lấy trạng thái và kiểm tra
            string trangThai = dal.GetTrangThaiLichHen(id);

            if (trangThai == "DaKham" || trangThai == "DaHuy")
                return $"Không thể xóa lịch hẹn có trạng thái '{trangThai}'!";

            // Gọi DAL để xóa
            try
            {
                bool result = dal.XoaLichHen(id);
                if (result)
                    return "OK";
                else
                    return "Xóa lịch hẹn thất bại!";
            }
            catch (Exception ex)
            {
                return "Lỗi: " + ex.Message;
            }
        }
    }
}
