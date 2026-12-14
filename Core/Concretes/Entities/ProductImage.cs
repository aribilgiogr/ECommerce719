using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class ProductImage : BaseEntity
    {
        public string ImageUrl { get; set; } = null!;
        public string? AltText { get; set; }

        public int DisplayOrder { get; set; }
        public bool IsCoverImage { get; set; } = false;

        public string ProductId { get; set; } = null!;
        public virtual Product Product { get; set; } = null!;
    }
}
