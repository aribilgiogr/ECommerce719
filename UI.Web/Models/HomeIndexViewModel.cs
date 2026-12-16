using Core.Concretes.DTOs;

namespace UI.Web.Models
{
    public class HomeIndexViewModel
    {
        public IEnumerable<ProductListItemDto> FeaturedProducts { get; set; } = [];
    }
}
