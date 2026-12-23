using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Slug { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Sku { get; set; } = null!;

        public string BrandId { get; set; } = null!;
        public virtual Brand Brand { get; set; } = null!;

        public string CategoryId { get; set; } = null!;
        public virtual Category Category { get; set; } = null!;

        public string StoreId { get; set; } = null!;
        public virtual Store Store { get; set; } = null!;

        public virtual ICollection<ProductFeature> Features { get; set; } = [];
        public virtual ICollection<ProductImage> Images { get; set; } = [];
        public virtual ICollection<ProductReview> Reviews { get; set; } = [];
        public virtual ICollection<CartItem> CartItems { get; set; } = [];
        public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
    }
}
