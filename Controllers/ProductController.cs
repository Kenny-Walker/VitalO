using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Product]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        IProductService _ProductService;
        public ProductController(IProductService ProductService)
        {
            _ProductService = ProductService;
        }

        [HttpPost("AddProduct")]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDto createProduct)
        {
            var Product = await _ProductService.AddProduct(createProduct); return Ok(Product);
        }

        [HttpPost("UpdateProduct")]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductDto updateProduct)
        {
            var Product = await _ProductService.UpdateProduct(updateProduct); return Ok(Product);
        }

        [HttpGet("GetProduct")]
        public async Task<IActionResult> GetProducts()
        {
            var Product = await _ProductService.GetAllProducts(); return Ok(Product);
        }

        [HttpGet("GetStoreProducts")]
        public async Task<IActionResult> GetStoreProducts(int StoreId)
        {
            var Product = await _ProductService.GetAllProductsByStoreId(StoreId); return Ok(Product);
        }

        [HttpDelete("DeleteProduct")]
        public async Task<IActionResult> DeleteProduct(int Id)
        {
            var Product = await _ProductService.DeleteProduct(Id); return Ok(Product);
        }
    }
}
