using Product.Common.DTOs;
using Product.Common.Models;

using System.Threading.Tasks;

namespace Product.Service.Abstraction
{
    /// <summary>
    /// Handles authentication business logic
    /// </summary>
    public interface IAuthService
    {
        /// <summary>
        /// Handles customer login
        /// </summary>
        Task<LoginResponseDTO> LoginAsync(LoginRequest request);

        /// <summary>
        /// Gets customer by phone number
        /// </summary>
        Task<Customer> GetCustomerByPhoneAsync(string phoneNumber);
    }
}