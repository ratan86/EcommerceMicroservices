using Microsoft.AspNetCore.Mvc;
using OrderService.Clients;
using OrderService.Models;
using OrderService.Services;



namespace OrderService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _service;
        //private readonly ICustomerApiClient _customerApiClient;

        //private readonly IProductApiClient _productApiClient;

        public OrderController(IOrderService service
            ) //ICustomerApiClient customerApiClient, IProductApiClient productApiClient
        {
            _service = service;
            //_customerApiClient = customerApiClient;
            //_productApiClient = productApiClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetOrders()
        {
            var orders = await _service.GetAllOrdersAsync();

            return Ok(orders);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            try
            {
                var createdOrder = await _service.CreateOrderWithValidationAsync(order);

                if (createdOrder == null)
                    return BadRequest("Invalid CustomerId or ProductId.");

                return Ok(createdOrder);
            }
            catch (Exception)
            {

                return StatusCode(
                    StatusCodes.Status503ServiceUnavailable,
                    "A dependent service is currently unavailable. Please try again later.");
            }
            
        }


        // The below methods were added temorarily to test the API clients. They can be removed once the service is fully functional.
        //[HttpGet("customer/{id}")]
        //public async Task<IActionResult> GetCustomer(int id)
        //{
        //    var customer = await _customerApiClient.GetCustomerByIdAsync(id);

        //    if (customer == null)
        //        return NotFound();

        //    return Ok(customer);
        //}

        //[HttpGet("product/{id}")]
        //public async Task<IActionResult> GetProduct(int id)
        //{
        //    var product = await _productApiClient.GetProductByIdAsync(id);

        //    if (product == null)
        //        return NotFound();

        //    return Ok(product);
        //}
    }
}

