using Core.Concretes.DTOs;

namespace Core.Abstracts.IServices
{
    public interface IStoreService
    {
        IEnumerable<ProductListItemDto> GetProducts();
        Task<ProductDetailDto?> GetProductAsync(string slug);
    }
}
