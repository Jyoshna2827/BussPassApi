using System.Data;
using Microsoft.Data.SqlClient;
using BussPassApi.Interfaces;
using BussPassApi.Models;

namespace BussPassApi.Repositories
{
    public class BulkRegistrationRepository : IBulkRegistrationRepository
    {
        private readonly string _connectionString;

        public BulkRegistrationRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public int RegisterBulk(BulkRegistrationDto dto)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("BPR_BulkRegistration", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@EmployeeID", dto.EmployeeID);
                cmd.Parameters.AddWithValue("@PPName", dto.PPName);
                cmd.Parameters.AddWithValue("@RouteName", dto.RouteName);
                cmd.Parameters.AddWithValue("@PID", dto.PID);
                cmd.Parameters.AddWithValue("@RouteID", dto.RouteID);
                cmd.Parameters.AddWithValue("@MobileNo", dto.MobileNo);
                cmd.Parameters.AddWithValue("@MEmpID", dto.MEmpID);

                conn.Open();
                return (int)cmd.ExecuteScalar(); // assuming SP returns int
            }
        }
    }
}
