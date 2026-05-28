namespace Product.Common.Models
{
    /// <summary>
    /// Stores application constant messages
    /// </summary>
    public static class AppConstants
    {
        // Validation Messages
        public const string FirstNameRequired =
            "First Name is required";

        public const string LastNameRequired =
            "Last Name is required";

        public const string PhoneNumberRequired =
            "Phone Number is required";

        public const string InvalidPhoneNumber =
            "Invalid phone number";

        public const string RestaurantIdRequired =
            "Restaurant Id is required";

        // Success Messages
        public const string CustomerInserted =
            "Customer inserted successfully";

        public const string CustomerUpdated =
            "Customer updated successfully";

        public const string CustomerDeleted =
            "Customer deleted successfully";

        // Error Messages
        public const string CustomerNotFound =
            "Customer not found";

        public const string CustomerGuidMismatch =
            "Customer Guid mismatch";

        public const string InternalServerError =
            "Something went wrong";

        public const string PasswordRequired =
            "Password is required";

        public const string PasswordLengthMessage =
            "Password must be between 6 and 100 characters";
    }
}