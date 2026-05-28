using Microsoft.Extensions.Configuration;
using Product.Common;
using Product.Common.Models;
using Product.Store.Abstraction;
using Microsoft.Data.SqlClient;
using Product.Common.DTOs;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Product.Store.Implementation
{
    /// <summary>
    /// Handles customer database operations
    /// </summary>
    public class CustomerStore : ICustomerStore
    {
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor Dependency Injection
        /// </summary>
        /// <param name="configuration"></param>
        public CustomerStore(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        /// <summary>
        /// Gets all customers
        /// </summary>
        /// <summary>
        /// Gets paginated customers
        /// </summary>
        public async Task<PaginatedResponseDTO<Customer>>
        GetAllCustomersAsync
        (
            int pageNumber,
            int pageSize
        )
        {
            PaginatedResponseDTO<Customer> response =
                new PaginatedResponseDTO<Customer>
                {
                    Data = new List<Customer>()
                };

            try
            {
                using SqlConnection connection =
                    new SqlConnection
                    (
                        _configuration.GetConnectionString
                        (
                            "DefaultConnection"
                        )
                    );

                using SqlCommand command =
                    new SqlCommand
                    (
                        SqlConstants.GetCustomers,
                        connection
                    );

                command.CommandType =
                    CommandType.StoredProcedure;

                command.Parameters.AddWithValue
                (
                    "@page_number",
                    pageNumber
                );

                command.Parameters.AddWithValue
                (
                    "@page_size",
                    pageSize
                );

                await connection.OpenAsync();

                using SqlDataReader reader =
                    await command.ExecuteReaderAsync();

                // FIRST RESULT SET -> TOTAL RECORDS
                if (await reader.ReadAsync())
                {
                    response.TotalRecords =
                        Convert.ToInt32
                        (
                            reader["total_records"]
                        );
                }

                // MOVE TO NEXT RESULT SET
                await reader.NextResultAsync();

                // CUSTOMER DATA
                while (await reader.ReadAsync())
                {
                    response.Data.Add
                    (
                        new Customer
                        {
                            CustomerGuid =
                                reader["customer_guid"].ToString(),

                            FirstName =
                                reader["first_name"].ToString(),

                            LastName =
                                reader["last_name"].ToString(),

                            PhoneNumber =
                                reader["phone_number"].ToString(),

                            RestaurantId =
                                Convert.ToInt32
                                (
                                    reader["restaurant_id"]
                                )
                        }
                    );
                }

                response.PageNumber = pageNumber;

                response.PageSize = pageSize;
            }
            catch (Exception)
            {
                throw;
            }

            return response;
        }

        /// <summary>
        /// Gets customer by guid
        /// </summary>
        public async Task<Customer> GetCustomerByIdAsync(string customerGuid)
        {
            Customer customer = null;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                using SqlCommand command =
                    new SqlCommand(SqlConstants.GetCustomerById, connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@customer_guid", customerGuid);

                await connection.OpenAsync();

                SqlDataReader reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    customer = new Customer
                    {
                        CustomerGuid = reader["customer_guid"].ToString(),

                        FirstName = reader["first_name"].ToString(),

                        LastName = reader["last_name"].ToString(),

                        PhoneNumber = reader["phone_number"].ToString(),

                        RestaurantId = Convert.ToInt32(reader["restaurant_id"])
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }

            return customer;
        }

        /// <summary>
        /// Gets complete customer details using joins
        /// </summary>
        public async Task<dynamic> GetCompleteCustomerDetailsAsync(string customerGuid)
        {
            dynamic customerDetails = null;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                using SqlCommand command =
                    new SqlCommand(SqlConstants.GetCompleteCustomerDetails, connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@customerGuid", customerGuid);

                await connection.OpenAsync();

                SqlDataReader reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    customerDetails = new
                    {
                        CustomerGuid = reader["customer_guid"].ToString(),

                        FirstName = reader["first_name"].ToString(),

                        LastName = reader["last_name"].ToString(),

                        PhoneNumber = reader["phone_number"].ToString(),

                        RestaurantGuid = reader["restaurant_guid"].ToString(),

                        RestaurantName = reader["restaurant_name"].ToString(),

                        Location = reader["city"].ToString(),

                        OrderGuid = reader["order_guid"].ToString(),

                        Quantity = Convert.ToInt32(reader["quantity"]),

                        TotalAmount = Convert.ToDecimal(reader["total_amount"]),

                        MenuGuid = reader["menu_guid"].ToString(),

                        ItemName = reader["item_name"].ToString(),

                        Price = Convert.ToDecimal(reader["price"]),

                        PaymentGuid = reader["payment_guid"].ToString(),

                        PaymentMethod = reader["payment_method"].ToString(),

                        PaymentStatus = reader["payment_status"].ToString()
                    };
                }
            }
            catch (Exception)
            {
                throw;
            }

            return customerDetails;
        }

        /// <summary>
        /// Inserts customer
        /// </summary>
        public async Task<int> InsertCustomerAsync(Customer customer)
        {
            int rowsAffected = 0;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                using SqlCommand command =
                    new SqlCommand(SqlConstants.InsertCustomer, connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@first_name", customer.FirstName);

                command.Parameters.AddWithValue("@last_name", customer.LastName);

                command.Parameters.AddWithValue("@phone_number", customer.PhoneNumber);

                command.Parameters.AddWithValue("@restaurant_id", customer.RestaurantId);

                command.Parameters.AddWithValue("@password_hash",customer.PasswordHash);

                await connection.OpenAsync();

                rowsAffected = await command.ExecuteNonQueryAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return rowsAffected;
        }

        /// <summary>
        /// Updates customer
        /// </summary>
        public async Task<int> UpdateCustomerAsync(Customer customer)
        {
            int rowsAffected = 0;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                using SqlCommand command =
                    new SqlCommand(SqlConstants.UpdateCustomer, connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@customer_guid", customer.CustomerGuid);

                command.Parameters.AddWithValue("@first_name", customer.FirstName);

                command.Parameters.AddWithValue("@last_name", customer.LastName);

                command.Parameters.AddWithValue("@phone_number", customer.PhoneNumber);

                command.Parameters.AddWithValue("@restaurant_id", customer.RestaurantId);

                command.Parameters.AddWithValue("@password_hash",customer.PasswordHash);

                await connection.OpenAsync();

                rowsAffected = await command.ExecuteNonQueryAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return rowsAffected;
        }

        /// <summary>
        /// Soft deletes customer
        /// </summary>
        public async Task<int> DeleteCustomerAsync(string customerGuid)
        {
            int rowsAffected = 0;

            try
            {
                using SqlConnection connection =
                    new SqlConnection(_configuration.GetConnectionString("DefaultConnection"));

                using SqlCommand command =
                    new SqlCommand(SqlConstants.DeleteCustomer, connection);

                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@customer_guid", customerGuid);

                await connection.OpenAsync();

                rowsAffected = await command.ExecuteNonQueryAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return rowsAffected;
        }
    }
}