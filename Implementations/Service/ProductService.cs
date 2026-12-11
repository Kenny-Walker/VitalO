using VitalO.Entities;
using VitalO.Implementations.Repository;
using VitalO.Interface.IRepo;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

namespace VitalO.Implementations.Service
{
    public class ProductService : IProductService
    {
        IProductRepo _productRepo;
        IUserRepo _userRepo;
        INotificationRepo _notificationRepo;
        public ProductService(IProductRepo productRepo, IUserRepo userRepo, INotificationRepo notificationRepo)
        {
            _productRepo = productRepo;
            _userRepo = userRepo;
            _notificationRepo = notificationRepo;
        }

        public async Task<BaseResponse> AddProduct(CreateProductDto createProduct)
        {
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Product\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (createProduct.ProductImage != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(createProduct.ProductImage.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(createProduct.ProductImage.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await createProduct.ProductImage.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            var product = new Product()
            {
                StoreId = createProduct.StoreId,
                ProductName = createProduct.ProductName,
                Type = createProduct.Type,
                ProductImage = imagePath,
                Description = createProduct.Description,
                Price = createProduct.Price,
                Quantity = createProduct.Quantity,
                QRCode = $"{createProduct.StoreId}pr{Guid.NewGuid():N}"[..16].ToUpperInvariant()
            };
            await _productRepo.CreateAsync(product);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = product.Id,
                Entity = Entities.Enums.EntityType.Product,
                Details = $"{product.ProductName} has been added to {product.Store.StoreName}"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Product Added",
                Success = true
            };
        }

        public async Task<BaseResponse> DeleteProduct(int Id)
        {
            var product = await _productRepo.GetProduct(Id);
            if(product == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to fetch product",
                    Success = false
                };
            }
            product.IsDeleted = true;
            await _productRepo.DeleteAsync(product);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = product.Id,
                Entity = Entities.Enums.EntityType.Product,
                Details = $"{product.ProductName} has been deleted"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Product Deleted",
                Success = true
            };
        }

        public async Task<ProductResponse> GetAllProducts()
        {
            var product = await _productRepo.GetAllProducts();
            if (product == null)
            {
                return new ProductResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Products",
                    Success = false
                };
            }
            var productList = new List<GetProductDto>();
            foreach (var x in product) productList.Add(GetProductDetails(x));
            return new ProductResponse
            {
                Data = productList,
                Success = true,
                Message = "Products Retrieved"
            };
        }

        public async Task<ProductResponse> GetAllProductsByStoreId(int StoreId)
        {
            var product = await _productRepo.GetAllProductsByStoreId(StoreId);
            if (product == null)
            {
                return new ProductResponse()
                {
                    Data = null,
                    Message = "Failed To Retrieve Products",
                    Success = false
                };
            }
            var productList = new List<GetProductDto>();
            foreach (var x in product) productList.Add(GetProductDetails(x));
            return new ProductResponse
            {
                Data = productList,
                Success = true,
                Message = "Products Retrieved"
            };
        }

        public async Task<BaseResponse> UpdateProduct(UpdateProductDto updateProduct)
        {

            var product = await _productRepo.GetProduct(updateProduct.Id);
            if(product == null)
            {
                return new BaseResponse()
                {
                    Message = "Failed to fetch product",
                    Success = false
                };
            }
            var path = Path.Combine(Directory.GetCurrentDirectory() + "..\\Images\\Product\\");
            if (!System.IO.Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var imagePath = "";
            if (updateProduct.ProductImage != null)
            {
                var fileName = Path.GetFileNameWithoutExtension(updateProduct.ProductImage.FileName);
                var filePath = Path.Combine(path, fileName);
                var extension = Path.GetExtension(updateProduct.ProductImage.FileName);
                if (!System.IO.Directory.Exists(filePath))
                {
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await updateProduct.ProductImage.CopyToAsync(stream);
                    }
                    imagePath = fileName;
                }
            }
            product.ProductName = updateProduct.ProductName;
            product.ProductImage = imagePath;
            product.Type = updateProduct.Type;
            product.Price = updateProduct.Price;
            product.Quantity = updateProduct.Quantity;
            product.Description = updateProduct.Description;
            await _productRepo.UpdateAsync(product);
            var notification = new Notification()
            {
                UserId = null,
                EntityId = product.Id,
                Entity = Entities.Enums.EntityType.Product,
                Details = $"{product.ProductName} has been updated in {product.Store.StoreName}"
            };
            await _notificationRepo.CreateAsync(notification);
            return new BaseResponse()
            {
                Message = "Product Updated",
                Success = true
            };
        }
        public GetProductDto GetProductDetails(Product x)
        {
            return new GetProductDto()
            {
                Id = x.Id,
                ProductName = x.ProductName,
                ProductImage = x.ProductImage,
                Description = x.Description,
                Price = x.Price,
                Quantity = x.Quantity,
                Type = x.Type,
                QRCode = x.QRCode,
                StoreId = x.StoreId,
                Store = new GetStoreDetailsDto()
                {
                    Id = x.Store.Id,
                    StoreName = x.Store.StoreName,
                    Address = x.Store.Address,
                    State = x.Store.State,
                    City = x.Store.City,
                    Latitude = x.Store.Latitude,
                    Longitude = x.Store.Longitude,
                    QRCode = x.Store.QRCode
                }
            };
        }
    }
}
