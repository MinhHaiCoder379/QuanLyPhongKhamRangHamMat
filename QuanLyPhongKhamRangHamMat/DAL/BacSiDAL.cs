using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyPhongKhamRangHamMat.DTO;

namespace QuanLyPhongKhamRangHamMat.DAL
{
    /// <summary>
    /// Data Access Layer cho Bác Sĩ
    /// (Chỉ cung cấp GetAllBacSi để phục vụ ComboBox)
    /// </summary>
    public class BacSiDAL
    {
        private string connectionString = "Server=DESKTOP-NB03MF0\\CAOHAI;Database=QuanLyPhongKhamRangHamMat;User Id=admin;Password=caohai2606;";

        /// <summary>
        /// Lấy toàn bộ danh sách bác sĩ
        /// </summary>
        public List<BacSiDTO> GetAllBacSi()
        {
            List<BacSiDTO> list = new List<BacSiDTO>();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Id, TenBacSi, ChuyenKhoa, SoDienThoai, Email, NgayTao FROM BacSi ORDER BY Id DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BacSiDTO dto = new BacSiDTO
                                {
                                    Id = (int)reader["Id"],
                                    TenBacSi = reader["TenBacSi"].ToString(),
                                    ChuyenKhoa = reader["ChuyenKhoa"] == DBNull.Value ? "" : reader["ChuyenKhoa"].ToString(),
                                    SoDienThoai = reader["SoDienThoai"] == DBNull.Value ? "" : reader["SoDienThoai"].ToString(),
                                    Email = reader["Email"] == DBNull.Value ? "" : reader["Email"].ToString(),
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
    }
}
