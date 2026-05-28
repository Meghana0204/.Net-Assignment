using System.Collections.Generic;
using System.Threading.Tasks;

using Product.Common.DTOs;
using Product.Common.Models;

namespace Product.Service.Abstraction
{
    /// <summary>
    /// Handles customer business logic
    /// </summary>
    public interface ICustomerService
    {
        /// <summary>
        /// Gets paginated customers
        /// </summary>
        Task<PaginatedResponseDTO<Customer>>
        GetAllCustomersAsync
        (
            int pageNumber,
            int pageSize
        );

        /// <summary>
        /// Gets customer by guid
        /// </summary>
        Task<Customer> GetCustomerByIdAsync(string customerGuid);

        /// <summary>
        /// Gets complete customer details using joins
        /// </summary>
        Task<dynamic> GetCompleteCustomerDetailsAsync(string customerGuid);

        /// <summary>
        /// Inserts new customer
        /// </summary>
        Task<int> InsertCustomerAsync(Customer customer);

        /// <summary>
        /// Updates customer details
        /// </summary>
        Task<int> UpdateCustomerAsync(Customer customer);

        /// <summary>
        /// Soft deletes customer
        /// </summary>
        Task<int> DeleteCustomerAsync(string customerGuid);
    }
}