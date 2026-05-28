using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using Product.Common.Models;

using Product.Service.Abstraction;

using System;
using System.Threading.Tasks;

namespace Product.API.Controllers
{
    /// <summary>
    /// Handles customer APIs
    /// </summary>
    [ApiController]

    [Route("api/[controller]/[action]")]

    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        /// <summary>
        /// Constructor Dependency Injection
        /// </summary>
        /// <param name="customerService"></param>
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        /// <summary>
        /// Gets paginated customers
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpGet]

        public async Task<IActionResult> GetCustomers
        (
            int pageNumber = 1,
            int pageSize = 5
        )
        {
            try
            {
                var customers =
                    await _customerService.GetAllCustomersAsync
                    (
                        pageNumber,
                        pageSize
                    );

                return Ok(customers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Gets customer by guid
        /// </summary>
        /// <param name="customerGuid"></param>
        [Authorize(Roles = "Admin")]
        [HttpGet("{customerGuid}")]
        public async Task<IActionResult> GetCustomerById
        (
            string customerGuid
        )
        {
            try
            {
                var customer =
                    await _customerService.GetCustomerByIdAsync
                    (
                        customerGuid
                    );

                if (customer == null)
                {
                    return NotFound();
                }

                return Ok(customer);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Gets complete customer details using joins
        /// </summary>
        /// <param name="customerGuid"></param>
        /// 
        [Authorize(Roles = "Admin")]
        [HttpGet("{customerGuid}")]
        public async Task<IActionResult> GetCompleteCustomerDetails
        (
            string customerGuid
        )
        {
            try
            {
                var customerDetails =
                    await _customerService
                    .GetCompleteCustomerDetailsAsync
                    (
                        customerGuid
                    );

                if (customerDetails == null)
                {
                    return NotFound();
                }

                return Ok(customerDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Inserts customer
        /// </summary>
        /// <param name="customer"></param>
        /// 
        [Authorize(Roles = "Admin")]
        [HttpPost]

        public async Task<IActionResult> InsertCustomer
        (
            [FromBody] Customer customer
        )
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result =
                    await _customerService.InsertCustomerAsync
                    (
                        customer
                    );

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Updates customer
        /// </summary>
        /// <param name="customerGuid"></param>
        /// <param name="customer"></param>
        /// 
        [Authorize(Roles = "Admin")]
        [HttpPut("{customerGuid}")]

        public async Task<IActionResult> UpdateCustomer
        (
            string customerGuid,

            [FromBody] Customer customer
        )
        {
            try
            {
                if (customerGuid != customer.CustomerGuid)
                {
                    return BadRequest
                    (
                        "Customer Guid mismatch"
                    );
                }

                var result =
                    await _customerService.UpdateCustomerAsync
                    (
                        customer
                    );

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        /// <summary>
        /// Soft deletes customer
        /// </summary>
        /// <param name="customerGuid"></param>
        /// 
        [Authorize(Roles = "Admin")]
        [HttpDelete("{customerGuid}")]

        public async Task<IActionResult> DeleteCustomer
        (
            string customerGuid
        )
        {
            try
            {
                var result =
                    await _customerService.DeleteCustomerAsync
                    (
                        customerGuid
                    );

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}