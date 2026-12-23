using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class OrderItem : BaseEntity
    {
        public string OrderId { get; set; } = null!;
        public virtual Order Order { get; set; } = null!;

        public string ProductId { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
        
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }
}
