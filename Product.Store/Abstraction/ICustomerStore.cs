using System.Collections.Generic;
using System.Threading.Tasks;

using Product.Common.DTOs;
using Product.Common.Models;

namespace Product.Store.Abstraction
{
    /// <summary>
    /// Handles database operations for customer
    /// </summary>
    public interface ICustomerStore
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
        /// Inserts customer
        /// </summary>
        Task<int> InsertCustomerAsync(Customer customer);

        /// <summary>
        /// Updates customer
        /// </summary>
        Task<int> UpdateCustomerAsync(Customer customer);

        /// <summary>
        /// Soft deletes customer
        /// </summary>
        Task<int> DeleteCustomerAsync(string customerGuid);
    }
}