using System.ComponentModel.DataAnnotations;

namespace Product.Common.Models
{
    /// <summary>
    /// Handles login request
    /// </summary>
    public class LoginRequest
    {
        [Required]
        public string PhoneNumber { get; set; }

        [Required]
        public string Password { get; set; }
    }
}