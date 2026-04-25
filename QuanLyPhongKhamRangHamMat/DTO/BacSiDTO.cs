using System;

namespace QuanLyPhongKhamRangHamMat.DTO
{
    /// <summary>
    /// Data Transfer Object cho Bác Sĩ
    /// </summary>
    public class BacSiDTO
    {
        public int Id { get; set; }
        public string TenBacSi { get; set; }
        public string ChuyenKhoa { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
