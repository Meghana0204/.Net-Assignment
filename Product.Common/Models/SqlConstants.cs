namespace Product.Common
{
    /// <summary>
    /// Stores SQL stored procedure names
    /// </summary>
    public static class SqlConstants
    {
        public const string GetCustomers = "usp_GetCustomers";

        public const string GetCustomerById = "usp_GetCustomerById";

        public const string InsertCustomer = "usp_InsertCustomer";

        public const string UpdateCustomer = "usp_UpdateCustomer";

        public const string DeleteCustomer = "usp_DeleteCustomer";

        public const string GetCompleteCustomerDetails = "usp_GetCompleteCustomerDetails";

        public const string GetCustomerByPhone = "usp_GetCustomerByPhone";
    }
}