using System.ComponentModel.DataAnnotations;

namespace Product.Common.Models
{
    /// <summary>
    /// Represents customer details
    /// </summary>
    public class Customer
    {
        public string? CustomerGuid { get; set; }

        [Required(ErrorMessage = AppConstants.FirstNameRequired)]
        [StringLength(50)]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = AppConstants.LastNameRequired)]
        [StringLength(50)]
        public string? LastName { get; set; }

        [Required(ErrorMessage = AppConstants.PhoneNumberRequired)]

        [RegularExpression(
            @"^[0-9]{10}$",
            ErrorMessage = AppConstants.InvalidPhoneNumber
        )]

        public string? PhoneNumber { get; set; }

        [Required(ErrorMessage = AppConstants.RestaurantIdRequired)]
        public int RestaurantId { get; set; }

        [Required(ErrorMessage = AppConstants.PasswordRequired)]

        [StringLength(
            100,
            MinimumLength = 6,
            ErrorMessage = AppConstants.PasswordLengthMessage
        )]

        public string? PasswordHash { get; set; }

        public int RoleId { get; set; }

        public string? RoleName { get; set; }
    }
}