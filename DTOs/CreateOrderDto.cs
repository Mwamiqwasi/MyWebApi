namespace MyWebApi.DTOs
{
    public class CreateOrderDto
    {
        public required string CustomerName { get; set; }
        public double Amount { get; set; }
    }
}
