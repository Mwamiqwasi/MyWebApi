using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWebApi.DTOs;
using MyWebApi.Services.Interfaces;

namespace MyWebApi.Controllers
{
    // Apply the Authorize attribute at the controller level
    // This requires all actions in this controller to have valid authentication
    [Authorize]

    // Apply the ApiController attribute to enable API-specific behaviors:
    // - Automatic HTTP 400 responses for invalid model state
    // - Attribute routing requirement
    // - Problem details for error responses
    // - Binding source parameter inference
    [ApiController]

    // Apply route attribute to define the base route for all actions in this controller
    // All endpoints will start with "api/orders"
    [Route("api/orders")]

    // Declare the OrdersController class that inherits from ControllerBase
    public class OrdersController : ControllerBase
    {
        // Declare a private readonly field to store the order service instance
        // Using readonly ensures this field can only be set in the constructor
        private readonly IOrderService _orderService;

        // Constructor for OrdersController that uses dependency injection
        // IOrderService is injected automatically by ASP.NET Core's DI container
        public OrdersController(IOrderService orderService)
        {
            // Assign the injected orderService to the private field
            _orderService = orderService;
        }

        // Define an HTTP GET endpoint for retrieving all orders
        // No route template specified, so it uses the base route "api/orders"
        [HttpGet]
        // Method that returns an IActionResult (flexible HTTP response type)
        // This method is synchronous since it doesn't have async/await keywords
        public IActionResult GetAll()
        {
            // Call GetAll method on the order service and wrap the result in HTTP 200 OK response
            // The result (list of orders) will be automatically serialized to JSON
            return Ok(_orderService.GetAll());
        }

        // Define an HTTP GET endpoint for retrieving a specific order by ID
        // "{id}" is a route parameter that captures the ID from the URL
        // Example: GET api/orders/5 would capture id=5
        [HttpGet("{id}")]
        // Method that returns an IActionResult
        // The "id" parameter is automatically bound from the route
        public IActionResult Get(int id)
        {
            // Call GetById method with the provided ID and wrap result in HTTP 200 OK response
            return Ok(_orderService.GetById(id));
        }

        // Define an HTTP POST endpoint for creating a new order
        // No route template specified, so it uses the base route "api/orders"
        [HttpPost]
        // Method that returns an IActionResult
        // CreateOrderDto parameter is automatically bound from the request body (JSON/XML)
        // [FromBody] attribute is inferred by ApiController attribute
        public IActionResult Create(CreateOrderDto dto)
        {
            // Call Create method on the order service with the DTO
            _orderService.Create(dto);

            // Return HTTP 200 OK response without any body
            return Ok();
        }

        // Define an HTTP PUT endpoint for updating an existing order
        // "{id}" is a route parameter that captures the ID from the URL
        // Example: PUT api/orders/5 would capture id=5
        [HttpPut("{id}")]
        // Method that returns an IActionResult
        // First parameter "id" is bound from the route, second "dto" from the request body
        public IActionResult Update(int id, CreateOrderDto dto)
        {
            // Call Update method on the order service with the ID and updated DTO
            _orderService.Update(id, dto);

            // Return HTTP 200 OK response
            return Ok();
        }

        // Apply the AllowAnonymous attribute to override the controller-level [Authorize]
        // This allows unauthenticated users to access the Delete action
        [AllowAnonymous]

        // Define an HTTP DELETE endpoint for removing an order
        // "{id}" is a route parameter that captures the ID from the URL
        // Example: DELETE api/orders/5 would capture id=5
        [HttpDelete("{id}")]
        // Method that returns an IActionResult
        public IActionResult Delete(int id)
        {
            // Call Delete method on the order service with the provided ID
            _orderService.Delete(id);

            // Return HTTP 200 OK response
            return Ok();
        }
    }
}
