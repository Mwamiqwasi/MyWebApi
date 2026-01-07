namespace MyWebApi.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public required string CustomerName { get; set; }
        public double Amount { get; set; }
    }
}
