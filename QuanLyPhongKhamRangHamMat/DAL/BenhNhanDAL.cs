using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyPhongKhamRangHamMat.DTO;

namespace QuanLyPhongKhamRangHamMat.DAL
{
    /// <summary>
    /// Data Access Layer cho Bệnh Nhân
    /// Xử lý toàn bộ truy vấn database
    /// </summary>
    public class BenhNhanDAL
    {
        private string connectionString = "Server=DESKTOP-NB03MF0\\CAOHAI;Database=QuanLyPhongKhamRangHamMat;User Id=admin;Password=caohai2606;";

        /// <summary>
        /// Lấy toàn bộ danh sách bệnh nhân
        /// </summary>
        public List<BenhNhanDTO> GetAllBenhNhan()
        {
            List<BenhNhanDTO> list = new List<BenhNhanDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, TenBenhNhan, NgaySinh, GioiTinh, SoDienThoai, DiaChi, NgayTao FROM BenhNhan ORDER BY Id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BenhNhanDTO dto = new BenhNhanDTO
                                {
                                    Id = (int)reader["Id"],
                                    TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                    NgaySinh = reader["NgaySinh"] == DBNull.Value ? null : (DateTime?)reader["NgaySinh"],
                                    GioiTinh = reader["GioiTinh"].ToString(),
                                    SoDienThoai = reader["SoDienThoai"].ToString(),
                                    DiaChi = reader["DiaChi"].ToString(),
                                    NgayTao = (DateTime)reader["NgayTao"]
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
        /// Lấy bệnh nhân theo ID
        /// </summary>
        public BenhNhanDTO GetBenhNhanById(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, TenBenhNhan, NgaySinh, GioiTinh, SoDienThoai, DiaChi, NgayTao FROM BenhNhan WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new BenhNhanDTO
                                {
                                    Id = (int)reader["Id"],
                                    TenBenhNhan = reader["TenBenhNhan"].ToString(),
                                    NgaySinh = reader["NgaySinh"] == DBNull.Value ? null : (DateTime?)reader["NgaySinh"],
                                    GioiTinh = reader["GioiTinh"].ToString(),
                                    SoDienThoai = reader["SoDienThoai"].ToString(),
                                    DiaChi = reader["DiaChi"].ToString(),
                                    NgayTao = (DateTime)reader["NgayTao"]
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
        /// Thêm bệnh nhân mới
        /// </summary>
        public bool ThemBenhNhan(BenhNhanDTO dto)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO BenhNhan (TenBenhNhan, NgaySinh, GioiTinh, SoDienThoai, DiaChi, NgayTao)
                                     VALUES (@TenBenhNhan, @NgaySinh, @GioiTinh, @SoDienThoai, @DiaChi, SYSDATETIME())";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@TenBenhNhan", dto.TenBenhNhan ?? "");
                        cmd.Parameters.AddWithValue("@NgaySinh", dto.NgaySinh ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@GioiTinh", dto.GioiTinh ?? "");
                        cmd.Parameters.AddWithValue("@SoDienThoai", dto.SoDienThoai ?? "");
                        cmd.Parameters.AddWithValue("@DiaChi", dto.DiaChi ?? "");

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
        /// Sửa thông tin bệnh nhân
        /// </summary>
        public bool SuaBenhNhan(BenhNhanDTO dto)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE BenhNhan 
                                     SET TenBenhNhan = @TenBenhNhan,
                                         NgaySinh = @NgaySinh,
                                         GioiTinh = @GioiTinh,
                                         SoDienThoai = @SoDienThoai,
                                         DiaChi = @DiaChi
                                     WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", dto.Id);
                        cmd.Parameters.AddWithValue("@TenBenhNhan", dto.TenBenhNhan ?? "");
                        cmd.Parameters.AddWithValue("@NgaySinh", dto.NgaySinh ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@GioiTinh", dto.GioiTinh ?? "");
                        cmd.Parameters.AddWithValue("@SoDienThoai", dto.SoDienThoai ?? "");
                        cmd.Parameters.AddWithValue("@DiaChi", dto.DiaChi ?? "");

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
        /// Xóa bệnh nhân
        /// </summary>
        public bool XoaBenhNhan(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM BenhNhan WHERE Id = @Id";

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
        /// Kiểm tra số điện thoại đã tồn tại chưa
        /// excludeId: ngoại trừ bệnh nhân có ID này (dùng khi sửa)
        /// </summary>
        public bool KiemTraSoDienThoaiTonTai(string soDienThoai, int? excludeId = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM BenhNhan WHERE SoDienThoai = @SoDienThoai";

                    if (excludeId.HasValue)
                    {
                        query += " AND Id != @ExcludeId";
                    }

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai);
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
        /// Kiểm tra bệnh nhân có tồn tại không
        /// </summary>
        public bool KiemTraBenhNhanTonTai(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM BenhNhan WHERE Id = @Id";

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
        /// Kiểm tra bệnh nhân có liên kết trong bảng khác không
        /// (LichHen, HoSoKham, HoaDon)
        /// </summary>
        public bool KiemTraBenhNhanCoLienKet(int id)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string[] tables = { "LichHen", "HoSoKham", "HoaDon" };

                    foreach (string table in tables)
                    {
                        string query = $"SELECT COUNT(*) FROM {table} WHERE BenhNhanId = @BenhNhanId";

                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@BenhNhanId", id);
                            int count = (int)cmd.ExecuteScalar();

                            if (count > 0)
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new Exception("Lỗi kết nối database: " + ex.Message);
            }

            return false;
        }
    }
}
