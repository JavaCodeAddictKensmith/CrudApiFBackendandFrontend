using CrudApi.ProductDtos;

namespace CrudApi.Services.IServices
{
    public interface IProductService
    {
        Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
        Task<ProductResponseDto?> GetProductAsync(int id, CancellationToken cancellationToken = default);
        Task<List<ProductResponseDto>> GetAllProductsAsync(CancellationToken cancellationToken = default);
        Task<bool> UpdateProductAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default);
        Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default);
    }
}
