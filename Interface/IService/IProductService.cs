using VitalO.Models.DTOs;

namespace VitalO.Interface.IService
{
    public interface IProductService
    {
        Task<BaseResponse> AddProduct(CreateProductDto createProduct);
        Task<BaseResponse> UpdateProduct(UpdateProductDto updateProduct);
        Task<ProductResponse> GetAllProducts();
        Task<ProductResponse> GetAllProductsByStoreId(int StoreId);
        Task<BaseResponse> DeleteProduct(int Id);
    }
}
