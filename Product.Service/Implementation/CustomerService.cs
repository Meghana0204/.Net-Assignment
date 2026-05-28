using Product.Common.DTOs;
using Product.Common.Models;
using Product.Service.Abstraction;
using Product.Store.Abstraction;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Product.Service.Implementation
{
    /// <summary>
    /// Handles customer business logic
    /// </summary>
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerStore _customerStore;

        /// <summary>
        /// Constructor Dependency Injection
        /// </summary>
        /// <param name="customerStore"></param>
        public CustomerService(ICustomerStore customerStore)
        {
            _customerStore = customerStore;
        }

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
            return await _customerStore.GetAllCustomersAsync
            (
                pageNumber,
                pageSize
            );
        }

        /// <summary>
        /// Gets customer by id
        /// </summary>
        public async Task<Customer> GetCustomerByIdAsync(string customerGuid)
        {
            return await _customerStore.GetCustomerByIdAsync(customerGuid);
        }

        /// <summary>
        /// Gets complete customer details using joins
        /// </summary>
        public async Task<dynamic> GetCompleteCustomerDetailsAsync(string customerGuid)
        {
            return await _customerStore.GetCompleteCustomerDetailsAsync(customerGuid);
        }

        /// <summary>
        /// Inserts new customer
        /// </summary>
        public async Task<int> InsertCustomerAsync(Customer customer)
        {
            customer.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(customer.PasswordHash);

            return await _customerStore.InsertCustomerAsync(customer);
        }

        /// <summary>
        /// Updates customer
        /// </summary>
        public async Task<int> UpdateCustomerAsync(Customer customer)
        {
            customer.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(customer.PasswordHash);

            return await _customerStore.UpdateCustomerAsync(customer);
        }

        /// <summary>
        /// Soft deletes customer
        /// </summary>
        public async Task<int> DeleteCustomerAsync(string customerGuid)
        {
            return await _customerStore.DeleteCustomerAsync(customerGuid);
        }
    }
}