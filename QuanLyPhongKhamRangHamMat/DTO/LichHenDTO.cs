using System;

namespace QuanLyPhongKhamRangHamMat.DTO
{
    /// <summary>
    /// Data Transfer Object cho Lịch Hẹn
    /// Dùng để vận chuyển dữ liệu giữa các layer
    /// </summary>
    public class LichHenDTO
    {
        public int Id { get; set; }
        public int BenhNhanId { get; set; }
        public int BacSiId { get; set; }
        public string TenBenhNhan { get; set; }
        public string TenBacSi { get; set; }
        public DateTime NgayHen { get; set; }
        public TimeSpan GioHen { get; set; }
        public string TrangThai { get; set; }
        public string GhiChu { get; set; }
    }
}
