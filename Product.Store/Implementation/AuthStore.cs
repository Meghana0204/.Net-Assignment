using Microsoft.Extensions.Configuration;
using Product.Common;
using Product.Common.Models;
using Product.Store.Abstraction;

using System;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace Product.Store.Implementation
{
    /// <summary>
    /// Handles authentication database operations
    /// </summary>
    public class AuthStore : IAuthStore
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor Dependency Injection
        /// </summary>
        public AuthStore(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Gets customer by phone number
        /// </summary>
        public async Task<Customer> GetCustomerByPhoneAsync
        (
            string phoneNumber
        )
        {
            Customer customer = null;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(
                        _configuration.GetConnectionString
                        (
                            "DefaultConnection"
                        )
                    );

                using SqlCommand command =
                    new SqlCommand
                    (
                        SqlConstants.GetCustomerByPhone,
                        connection
                    );

                command.CommandType =
                    CommandType.StoredProcedure;

                command.Parameters.AddWithValue
                (
                    "@phone_number",
                    phoneNumber
                );

                await connection.OpenAsync();

                using SqlDataReader reader =
                    await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    customer = new Customer
                    {
                        CustomerGuid =
                            reader["customer_guid"].ToString(),

                        FirstName =
                            reader["first_name"].ToString(),

                        LastName =
                            reader["last_name"].ToString(),

                        PhoneNumber =
                            reader["phone_number"].ToString(),

                        PasswordHash =
                            reader["password_hash"].ToString(),

                        RoleId =
                        reader["role_id"] != DBNull.Value?
                        Convert.ToInt32(reader["role_id"]):0,

                        RoleName =
                        reader["role_name"] != DBNull.Value?
                        reader["role_name"].ToString():string.Empty
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }

            return customer;
        }
    }
}