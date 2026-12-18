using Core.Concretes.DTOs;

namespace Core.Abstracts.IServices
{
    public interface IStoreService
    {
        IEnumerable<ProductListItemDto> GetProducts();
        IEnumerable<ProductListItemDto> GetProductsByCategory(string id);
        IEnumerable<ProductListItemDto> GetProductsByBrand(string id);
        Task<ProductDetailDto?> GetProductAsync(string slug);
    }
}
