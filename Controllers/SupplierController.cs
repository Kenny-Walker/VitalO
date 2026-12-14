using Microsoft.AspNetCore.Mvc;
using VitalO.Interface.IService;
using VitalO.Models.DTOs;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace VitalO.Controllers
{
    [Route("api/[Supplier]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        ISupplierService _SupplierService;
        public SupplierController(ISupplierService SupplierService)
        {
            _SupplierService = SupplierService;
        }

        [HttpPost("AddSupplier")]
        public async Task<IActionResult> AddSupplier([FromBody] AddSupplierDto createSupplier)
        {
            var Supplier = await _SupplierService.AddSupplier(createSupplier); return Ok(Supplier);
        }

        [HttpPost("AddStoreSupplier")]
        public async Task<IActionResult> AddStoreSupplier([FromBody] AddStoreSupplierDto createSupplier)
        {
            var Supplier = await _SupplierService.AssignStoreSupplier(createSupplier); return Ok(Supplier);
        }

        [HttpGet("GetStoreSupplier")]
        public async Task<IActionResult> GetStoreSuppliers(int StoreId)
        {
            var Supplier = await _SupplierService.GetStoreSuppliers(StoreId); return Ok(Supplier);
        }

        [HttpGet("GetSupplier")]
        public async Task<IActionResult> GetSuppliers()
        {
            var Supplier = await _SupplierService.GetSuppliers(); return Ok(Supplier);
        }
    }
}
