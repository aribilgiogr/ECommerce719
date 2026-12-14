using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class ProductReview : BaseEntity
    {
        public string Content { get; set; } = null!;
        public int Star { get; set; }

        public string ProductId { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;

        public string CustomerId { get; set; } = null!;
        public virtual Customer Customer { get; set; } = null!;
    }
}
