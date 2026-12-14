using Core.Abstracts.Bases;

namespace Core.Concretes.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int DisplayOrder { get; set; }
        
        // ParentId boşsa bu ana kategoridir.
        public string? ParentId { get; set; }
        public virtual Category? Parent { get; set; }

        // Altkategori listesi
        public virtual ICollection<Category> SubCategories { get; set; } = [];

        public virtual ICollection<Product> Products { get; set; } = [];
    }
}
