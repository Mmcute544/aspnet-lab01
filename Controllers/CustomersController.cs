using Microsoft.AspNetCore.Mvc;
using CustomerManagement.Api.Services;

namespace CustomerMangement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController: ControllerBase
    {
        private readonly CustomerService _customerService;
        public CustomersController()
        {
            _customerService = new CustomerService();
        }

        //Endpoint 1: GET /api/customers
        [HttpGet()]
        public IActionResult GetCustomer()
        {
            var customers = _customerService.GetAllCustomers();
            return Ok(customers); //to .json
        }

        //Endpoint 2: GET /api/customers/stats
        [HttpGet("stats")]
        public IActionResult GetStats()
        {
            var stats = _customerService.GetStats();
            return Ok(stats);
        }
    }
}