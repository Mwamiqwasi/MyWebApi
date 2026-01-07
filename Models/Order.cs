namespace MyWebApi.Models
{
    public class Order
    {
        public int Id { get; set; }
        public required string CustomerName { get; set; }
        public double Amount { get; set; }
    }
}
