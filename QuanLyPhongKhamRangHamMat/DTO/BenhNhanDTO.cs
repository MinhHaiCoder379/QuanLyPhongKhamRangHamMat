using System;

namespace QuanLyPhongKhamRangHamMat.DTO
{
    /// <summary>
    /// Data Transfer Object cho Bệnh Nhân
    /// Dùng để vận chuyển dữ liệu giữa các layer
    /// </summary>
    public class BenhNhanDTO
    {
        public int Id { get; set; }
        public string TenBenhNhan { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
