using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class CartItem : BaseEntity
    {
        public string CartId { get; set; } = null!;
        public virtual Cart Cart { get; set; } = null!;

        public int Quantity { get; set; }

        public string ProductId { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}
