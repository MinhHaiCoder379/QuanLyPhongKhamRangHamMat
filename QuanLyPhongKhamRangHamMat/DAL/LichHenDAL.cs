using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyPhongKhamRangHamMat.DTO;

namespace QuanLyPhongKhamRangHamMat.DAL
{
    /// <summary>
    /// Data Access Layer cho Lịch Hẹn
    /// Xử lý toàn bộ truy vấn database
    /// </summary>
    public class LichHenDAL
    {
        private string connectionString = "Server=DESKTOP-NB03MF0\\CAOHAI;Database=QuanLyPhongKhamRangHamMat;User Id=admin;Password=caohai2606;";

        /// <summary>
        /// Lấy toàn bộ danh sách lịch hẹn (kèm tên bệnh nhân + tên bác sĩ)
        /// </summary>
        public List<LichHenDTO> GetAllLichHen()
        {
            List<LichHenDTO> list = new List<LichHenDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                        lh.Id,
                                        lh.BenhNhanId,
                                        lh.BacSiId,
                                        bn.TenBenhNhan,
                                        bs.TenBacSi,
                                        lh.NgayHen,
                                        lh.GioHen,
                                        lh.TrangThai,
                                        lh.GhiChu
                                    FROM LichHen lh
                                    JOIN BenhNhan bn ON lh.BenhNhanId = bn.Id
                                    JOIN BacSi bs ON lh.BacSiId = bs.Id
                                    ORDER BY lh.NgayHen DESC, lh.GioHen DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                LichHenDTO dto = new LichHenDTO
                                {
                                    Id = (int)reader["Id"],
                                    BenhNhanId = (int)reader["BenhNhanId"],
                                    BacSiId = (int)reader["BacSiId"],
                                    TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                    TenBacSi = reader["TenBacSi"].ToString(),
                                    NgayHen = (DateTime)reader["NgayHen"],
                                    GioHen = (TimeSpan)reader["GioHen"],
                                    TrangThai = reader["TrangThai"].ToString(),
                                    GhiChu = reader["GhiChu"] == DBNull.Value ? "" : reader["GhiChu"].ToString()
                                };
                                list.Add(dto);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }

            return list;
        }

        /// <summary>
        /// Lấy lịch hẹn theo ID
        /// </summary>
        public LichHenDTO GetLichHenById(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT 
                                        lh.Id,
                                        lh.BenhNhanId,
                                        lh.BacSiId,
                                        bn.TenBenhNhan,
                                        bs.TenBacSi,
                                        lh.NgayHen,
                                        lh.GioHen,
                                        lh.TrangThai,
                                        lh.GhiChu
                                    FROM LichHen lh
                                    JOIN BenhNhan bn ON lh.BenhNhanId = bn.Id
                                    JOIN BacSi bs ON lh.BacSiId = bs.Id
                                    WHERE lh.Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new LichHenDTO
                                {
                                    Id = (int)reader["Id"],
                                    BenhNhanId = (int)reader["BenhNhanId"],
                                    BacSiId = (int)reader["BacSiId"],
                                    TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                    TenBacSi = reader["TenBacSi"].ToString(),
                                    NgayHen = (DateTime)reader["NgayHen"],
                                    GioHen = (TimeSpan)reader["GioHen"],
                                    TrangThai = reader["TrangThai"].ToString(),
                                    GhiChu = reader["GhiChu"] == DBNull.Value ? "" : reader["GhiChu"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }

            return null;
        }

        /// <summary>
        /// Thêm lịch hẹn mới
        /// </summary>
        public bool ThemLichHen(LichHenDTO dto)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO LichHen (BenhNhanId, BacSiId, NgayHen, GioHen, TrangThai, GhiChu)
                                     VALUES (@BenhNhanId, @BacSiId, @NgayHen, @GioHen, @TrangThai, @GhiChu)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BenhNhanId", dto.BenhNhanId);
                        cmd.Parameters.AddWithValue("@BacSiId", dto.BacSiId);
                        cmd.Parameters.AddWithValue("@NgayHen", dto.NgayHen);
                        cmd.Parameters.AddWithValue("@GioHen", dto.GioHen);
                        cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai ?? "ChoXacNhan");
                        cmd.Parameters.AddWithValue("@GhiChu", dto.GhiChu ?? "");

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }
        }

        /// <summary>
        /// Sửa thông tin lịch hẹn
        /// </summary>
        public bool SuaLichHen(LichHenDTO dto)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE LichHen 
                                     SET BenhNhanId = @BenhNhanId,
                                         BacSiId = @BacSiId,
                                         NgayHen = @NgayHen,
                                         GioHen = @GioHen,
                                         TrangThai = @TrangThai,
                                         GhiChu = @GhiChu
                                     WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", dto.Id);
                        cmd.Parameters.AddWithValue("@BenhNhanId", dto.BenhNhanId);
                        cmd.Parameters.AddWithValue("@BacSiId", dto.BacSiId);
                        cmd.Parameters.AddWithValue("@NgayHen", dto.NgayHen);
                        cmd.Parameters.AddWithValue("@GioHen", dto.GioHen);
                        cmd.Parameters.AddWithValue("@TrangThai", dto.TrangThai ?? "ChoXacNhan");
                        cmd.Parameters.AddWithValue("@GhiChu", dto.GhiChu ?? "");

                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }
        }

        /// <summary>
        /// Xóa lịch hẹn
        /// </summary>
        public bool XoaLichHen(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM LichHen WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        int result = cmd.ExecuteNonQuery();
                        return result > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }
        }

        /// <summary>
        /// Kiểm tra lịch hẹn đã tồn tại (để tránh trùng)
        /// excludeId: ngoại trừ lịch hẹn có ID này (dùng khi sửa)
        /// </summary>
        public bool KiemTraLichHenTrung(int benhnhanId, DateTime ngayhen, TimeSpan giohhen, int? excludeId = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM LichHen WHERE BenhNhanId = @BenhNhanId AND NgayHen = @NgayHen AND GioHen = @GioHen";

                    if (excludeId.HasValue)
                    {
                        query += " AND Id != @ExcludeId";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BenhNhanId", benhnhanId);
                        cmd.Parameters.AddWithValue("@NgayHen", ngayhen);
                        cmd.Parameters.AddWithValue("@GioHen", giohhen);

                        if (excludeId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@ExcludeId", excludeId.Value);
                        }

                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }
        }

        /// <summary>
        /// Kiểm tra lịch hẹn có tồn tại không
        /// </summary>
        public bool KiemTraLichHenTonTai(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM LichHen WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }
        }

        /// <summary>
        /// Lấy trạng thái của lịch hẹn
        /// </summary>
        public string GetTrangThaiLichHen(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT TrangThai FROM LichHen WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);
                        object result = cmd.ExecuteScalar();
                        return result?.ToString() ?? "";
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }
        }
    }
}
