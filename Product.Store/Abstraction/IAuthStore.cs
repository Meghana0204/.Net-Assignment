using System;
using System.Collections.Generic;
using System.Text;
using Product.Common.Models;
using System.Threading.Tasks;

namespace Product.Store.Abstraction
{
    public interface IAuthStore
    {
        Task<Customer> GetCustomerByPhoneAsync(string phoneNumber);
    }
}
