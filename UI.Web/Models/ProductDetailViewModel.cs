using Core.Concretes.DTOs;

namespace UI.Web.Models
{
    public class ProductDetailViewModel
    {
        public ProductDetailDto Detail { get; set; } = null!;
        public IEnumerable<ProductListItemDto> CategoryProducts { get; set; } = [];
        public IEnumerable<ProductListItemDto> BrandProducts { get; set; } = [];
    }
}
