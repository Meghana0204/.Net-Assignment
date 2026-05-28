using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

using Product.Common.DTOs;
using Product.Common.Models;

using Product.Service.Abstraction;

using Product.Store.Abstraction;

using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Product.Service.Implementation
{
    /// <summary>
    /// Handles authentication business logic
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IAuthStore _authStore;

        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor Dependency Injection
        /// </summary>
        public AuthService
        (
            IAuthStore authStore,
            IConfiguration configuration
        )
        {
            _authStore = authStore;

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
            return await _authStore.GetCustomerByPhoneAsync
            (
                phoneNumber
            );
        }

        /// <summary>
        /// Handles customer login
        /// </summary>
        public async Task<LoginResponseDTO> LoginAsync
        (
            LoginRequest request
        )
        {
            var customer =
                await _authStore.GetCustomerByPhoneAsync
                (
                    request.PhoneNumber
                );

            if (customer == null)
            {
                return null;
            }

            bool isPasswordValid =
                BCrypt.Net.BCrypt.Verify
                (
                    request.Password,
                    customer.PasswordHash
                );

            if (!isPasswordValid)
            {
                return null;
            }

            var claims = new[]
            {
                new Claim
                (
                    ClaimTypes.Name,
                    customer.FirstName
                ),

                new Claim
                (
                    ClaimTypes.Role,
                    customer.RoleName
                ),

                new Claim
                (
                    "CustomerGuid",
                    customer.CustomerGuid
                )
            };

            var key =
                new SymmetricSecurityKey
                (
                    Encoding.UTF8.GetBytes
                    (
                        _configuration["Jwt:Key"]
                    )
                );

            var credentials =
                new SigningCredentials
                (
                    key,
                    SecurityAlgorithms.HmacSha256
                );

            var token =
                new JwtSecurityToken
                (
                    issuer:
                        _configuration["Jwt:Issuer"],

                    audience:
                        _configuration["Jwt:Audience"],

                    claims:
                        claims,

                    expires:
                        DateTime.Now.AddHours(2),

                    signingCredentials:
                        credentials
                );

            return new LoginResponseDTO
            {
                Token =
                    new JwtSecurityTokenHandler()
                    .WriteToken(token)
            };
        }
    }
}