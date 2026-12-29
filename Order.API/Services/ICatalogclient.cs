using Order.API.DTOs;

namespace Order.API.Services;

public interface ICatalogClient
{
    Task<ProductCatalogDto?> GetProductByIdAsync(int productId);
}
