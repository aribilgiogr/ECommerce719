namespace Core.Concretes.DTOs
{
    public class OrderItemDto
    {
        public int Quantity { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public decimal UnitTotalPrice => UnitPrice * Quantity;
    }
}
